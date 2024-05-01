namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelLoader;
using DIKUArcade.Entities;

public class LevelLoaderTests {
    private LevelLoader levelLoader = null!;
    private string filePath = null!;

    [SetUp]
    public void Setup() {
        this.levelLoader = new LevelLoader();
        this.filePath = "../../../BreakoutTests/LevelLoadingTests/completeLvl.txt";
    }

    [Test]
    public void TestLoadingFile() {
        EntityContainer<Entity> entities = this.levelLoader.LoadLevel(filePath);
        Assert.That(entities.CountEntities(), Is.EqualTo(3));
    }
}