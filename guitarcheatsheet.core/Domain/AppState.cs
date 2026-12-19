using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public sealed record AppState {
  private IReadOnlySet<Note>? _highlightedNoteCache;
  private IReadOnlyList<CagedShape.FretWindow>? _cagedWindowCache;

  public InstrumentDisplay InstrumentDisplay {
    get;
    init {
      if (field != value) {
        _cagedWindowCache = null;
      }
      field = value;
      if (field.IsUkulele) {
        LastUkulele = value;
      }
    }
  } = InstrumentDisplay.Guitar;

  public InstrumentDisplay LastUkulele { get; private init; } = InstrumentDisplay.SopranoUkulele;

  public Note Key {
    get;
    init {
      if (field != value) {
        _highlightedNoteCache = null;
        _cagedWindowCache = null;
      }
      field = value;
    }
  } = Note.Parse("C");

  public Scale Scale {
    get;
    init {
      if (field != value) {
        _highlightedNoteCache = null;
        _cagedWindowCache = null;
      }
      field = value;
      var count = GetChordList().Count;
      CheckedChordIndices = [.. CheckedChordIndices.Where(i => i < count)];
    }
  } = Scale.Ionian;

  public bool DisplayNotes { get; init; } = true;

  public bool ChordsInKey {
    get;
    init {
      if (field != value) {
        _highlightedNoteCache = null;
        CheckedChordIndices = [];
      }
      field = value;
    }
  } = true;

  public bool MultipleHighlights { get; init; }

  public ImmutableHashSet<CagedShape> CagedShapes {
    get;
    init {
      if (field != value) {
        _cagedWindowCache = null;
      }
      field = value;
    }
  } = ImmutableHashSet<CagedShape>.Empty;

  public ImmutableHashSet<int> CheckedChordIndices {
    get;
    init {
      if (field != value) {
        _highlightedNoteCache = null;
      }
      field = value;
    }
  } = ImmutableHashSet<int>.Empty;

  public bool CanUseChordsInKey => Scale.AllowsChordsInKey;

  public bool CanUseCaged => InstrumentDisplay.CagedOffset is not null;

  public IReadOnlySet<Note> GetHighlightedNotes() {
    if (_highlightedNoteCache is null) {
      var chords = GetChordList();
      _highlightedNoteCache = CheckedChordIndices
          .Where(i => i < chords.Count)
          .SelectMany(i => chords[i].Notes)
          .ToHashSet()
          .AsReadOnly();
    }
    return _highlightedNoteCache;
  }

  public IReadOnlyList<Chord> GetChordList() => CheckedChordList.GetChordList(Key, Scale, ChordsInKey);

  public IReadOnlyList<CagedShape.FretWindow> GetCagedWindows() {
    _cagedWindowCache ??= InstrumentDisplay.CagedOffset is { } offset
        ? CagedShapes.SelectMany(shape => shape.Windows(Key, Scale, InstrumentDisplay.NrOfFrets, offset)).ToList()
        : [];
    return _cagedWindowCache;
  }
}
