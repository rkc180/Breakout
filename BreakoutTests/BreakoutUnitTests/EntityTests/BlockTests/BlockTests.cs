namespace BreakoutTests.EntityTests.BlockTests;

public class BlockTests {
    private Block block = null!;

    [SetUp]
    public void Setup() {
        this.block = new Block(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage());
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.block, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHasProperties() {
        Assert.That(this.block.Value, Is.EqualTo(1));
        Assert.That(this.block.Health, Is.EqualTo(1));
    }

    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.block.Health, Is.EqualTo(1));
        block.Hit();
        Assert.That(this.block.Health, Is.EqualTo(0));
        Assert.That(this.block.IsDeleted(), Is.EqualTo(true));
    }

    [Test]
    public void TestBlockIsDestroyed() {
        Assert.That(this.block.Health, Is.EqualTo(1));
        block.Hit();
        Assert.That(this.block.Health, Is.EqualTo(0));
        Assert.That(this.block.IsDeleted(), Is.EqualTo(true));
    }
}
