using System.Collections.Generic;
using System.Text;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

internal enum NoteState {
  None,
  Scale,
  Highlight,
}

/// <summary>How a note looks on any instrument: its state, fill and label, plus shared SVG helpers.</summary>
internal static class NoteDisplay {
  public static NoteState StateOf(AppState state, IReadOnlySet<int> highlighted, Note note) =>
      highlighted.Contains(note.NormalizedNumber) ? NoteState.Highlight
      : state.Scale.Contains(state.Key, note) ? NoteState.Scale
      : NoteState.None;

  public static string LabelOf(AppState state, int note) =>
      state.DisplayNotes ? Note.ToName(note) : Interval.LabelOf(state.Key.RawNumber, note);

  public static string FillOf(NoteState noteState, string noneFill) => noteState switch {
    NoteState.Scale => Theme.ScaleFill,
    NoteState.Highlight => Theme.HighlightFill,
    _ => noneFill,
  };

  public static string NameOf(NoteState noteState) => noteState switch {
    NoteState.Scale => "scale",
    NoteState.Highlight => "highlight",
    _ => "none",
  };

  public static void AppendSvgStart(StringBuilder svg) =>
      svg.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {Theme.Width} {Theme.Height}\"" +
          $" font-family=\"{Theme.FontFamily}\" font-size=\"{Theme.FontSize}\" fill=\"{Theme.Text}\">" +
          $"<rect width=\"{Theme.Width}\" height=\"{Theme.Height}\" fill=\"{Theme.Background}\"/>");

  public static void AppendLabel(StringBuilder svg, string label, int x, int y, string anchor) =>
      svg.Append($"<text x=\"{x}\" y=\"{y}\" text-anchor=\"{anchor}\" dominant-baseline=\"central\">" +
          $"{Html.Escape(label)}</text>");
}
