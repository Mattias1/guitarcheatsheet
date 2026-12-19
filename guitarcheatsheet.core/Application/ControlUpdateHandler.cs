using System;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.Application;

public static class ControlUpdateHandler {
  public static AppState WithControlValue(AppState state, string control, string value) => control switch {
      ControlName.Instrument => SelectTab(state, value),
      ControlName.Ukulele => state with { InstrumentDisplay = InstrumentDisplay.UkuleleFromName(value) },
      ControlName.Key => state with { Key = Note.Parse(value) },
      ControlName.Scale => state with { Scale = Scale.FromName(value) },
      ControlName.DisplayNotes => state with { DisplayNotes = bool.Parse(value) },
      ControlName.ChordsInKey => state with { ChordsInKey = bool.Parse(value) },
      ControlName.MultipleHighlights => state with { MultipleHighlights = bool.Parse(value) },
      _ when control.StartsWith(ControlName.CagedPrefix) => CheckCaged(state, control, bool.Parse(value)),
      _ when control.StartsWith(ControlName.ChordPrefix) => CheckChord(state, control, bool.Parse(value)),
      _ => throw new ArgumentException($"Unknown control '{control}'.", nameof(control)),
  };

  private static AppState SelectTab(AppState state, string tabValue) => tabValue switch {
      InstrumentDisplay.GuitarTab => state with { InstrumentDisplay = InstrumentDisplay.Guitar },
      InstrumentDisplay.PianoTab => state with { InstrumentDisplay = InstrumentDisplay.Piano },
      InstrumentDisplay.UkuleleTab => state with { InstrumentDisplay = state.LastUkulele },
      _ => throw new ArgumentException($"Unknown instrument tab '{tabValue}'.", nameof(tabValue))
  };

  private static AppState CheckCaged(AppState state, string control, bool isChecked) {
    var shape = CagedShape.FromName(control[ControlName.CagedPrefix.Length..]);
    return state with {
        CagedShapes = state.MultipleHighlights
            ? isChecked ? state.CagedShapes.Add(shape) : state.CagedShapes.Remove(shape)
            : isChecked ? [shape] : [],
    };
  }

  private static AppState CheckChord(AppState state, string control, bool isChecked) {
    var index = int.Parse(control[ControlName.ChordPrefix.Length..]);
    return state with {
      CheckedChordIndices = state.MultipleHighlights
        ? isChecked ? state.CheckedChordIndices.Add(index) : state.CheckedChordIndices.Remove(index)
        : isChecked ? [index] : []
    };
  }
}
