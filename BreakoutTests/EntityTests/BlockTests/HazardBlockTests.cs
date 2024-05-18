namespace BreakoutTests.EntityTests.BlockTests;

public class HazardBlockTests {
    private HazardBlock hazardBlock = null!;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        this.hazardBlock = new HazardBlock(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'p', HazardType.ClockDown, "ball");
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.hazardBlock, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.hazardBlock.Health, Is.EqualTo(1));
        hazardBlock.IsHit();
        Assert.That(this.hazardBlock.Health, Is.EqualTo(0));
        Assert.That(this.hazardBlock.IsDeleted(), Is.True);
    }

    [Test]
    public void TestSpawnSpecialEffect() {
        Assert.That(this.hazardBlock.SpawnSpecialEffect(), Is.InstanceOf<Hazard>());
    }
}