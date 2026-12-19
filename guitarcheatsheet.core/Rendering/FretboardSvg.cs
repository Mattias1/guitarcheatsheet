using System.Text;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Rendering;

public static class FretboardSvg {
  private const string _scaleFadeId = "fade-scale";
  private const string _highlightFadeId = "fade-highlight";
  private const string _cagedFadeId = "fade-caged";

  public static string Render(AppState state) {
    var svg = new StringBuilder();
    SvgHelper.AppendSvgStart(svg);
    AppendDefinitions(svg);
    AppendFrettedCells(svg, state);
    AppendOpenStrings(svg, state);
    AppendGrid(svg, state.InstrumentDisplay);
    AppendFretNumbers(svg, state.InstrumentDisplay);
    SvgHelper.AppendSvgEnd(svg);
    return svg.ToString();
  }

  private static void AppendDefinitions(StringBuilder svg) {
    svg.Append("<defs>");
    AppendFade(svg, _scaleFadeId, Theme.ScaleFill);
    AppendFade(svg, _highlightFadeId, Theme.HighlightFill);
    AppendFade(svg, _cagedFadeId, Theme.CagedFill);
    svg.Append("</defs>");
  }

  private static void AppendFade(StringBuilder svg, string id, string color) {
    svg.Append($"<linearGradient id=\"{id}\"><stop offset=\"0\" stop-color=\"{Theme.Background}\"/>"
        + $"<stop offset=\"1\" stop-color=\"{color}\"/></linearGradient>");
  }

  private static void AppendFrettedCells(StringBuilder svg, AppState state) {
    var instrument = state.InstrumentDisplay;
    for (var stringIndex = 0; stringIndex < instrument.NrOfStrings; stringIndex++) {
      for (var fret = 1; fret <= instrument.NrOfFrets; fret++) {
        var note = instrument.Tuning[stringIndex] + fret;
        var noteState = SvgHelper.GetNoteState(state, note, fret);
        var x = Theme.OffsetX + (fret - 1) * Theme.CellWidth;
        var y = Theme.OffsetY + stringIndex * Theme.CellHeight;

        OpenCell(svg, stringIndex, fret, noteState);
        if (noteState != NoteState.None) {
          svg.Append($"<rect x=\"{x}\" y=\"{y}\" width=\"{Theme.CellWidth}\" height=\"{Theme.CellHeight}\""
              + $" fill=\"{SvgHelper.GetFillColor(noteState)}\"/>");
          AppendLabel(svg, SvgHelper.GetLabel(state, note), x + Theme.CellWidth / 2, y + Theme.CellHeight / 2, "middle");
        }
        svg.Append("</g>");
      }
    }
  }

  private static void AppendOpenStrings(StringBuilder svg, AppState state) {
    var instrument = state.InstrumentDisplay;
    for (var stringIndex = 0; stringIndex < instrument.NrOfStrings; stringIndex++) {
      var note = instrument.Tuning[stringIndex];
      var noteState = SvgHelper.GetNoteState(state, note, 0);
      var y = Theme.OffsetY + stringIndex * Theme.CellHeight;

      OpenCell(svg, stringIndex, 0, noteState);
      if (noteState != NoteState.None) {
        const int blockX = Theme.OffsetX - Theme.OpenStringWidth;
        var fadeId = noteState switch {
            NoteState.Highlighted => _highlightFadeId,
            NoteState.Caged => _cagedFadeId,
            _ => _scaleFadeId
        };
        svg.Append($"<rect x=\"{blockX}\" y=\"{y}\" width=\"{Theme.OpenStringWidth}\""
            + $" height=\"{Theme.CellHeight}\" fill=\"{SvgHelper.GetFillColor(noteState)}\"/>");
        svg.Append($"<rect x=\"{blockX - Theme.FadeWidth}\" y=\"{y}\" width=\"{Theme.FadeWidth}\""
            + $" height=\"{Theme.CellHeight}\" fill=\"url(#{fadeId})\"/>");
      }

      AppendLabel(svg, SvgHelper.GetLabel(state, note), Theme.OpenStringLabelX, y + Theme.CellHeight / 2, "end");
      svg.Append("</g>");
    }
  }

  private static void AppendLabel(StringBuilder svg, string label, int x, int y, string anchor) {
    svg.Append($"<text x=\"{x}\" y=\"{y}\" text-anchor=\"{anchor}\" dominant-baseline=\"central\">"
        + $"{HtmlHelper.Escape(label)}</text>");
  }

  private static void AppendGrid(StringBuilder svg, InstrumentDisplay instrumentDisplay) {
    var right = Theme.OffsetX + instrumentDisplay.NrOfFrets * Theme.CellWidth;
    var bottom = Theme.OffsetY + instrumentDisplay.NrOfStrings * Theme.CellHeight;

    svg.Append($"<g stroke=\"{Theme.Text}\" stroke-width=\"1\">");
    for (var i = 0; i <= instrumentDisplay.NrOfStrings; i++) {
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
    var y = Theme.OffsetY + instrumentDisplay.NrOfStrings * Theme.CellHeight + Theme.FretNumberGap;
    foreach (var fret in Theme.NumberedFrets) {
      var x = Theme.OffsetX + fret * Theme.CellWidth - Theme.CellWidth / 2;
      svg.Append($"<text class=\"fret-number\" x=\"{x}\" y=\"{y}\""
          + $" text-anchor=\"middle\" dominant-baseline=\"hanging\">{fret}</text>");
    }
  }

  private static void OpenCell(StringBuilder svg, int stringIndex, int fret, NoteState noteState) {
    svg.Append($"<g class=\"cell\" data-string=\"{stringIndex}\" data-fret=\"{fret}\""
        + $" data-state=\"{SvgHelper.GetNoteStateName(noteState)}\">");
  }

  private static void AppendLine(StringBuilder svg, int x1, int y1, int x2, int y2) =>
      svg.Append($"<line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\"/>");
}
