using System.Collections.Generic;
using System.Linq;
using System.Text;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

/// <summary>
/// Draws a stringed instrument's neck as SVG. Every cell is a group with <c>data-string</c> (0 = top row),
/// <c>data-fret</c> (0 = open string), <c>data-state</c> (<c>none</c>, <c>scale</c> or <c>highlight</c>) and,
/// inside the selected CAGED position, <c>data-caged="true"</c>. A chord highlight wins over the CAGED shade.
/// </summary>
public static class FretboardSvg {
  private const string ScaleFadeId = "fade-scale";
  private const string HighlightFadeId = "fade-highlight";
  private const string CagedFadeId = "fade-caged";

  public static string Render(AppState state) {
    var cells = new CellContext(state, state.GetHighlightedNotes(), state.GetCagedBoxes());
    var svg = new StringBuilder();
    NoteDisplay.AppendSvgStart(svg);
    AppendDefinitions(svg);
    AppendFrettedCells(svg, cells);
    AppendOpenStrings(svg, cells);
    AppendGrid(svg, state.InstrumentDisplay);
    AppendFretNumbers(svg, state.InstrumentDisplay);
    svg.Append("</svg>");
    return svg.ToString();
  }

  private static void AppendDefinitions(StringBuilder svg) {
    svg.Append("<defs>");
    AppendFade(svg, ScaleFadeId, Theme.ScaleFill);
    AppendFade(svg, HighlightFadeId, Theme.HighlightFill);
    AppendFade(svg, CagedFadeId, Theme.CagedFill);
    svg.Append("</defs>");
  }

  private static void AppendFade(StringBuilder svg, string id, string color) =>
      svg.Append($"<linearGradient id=\"{id}\"><stop offset=\"0\" stop-color=\"{Theme.Background}\"/>" +
          $"<stop offset=\"1\" stop-color=\"{color}\"/></linearGradient>");

  private static void AppendFrettedCells(StringBuilder svg, CellContext cells) {
    var instrument = cells.State.InstrumentDisplay;
    for (var stringIndex = 0; stringIndex < instrument.Tuning.Count; stringIndex++) {
      for (var fret = 1; fret <= instrument.NrOfFrets; fret++) {
        var note = instrument.Tuning[stringIndex] + fret;
        var noteState = NoteDisplay.StateOf(cells.State, cells.Highlighted, note);
        var isCaged = cells.IsCaged(note, fret);
        var x = Theme.OffsetX + (fret - 1) * Theme.CellWidth;
        var y = Theme.OffsetY + stringIndex * Theme.CellHeight;

        OpenCell(svg, stringIndex, fret, noteState, isCaged);
        if (noteState != NoteState.None) {
          svg.Append($"<rect x=\"{x}\" y=\"{y}\" width=\"{Theme.CellWidth}\" height=\"{Theme.CellHeight}\"" +
              $" fill=\"{CellFill(noteState, isCaged)}\"/>");
          NoteDisplay.AppendLabel(svg, NoteDisplay.LabelOf(cells.State, note.RawNumber), x + Theme.CellWidth / 2, y + Theme.CellHeight / 2, "middle");
        }
        svg.Append("</g>");
      }
    }
  }

  private static void AppendOpenStrings(StringBuilder svg, CellContext cells) {
    var tuning = cells.State.InstrumentDisplay.Tuning;
    for (var stringIndex = 0; stringIndex < tuning.Count; stringIndex++) {
      var note = tuning[stringIndex];
      var noteState = NoteDisplay.StateOf(cells.State, cells.Highlighted, note);
      var isCaged = cells.IsCaged(note, 0);
      var y = Theme.OffsetY + stringIndex * Theme.CellHeight;

      OpenCell(svg, stringIndex, 0, noteState, isCaged);
      if (noteState != NoteState.None) {
        var blockX = Theme.OffsetX - Theme.OpenStringWidth;
        var fadeId = noteState == NoteState.Highlight ? HighlightFadeId : isCaged ? CagedFadeId : ScaleFadeId;
        svg.Append($"<rect x=\"{blockX}\" y=\"{y}\" width=\"{Theme.OpenStringWidth}\"" +
            $" height=\"{Theme.CellHeight}\" fill=\"{CellFill(noteState, isCaged)}\"/>");
        svg.Append($"<rect x=\"{blockX - Theme.FadeWidth}\" y=\"{y}\" width=\"{Theme.FadeWidth}\"" +
            $" height=\"{Theme.CellHeight}\" fill=\"url(#{fadeId})\"/>");
      }
      NoteDisplay.AppendLabel(svg, NoteDisplay.LabelOf(cells.State, note.RawNumber), Theme.OpenStringLabelX, y + Theme.CellHeight / 2, "end");
      svg.Append("</g>");
    }
  }

  private static void AppendGrid(StringBuilder svg, InstrumentDisplay instrumentDisplay) {
    var strings = instrumentDisplay.Tuning.Count;
    var right = Theme.OffsetX + instrumentDisplay.NrOfFrets * Theme.CellWidth;
    var bottom = Theme.OffsetY + strings * Theme.CellHeight;

    svg.Append($"<g stroke=\"{Theme.Text}\" stroke-width=\"1\">");
    for (var i = 0; i <= strings; i++) {
      var y = Theme.OffsetY + i * Theme.CellHeight;
      AppendLine(svg, Theme.NutX, y, right, y);
    }
    for (var i = 0; i <= instrumentDisplay.NrOfFrets; i++) {
      var x = Theme.OffsetX + i * Theme.CellWidth;
      AppendLine(svg, x, Theme.OffsetY, x, bottom);
    }
    AppendLine(svg, Theme.NutX, Theme.OffsetY, Theme.NutX, bottom);
    svg.Append("</g>");
  }

  private static void AppendFretNumbers(StringBuilder svg, InstrumentDisplay instrumentDisplay) {
    var y = Theme.OffsetY + instrumentDisplay.Tuning.Count * Theme.CellHeight + Theme.FretNumberGap;
    foreach (var fret in Theme.NumberedFrets) {
      var x = Theme.OffsetX + fret * Theme.CellWidth - Theme.CellWidth / 2;
      svg.Append($"<text class=\"fret-number\" x=\"{x}\" y=\"{y}\"" +
          $" text-anchor=\"middle\" dominant-baseline=\"hanging\">{fret}</text>");
    }
  }

  private static void OpenCell(StringBuilder svg, int stringIndex, int fret, NoteState noteState, bool isCaged) =>
      svg.Append($"<g class=\"cell\" data-string=\"{stringIndex}\" data-fret=\"{fret}\"" +
          $" data-state=\"{NoteDisplay.NameOf(noteState)}\"{(isCaged ? " data-caged=\"true\"" : "")}>");

  private static string CellFill(NoteState noteState, bool isCaged) =>
      isCaged && noteState == NoteState.Scale ? Theme.CagedFill : NoteDisplay.FillOf(noteState, Theme.Background);

  private static void AppendLine(StringBuilder svg, int x1, int y1, int x2, int y2) =>
      svg.Append($"<line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\"/>");

  private sealed record CellContext(
      AppState State, IReadOnlySet<int> Highlighted, IReadOnlyList<(int From, int To)> CagedBoxes) {
    public bool IsCaged(Note note, int fret) =>
        State.Scale.Contains(State.Key, note) && CagedBoxes.Any(box => fret >= box.From && fret <= box.To);
  }
}
