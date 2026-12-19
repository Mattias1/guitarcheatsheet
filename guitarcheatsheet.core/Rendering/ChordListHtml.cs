using System.Text;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

public static class ChordListHtml {
  public static string Render(AppState state) {
    var chords = state.GetChordList();
    var html = new StringBuilder();
    for (var i = 0; i < chords.Count; i++) {
      var checkedAttribute = state.CheckedChordIndices.Contains(i) ? " checked" : "";
      html.Append("<label class=\"chord\">");
      html.Append($"<input type=\"checkbox\" name=\"{ControlName.Chord(i)}\"{checkedAttribute}>");
      html.Append($" {HtmlHelper.Escape(chords[i].ToString())}</label>");
    }
    return html.ToString();
  }
}
