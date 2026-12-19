using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.App;

public sealed record AppState {
  public Note Key { get; init; } = Note.Parse("C");

  public Scale Scale { get; init; } = Scale.Ionian;

  public InstrumentDisplay InstrumentDisplay { get; init; } = InstrumentDisplay.Guitar;

  /// <summary>The ukulele variant the Ukulele tab brings back.</summary>
  public InstrumentDisplay LastUkulele { get; init; } = InstrumentDisplay.SopranoUkulele;

  public bool DisplayNotes { get; init; } = true;

  public bool ChordsInKey { get; init; } = true;

  public bool MultipleHighlights { get; init; }

  /// <summary>The checked CAGED positions.</summary>
  public ImmutableHashSet<CagedShape> CagedShapes { get; init; } = ImmutableHashSet<CagedShape>.Empty;

  /// <summary>Positions in the chord list that are checked.</summary>
  public ImmutableHashSet<int> CheckedChords { get; init; } = ImmutableHashSet<int>.Empty;

  public bool CanUseChordsInKey => Scale.AllowsChordsInKey;

  public bool CanUseCaged => InstrumentDisplay.CagedOffset is not null;

  public IReadOnlyList<Chord> GetChords() => ChordCatalog.For(Key, Scale, ChordsInKey);

  /// <summary>The notes (0..11) of all checked chords.</summary>
  public IReadOnlySet<int> GetHighlightedNotes() {
    var chords = GetChords();
    return CheckedChords
        .Where(i => i < chords.Count)
        .SelectMany(i => chords[i].Notes)
        .Select(n => n.NormalizedNumber)
        .ToHashSet();
  }

  /// <summary>The fret windows of all checked CAGED positions, or none when they don't apply.</summary>
  public IReadOnlyList<(int From, int To)> GetCagedBoxes() {
    return InstrumentDisplay.CagedOffset is { } offset
        ? CagedShapes.SelectMany(shape => shape.Boxes(Key.NormalizedNumber, Scale, InstrumentDisplay.NrOfFrets, offset)).ToList()
        : [];
  }
}
