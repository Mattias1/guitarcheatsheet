using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class IntervalTests {
  [Fact]
  public void EverySemitoneAboveTheRootHasALabel() {
    var c = Note.ParseRaw("C");

    Enumerable.Range(0, 12).Select(n => Interval.LabelOf(c, c + n)).Should().Equal(
        "1", "b2", "2", "b3", "3", "4", "#4", "5", "b6", "6", "b7", "7");
  }

  [Fact]
  public void LabelsWrapAroundTheOctave() {
    Interval.LabelOf(Note.ParseRaw("G"), Note.ParseRaw("F")).Should().Be("b7");
  }
}
