using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Core.App;

/// <summary>The form control names shared by the rendered HTML, <see cref="StateUpdate"/> and the page.</summary>
public static class Controls {
  public const string Instrument = "instrument";
  public const string Ukulele = "ukulele";
  public const string Key = "key";
  public const string Scale = "scale";
  public const string DisplayNotes = "notes";
  public const string ChordsInKey = "inkey";
  public const string MultipleHighlights = "multiple";
  public const string CagedPrefix = "caged:";
  public const string ChordPrefix = "chord:";

  public static string Caged(CagedShape shape) => CagedPrefix + shape.Name;

  public static string Chord(int index) => ChordPrefix + index;
}
