namespace BreakoutTests.LevelTests;

public class LevelTests {
    private Level level = null!;

    [SetUp]
    public void Setup() {
        this.level = new Level("completeLvl1.txt");
    }

    [Test]
    public void TestTimeOver_WhenNoTimeInLevel() {
        Assert.That(this.level.TimeInLevel, Is.Null);
        Assert.That(this.level.IsTimeOver(), Is.False);
    }

    [Test]
    public void TestTimeNotOver_WhenTimeLeft() {
        level = new Level("level1.txt");
        Assert.That(this.level.TimeInLevel, Is.Not.Null);
        Assert.That(this.level.TimeInLevel, Is.Not.EqualTo(0));
        Assert.That(this.level.IsTimeOver(), Is.False);
    }

    [Test]
    public void TestTimeOver_WhenNoTimeLeft() {
        level = new Level("level1.txt");
        Assert.That(this.level.TimeInLevel, Is.Not.Null);
        Assert.That(this.level.TimeInLevel, Is.Not.EqualTo(0));
        while (this.level.TimeInLevel != 0) {
            this.level.DecrementTime();
        }
        Assert.That(this.level.IsTimeOver(), Is.True);
    }
}