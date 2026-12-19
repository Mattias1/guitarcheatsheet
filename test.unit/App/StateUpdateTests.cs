using AwesomeAssertions;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.App;

public class StateUpdateTests {
  private static readonly AppState Default = new();

  [Fact]
  public void KeyAndScaleUpdateTheirSetting() {
    var state = StateUpdate.Apply(Default, Controls.Key, "G#");
    state = StateUpdate.Apply(state, Controls.Scale, "V. Mixolydian");

    state.Key.Name.Should().Be("G#");
    state.Scale.Should().BeSameAs(Scale.Mixolydian);
  }

  [Fact]
  public void CheckboxesUpdateTheirSetting() {
    var state = StateUpdate.Apply(Default, Controls.DisplayNotes, "false");
    state = StateUpdate.Apply(state, Controls.ChordsInKey, "false");
    state = StateUpdate.Apply(state, Controls.MultipleHighlights, "true");

    state.DisplayNotes.Should().BeFalse();
    state.ChordsInKey.Should().BeFalse();
    state.MultipleHighlights.Should().BeTrue();
  }

  [Fact]
  public void CheckingACagedPositionReplacesThePreviousOne() {
    var state = StateUpdate.Apply(Default, Controls.Caged(CagedShape.G), "true");
    state = StateUpdate.Apply(state, Controls.Caged(CagedShape.E), "true");
    state.CagedShapes.Should().BeEquivalentTo([CagedShape.E]);

    StateUpdate.Apply(state, Controls.Caged(CagedShape.E), "false").CagedShapes.Should().BeEmpty();
  }

  [Fact]
  public void MultipleHighlightsAllowSeveralCagedPositions() {
    var state = StateUpdate.Apply(Default with { MultipleHighlights = true }, Controls.Caged(CagedShape.G), "true");
    state = StateUpdate.Apply(state, Controls.Caged(CagedShape.E), "true");
    state.CagedShapes.Should().BeEquivalentTo([CagedShape.G, CagedShape.E]);

    StateUpdate.Apply(state, Controls.Caged(CagedShape.G), "false").CagedShapes.Should().BeEquivalentTo([CagedShape.E]);
  }

  [Fact]
  public void ControlNamesIgnoreCase() {
    StateUpdate.Apply(Default, "KEY", "D").Key.Should().Be(Note.Parse("D"));
  }

  [Theory]
  [InlineData("Guitar")]
  [InlineData("Piano")]
  public void TabsSelectTheirInstrument(string tab) {
    StateUpdate.Apply(Default, Controls.Instrument, tab).InstrumentDisplay.Tab.Should().Be(tab);
  }

  [Fact]
  public void ChoosingAUkuleleVariantSelectsItAndRemembersIt() {
    var state = StateUpdate.Apply(Default, Controls.Ukulele, "Baritone");
    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.BaritoneUkulele);

    state = StateUpdate.Apply(state, Controls.Instrument, InstrumentDisplay.GuitarTab);
    state = StateUpdate.Apply(state, Controls.Instrument, InstrumentDisplay.UkuleleTab);

    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.BaritoneUkulele);
  }

  [Fact]
  public void TheUkuleleTabStartsWithTheSoprano() {
    StateUpdate.Apply(Default, Controls.Instrument, InstrumentDisplay.UkuleleTab).InstrumentDisplay
        .Should().BeSameAs(InstrumentDisplay.SopranoUkulele);
  }

  [Fact]
  public void CheckingAChordUnchecksTheOthersWithoutMultipleHighlights() {
    var state = StateUpdate.Apply(Default, Controls.Chord(0), "true");
    state = StateUpdate.Apply(state, Controls.Chord(3), "true");

    state.CheckedChords.Should().BeEquivalentTo([3]);
  }

  [Fact]
  public void UncheckingTheChordClearsTheHighlightWithoutMultipleHighlights() {
    var state = StateUpdate.Apply(Default, Controls.Chord(3), "true");
    state = StateUpdate.Apply(state, Controls.Chord(3), "false");

    state.CheckedChords.Should().BeEmpty();
  }

  [Fact]
  public void MultipleHighlightsAddAndRemoveSingleChords() {
    var state = Default with { MultipleHighlights = true };
    state = StateUpdate.Apply(state, Controls.Chord(0), "true");
    state = StateUpdate.Apply(state, Controls.Chord(3), "true");
    state = StateUpdate.Apply(state, Controls.Chord(5), "true");
    state = StateUpdate.Apply(state, Controls.Chord(3), "false");

    state.CheckedChords.Should().BeEquivalentTo([0, 5]);
  }

  [Fact]
  public void TurningMultipleHighlightsOffKeepsTheCheckedChords() {
    var state = Default with { MultipleHighlights = true, CheckedChords = [0, 5] };

    StateUpdate.Apply(state, Controls.MultipleHighlights, "false").CheckedChords.Should().BeEquivalentTo([0, 5]);
  }

  [Fact]
  public void CheckedChordsKeepTheirPositionWhenKeyOrScaleChanges() {
    var state = Default with { MultipleHighlights = true, CheckedChords = [0, 3, 4] };

    state = StateUpdate.Apply(state, Controls.Key, "G");
    state = StateUpdate.Apply(state, Controls.Scale, "II. Dorian");

    state.CheckedChords.Should().BeEquivalentTo([0, 3, 4]);
  }

  [Fact]
  public void SwitchingChordsInKeyClearsTheCheckedChords() {
    var state = Default with { CheckedChords = [2] };

    StateUpdate.Apply(state, Controls.ChordsInKey, "false").CheckedChords.Should().BeEmpty();
  }

  [Fact]
  public void SwitchingToAScaleWithoutChordsInKeyKeepsPositionsThatStillExist() {
    var state = Default with { MultipleHighlights = true, CheckedChords = [2, 9, 12] };

    StateUpdate.Apply(state, Controls.Scale, "Pentatonic").CheckedChords.Should().BeEquivalentTo([2, 9]);
  }

  [Theory]
  [InlineData("volume", "11")]
  [InlineData("chord:x", "true")]
  [InlineData("instrument", "Banjo")]
  public void UnknownControlsAndValuesAreRejected(string control, string value) {
    var apply = () => StateUpdate.Apply(Default, control, value);

    apply.Should().Throw<Exception>();
  }
}
