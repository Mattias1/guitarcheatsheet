using AwesomeAssertions;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.App;

public class AppStateTests {
  [Fact]
  public void DefaultsToCMajorOnGuitar() {
    var state = new AppState();

    state.Key.Name.Should().Be("C");
    state.Scale.Should().BeSameAs(Scale.Ionian);
    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.Guitar);
    state.LastUkulele.Should().BeSameAs(InstrumentDisplay.SopranoUkulele);
    state.DisplayNotes.Should().BeTrue();
    state.ChordsInKey.Should().BeTrue();
    state.MultipleHighlights.Should().BeFalse();
    state.CagedShapes.Should().BeEmpty();
    state.CheckedChords.Should().BeEmpty();
  }

  [Fact]
  public void HighlightedNotesAreTheUnionOfTheCheckedChords() {
    var state = new AppState { CheckedChords = [0, 1] };

    state.GetHighlightedNotes().Select(Note.ToName).Should().BeEquivalentTo(["C", "E", "G", "D", "F", "A"]);
  }

  [Fact]
  public void HighlightedNotesAreNormalized() {
    var state = new AppState { ChordsInKey = false, CheckedChords = [8] };

    state.GetHighlightedNotes().Should().OnlyContain(n => n >= 0 && n < 12);
  }

  [Fact]
  public void CagedBoxesMoveWithTheUkuleleTuningAndDoNotApplyToThePiano() {
    var state = new AppState { CagedShapes = [CagedShape.E] };

    state.GetCagedBoxes().Should().Equal((7, 10));
    (state with { InstrumentDisplay = InstrumentDisplay.BaritoneUkulele }).GetCagedBoxes().Should().Equal((7, 10));
    (state with { InstrumentDisplay = InstrumentDisplay.TenorUkulele }).GetCagedBoxes().Should().Equal((2, 5), (14, 14));
    (state with { InstrumentDisplay = InstrumentDisplay.TenorUkuleleHalfStepDown }).GetCagedBoxes().Should().Equal((3, 6));
    (state with { InstrumentDisplay = InstrumentDisplay.Piano }).GetCagedBoxes().Should().BeEmpty();
  }

  [Fact]
  public void UkulelesAreTunedLikeTheTopStringsOfAGuitar() {
    InstrumentDisplay.Guitar.CagedOffset.Should().Be(0);
    InstrumentDisplay.SopranoUkulele.CagedOffset.Should().Be(5);
    InstrumentDisplay.TenorUkulele.CagedOffset.Should().Be(5);
    InstrumentDisplay.TenorUkuleleHalfStepDown.CagedOffset.Should().Be(4);
    InstrumentDisplay.BaritoneUkulele.CagedOffset.Should().Be(0);
    InstrumentDisplay.Piano.CagedOffset.Should().BeNull();
  }

  [Fact]
  public void CagedBoxesFollowTheRelativeMajorInMinorKeys() {
    var state = new AppState { Key = Note.Parse("A"), Scale = Scale.Aeolian, CagedShapes = [CagedShape.E] };

    state.GetCagedBoxes().Should().Contain((7, 10));
  }
}
