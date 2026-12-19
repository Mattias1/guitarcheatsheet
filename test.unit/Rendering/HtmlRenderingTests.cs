using System.Text.RegularExpressions;
using AwesomeAssertions;
using GuitarCheatSheet.Core.App;
using GuitarCheatSheet.Core.Rendering;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Rendering;

public class HtmlRenderingTests {
  [Fact]
  public void ChordListHasACheckboxPerChordLabelledWithItsNotes() {
    var html = ChordListHtml.Render(new AppState());

    Regex.Count(html, "<label class=\"chord\">").Should().Be(13);
    html.Should().Contain("name=\"chord:1\"> Dm: D F A</label>");
  }

  [Fact]
  public void ChordListMarksCheckedChords() {
    var html = ChordListHtml.Render(new AppState { CheckedChords = [2] });

    html.Should().Contain("name=\"chord:2\" checked>");
    Regex.Count(html, " checked").Should().Be(1);
  }

  [Fact]
  public void SettingsSelectTheCurrentValues() {
    var html = SettingsHtml.Render(new AppState { Scale = Scale.Dorian, CagedShapes = [CagedShape.G] });

    html.Should().Contain("<option value=\"C\" selected>C</option>");
    html.Should().Contain("<option value=\"II. Dorian\" selected>II. Dorian</option>");
    html.Should().Contain("name=\"caged:G\" checked> G</label>");
  }

  [Fact]
  public void SettingsUseTheControlNamesStateUpdateUnderstands() {
    var html = SettingsHtml.Render(new AppState());

    html.Should().Contain($"<select name=\"{Controls.Key}\">");
    html.Should().Contain($"<select name=\"{Controls.Scale}\">");
    html.Should().Contain($"name=\"{Controls.DisplayNotes}\" checked> Display notes");
    html.Should().Contain($"name=\"{Controls.ChordsInKey}\" checked> Chords in key");
    html.Should().Contain($"name=\"{Controls.MultipleHighlights}\"> Multiple highlights");
    html.Should().Contain($"name=\"{Controls.Caged(CagedShape.C)}\"> C</label>");
  }

  [Fact]
  public void SettingsDisableWhatDoesNotApply() {
    var html = SettingsHtml.Render(new AppState { Scale = Scale.Pentatonic, InstrumentDisplay = InstrumentDisplay.Piano });

    html.Should().Contain($"name=\"{Controls.ChordsInKey}\" checked disabled>");
    html.Should().Contain("<fieldset id=\"caged\" class=\"caged\" disabled>");
  }

  [Fact]
  public void TabsOfferGuitarPianoAndUkuleleWithItsVariants() {
    var html = InstrumentTabsHtml.RenderTabs(new AppState { LastUkulele = InstrumentDisplay.TenorUkulele });

    html.Should().Contain($"name=\"{Controls.Instrument}\" value=\"Guitar\" checked> Guitar");
    html.Should().Contain($"name=\"{Controls.Instrument}\" value=\"Piano\"> Piano");
    html.Should().Contain($"name=\"{Controls.Instrument}\" value=\"Ukulele\"> Ukulele");
    html.Should().Contain($"<select name=\"{Controls.Ukulele}\">");
    html.Should().Contain("<option value=\"Tenor\" selected>Tenor</option>");
    html.Should().Contain("<option value=\"Tenor ½♭\">Tenor ½♭</option>");
  }

  [Fact]
  public void SelectedTabSelectorPointsAtTheInstrumentsTab() {
    InstrumentTabsHtml.SelectedTabSelector(new AppState { InstrumentDisplay = InstrumentDisplay.BaritoneUkulele })
        .Should().Be("input[name='instrument'][value='Ukulele']");
  }
}
