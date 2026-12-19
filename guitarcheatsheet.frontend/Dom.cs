using System;
using System.Runtime.InteropServices.JavaScript;

namespace GuitarCheatSheet.Frontend;

internal static partial class Dom {
  [JSImport("setHtml", "app.host")]
  public static extern void SetHtml(string selector, string html);

  [JSImport("setChecked", "app.host")]
  public static extern void SetChecked(string selector, bool isChecked);

  [JSImport("setDisabled", "app.host")]
  public static extern void SetDisabled(string selector, bool isDisabled);

  /// <summary>
  /// Calls the handler with (control name, value) for every change event inside the element; checkboxes pass "true"
  /// or "false".
  /// </summary>
  [JSImport("onControlChange", "app.host")]
  public static extern void OnControlChange(string selector, Action<string, string> handler);
}
