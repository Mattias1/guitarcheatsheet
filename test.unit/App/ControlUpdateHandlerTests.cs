using AwesomeAssertions;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.App;

public class ControlUpdateHandlerTests {
  private static readonly AppState _defaultState = new();

  [Fact]
  public void KeyAndScaleUpdateTheirSetting() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Key, "G#");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Scale, "V. Mixolydian");

    state.Key.Name.Should().Be("G#");
    state.Scale.Should().BeSameAs(Scale.Mixolydian);
  }

  [Fact]
  public void CheckboxesUpdateTheirSetting() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.DisplayNotes, "false");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.ChordsInKey, "false");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.MultipleHighlights, "true");

    state.DisplayNotes.Should().BeFalse();
    state.ChordsInKey.Should().BeFalse();
    state.MultipleHighlights.Should().BeTrue();
  }

  [Fact]
  public void CheckingACagedPositionReplacesThePreviousOne() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Caged(CagedShape.G), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Caged(CagedShape.E), "true");
    state.CagedShapes.Should().BeEquivalentTo([CagedShape.E]);

    state = ControlUpdateHandler.WithControlValue(state, ControlName.Caged(CagedShape.E), "false");
    state.CagedShapes.Should().BeEmpty();
  }

  [Fact]
  public void MultipleHighlightsAllowSeveralCagedPositions() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState with { MultipleHighlights = true }, ControlName.Caged(CagedShape.G), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Caged(CagedShape.E), "true");
    state.CagedShapes.Should().BeEquivalentTo([CagedShape.G, CagedShape.E]);

    state = ControlUpdateHandler.WithControlValue(state, ControlName.Caged(CagedShape.G), "false");
    state.CagedShapes.Should().BeEquivalentTo([CagedShape.E]);
  }

  [Theory]
  [InlineData("Guitar")]
  [InlineData("Piano")]
  public void TabsSelectTheirInstrument(string tab) {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Instrument, tab);
    state.InstrumentDisplay.Tab.Should().Be(tab);
  }

  [Fact]
  public void TheUkuleleTabStartsWithTheSoprano() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Instrument, InstrumentDisplay.UkuleleTab);
    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.SopranoUkulele);
  }

  [Fact]
  public void ChoosingAUkuleleVariantSelectsItAndRemembersIt() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Ukulele, "Baritone");
    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.BaritoneUkulele);

    state = ControlUpdateHandler.WithControlValue(state, ControlName.Instrument, InstrumentDisplay.GuitarTab);
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Instrument, InstrumentDisplay.UkuleleTab);

    state.InstrumentDisplay.Should().BeSameAs(InstrumentDisplay.BaritoneUkulele);
  }

  [Fact]
  public void CheckingAChordUnchecksTheOthersWithoutMultipleHighlights() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Chord(0), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(3), "true");

    state.CheckedChordIndices.Should().BeEquivalentTo([3]);
  }

  [Fact]
  public void UncheckingTheChordClearsTheHighlightWithoutMultipleHighlights() {
    var state = ControlUpdateHandler.WithControlValue(_defaultState, ControlName.Chord(3), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(3), "false");

    state.CheckedChordIndices.Should().BeEmpty();
  }

  [Fact]
  public void MultipleHighlightsAddAndRemoveSingleChords() {
    var state = _defaultState with { MultipleHighlights = true };
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(0), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(3), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(5), "true");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Chord(3), "false");

    state.CheckedChordIndices.Should().BeEquivalentTo([0, 5]);
  }

  [Fact]
  public void TurningMultipleHighlightsOffKeepsTheCheckedChords() {
    var state = _defaultState with { MultipleHighlights = true, CheckedChordIndices = [0, 5] };

    state = ControlUpdateHandler.WithControlValue(state, ControlName.MultipleHighlights, "false");
    state.CheckedChordIndices.Should().BeEquivalentTo([0, 5]);
  }

  [Fact]
  public void CheckedChordsKeepTheirPositionWhenKeyOrScaleChanges() {
    var state = _defaultState with { MultipleHighlights = true, CheckedChordIndices = [0, 3, 4] };

    state = ControlUpdateHandler.WithControlValue(state, ControlName.Key, "G");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Scale, "II. Dorian");

    state.CheckedChordIndices.Should().BeEquivalentTo([0, 3, 4]);
  }

  [Fact]
  public void SwitchingChordsInKeyClearsTheCheckedChords() {
    var state = _defaultState with { CheckedChordIndices = [2] };

    state = ControlUpdateHandler.WithControlValue(state, ControlName.ChordsInKey, "false");
    state.CheckedChordIndices.Should().BeEmpty();
  }

  [Fact]
  public void SwitchingToAScaleWithoutChordsInKeyAndBackKeepsPositions() {
    var state = _defaultState with { MultipleHighlights = true, CheckedChordIndices = [2, 9, 12] };

    state = ControlUpdateHandler.WithControlValue(state, ControlName.Scale, "Pentatonic");
    state = ControlUpdateHandler.WithControlValue(state, ControlName.Scale, "I. Major / Ionian");
    state.CheckedChordIndices.Should().BeEquivalentTo([2, 9, 12]);
  }

  [Theory]
  [InlineData("volume", "11")]
  [InlineData("chord:x", "true")]
  [InlineData("instrument", "Banjo")]
  public void UnknownControlsAndValuesAreRejected(string control, string value) {
    var apply = () => ControlUpdateHandler.WithControlValue(_defaultState, control, value);

    apply.Should().Throw<Exception>();
  }
}
