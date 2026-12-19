using System.Linq;
using System.Text;
using GuitarCheatSheet.Core.App;

namespace GuitarCheatSheet.Core.Rendering;

/// <summary>
/// The instrument tabs: radio inputs styled as tabs, the Ukulele tab with a variant dropdown. They are rendered once;
/// afterwards the page only checks the tab from <see cref="SelectedTabSelector"/>.
/// </summary>
public static class InstrumentTabsHtml {
  public static string RenderTabs(AppState state) {
    var html = new StringBuilder();
    AppendTabStart(html, state, InstrumentDisplay.GuitarTab);
    html.Append("</label>");
    AppendTabStart(html, state, InstrumentDisplay.PianoTab);
    html.Append("</label>");
    AppendTabStart(html, state, InstrumentDisplay.UkuleleTab);
    html.Append(' ');
    Html.AppendSelect(html, Controls.Ukulele, InstrumentDisplay.Ukuleles.Select(u => u.Variant), state.LastUkulele.Variant);
    html.Append("</label>");
    return html.ToString();
  }

  public static string SelectedTabSelector(AppState state) =>
      $"input[name='{Controls.Instrument}'][value='{state.InstrumentDisplay.Tab}']";

  private static void AppendTabStart(StringBuilder html, AppState state, string tab) {
    var isChecked = state.InstrumentDisplay.Tab == tab ? " checked" : "";
    html.Append("<label class=\"tab\">");
    html.Append($"<input type=\"radio\" name=\"{Controls.Instrument}\" value=\"{tab}\"{isChecked}> {tab}");
  }

  /// <summary>Draws the selected instrument: a keyboard for the piano, a neck for stringed instruments.</summary>
  public static string RenderInstrumentSvg(AppState state)
    => state.InstrumentDisplay.IsKeyboard ? KeyboardSvg.Render(state) : FretboardSvg.Render(state);
}
