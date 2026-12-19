using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class ScaleTests {
  [Fact]
  public void ListsTheSevenModesFollowedByTheOtherScales() {
    Scale.All.Select(s => s.Name).Should().Equal(
        "I. Ionian (major)", "II. Dorian", "III. Phrygian", "IV. Lydian", "V. Mixolydian", "VI. Aeolian (minor)",
        "VII. Locrian", "Pentatonic", "Blues I", "Blues II");
  }

  [Theory]
  [InlineData("C", true)]
  [InlineData("B", true)]
  [InlineData("C#", false)]
  public void ContainsChecksMembershipRelativeToTheRoot(string rawNote, bool expected) {
    var key = Note.Parse("C");
    Scale.Ionian.Contains(key, Note.Parse(rawNote)).Should().Be(expected);
  }

  [Fact]
  public void ContainsIgnoresTheOctave() {
    var key = Note.Parse("C");
    Scale.Ionian.Contains(key, Note.Parse("F") + 12).Should().BeTrue();
  }

  [Fact]
  public void TheKeyIsTheRootOfEveryScale() {
    var key = Note.Parse("C");
    foreach (var scale in Scale.All) {
      if (scale.AllowsChordsInKey) {
        var firstChord = scale.BuildChord(key, 1, 3, 5);
        firstChord.Notes[0].Should().Be(key, $"Because it's the {key.Name} {scale.Name} scale");
      } else {
        scale.Contains(key, key).Should().BeTrue();
      }
    }
  }

  [Fact]
  public void EveryScaleHasExactlyTheNotesOfItsParentMajor() {
    var key = Note.Parse("C");
    foreach (var scale in Scale.All.Where(s => s.AllowsChordsInKey)) {
      var parent = key + scale.ParentMajorInterval;
      var notesInScale = Note.All.Where(n => scale.Contains(key, n));
      var expected = Note.All.Where(n => Scale.Ionian.Contains(parent, n));
      notesInScale.Should().Equal(expected, scale.Name);
    }
  }

  [Fact]
  public void FromNameRejectsUnknownScales() {
    var fromName = () => Scale.FromName("Chromatic");

    fromName.Should().Throw<ArgumentException>();
  }

  [Theory]
  [InlineData("1,3,5", "Em")]
  [InlineData("1,3,5,7", "Em7")]
  [InlineData("2,4,6", "F#dim")]
  [InlineData("7,3,4", "Dsus4")]
  [InlineData("6,1,3,5", "Cmaj7")]
  public void TestBuildChord(string noteOffsetsFromKey, string expectedName) {
    var scale = Scale.Aeolian;
    var key = Note.Parse("E");
    scale.BuildChord(key, noteOffsetsFromKey).Name.Should().Be(expectedName);
  }
}
