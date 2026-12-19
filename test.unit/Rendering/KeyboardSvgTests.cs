using System.Xml.Linq;
using AwesomeAssertions;
using GuitarCheatSheet.Core.Application;
using GuitarCheatSheet.Core.Rendering;
using GuitarCheatSheet.Core.Domain;

namespace Test.Unit.Rendering;

public class KeyboardSvgTests {
  private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
  private static readonly AppState Piano = new() { InstrumentDisplay = InstrumentDisplay.Piano };

  [Fact]
  public void DrawsTwoOctavesOfKeys() {
    var svg = Render(Piano);

    Keys(svg).Select(k => (int)k.Attribute("data-key")!).Should().BeEquivalentTo(Enumerable.Range(0, 24));
  }

  [Fact]
  public void StartsAtCAndMarksTheScale() {
    var svg = Render(Piano);

    Key(svg, 0).Should().Be(("scale", "C"));
    Key(svg, 1).Should().Be(("none", null));
    Key(svg, 23).Should().Be(("scale", "B"));
  }

  // NOTE: Flaky test - the cache seems to be wrong in some cases? Do I need to clear the cache in the copy constructor maybe?
  [Fact]
  public void HighlightsTheNotesOfCheckedChordsInBothOctaves() {
    var svg = Render(Piano with { CheckedChordIndices = [5] });

    Key(svg, 9).State.Should().Be("highlight");
    Key(svg, 21).State.Should().Be("highlight");
    Key(svg, 11).State.Should().Be("scale");
  }

  [Fact]
  public void KeysOfCheckedChordsAreShadedAndLabelsContrastWithTheKey() {
    var svg = Render(
        Piano with { Key = Note.Parse("A"), Scale = Scale.Aeolian, ChordsInKey = false, CheckedChordIndices = [0] });

    KeyFill(svg, 9).Should().Be(Theme.WhiteKeyHighlightFill, "A is a white key in the A major chord");
    KeyFill(svg, 1).Should().Be(Theme.BlackKeyHighlightFill, "C# is a black key in the A major chord");
    KeyFill(svg, 11).Should().Be(Theme.WhiteKeyFill);
    LabelColor(svg, 11).Should().Be(Theme.WhiteKeyText);
    LabelColor(svg, 1).Should().Be(Theme.Text);
  }

  [Fact]
  public void
      LabelsShowIntervalsWithoutDisplayNotes() {
    var svg = Render(Piano with { DisplayNotes = false, Key = Note.Parse("G") });

    Key(svg, 7).Should().Be(("scale", "1"));
    Key(svg, 6).Should().Be(("scale", "7"));
  }

  [Fact]
  public void ThePageDrawsAKeyboardForThePianoAndANeckOtherwise() {
    InstrumentTabsHtml.RenderInstrumentSvg(Piano).Should().Contain("class=\"key\"").And.NotContain("class=\"cell\"");
    InstrumentTabsHtml.RenderInstrumentSvg(new AppState()).Should().Contain("class=\"cell\"").And.NotContain("class=\"key\"");
  }

  private static XDocument Render(AppState state) => XDocument.Parse(KeyboardSvg.Render(state));

  private static IEnumerable<XElement> Keys(XDocument svg) =>
      svg.Descendants(Svg + "g").Where(g => (string?)g.Attribute("class") == "key");

  private static XElement FindKey(XDocument svg, int semitone) =>
      Keys(svg).Single(k => (int)k.Attribute("data-key")! == semitone);

  private static string? KeyFill(XDocument svg, int semitone) =>
      (string?)FindKey(svg, semitone).Element(Svg + "rect")?.Attribute("fill");

  private static string? LabelColor(XDocument svg, int semitone) =>
      (string?)FindKey(svg, semitone).Element(Svg + "text")?.Attribute("fill");

  private static (string State, string? Label) Key(XDocument svg, int semitone) {
    var key = Keys(svg).Single(k => (int)k.Attribute("data-key")! == semitone);
    return ((string)key.Attribute("data-state")!, key.Descendants(Svg + "text").SingleOrDefault()?.Value);
  }
}
