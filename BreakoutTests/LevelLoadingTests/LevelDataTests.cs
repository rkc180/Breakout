namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading;

public class LevelDataTests {
    LevelData levelData;

    List<string> mapData = new List<string> { "-k-" };
    Dictionary<string, string> metaData = new Dictionary<string, string> { { "LEVEL", "1" } };
    Dictionary<string, string> legendData = new Dictionary<string, string> { { "k", "block.png" } };

    [SetUp]
    public void Setup() {
        levelData = new LevelData(mapData, metaData, legendData);
    }

    [Test]
    public void TestPublicGet() {
        Assert.That(levelData.MapData, Is.EqualTo(mapData));
        Assert.That(levelData.MetaData, Is.EqualTo(metaData));
        Assert.That(levelData.LegendData, Is.EqualTo(legendData));
    }

    [Test]
    public void TestPrivateSet() {
        Assert.Multiple(() => {
            Assert.That(typeof(LevelData).GetProperty("MapData")?.GetSetMethod(), Is.Null);
            Assert.That(typeof(LevelData).GetProperty("MetaData")?.GetSetMethod(), Is.Null);
            Assert.That(typeof(LevelData).GetProperty("LegendData")?.GetSetMethod(), Is.Null);
        });
    }
}

