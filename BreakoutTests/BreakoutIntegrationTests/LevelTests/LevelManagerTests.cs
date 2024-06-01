namespace BreakoutTests.LevelTests;

public class LevelManagerTests {
    private LevelManager levelManager = null!;

    [SetUp]
    public void Setup() {
        this.levelManager = new LevelManager();
        levelManager.LoadAllLevels();
    }

    [Test]
    public void TestLoadsNextLevel() {
        Level firstLevel = (Level) levelManager.ActiveLevel;
        levelManager.NextLevel();
        Level secondLevel = (Level) levelManager.ActiveLevel;
        Assert.That(firstLevel, Is.Not.EqualTo(secondLevel));
    }
}