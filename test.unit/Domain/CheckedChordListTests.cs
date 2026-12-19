using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class CheckedChordListTests {
  [Fact]
  public void InKeyChordsOfCIonian() {
    var chords = CheckedChordList.GetChordList(Note.Parse("C"), Scale.Ionian, chordsInKey: true);

    chords.Select(c => c.ToString()).Should().Equal(
        "C: C E G", "Dm: D F A", "Em: E G B", "F: F A C", "G: G B D", "Am: A C E", "Bdim: B D F",
        "G7: G B D F", "Am7: A C E G", "Cmaj7: C E G B", "Fmaj7: F A C E", "Amadd9: A C E B", "Dmadd9: D F A E");
  }

  [Fact]
  public void InKeyChordsFollowTheScaleWithTheKeyAsRoot() {
    var chords = CheckedChordList.GetChordList(Note.Parse("C"), Scale.Dorian, chordsInKey: true);

    chords.Select(c => c.Name).Should().Equal(
        "Cm", "Dm", "D#", "F", "Gm", "Adim", "A#", "Gm7", "Am7b5", "Cm7", "F7", "A?", "D?");
  }

  [Fact]
  public void GenericChordsAreBuiltOnTheKey() {
    var chords = CheckedChordList.GetChordList(Note.Parse("G"), Scale.Ionian, chordsInKey: false);

    chords.Select(c => c.ToString()).Should().Equal(
        "G: G B D", "Gm: G A# D", "Gdim: G A# C#", "Gaug: G B D#",
        "Gsus4: G C D", "Gsus2: G A D",
        "G7: G B D F", "Gm7: G A# D F", "Gmaj7: G B D F#", "Gdim7: G A# C# E", "Gaug7: G B D# F",
        "G6: G B D E", "Gm6: G A# D E",
        "Gadd9: G B D A", "Gmadd9: G A# D A", "Gadd4: G B C D");
  }

  [Fact]
  public void ScalesWithoutChordsInKeyFallBackToGenericChords() {
    var chords = CheckedChordList.GetChordList(Note.Parse("C"), Scale.Pentatonic, chordsInKey: true);

    chords.Should().HaveCount(16);
    chords[0].Name.Should().Be("C");
    chords[1].Name.Should().Be("Cm");
  }
}
