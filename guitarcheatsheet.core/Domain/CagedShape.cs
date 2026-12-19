using System;
using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public sealed class CagedShape {
  public static readonly CagedShape C = new("C", 0, 3);
  public static readonly CagedShape A = new("A", -1, 3);
  public static readonly CagedShape G = new("G", -1, 3);
  public static readonly CagedShape E = new("E", -1, 2);
  public static readonly CagedShape D = new("D", -1, 3);

  public static IReadOnlyList<CagedShape> All { get; } = [C, A, G, E, D];

  private readonly int _scaleFrom;
  private readonly int _scaleTo;

  public string Name { get; }

  private Note OpenChordRoot { get; }

  private CagedShape(string name, int scaleFrom, int scaleTo) {
    Name = name;
    OpenChordRoot = Note.Parse(name);
    _scaleFrom = scaleFrom;
    _scaleTo = scaleTo;
  }

  public static CagedShape FromName(string name) {
    return All.FirstOrDefault(s => s.Name == name)
        ?? throw new ArgumentException($"Unknown CAGED shape '{name}'.", nameof(name));
  }

  /// <summary>
  /// The fret windows for this position of the (major) scale.
  /// </summary>
  /// <param name="tuningOffset">
  /// Semitones the strings sit above a guitar's, for instruments tuned like its top strings (5 for a GCEA ukulele).
  /// </param>
  public IReadOnlyList<FretWindow> Windows(Note root, Scale scale, int frets, int tuningOffset = 0) {
    // TODO: Hmmm, do we want to define Note - Note?
    var shift = (root + scale.ParentMajorInterval - tuningOffset - OpenChordRoot.RawNumber).NormalizedNumber;
    var (from, to) = (_scaleFrom + shift, _scaleTo + shift);

    var windows = new List<FretWindow>();
    foreach (var octave in new[] { 0, 12 }) {
      if (to + octave >= 0 && from + octave <= frets) {
        windows.Add(new FretWindow(Math.Max(from + octave, 0), Math.Min(to + octave, frets)));
      }
    }
    return windows.AsReadOnly();
  }

  // --- Common overrides ---
  public override string ToString() => Name;

  // --- Inner class definitions ---
  public record FretWindow(int From, int To);
}
