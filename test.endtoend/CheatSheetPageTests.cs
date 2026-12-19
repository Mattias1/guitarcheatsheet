using AwesomeAssertions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Test.EndToEnd;

public class CheatSheetPageTests(SiteFixture site) : IClassFixture<SiteFixture>, IAsyncLifetime {
  private readonly List<string> _errors = [];
  private IPage _page = null!;

  public async ValueTask InitializeAsync() {
    _page = await site.Browser.NewPageAsync();
    _page.Console += (_, message) => { if (message.Type == "error") _errors.Add(message.Text); };
    _page.PageError += (_, error) => _errors.Add(error);
    await _page.GotoAsync(site.BaseUrl);
    await Expect(_page.Locator("#diagram svg")).ToBeVisibleAsync();
  }

  public async ValueTask DisposeAsync() => await _page.CloseAsync();

  [Fact]
  public async Task OpensOnCMajorForGuitar() {
    await Expect(_page.Locator("input[name='instrument'][value='Guitar']")).ToBeCheckedAsync();
    await Expect(_page.Locator("select[name='key']")).ToHaveValueAsync("C");
    await Expect(_page.Locator("#diagram .cell")).ToHaveCountAsync(6 * 15);
    await ExpectCell(stringIndex: 0, fret: 1, "scale", "F");
    await ExpectCell(stringIndex: 0, fret: 2, "none", "");
    await Expect(_page.Locator("#chords input")).ToHaveCountAsync(13);
    _errors.Should().BeEmpty();
  }

  [Fact]
  public async Task SettingsRedrawTheFretboard() {
    await _page.Locator("select[name='key']").SelectOptionAsync("G");
    await ExpectCell(stringIndex: 0, fret: 2, "scale", "F#");

    await _page.Locator("select[name='scale']").SelectOptionAsync("II. Dorian");
    await ExpectCell(stringIndex: 0, fret: 1, "scale", "F");

    await _page.Locator("input[name='notes']").UncheckAsync();
    await ExpectCell(stringIndex: 0, fret: 1, "scale", "b7");
    _errors.Should().BeEmpty();
  }

  [Fact]
  public async Task CheckingChordsHighlightsTheirNotes() {
    await Chord(0).ClickAsync();
    await ExpectCell(stringIndex: 0, fret: 3, "highlight", "G");

    await Chord(1).ClickAsync();
    await Expect(Chord(0)).Not.ToBeCheckedAsync();
    await ExpectCell(stringIndex: 0, fret: 3, "scale", "G");
    await ExpectCell(stringIndex: 0, fret: 1, "highlight", "F");

    await _page.Locator("input[name='multiple']").CheckAsync();
    await Chord(0).ClickAsync();
    await Expect(Chord(1)).ToBeCheckedAsync();
    await ExpectCell(stringIndex: 0, fret: 3, "highlight", "G");
    _errors.Should().BeEmpty();
  }

  [Fact]
  public async Task SwitchingToGenericChordsClearsTheCheckedChords() {
    await Chord(2).ClickAsync();

    await _page.Locator("input[name='inkey']").UncheckAsync();

    await Expect(_page.Locator("#chords input")).ToHaveCountAsync(10);
    await Expect(_page.Locator("#chords input:checked")).ToHaveCountAsync(0);
    await Expect(_page.Locator("#chords label").Nth(2)).ToHaveTextAsync("Cdim: C D# F#");
    _errors.Should().BeEmpty();
  }

  [Fact]
  public async Task InstrumentTabsSwitchBetweenGuitarPianoAndUkuleles() {
    await _page.Locator("input[name='caged:C']").CheckAsync();
    await Expect(_page.Locator("#diagram [data-caged='true']").First).ToBeVisibleAsync();

    await ClickTab("Piano");
    await Expect(_page.Locator("#diagram .key")).ToHaveCountAsync(24);
    await Expect(_page.Locator("#diagram .key[data-key='0']")).ToHaveAttributeAsync("data-state", "scale");
    await Expect(_page.Locator("input[name='caged:C']")).ToBeDisabledAsync();

    await _page.Locator("select[name='ukulele']").SelectOptionAsync("Baritone");
    await Expect(_page.Locator("input[name='instrument'][value='Ukulele']")).ToBeCheckedAsync();
    await Expect(_page.Locator("#diagram .cell")).ToHaveCountAsync(4 * 15);
    await Expect(_page.Locator("input[name='caged:C']")).ToBeEnabledAsync();
    await Expect(_page.Locator("#diagram [data-caged='true']").First).ToBeVisibleAsync();

    await ClickTab("Guitar");
    await ClickTab("Ukulele");
    await Expect(_page.Locator("#diagram .cell")).ToHaveCountAsync(4 * 15);
    await ExpectCell(stringIndex: 3, fret: 0, "scale", "D");
    _errors.Should().BeEmpty();
  }

  private ILocator Chord(int index) => _page.Locator($"input[name='chord:{index}']");

  private Task ClickTab(string name) =>
      _page.Locator($"label.tab:has(input[value='{name}'])").ClickAsync(new() { Position = new() { X = 4, Y = 4 } });

  private async Task ExpectCell(int stringIndex, int fret, string state, string label) {
    var cell = _page.Locator($"#diagram .cell[data-string='{stringIndex}'][data-fret='{fret}']");
    await Expect(cell).ToHaveAttributeAsync("data-state", state);
    await Expect(cell).ToHaveTextAsync(label);
  }
}
