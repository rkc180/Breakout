namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading;
using Breakout.LevelLoading.LevelParser;

public class LevelParserTests {
    private ILevelParser parser = null!;
    private List<string> validData = null!;
    private List<string> invalidData = null!;
    private LevelData validLevelData = null!;

    [SetUp]
    public void Setup() {
        this.parser = new LevelParser();
        this.validData = new List<string> {
            "map:",
            "-k-",
            "map/",

            "meta:",
            "LEVEL: 1",
            "meta/",

            "legend:",
            "k) 1.png",
            "legend/"
        };
        this.invalidData = new List<string> {
            "map:",
            " ",
            "map/",

            "meta:",
            "LEVEL: 1",
            "meta/",

            "legend:",
            "k) 1.png",
            "legend/"
        };
        validLevelData = new LevelData(
            new List<string> {
                "-k-"
            },
            new Dictionary<string, string> {
                {"LEVEL", "1"}
            },
            new Dictionary<string, string> {
                {"k", "1.png"}
            });
    }

    [Test]
    public void TestParsingValidData() {
        LevelData parsedLevel = parser.ParseLevel(validData);
        Assert.Multiple(() => {
            Assert.That(parsedLevel.MapData, Is.EqualTo(validLevelData.MapData));
            Assert.That(parsedLevel.MetaData, Is.EqualTo(validLevelData.MetaData));
            Assert.That(parsedLevel.LegendData, Is.EqualTo(validLevelData.LegendData));
        });
    }

    [Test]
    public void TestParsingInvalidMapData() {
        LevelData parsedLevel = parser.ParseLevel(invalidData);
        Assert.Multiple(() => {
            Assert.That(parsedLevel.MapData, Is.EqualTo(new List<string>()));
            Assert.That(parsedLevel.MetaData, Is.EqualTo(new Dictionary<string, string>()));
            Assert.That(parsedLevel.LegendData, Is.EqualTo(new Dictionary<string, string>()));
        });
    }
}