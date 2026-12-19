using System.Text;
using GuitarCheatSheet.Core.App;

namespace GuitarCheatSheet.Core.Rendering;

public static class ChordListHtml {
  public static string Render(AppState state) {
    var chords = state.GetChords();
    var html = new StringBuilder();
    for (var i = 0; i < chords.Count; i++) {
      var isChecked = state.CheckedChords.Contains(i) ? " checked" : "";
      html.Append("<label class=\"chord\">");
      html.Append($"<input type=\"checkbox\" name=\"{Controls.Chord(i)}\"{isChecked}>");
      html.Append($" {Html.Escape(chords[i].ToString())}</label>");
    }
    return html.ToString();
  }
}
