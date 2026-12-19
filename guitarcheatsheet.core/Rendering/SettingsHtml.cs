using System.Collections.Generic;
using System.Linq;
using System.Text;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;
using static GuitarCheatSheet.Core.Rendering.NoteDisplay;

namespace GuitarCheatSheet.Core.Rendering;

/// <summary>
/// The music settings, options and CAGED checkboxes. They are rendered once; afterwards the page only enables or
/// disables <see cref="ChordsInKeySelector"/> and <see cref="CagedSelector"/>, and checks the CAGED checkboxes
/// (<see cref="CagedCheckboxSelector"/>), since checking one can uncheck the others.
/// </summary>
public static class SettingsHtml {
  public const string ChordsInKeySelector = "input[name='" + Controls.ChordsInKey + "']";
  public const string CagedSelector = "#caged";

  public static string CagedCheckboxSelector(CagedShape shape) => $"input[name='{Controls.Caged(shape)}']";

  public static string Render(AppState state) {
    var html = new StringBuilder();
    html.Append("<div class=\"selects\">");
    AppendSelect(html, "Key", Controls.Key, Note.All.Select(n => n.Name), state.Key.Name);
    AppendSelect(html, "Scale", Controls.Scale, Scale.All.Select(s => s.Name), state.Scale.Name);
    html.Append("</div><div class=\"options\">");
    AppendCheckbox(html, "Display notes", Controls.DisplayNotes, state.DisplayNotes, isEnabled: true);
    AppendCheckbox(html, "Chords in key", Controls.ChordsInKey, state.ChordsInKey, state.CanUseChordsInKey);
    AppendCheckbox(html, "Multiple highlights", Controls.MultipleHighlights, state.MultipleHighlights, isEnabled: true);
    AppendCagedButtons(html, state);
    html.Append("</div>");
    return html.ToString();
  }

  private static void AppendSelect(
      StringBuilder html, string label, string name, IEnumerable<string> options, string selected) {
    html.Append($"<label>{label}: ");
    Html.AppendSelect(html, name, options, selected);
    html.Append("</label>");
  }

  private static void AppendCheckbox(StringBuilder html, string label, string name, bool isChecked, bool isEnabled) =>
      html.Append($"<label><input type=\"checkbox\" name=\"{name}\"" +
          $"{(isChecked ? " checked" : "")}{(isEnabled ? "" : " disabled")}> {label}</label>");

  private static void AppendCagedButtons(StringBuilder html, AppState state) {
    html.Append($"<fieldset id=\"caged\" class=\"caged\"{(state.CanUseCaged ? "" : " disabled")}>");
    html.Append("<legend>CAGED:</legend>");
    foreach (var shape in CagedShape.All) {
      var isChecked = state.CagedShapes.Contains(shape) ? " checked" : "";
      html.Append($"<label><input type=\"checkbox\" name=\"{Controls.Caged(shape)}\"{isChecked}>");
      html.Append($" {shape.Name}</label>");
    }
    html.Append("</fieldset>");
  }
}
