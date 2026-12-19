using System;
using System.Collections.Immutable;
using System.Linq;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.App;

public static class StateUpdate {
  /// <summary>
  /// Applies a change of one form control to the state. Checked chords keep their position in the chord list;
  /// positions beyond the end of a shorter list are dropped, and switching "Chords in key" clears them all.
  /// </summary>
  public static AppState Apply(AppState state, string control, string value) {
    var updated = ApplyControl(state, control.ToLowerInvariant(), value);
    return updated.ChordsInKey != state.ChordsInKey
        ? updated with { CheckedChords = [] }
        : DropCheckedChordsOutOfRange(updated);
  }

  private static AppState ApplyControl(AppState state, string control, string value) => control switch {
    Controls.Instrument => SelectTab(state, value),
    Controls.Ukulele => SelectUkulele(state, InstrumentDisplay.UkuleleFromName(value)),
    Controls.Key => state with { Key = Note.Parse(value) },
    Controls.Scale => state with { Scale = Scale.FromName(value) },
    Controls.DisplayNotes => state with { DisplayNotes = bool.Parse(value) },
    Controls.ChordsInKey => state with { ChordsInKey = bool.Parse(value) },
    Controls.MultipleHighlights => state with { MultipleHighlights = bool.Parse(value) },
    _ when control.StartsWith(Controls.CagedPrefix) =>
        CheckCaged(state, ParseCagedShape(control), bool.Parse(value)),
    _ when control.StartsWith(Controls.ChordPrefix) =>
        CheckChord(state, ParseChordIndex(control), bool.Parse(value)),
    _ => throw new ArgumentException($"Unknown control '{control}'.", nameof(control)),
  };

  private static AppState SelectTab(AppState state, string tab) {
    return tab switch {
        InstrumentDisplay.GuitarTab => state with { InstrumentDisplay = InstrumentDisplay.Guitar },
        InstrumentDisplay.PianoTab => state with { InstrumentDisplay = InstrumentDisplay.Piano },
        InstrumentDisplay.UkuleleTab => state with { InstrumentDisplay = state.LastUkulele },
        _ => throw new ArgumentException($"Unknown instrument tab '{tab}'.", nameof(tab))
    };
  }

  private static AppState SelectUkulele(AppState state, InstrumentDisplay ukulele) =>
      state with { InstrumentDisplay = ukulele, LastUkulele = ukulele };

  private static CagedShape ParseCagedShape(string control) =>
      CagedShape.FromName(control[Controls.CagedPrefix.Length..]);

  private static AppState CheckCaged(AppState state, CagedShape shape, bool isChecked) => state with {
    CagedShapes = state.MultipleHighlights
          ? isChecked ? state.CagedShapes.Add(shape) : state.CagedShapes.Remove(shape)
          : isChecked ? [shape] : [],
  };

  private static AppState CheckChord(AppState state, int index, bool isChecked) {
    if (!state.MultipleHighlights) {
      return state with { CheckedChords = isChecked ? [index] : [] };
    }

    return state with {
      CheckedChords = isChecked ? state.CheckedChords.Add(index) : state.CheckedChords.Remove(index),
    };
  }

  private static int ParseChordIndex(string control) => int.Parse(control.AsSpan(Controls.ChordPrefix.Length));

  private static AppState DropCheckedChordsOutOfRange(AppState state) {
    var count = state.GetChords().Count;
    return state.CheckedChords.All(i => i < count)
        ? state
        : state with { CheckedChords = state.CheckedChords.Where(i => i < count).ToImmutableHashSet() };
  }
}
