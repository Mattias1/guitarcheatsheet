using System;
using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

/// <summary>
/// One of the five CAGED positions on a guitar in standard tuning, with the fret span of its major scale pattern.
/// </summary>
public sealed class CagedShape {
  public static readonly CagedShape C = new("C", 0, 3);
  public static readonly CagedShape A = new("A", -1, 3);
  public static readonly CagedShape G = new("G", -1, 3);
  public static readonly CagedShape E = new("E", -1, 2);
  public static readonly CagedShape D = new("D", -1, 3);

  /// <summary>The shapes in CAGED order, which is also their order up the neck.</summary>
  public static IReadOnlyList<CagedShape> All { get; } = [C, A, G, E, D];

  private readonly int _scaleFrom;
  private readonly int _scaleTo;

  /// <param name="scaleFrom">First fret of the scale pattern, relative to the open chord with this name.</param>
  /// <param name="scaleTo">Last fret of the scale pattern, relative to the open chord with this name.</param>
  private CagedShape(string name, int scaleFrom, int scaleTo) {
    Name = name;
    OpenChordRoot = Note.ParseRaw(name);
    _scaleFrom = scaleFrom;
    _scaleTo = scaleTo;
  }

  public string Name { get; }

  private int OpenChordRoot { get; }

  public static CagedShape FromName(string name) {
    return All.FirstOrDefault(s => s.Name == name)
        ?? throw new ArgumentException($"Unknown CAGED shape '{name}'.", nameof(name));
  }

  /// <summary>
  /// The fret windows (inclusive, 0 = open strings) of this position of the scale's parent major, clipped to the neck.
  /// </summary>
  /// <param name="tuningOffset">
  /// Semitones the strings sit above a guitar's, for instruments tuned like its top strings (5 for a G C E A ukulele).
  /// </param>
  public IReadOnlyList<(int From, int To)> Boxes(int root, Scale scale, int frets, int tuningOffset = 0) {
    var (from, to) = Window(root + scale.ParentMajorInterval - tuningOffset);

    var boxes = new List<(int From, int To)>();
    foreach (var octave in new[] { 0, 12 }) {
      if (to + octave >= 0 && from + octave <= frets) {
        boxes.Add((Math.Max(from + octave, 0), Math.Min(to + octave, frets)));
      }
    }
    return boxes;
  }

  private (int From, int To) Window(int majorRoot) {
    var shift = Note.Normalize(majorRoot - OpenChordRoot);
    return (_scaleFrom + shift, _scaleTo + shift);
  }

  public override string ToString() => Name;
}
