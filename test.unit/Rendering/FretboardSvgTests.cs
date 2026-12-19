using System.Xml.Linq;
using AwesomeAssertions;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Rendering;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Rendering;

public class FretboardSvgTests {
  private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

  [Theory]
  [MemberData(nameof(StringedInstruments))]
  public void DrawsACellPerStringAndFretIncludingOpenStrings(InstrumentDisplay instrumentDisplay) {
    var svg = Render(new AppState { InstrumentDisplay = instrumentDisplay });

    Cells(svg).Should().HaveCount(instrumentDisplay.Tuning.Count * (instrumentDisplay.NrOfFrets + 1));
  }

  public static TheoryData<InstrumentDisplay> StringedInstruments() =>
      [InstrumentDisplay.Guitar, .. InstrumentDisplay.Ukuleles];

  [Fact]
  public void ScaleNotesAreFilledAndLabelledWithTheirName() {
    var svg = Render(new AppState());

    Cell(svg, stringIndex: 0, fret: 1).Should().Be(("scale", "F"));
    Cell(svg, stringIndex: 0, fret: 2).Should().Be(("none", null));
  }

  [Fact]
  public void WithoutDisplayNotesLabelsShowTheIntervalFromTheKey() {
    var svg = Render(new AppState { DisplayNotes = false });

    Cell(svg, stringIndex: 0, fret: 1).Should().Be(("scale", "4"));
    Cell(svg, stringIndex: 0, fret: 0).Should().Be(("scale", "3"));
  }

  [Fact]
  public void IntervalsAreCorrectForScalesWithFewerNotes() {
    var svg = Render(new AppState { Scale = Scale.Pentatonic, DisplayNotes = false });

    Cell(svg, stringIndex: 0, fret: 3).Should().Be(("scale", "5"));
    Cell(svg, stringIndex: 0, fret: 5).Should().Be(("scale", "6"));
  }

  [Fact]
  public void NotesOfCheckedChordsAreHighlighted() {
    var svg = Render(new AppState { CheckedChords = [0] });

    Cell(svg, stringIndex: 0, fret: 0).Should().Be(("highlight", "E"));
    Cell(svg, stringIndex: 0, fret: 1).Should().Be(("scale", "F"));
    Cell(svg, stringIndex: 0, fret: 3).Should().Be(("highlight", "G"));
  }

  [Fact]
  public void HighlightedNoteOutsideTheScaleShowsItsInterval() {
    var svg = Render(new AppState { ChordsInKey = false, CheckedChords = [1], DisplayNotes = false });

    Cell(svg, stringIndex: 0, fret: 11).Should().Be(("highlight", "b3"));
  }

  [Theory]
  [InlineData(true, "E")]
  [InlineData(false, "b3")]
  public void OpenStringsOutsideTheScaleAreStillLabelled(bool displayNotes, string label) {
    var svg = Render(new AppState { Key = Note.Parse("C#"), DisplayNotes = displayNotes });

    Cell(svg, stringIndex: 0, fret: 0).Should().Be(("none", label));
  }

  [Fact]
  public void CagedPositionMarksTheScaleNotesInsideItsBox() {
    var svg = Render(new AppState { CagedShapes = [CagedShape.C] });

    IsCaged(svg, stringIndex: 0, fret: 0).Should().BeTrue();
    IsCaged(svg, stringIndex: 0, fret: 1).Should().BeTrue();
    IsCaged(svg, stringIndex: 0, fret: 2).Should().BeFalse("F# is not in C major");
    IsCaged(svg, stringIndex: 0, fret: 5).Should().BeFalse("fret 5 is outside the C-shape box");
    Cell(svg, stringIndex: 0, fret: 1).Should().Be(("scale", "F"));
  }

  [Fact]
  public void CagedCellsGetAGentlerShadeAndChordHighlightsWin() {
    var svg = Render(new AppState { CagedShapes = [CagedShape.C], CheckedChords = [0] });

    Fill(svg, stringIndex: 0, fret: 1).Should().Be(Theme.CagedFill);
    Fill(svg, stringIndex: 0, fret: 3).Should().Be(Theme.HighlightFill);
    Fill(svg, stringIndex: 0, fret: 5).Should().Be(Theme.ScaleFill);
  }

  [Fact]
  public void WithoutACagedPositionNothingIsMarked() {
    var svg = Render(new AppState());

    Cells(svg).Should().NotContain(c => c.Attribute("data-caged") != null);
  }

  [Fact]
  public void NumbersTheUsualMarkerFrets() {
    var svg = Render(new AppState());

    svg.Descendants(Svg + "text").Where(t => (string?)t.Attribute("class") == "fret-number").Select(t => t.Value)
        .Should().Equal("3", "5", "7", "9", "12");
  }

  private static XDocument Render(AppState state) => XDocument.Parse(FretboardSvg.Render(state));

  private static IEnumerable<XElement> Cells(XDocument svg) =>
      svg.Descendants(Svg + "g").Where(g => (string?)g.Attribute("class") == "cell");

  private static XElement FindCell(XDocument svg, int stringIndex, int fret) =>
      Cells(svg).Single(g => (int)g.Attribute("data-string")! == stringIndex && (int)g.Attribute("data-fret")! == fret);

  private static (string State, string? Label) Cell(XDocument svg, int stringIndex, int fret) {
    var cell = FindCell(svg, stringIndex, fret);
    return ((string)cell.Attribute("data-state")!, cell.Element(Svg + "text")?.Value);
  }

  private static string? Fill(XDocument svg, int stringIndex, int fret) =>
      (string?)FindCell(svg, stringIndex, fret).Element(Svg + "rect")?.Attribute("fill");

  private static bool IsCaged(XDocument svg, int stringIndex, int fret) =>
      (string?)FindCell(svg, stringIndex, fret).Attribute("data-caged") == "true";
}
