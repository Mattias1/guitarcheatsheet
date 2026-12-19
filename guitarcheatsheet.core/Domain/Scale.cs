using System;
using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public sealed class Scale {
  public static readonly Scale Ionian = new("I. Ionian (major)", [0, 2, 4, 5, 7, 9, 11], parentMajorInterval: 0);
  public static readonly Scale Dorian = new("II. Dorian", [0, 2, 3, 5, 7, 9, 10], parentMajorInterval: 10);
  public static readonly Scale Phrygian = new("III. Phrygian", [0, 1, 3, 5, 7, 8, 10], parentMajorInterval: 8);
  public static readonly Scale Lydian = new("IV. Lydian", [0, 2, 4, 6, 7, 9, 11], parentMajorInterval: 7);
  public static readonly Scale Mixolydian = new("V. Mixolydian", [0, 2, 4, 5, 7, 9, 10], parentMajorInterval: 5);
  public static readonly Scale Aeolian = new("VI. Aeolian (minor)", [0, 2, 3, 5, 7, 8, 10], parentMajorInterval: 3);
  public static readonly Scale Locrian = new("VII. Locrian", [0, 1, 3, 5, 6, 8, 10], parentMajorInterval: 1);
  public static readonly Scale Pentatonic = new("Pentatonic", [0, 2, 4, 7, 9], parentMajorInterval: 0);
  public static readonly Scale Blues1 = new("Blues I", [0, 2, 3, 4, 7, 9], parentMajorInterval: 0);
  public static readonly Scale Blues2 = new("Blues II", [0, 3, 5, 6, 7, 10], parentMajorInterval: 3);

  public static IReadOnlyList<Scale> All { get; } = [Ionian, Dorian, Phrygian, Lydian, Mixolydian, Aeolian, Locrian, Pentatonic, Blues1, Blues2];

  private readonly int[] _intervals;

  public string Name { get; }
  public int ParentMajorInterval { get; }

  public bool AllowsChordsInKey => _intervals.Length == 7;

  private Scale(string name, int[] intervals, int parentMajorInterval) {
    Name = name;
    _intervals = intervals;
    ParentMajorInterval = parentMajorInterval;
  }

  public static Scale FromName(string name) {
    return All.FirstOrDefault(s => s.Name == name) ?? throw new ArgumentException($"Unknown scale '{name}'.", nameof(name));
  }

  public bool Contains(Note key, Note note) => _intervals.Contains((note - key.RawNumber).NormalizedNumber);

  /// <summary>
  /// Create a chord given the note-offsets in a key. For example, 1,3,5 in the key of C major marks the C chord.
  /// </summary>
  /// <param name="key">The key, or root note, for this scale</param>
  /// <param name="noteOffsetsFromKey">1-based comma-separated index for the notes in this key</param>
  public Chord BuildChord(Note key, string noteOffsetsFromKey) => BuildChord(key, noteOffsetsFromKey.Split(",").Select(int.Parse).ToArray());
  /// <summary>
  /// Create a chord given the note-offsets in a key. For example, 1,3,5 in the key of C major marks the C chord.
  /// </summary>
  /// <param name="key">The key, or root note, for this scale</param>
  /// <param name="noteOffsetsFromKey">1-based index for the notes in this key</param>
  public Chord BuildChord(Note key, params int[] noteOffsetsFromKey) {
    if (!AllowsChordsInKey) {
      throw new InvalidOperationException($"Cannot build chords for key '{key}' in scale '{Name}'.");
    }

    var notes = noteOffsetsFromKey
        .Select(offset => _intervals[(offset + _intervals.Length - 1) % _intervals.Length])
        .Select(interval => key + interval);
    return new Chord(notes);
  }

  // --- Common overrides ---
  public override string ToString() => Name;
}
