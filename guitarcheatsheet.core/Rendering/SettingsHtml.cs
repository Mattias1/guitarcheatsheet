using System.Collections.Generic;
using System.Linq;
using System.Text;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

public static class SettingsHtml {
  public const string ChordsInKeySelector = "input[name='" + ControlName.ChordsInKey + "']";
  public const string CagedSelector = "#caged";

  public static string CagedCheckboxSelector(CagedShape shape) => $"input[name='{ControlName.Caged(shape)}']";

  public static string Render(AppState state) {
    var html = new StringBuilder();
    html.Append("<div class=\"selects\">");
    AppendSelect(html, "Key", ControlName.Key, Note.All.Select(n => n.Name), state.Key.Name);
    AppendSelect(html, "Scale", ControlName.Scale, Scale.All.Select(s => s.Name), state.Scale.Name);
    html.Append("</div><div class=\"options\">");
    AppendCheckbox(html, "Display notes", ControlName.DisplayNotes, state.DisplayNotes, isEnabled: true);
    AppendCheckbox(html, "Chords in key", ControlName.ChordsInKey, state.ChordsInKey, state.CanUseChordsInKey);
    AppendCheckbox(html, "Multiple highlights", ControlName.MultipleHighlights, state.MultipleHighlights, isEnabled: true);
    AppendCagedButtons(html, state);
    html.Append("</div>");
    return html.ToString();
  }

  private static void AppendSelect(StringBuilder html, string label, string name, IEnumerable<string> options, string selected) {
    html.Append($"<label>{label}: ");
    HtmlHelper.AppendSelect(html, name, options, selected);
    html.Append("</label>");
  }

  private static void AppendCheckbox(StringBuilder html, string label, string name, bool isChecked, bool isEnabled) {
    html.Append($"<label><input type=\"checkbox\" name=\"{name}\""
        + $"{(isChecked ? " checked" : "")}{(isEnabled ? "" : " disabled")}> {label}</label>");
  }

  private static void AppendCagedButtons(StringBuilder html, AppState state) {
    html.Append($"<fieldset id=\"caged\" class=\"caged\"{(state.CanUseCaged ? "" : " disabled")}>");
    html.Append("<legend>CAGED:</legend>");
    foreach (var shape in CagedShape.All) {
      var checkedAttribute = state.CagedShapes.Contains(shape) ? " checked" : "";
      html.Append($"<label><input type=\"checkbox\" name=\"{ControlName.Caged(shape)}\"{checkedAttribute}>");
      html.Append($" {shape.Name}</label>");
    }
    html.Append("</fieldset>");
  }
}
