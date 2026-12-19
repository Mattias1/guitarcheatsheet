using System.Runtime.InteropServices.JavaScript;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Rendering;
using GuitarCheatSheet.Core.Domain;

namespace GuitarCheatSheet.Frontend;

public static partial class PageExports {
  private static AppState _state = new();

  [JSExport("start")]
  public static void Start() {
    Dom.SetHtml("#instruments", InstrumentTabsHtml.RenderTabs(_state));
    Dom.SetHtml("#settings", SettingsHtml.Render(_state));
    Render();
    Dom.OnControlChange("#controls", OnControlChange);
  }

  private static void OnControlChange(string control, string value) {
    _state = ControlUpdateHandler.WithControlValue(_state, control, value);
    Render();
  }

  private static void Render() {
    Dom.SetHtml("#diagram", InstrumentTabsHtml.RenderInstrumentSvg(_state));
    Dom.SetHtml("#chords", ChordListHtml.Render(_state));
    Dom.SetChecked(InstrumentTabsHtml.SelectedTabSelector(_state), true);
    Dom.SetDisabled(SettingsHtml.ChordsInKeySelector, !_state.CanUseChordsInKey);
    Dom.SetDisabled(SettingsHtml.CagedSelector, !_state.CanUseCaged);
    foreach (var shape in CagedShape.All) {
      Dom.SetChecked(SettingsHtml.CagedCheckboxSelector(shape), _state.CagedShapes.Contains(shape));
    }
  }
}
