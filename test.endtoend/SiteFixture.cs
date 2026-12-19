using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Test.EndToEnd;

public sealed class SiteFixture : IAsyncLifetime {
  private WebApplication? _server;
  private IPlaywright? _playwright;

  public IBrowser Browser { get; private set; } = null!;
  public string BaseUrl { get; private set; } = null!;

  public async ValueTask InitializeAsync() {
    await StartServerAsync();
    await StartBrowserAsync();
  }

  public async ValueTask DisposeAsync() {
    if (Browser is not null) {
      await Browser.DisposeAsync();
    }
    _playwright?.Dispose();
    if (_server is not null) {
      await _server.DisposeAsync();
    }
  }

  private async Task StartServerAsync() {
    var siteRoot = Path.Combine(AppContext.BaseDirectory, "site");
    if (!File.Exists(Path.Combine(siteRoot, "index.html"))) {
      throw new InvalidOperationException(
          $"Published site not found at '{siteRoot}'. Build the test project to publish it.");
    }

    var builder = WebApplication.CreateSlimBuilder();
    builder.WebHost.UseUrls("http://127.0.0.1:0");
    _server = builder.Build();

    var files = new PhysicalFileProvider(siteRoot);
    var contentTypes = new FileExtensionContentTypeProvider();
    contentTypes.Mappings[".mjs"] = "text/javascript";
    contentTypes.Mappings[".wasm"] = "application/wasm";
    _server.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
    _server.UseStaticFiles(new StaticFileOptions {
      FileProvider = files,
      ContentTypeProvider = contentTypes,
      ServeUnknownFileTypes = true,
    });

    await _server.StartAsync();
    BaseUrl = _server.Services.GetRequiredService<IServer>()
        .Features.GetRequiredFeature<IServerAddressesFeature>().Addresses.First();
  }

  private async Task StartBrowserAsync() {
    var exitCode = Microsoft.Playwright.Program.Main(["install", "firefox"]);
    if (exitCode != 0) {
      throw new InvalidOperationException($"Installing Firefox for Playwright failed with exit code {exitCode}.");
    }

    _playwright = await Playwright.CreateAsync();
    Browser = await _playwright.Firefox.LaunchAsync();
  }
}
