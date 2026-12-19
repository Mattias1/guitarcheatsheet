using GuitarCheatSheet.Core.Domain;
using System;
using System.Linq;
using System.Text;

namespace GuitarCheatSheet.Core.Rendering;

internal enum NoteState {
  None,
  InScale,
  Caged,
  Highlighted,
}

internal static class SvgHelper {
  private static readonly string[] _intervalLabels = ["1", "b2", "2", "b3", "3", "4", "#4", "5", "b6", "6", "b7", "7"];

  public static void AppendSvgStart(StringBuilder svg) {
    svg.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {Theme.Width} {Theme.Height}\""
        + $" font-family=\"{Theme.FontFamily}\" font-size=\"{Theme.FontSize}\" fill=\"{Theme.Text}\">"
        + $"<rect width=\"{Theme.Width}\" height=\"{Theme.Height}\" fill=\"{Theme.Background}\"/>");
  }

  public static void AppendSvgEnd(StringBuilder svg) => svg.Append("</svg>");

  public static NoteState GetNoteState(AppState state, Note note, int fret = -1) {
    var highlighted = state.GetHighlightedNotes();
    var cagedWindows = state.GetCagedWindows();
    var scaleContainsNote = state.Scale.Contains(state.Key, note);

    return highlighted.Contains(note) ? NoteState.Highlighted
        : scaleContainsNote && cagedWindows.Any(w => w.From <= fret && fret <= w.To) ? NoteState.Caged
        : scaleContainsNote ? NoteState.InScale
        : NoteState.None;
  }

  public static string GetLabel(AppState state, Note note) {
    return state.DisplayNotes ? note.Name : _intervalLabels[(note - state.Key.RawNumber).NormalizedNumber];
  }

  public static string GetFillColor(NoteState noteState) => noteState switch {
      NoteState.Highlighted => Theme.HighlightFill,
      NoteState.Caged => Theme.CagedFill,
      NoteState.InScale => Theme.ScaleFill,
      NoteState.None => Theme.Background,
      _ => throw new ArgumentException($"Unknown NoteState '{noteState}'.", nameof(noteState))
  };

  public static string GetNoteStateName(NoteState noteState) => noteState switch {
      NoteState.Highlighted => "highlight",
      NoteState.Caged => "caged",
      NoteState.InScale => "scale",
      NoteState.None => "none",
      _ => throw new ArgumentException($"Unknown NoteState '{noteState}'.", nameof(noteState))
  };
}
