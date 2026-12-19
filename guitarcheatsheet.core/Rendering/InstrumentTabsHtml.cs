using System.Linq;
using System.Text;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

public static class InstrumentTabsHtml {
  public static string RenderTabs(AppState state) {
    var html = new StringBuilder();
    AppendTab(html, state, InstrumentDisplay.GuitarTab);
    AppendTab(html, state, InstrumentDisplay.PianoTab);
    AppendTabStart(html, state, InstrumentDisplay.UkuleleTab);
    html.Append(' ');
    HtmlHelper.AppendSelect(html, ControlName.Ukulele, InstrumentDisplay.Ukuleles.Select(u => u.Variant), state.LastUkulele.Variant);
    AppendTabEnd(html);
    return html.ToString();
  }

  private static void AppendTab(StringBuilder html, AppState state, string tab) {
    AppendTabStart(html, state, tab);
    AppendTabEnd(html);
  }

  private static void AppendTabStart(StringBuilder html, AppState state, string tab) {
    var isChecked = state.InstrumentDisplay.Tab == tab ? " checked" : "";
    html.Append("<label class=\"tab\">");
    html.Append($"<input type=\"radio\" name=\"{ControlName.Instrument}\" value=\"{tab}\"{isChecked}> {tab}");
  }

  private static void AppendTabEnd(StringBuilder html) => html.Append("</label>");

  public static string SelectedTabSelector(AppState state) =>
      $"input[name='{ControlName.Instrument}'][value='{state.InstrumentDisplay.Tab}']";

  public static string RenderInstrumentSvg(AppState state) =>
      state.InstrumentDisplay.IsKeyboard ? KeyboardSvg.Render(state) : FretboardSvg.Render(state);
}
