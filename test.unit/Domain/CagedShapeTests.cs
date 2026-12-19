using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;
using FretWindow = GuitarCheatSheet.Core.Domain.CagedShape.FretWindow;

namespace Test.Unit.Domain;

public class CagedShapeTests {
  private const int _frets = 14;

  [Theory]
  [InlineData("C", 0, 3)]
  [InlineData("A", 2, 6)]
  [InlineData("G", 4, 8)]
  [InlineData("E", 7, 10)]
  [InlineData("D", 9, 13)]
  public void CMajorPositionsMatchTheUsualCharts(string shape, int from, int to) {
    var windows = CagedShape.FromName(shape).Windows(Note.Parse("C"), Scale.Ionian, _frets);

    windows.Should().Contain(new FretWindow(from, to));
  }

  [Theory]
  [InlineData("C", 0, 3)]
  [InlineData("A", 2, 6)]
  [InlineData("G", 4, 8)]
  [InlineData("E", 7, 10)]
  [InlineData("D", 9, 13)]
  public void MinorPositionsComeFromTheRelativeMajorPositions(string shape, int from, int to) {
    var windows = CagedShape.FromName(shape).Windows(Note.Parse("A"), Scale.Aeolian, _frets);

    windows.Should().Contain(new FretWindow(from, to));
  }

  [Theory]
  [InlineData("II. Dorian", "E", 2, 5)]
  [InlineData("IV. Lydian", "C", 4, 7)]
  public void ScalesUseTheWindowsOfTheirParentMajor(string scale, string shape, int from, int to) {
    var windows = CagedShape.FromName(shape).Windows(Note.Parse("A"), Scale.FromName(scale), _frets);

    windows.Should().Contain(new FretWindow(from, to));
  }

  [Fact]
  public void APositionRepeatsAnOctaveHigherClippedToTheNeck() {
    var windows = CagedShape.C.Windows(Note.Parse("C"), Scale.Ionian, _frets);

    windows.Should().Equal(new FretWindow(0, 3), new FretWindow(12, 14));
  }

  [Fact]
  public void APatternReachingBelowTheNutStopsAtTheOpenStrings() {
    var windows = CagedShape.A.Windows(Note.Parse("A"), Scale.Ionian, _frets);

    windows.Should().Equal(new FretWindow(0, 3), new FretWindow(11, 14));
  }
}
