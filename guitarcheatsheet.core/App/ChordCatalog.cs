using System.Collections.Generic;
using System.Linq;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.App;

public static class ChordCatalog {
  private static readonly int[][] _genericChordIntervals =
  [
      [0, 4, 7],
      [0, 3, 7],
      [0, 3, 6],
      [0, 5, 7],
      [0, 2, 7],
      [0, 4, 7, 10],
      [0, 3, 7, 10],
      [0, 4, 7, 11],
      [0, 4, 7, 14],
      [0, 3, 7, 14],
  ];

  private static readonly int[][] _inKeyChordScaleOffsets =
  [
      [1, 3, 5],
      [2, 4, 6],
      [3, 5, 7],
      [4, 6, 8],
      [5, 7, 2],
      [6, 8, 3],
      [7, 2, 4],
      [5, 7, 2, 4],
      [6, 8, 3, 5],
      [1, 3, 5, 7],
      [4, 6, 8, 3],
      [6, 8, 3, 7],
      [2, 4, 6, 3],
  ];

  /// <summary>
  /// The chords offered for the key: the chords of the scale when <paramref name="chordsInKey"/> is set and the
  /// scale has chords in key, otherwise the generic chord types on the key's root.
  /// </summary>
  public static IReadOnlyList<Chord> For(Note key, Scale scale, bool chordsInKey) {
    var chords = chordsInKey && scale.AllowsChordsInKey
        ? _inKeyChordScaleOffsets.Select(offsets => scale.BuildChord(key, offsets))
        : _genericChordIntervals.Select(intervals => new Chord(intervals.Select(i => key + i)));
    return chords.ToArray().AsReadOnly();
  }
}
