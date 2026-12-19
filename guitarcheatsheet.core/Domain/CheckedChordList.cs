using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public static class CheckedChordList {
  private static readonly int[][] _genericChordIntervals = [
      [0, 4, 7],      // major
      [0, 3, 7],      // minor
      [0, 3, 6],      // dim
      [0, 4, 8],      // aug
      [0, 5, 7],      // sus4
      [0, 2, 7],      // sus2
      [0, 4, 7, 10],  // 7
      [0, 3, 7, 10],  // m7
      [0, 4, 7, 11],  // maj7
      [0, 3, 6, 9],   // dim7
      [0, 4, 8, 10],  // aug7
      [0, 4, 7, 9],   // 6
      [0, 3, 7, 9],   // m6
      [0, 4, 7, 14],  // add9
      [0, 3, 7, 14],  // m add9
      [0, 4, 5, 7],   // add4
  ];

  private static readonly int[][] _inKeyChordScaleOffsets = [
      [1, 3, 5],      // I
      [2, 4, 6],      // ii
      [3, 5, 7],      // iii
      [4, 6, 8],      // IV
      [5, 7, 2],      // V
      [6, 8, 3],      // vi
      [7, 2, 4],      // vii (dim)
      [5, 7, 2, 4],   // Dominant 7
      [6, 8, 3, 5],   // vi (m) 7
      [1, 3, 5, 7],   // I  maj7
      [4, 6, 8, 3],   // IV maj7
      [6, 8, 3, 7],   // vi add9
      [2, 4, 6, 3],   // ii add9
  ];

  public static IReadOnlyList<Chord> GetChordList(Note key, Scale scale, bool chordsInKey) {
    var chords = chordsInKey && scale.AllowsChordsInKey
        ? _inKeyChordScaleOffsets.Select(offsets => scale.BuildChord(key, offsets))
        : _genericChordIntervals.Select(intervals => new Chord(intervals.Select(i => key + i)));
    return chords.ToArray().AsReadOnly();
  }
}
