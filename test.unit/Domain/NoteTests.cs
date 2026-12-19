using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class NoteTests {
  [Fact]
  public void TestNames() {
    Note.All.Select(n => n.Name).Should().Equal("A", "A#", "B", "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#");
  }

  [Fact]
  public void ParseIsTheInverseOfName() {
    foreach (var note in Note.All) {
      Note.Parse(note.Name).Should().Be(note);
    }
  }

  [Theory]
  [InlineData("F", "F")]
  [InlineData("F#", "F#")]
  [InlineData("Eb", "D#")]
  [InlineData("Ab", "G#")]
  [InlineData("Cb", "B")]
  [InlineData("e", "E")]
  [InlineData("eb", "D#")]
  public void ParseAcceptsValidNames(string name, string expected) {
    Note.Parse(name).Name.Should().Be(expected);
  }

  [Theory]
  [InlineData("")]
  [InlineData("H")]
  [InlineData("Cx")]
  [InlineData("C##")]
  [InlineData("E##")]
  public void ParseRejectsInvalidNames(string name) {
    var parseFunc = () => Note.Parse(name);
    parseFunc.Should().Throw<FormatException>();
  }

  [Theory]
  [InlineData(7, 7)]
  [InlineData(12, 0)]
  [InlineData(25, 1)]
  [InlineData(-1, 11)]
  public void NormalizedNumberWrapsIntoOneOctave(int semiTones, int expected) {
    var note = Note.Default + semiTones;
    note.NormalizedNumber.Should().Be(expected);
  }

  [Theory]
  [InlineData("A")]
  [InlineData("C#")]
  [InlineData(null)]
  public void TestEquals(string? rawNote) {
    var left = rawNote is null ? null : Note.Parse(rawNote);
    var right = rawNote is null ? null : Note.Parse(rawNote);

    if (right is null) {
      left.Should().BeNull();
    } else {
      left?.Should().Be(right); // Strange, `this` from `Should()` is annotated as not nullable
    }
    left?.CompareTo(right).Should().Be(0);
    left?.Equals(right).Should().BeTrue();
    left?.GetHashCode().Should().Be(right?.GetHashCode() ?? 0);
    (left == right).Should().BeTrue();
    (left != right).Should().BeFalse();
  }

  [Theory]
  [InlineData("C", "C#")]
  [InlineData("A", null)]
  [InlineData( null, "A")]
  public void TestNotEquals(string? leftRawNote, string? rightRawNote) {
    var left = leftRawNote is null ? null : Note.Parse(leftRawNote);
    var right = rightRawNote is null ? null : Note.Parse(rightRawNote);

    if (right is null) {
      left?.Should().NotBeNull();
    } else {
      left.Should().NotBe(right);
    }
    // Don't check hash codes here - it's fine if they match (hopefully accidentally)
    left?.CompareTo(right).Should().NotBe(0);
    left?.Equals(right).Should().BeFalse();
    (left == right).Should().BeFalse();
    (left != right).Should().BeTrue();
  }

  [Fact]
  public void NotesInDifferentOctavesAreNotEqual() {
    var left = Note.Parse("C");
    var right = left + 12;
    left.Should().NotBe(right);
  }

  [Theory]
  [InlineData("C", 4, "E")]
  [InlineData("G", 2, "A")]
  [InlineData("C#", 24, "C#")]
  [InlineData("F#", -24, "F#")]
  [InlineData("C", -3, "A")]
  [InlineData(null, 4, null)]
  public void TestAdditionAndSubtraction(string? rawNote, int semiTones, string? expectedName) {
    var note = rawNote is null ? null : Note.Parse(rawNote);
    if (note is null) {
      (note + semiTones).Should().BeNull();
      (note - -semiTones).Should().BeNull();
    } else {
      (note + semiTones).Name.Should().Be(expectedName);
      (note - -semiTones).Name.Should().Be(expectedName);
    }
  }

  [Fact]
  public void AdditionAndSubtractionPastOctavesAreNotEqual() {
    var note = Note.Parse("C");
    (note + 12).Should().NotBe(note);
    (note - 12).Should().NotBe(note);
  }
}
