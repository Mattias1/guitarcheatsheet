namespace GuitarCheatSheet.Core.Rendering;

/// <summary>Colors and sizes of the original Python app; sizes are SVG user units (the Python canvas pixels).</summary>
public static class Theme {
  public const string Background = "#524540";
  public const string Text = "#eeeeee";
  public const string ScaleFill = "#343030";
  public const string HighlightFill = "#807878";
  public const string CagedFill = "#262222";

  public const string FontFamily = "Consolas, monospace";
  public const int FontSize = 21;

  public const int Width = 1111;
  public const int Height = 300;
  public const int OffsetX = 40;
  public const int OffsetY = 20;
  public const int CellWidth = 75;
  public const int CellHeight = 40;

  public const int OpenStringWidth = 14;
  public const int FadeWidth = 19;
  public const int OpenStringLabelX = OffsetX - 9;
  public const int NutX = OffsetX - 3;
  public const int FretNumberGap = 3;

  public const string WhiteKeyFill = "#ece6df";
  public const string WhiteKeyHighlightFill = "#b5a79e";
  public const string WhiteKeyText = "#1f1b1a";
  public const string BlackKeyFill = "#1f1b1a";
  public const string BlackKeyHighlightFill = "#5a4f4b";
  public const string KeyEdge = "#2a2422";
  public const string CaseFill = "#2a2422";
  public const int WhiteKeyWidth = CellWidth;
  public const int WhiteKeyHeight = 240;
  public const int WhiteKeyCorner = 6;
  public const int BlackKeyWidth = 44;
  public const int BlackKeyHeight = 150;
  public const int BlackKeyCorner = 4;
  public const int CaseHeight = 16;
  public const int CaseOverhang = 6;
  public const int KeyLabelInset = 24;

  public static readonly int[] NumberedFrets = [3, 5, 7, 9, 12];
}
