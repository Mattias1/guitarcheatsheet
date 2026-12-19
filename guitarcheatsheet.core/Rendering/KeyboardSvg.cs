using System.Collections.Generic;
using System.Text;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

/// <summary>
/// Draws two octaves of a piano keyboard, C to B, as SVG: ivory and black keys, with a label on every key in the
/// scale or in a checked chord, and keys of checked chords shaded (darker white keys, lighter black keys). Every key
/// is a group with <c>data-key</c> (semitones above the first C) and <c>data-state</c> (<c>none</c>, <c>scale</c> or
/// <c>highlight</c>).
/// </summary>
public static class KeyboardSvg {
  private const int _octaves = 2;
  private static readonly int[] _whiteKeySemitones = [0, 2, 4, 5, 7, 9, 11];
  private static readonly (int Semitone, int WhiteKeysBefore)[] _blackKeys = [(1, 1), (3, 2), (6, 4), (8, 5), (10, 6)];
  private static readonly Note _c = Note.Parse("C");

  public static string Render(AppState state) {
    var highlighted = state.GetHighlightedNotes();
    var svg = new StringBuilder();
    NoteDisplay.AppendSvgStart(svg);
    AppendWhiteKeys(svg, state, highlighted);
    AppendBlackKeys(svg, state, highlighted);
    AppendCase(svg);
    svg.Append("</svg>");
    return svg.ToString();
  }

  private static void AppendWhiteKeys(StringBuilder svg, AppState state, IReadOnlySet<int> highlighted) {
    for (var octave = 0; octave < _octaves; octave++) {
      for (var i = 0; i < _whiteKeySemitones.Length; i++) {
        var x = Theme.OffsetX + (octave * _whiteKeySemitones.Length + i) * Theme.WhiteKeyWidth;
        var key = new KeyShape(
            x, Theme.WhiteKeyWidth, Theme.WhiteKeyHeight, Theme.WhiteKeyCorner,
            Theme.WhiteKeyFill, Theme.WhiteKeyHighlightFill, Theme.WhiteKeyText);
        AppendKey(svg, state, highlighted, octave * 12 + _whiteKeySemitones[i], key);
      }
    }
  }

  private static void AppendBlackKeys(StringBuilder svg, AppState state, IReadOnlySet<int> highlighted) {
    for (var octave = 0; octave < _octaves; octave++) {
      foreach (var (semitone, whiteKeysBefore) in _blackKeys) {
        var boundary = Theme.OffsetX + (octave * _whiteKeySemitones.Length + whiteKeysBefore) * Theme.WhiteKeyWidth;
        var key = new KeyShape(
            boundary - Theme.BlackKeyWidth / 2, Theme.BlackKeyWidth, Theme.BlackKeyHeight, Theme.BlackKeyCorner,
            Theme.BlackKeyFill, Theme.BlackKeyHighlightFill, Theme.Text);
        AppendKey(svg, state, highlighted, octave * 12 + semitone, key);
      }
    }
  }

  private static void AppendKey(
      StringBuilder svg, AppState state, IReadOnlySet<int> highlighted, int semitone, KeyShape key) {
    var note = _c + semitone;
    var noteState = NoteDisplay.StateOf(state, highlighted, note);
    svg.Append($"<g class=\"key\" data-key=\"{semitone}\" data-state=\"{NoteDisplay.NameOf(noteState)}\">");
    var fill = noteState == NoteState.Highlight ? key.HighlightFill : key.Fill;
    svg.Append($"<rect x=\"{key.X}\" y=\"{Theme.OffsetY}\" width=\"{key.Width}\" height=\"{key.Height}\"" +
        $" rx=\"{key.Corner}\" fill=\"{fill}\" stroke=\"{Theme.KeyEdge}\" stroke-width=\"1.5\"/>");
    if (noteState != NoteState.None) {
      var labelY = Theme.OffsetY + key.Height - Theme.KeyLabelInset;
      svg.Append($"<text x=\"{key.X + key.Width / 2}\" y=\"{labelY}\" text-anchor=\"middle\"" +
          $" dominant-baseline=\"central\" fill=\"{key.LabelColor}\">{Html.Escape(NoteDisplay.LabelOf(state, note.NormalizedNumber))}</text>");
    }
    svg.Append("</g>");
  }

  private static void AppendCase(StringBuilder svg) {
    var width = _octaves * _whiteKeySemitones.Length * Theme.WhiteKeyWidth;
    svg.Append($"<rect class=\"case\" x=\"{Theme.OffsetX - Theme.CaseOverhang}\"" +
        $" y=\"{Theme.OffsetY - Theme.CaseHeight + Theme.WhiteKeyCorner}\" width=\"{width + 2 * Theme.CaseOverhang}\"" +
        $" height=\"{Theme.CaseHeight}\" rx=\"3\" fill=\"{Theme.CaseFill}\"/>");
  }

  private sealed record KeyShape(
      int X, int Width, int Height, int Corner, string Fill, string HighlightFill, string LabelColor);
}
