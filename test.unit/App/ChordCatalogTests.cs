using AwesomeAssertions;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.App;

public class ChordCatalogTests {
  [Fact]
  public void InKeyChordsOfCIonian() {
    var chords = ChordCatalog.For(Note.Parse("C"), Scale.Ionian, chordsInKey: true);

    chords.Select(c => c.ToString()).Should().Equal(
        "C: C E G", "Dm: D F A", "Em: E G B", "F: F A C", "G: G B D", "Am: A C E", "Bdim: B D F",
        "G7: G B D F", "Am7: A C E G", "Cmaj7: C E G B", "Fmaj7: F A C E", "Am2: A C E B", "Dm2: D F A E");
  }

  [Fact]
  public void InKeyChordsFollowTheScaleWithTheKeyAsRoot() {
    var chords = ChordCatalog.For(Note.Parse("C"), Scale.Dorian, chordsInKey: true);

    chords.Select(c => c.Name).Should().Equal(
        "Cm", "Dm", "D#", "F", "Gm", "Adim", "A#", "Gm7", "A?", "Cm7", "F7", "A?", "D?");
  }

  [Fact]
  public void GenericChordsAreBuiltOnTheKey() {
    var chords = ChordCatalog.For(Note.Parse("G"), Scale.Ionian, chordsInKey: false);

    chords.Select(c => c.ToString()).Should().Equal(
        "G: G B D", "Gm: G A# D", "Gdim: G A# C#", "Gsus4: G C D", "Gsus2: G A D",
        "G7: G B D F", "Gm7: G A# D F", "Gmaj7: G B D F#", "G2: G B D A", "Gm2: G A# D A");
  }

  [Fact]
  public void ScalesWithoutChordsInKeyFallBackToGenericChords() {
    var chords = ChordCatalog.For(Note.Parse("C"), Scale.Pentatonic, chordsInKey: true);

    chords.Should().HaveCount(10);
    chords[1].Name.Should().Be("Cm");
  }
}
