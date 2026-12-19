using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class ChordTests {
  [Theory]
  [InlineData("A,C#,E", "A")]
  [InlineData("A,C,E", "Am")]
  [InlineData("A,C,D#", "Adim")]
  [InlineData("A,C#,F", "Aaug")]
  [InlineData("A,D,E", "Asus4")]
  [InlineData("A,B,E", "Asus2")]
  [InlineData("A,C#,E,G", "A7")]
  [InlineData("A,C,E,G", "Am7")]
  [InlineData("A,C#,E,G#", "Amaj7")]
  [InlineData("A,C,D#,F#", "Adim7")] // TODO: Is this correct?
  [InlineData("A,C#,E,B", "A2")] // TODO: This chord doesn't exist - it's supposed to be Aadd9 (the A9 contains the 7 as well)
  [InlineData("A,C,E,B", "Am2")] // TODO: This one probably too
  [InlineData("A,A#,B", "A?")]
  public void TestChordNames(string notes, string expected) {
    Chord.FromNotes(notes).Name.Should().Be(expected);
  }

  [Fact]
  public void ChordConstructionDoesNotDependOnNoteOrder() {
    Chord.FromNotes("c,g,e").Name.Should().Be("C");
  }

  [Fact]
  public void TransposeMovesEveryNoteAndWraps() {
    var chord = Chord.FromNotes("A,C,E").Transpose(10);
    chord.ToString().Should().Be("Gm: G A# D");
  }

  [Fact]
  public void ToStringShowsTheNameAndNotesInChordOrder() {
    Chord.FromNotes("A,C,E").Transpose(3).ToString().Should().Be("Cm: C D# G");
  }

  [Fact]
  public void AChordNeedsMoreThanOneNote() {
    var createFunc = () => new Chord([Note.Default]);

    createFunc.Should().Throw<ArgumentException>();
  }
}
