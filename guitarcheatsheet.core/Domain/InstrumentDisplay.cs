using System;
using System.Collections.Generic;
using System.Linq;

namespace GuitarCheatSheet.Core.Domain;

public sealed class InstrumentDisplay {
  public const string GuitarTab = "Guitar";
  public const string PianoTab = "Piano";
  public const string UkuleleTab = "Ukulele";

  public static readonly InstrumentDisplay Guitar = new(GuitarTab, GuitarTab, 14, "E", "B", "G", "D", "A", "E");
  public static readonly InstrumentDisplay Piano = new(PianoTab, PianoTab, nrOfFrets: 0, tuning: []);
  public static readonly InstrumentDisplay SopranoUkulele = new(UkuleleTab, "Soprano", 12, "A", "E", "C", "G");
  public static readonly InstrumentDisplay TenorUkulele = new(UkuleleTab, "Tenor", 14, "A", "E", "C", "G");
  public static readonly InstrumentDisplay TenorUkuleleHalfStepDown = new(UkuleleTab, "Tenor ½♭", 14, "G#", "D#", "B", "F#");
  public static readonly InstrumentDisplay BaritoneUkulele = new(UkuleleTab, "Baritone", 14, "E", "B", "G", "D");

  public static IReadOnlyList<InstrumentDisplay> Ukuleles { get; } = [SopranoUkulele, TenorUkulele, TenorUkuleleHalfStepDown, BaritoneUkulele];

  public string Tab { get; }
  public string Variant { get; }
  public int NrOfFrets { get; }
  public int NrOfStrings => Tuning.Count;
  public IReadOnlyList<Note> Tuning { get; }

  public bool IsKeyboard => Tab == PianoTab;
  public bool IsUkulele => Tab == UkuleleTab;

  public int? CagedOffset => IsKeyboard ? null : (Tuning[0] - Guitar.Tuning[0].RawNumber).NormalizedNumber;

  private InstrumentDisplay(string tab, string variant, int nrOfFrets, params string[] tuning) {
    Tab = tab;
    Variant = variant;
    NrOfFrets = nrOfFrets;
    Tuning = tuning.Select(Note.Parse).ToArray();
  }

  public static InstrumentDisplay UkuleleFromName(string name) {
    return Ukuleles.FirstOrDefault(u => u.Variant == name)
        ?? throw new ArgumentException($"Unknown ukulele '{name}'.", nameof(name));
  }

  // --- Common overrides ---
  public override string ToString() => Variant;
}
