using System;
using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public sealed class Chord {
  private static readonly Dictionary<string, string> _suffixesByIntervals = new() {
      ["0,4,7"] = "",
      ["0,3,7"] = "m",
      ["0,3,6"] = "dim",
      ["0,4,8"] = "aug",
      ["0,5,7"] = "sus4",
      ["0,2,7"] = "sus2",
      ["0,4,7,10"] = "7",
      ["0,3,7,10"] = "m7",
      ["0,4,7,11"] = "maj7",
      ["0,3,6,9"] = "dim7",
      ["0,4,8,10"] = "aug7",
      ["0,4,7,9"] = "6",
      ["0,3,7,9"] = "m6",
      ["0,2,4,7"] = "add9",
      ["0,2,3,7"] = "madd9",
      ["0,4,5,7"] = "add4",
      ["0,3,6,10"] = "m7b5",
  };

  public IReadOnlyList<Note> Notes { get; }

  private Note Root => Notes[0];

  public string Name => Root.Name + GetSuffix();

  public Chord(IEnumerable<Note> notes) {
    Notes = notes.ToArray();
    if (Notes.Count < 3) {
      throw new ArgumentException("A chord needs at least three notes.", nameof(notes));
    }
  }

  private string GetSuffix() {
      var normalizedIntervals = string.Join(",", Notes.Select(n => (n - Root.RawNumber).NormalizedNumber).OrderBy(n => n));
      return _suffixesByIntervals.GetValueOrDefault(normalizedIntervals, "?");
  }

  public Chord Transpose(int semitones) => new Chord(Notes.Select(n => n + semitones));

  public static Chord FromNotes(string notes) => new Chord(notes.Split(',').Select(Note.Parse));

  // --- Common overrides ---
  public override string ToString() => ToString(" ");
  public string ToString(string separator) => $"{Name}: {string.Join(separator, Notes.Select(n => n.Name))}";
}
