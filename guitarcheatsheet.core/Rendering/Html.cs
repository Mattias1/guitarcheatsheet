using System.Collections.Generic;
using System.Text;

namespace GuitarCheatSheet.Core.Rendering;

internal static class Html {
  public static string Escape(string text) {
    var builder = new StringBuilder(text.Length);
    foreach (var c in text) {
      builder.Append(c switch {
        '&' => "&amp;",
        '<' => "&lt;",
        '>' => "&gt;",
        '"' => "&quot;",
        _ => c.ToString(),
      });
    }
    return builder.ToString();
  }

  public static void AppendSelect(StringBuilder html, string name, IEnumerable<string> options, string selected) {
    html.Append($"<select name=\"{name}\">");
    foreach (var option in options) {
      var isSelected = option == selected ? " selected" : "";
      var escaped = Escape(option);
      html.Append($"<option value=\"{escaped}\"{isSelected}>{escaped}</option>");
    }
    html.Append("</select>");
  }
}
