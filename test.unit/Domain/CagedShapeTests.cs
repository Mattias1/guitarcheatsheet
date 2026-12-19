using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class CagedShapeTests {
  private const int _frets = 14;
  private static readonly int[] _standardTuningAboveLowE = [0, 5, 10, 15, 19, 24];
  private static readonly Note _lowE = Note.Parse("E");

  [Theory]
  [InlineData("II. Dorian", "E", 2, 5)]
  [InlineData("IV. Lydian", "C", 4, 7)]
  public void ScalesUseTheBoxesOfTheirParentMajor(string scale, string shape, int from, int to) {
    var boxes = CagedShape.FromName(shape).Boxes(Note.ParseRaw("A"), Scale.FromName(scale), _frets);

    boxes.Should().Contain((from, to));
  }

  // TODO: What's this test about? Delete it?
  [Fact]
  public void EveryPositionPlaysEachModeAndThePentatonicInOrderWithoutGapsOrRepeats() {
    var root = Note.Parse("C");
    foreach (var scale in Scale.All.Where(s => s.AllowsChordsInKey || s == Scale.Pentatonic)) {
      foreach (var shape in CagedShape.All) {
        var played = PlayUpThePosition(root, scale, shape.Boxes(root.NormalizedNumber, scale, frets: 30)[^1]);

        var allScaleNotes = Enumerable.Range(played[0], played[^1] - played[0] + 1)
            .Where(p => scale.Contains(root, _lowE + p));
        played.Should().Equal(allScaleNotes, $"{shape} position of C {scale}");
      }
    }
  }

  private static List<int> PlayUpThePosition(Note root, Scale scale, (int From, int To) box) {
    return _standardTuningAboveLowE
        .SelectMany(open => Enumerable.Range(box.From, box.To - box.From + 1).Select(fret => open + fret))
        .Where(pitch => scale.Contains(root, _lowE + pitch))
        .ToList();
  }

  [Theory]
  [InlineData("C", 0, 3)]
  [InlineData("A", 2, 6)]
  [InlineData("G", 4, 8)]
  [InlineData("E", 7, 10)]
  [InlineData("D", 9, 13)]
  public void CMajorPositionsMatchTheUsualCharts(string shape, int from, int to) {
    var boxes = CagedShape.FromName(shape).Boxes(Note.ParseRaw("C"), Scale.Ionian, _frets);

    boxes.Should().Contain((from, to));
  }

  [Fact]
  public void APositionRepeatsAnOctaveHigherClippedToTheNeck() {
    var boxes = CagedShape.C.Boxes(Note.ParseRaw("C"), Scale.Ionian, _frets);

    boxes.Should().Equal((0, 3), (12, 14));
  }

  [Fact]
  public void APatternReachingBelowTheNutStopsAtTheOpenStrings() {
    var boxes = CagedShape.A.Boxes(Note.ParseRaw("A"), Scale.Ionian, _frets);

    boxes.Should().Equal((0, 3), (11, 14));
  }

  [Theory]
  [InlineData("C", 0, 3)]
  [InlineData("A", 2, 6)]
  [InlineData("G", 4, 8)]
  [InlineData("E", 7, 10)]
  [InlineData("D", 9, 13)]
  public void MinorPositionsAreTheRelativeMajorBoxesWithTheSameNames(string shape, int from, int to) {
    var boxes = CagedShape.FromName(shape).Boxes(Note.ParseRaw("A"), Scale.Aeolian, _frets);

    boxes.Should().Contain((from, to));
  }
}
