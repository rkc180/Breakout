namespace BreakoutTests.EntityTests.BlockTests;

public class PowerUpBlockTests {
    private PowerUpBlock powerUpBlock = null!;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        this.powerUpBlock = new PowerUpBlock(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'p', PowerUpType.ClockUp, "ball");
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.powerUpBlock, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.powerUpBlock.Health, Is.EqualTo(1));
        powerUpBlock.IsHit();
        Assert.That(this.powerUpBlock.Health, Is.EqualTo(0));
    }

    [Test]
    public void TestSpawnSpecialEffect() {
        Assert.That(this.powerUpBlock.SpawnSpecialEffect(), Is.InstanceOf<PowerUp>());
    }
}