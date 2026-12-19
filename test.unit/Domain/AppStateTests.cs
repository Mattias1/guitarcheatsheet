using AwesomeAssertions;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Domain;

public class AppStateTests {
  [Fact]
  public void TestDefaults() {
    var state = new AppState();

    state.Key.Name.Should().Be("C");
    state.Scale.Should().BeSameAs(Scale.Ionian);
    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.Guitar);
    state.LastUkulele.Should().BeSameAs(InstrumentDisplay.SopranoUkulele);
    state.DisplayNotes.Should().BeTrue();
    state.ChordsInKey.Should().BeTrue();
    state.MultipleHighlights.Should().BeFalse();
    state.CagedShapes.Should().BeEmpty();
    state.CheckedChordIndices.Should().BeEmpty();
  }

  [Fact]
  public void HighlightedNotesAreTheUnionOfTheCheckedChords() {
    var state = new AppState { CheckedChordIndices = [0, 1] };

    state.GetHighlightedNotes().Select(n => n.Name).Should().BeEquivalentTo("C", "E", "G", "D", "F", "A");
  }

  [Fact]
  public void HighlightedNotesAreNormalized() {
    var state = new AppState { ChordsInKey = false, CheckedChordIndices = [8] };

    state.GetHighlightedNotes().Should().OnlyContain(n => n.RawNumber >= 0 && n.RawNumber < 12);
  }

  [Fact]
  public void CagedBoxesMoveWithTheUkuleleTuningAndDoNotApplyToThePiano() {
    var state = new AppState { CagedShapes = [CagedShape.E] };

    state.GetCagedWindows().Should().Equal(new CagedShape.FretWindow(7, 10));
    (state with { InstrumentDisplay = InstrumentDisplay.BaritoneUkulele }).GetCagedWindows().Should().Equal(new CagedShape.FretWindow(7, 10));
    (state with { InstrumentDisplay = InstrumentDisplay.TenorUkulele }).GetCagedWindows().Should().Equal(new CagedShape.FretWindow(2, 5), new CagedShape.FretWindow(14, 14));
    (state with { InstrumentDisplay = InstrumentDisplay.TenorUkuleleHalfStepDown }).GetCagedWindows().Should().Equal(new CagedShape.FretWindow(3, 6));
    (state with { InstrumentDisplay = InstrumentDisplay.Piano }).GetCagedWindows().Should().BeEmpty();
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

    state.GetCagedWindows().Should().Contain(new CagedShape.FretWindow(7, 10));
  }
}
