using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

/// <summary>
/// Notes are integers 0..11 with A = 0, matching the original Python app.
/// </summary>
public sealed class Note : IEquatable<Note>, IComparable<Note> {
  private static readonly string[] _names = ["A", "A#", "B", "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#"];
  private static readonly int[] _letterOffsets = [0, 2, 3, 5, 7, 8, 10];

  public static Note Default => new Note(0);
  public static IReadOnlyList<Note> All => Enumerable.Range(0, 12).Select(n => new Note(n)).ToList().AsReadOnly();

  public int RawNumber { get; }
  public int NormalizedNumber => (RawNumber % 12 + 12) % 12;

  public string Name => _names[NormalizedNumber];

  private Note(int rawNumberNote) {
    RawNumber = rawNumberNote;
  }

  public static Note Parse(string name) {
    if (string.IsNullOrEmpty(name) || name.Length > 2) {
      throw new FormatException($"'{name}' is not a note name.");
    }

    var letter = char.ToUpperInvariant(name[0]);
    if (letter is < 'A' or > 'G') {
      throw new FormatException($"'{name}' is not a note name.");
    }

    var note = _letterOffsets[letter - 'A'];
    if (name.Length == 2) {
      note += name[1] switch {
        '#' => 1,
        'b' => -1,
        _ => throw new FormatException($"'{name}' is not a note name."),
      };
    }
    return new Note(note);
  }

  // TODO: DELETE
  public static int ParseRaw(string name) => Normalize(Parse(name).RawNumber);

  // TODO: DELETE?
  public static int Normalize(int note) => (note % 12 + 12) % 12;

  // TODO: Delete
  public static string ToName(int note) => _names[Normalize(note)];

  // --- Common overrides ---
  public override bool Equals(object? obj) => obj is Note note && Equals(note);
  public bool Equals(Note? obj) => RawNumber == obj?.RawNumber;

  public override int GetHashCode() => RawNumber.GetHashCode();

  public int CompareTo(Note? other) => RawNumber.CompareTo(other?.RawNumber);

  public static bool operator ==(Note? left, Note? right) => left?.Equals(right) ?? right is null;
  public static bool operator !=(Note? left, Note? right) => !left?.Equals(right) ?? right is not null;
  [return: NotNullIfNotNull(nameof(note))]
  public static Note? operator +(Note? note, int semiToneInterval) => note is null ? null : new Note(note.RawNumber + semiToneInterval);
  [return: NotNullIfNotNull(nameof(note))]
  public static Note? operator -(Note? note, int semiToneInterval) => note is null ? null : new Note(note.RawNumber - semiToneInterval);

  public override string ToString() => $"{Name} ({RawNumber})";
}
