namespace GuitarCheatSheet.Core.Domain;

public static class Interval {
  private static readonly string[] _labels = ["1", "b2", "2", "b3", "3", "4", "#4", "5", "b6", "6", "b7", "7"];

  /// <summary>The label of the note's interval above the root, e.g. "b3" for D# above C.</summary>
  public static string LabelOf(int root, int note) => _labels[Note.Normalize(note - root)];
}
