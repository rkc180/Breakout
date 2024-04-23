namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading;
using Breakout.LevelLoading.LevelParser;

public class LevelParserTests {
    private ILevelParser parser;
    private List<string> validData;
    private List<string> invalidData;
    private LevelData validLevelData;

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
    public void TestValidData () {
        LevelData parsedLevel = parser.ParseLevel(validData);
        Assert.That(parsedLevel.MapData, Is.EqualTo(validLevelData.MapData));
        Assert.That(parsedLevel.MetaData, Is.EqualTo(validLevelData.MetaData));
        Assert.That(parsedLevel.LegendData, Is.EqualTo(validLevelData.LegendData));
    }

    [Test]
    public void TestInvalidMapData () {
        LevelData parsedLevel = parser.ParseLevel(invalidData);
        Assert.That(parsedLevel.MapData, Is.EqualTo(new List<string>()));
        Assert.That(parsedLevel.MetaData, Is.EqualTo(validLevelData.MetaData));
        Assert.That(parsedLevel.LegendData, Is.EqualTo(validLevelData.LegendData));
    }
}