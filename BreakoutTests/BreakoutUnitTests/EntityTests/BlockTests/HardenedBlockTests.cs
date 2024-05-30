namespace BreakoutTests.EntityTests.BlockTests;

public class HardenedBlockTests {
    private HardenedBlock block = null!;

    [SetUp]
    public void Setup() {
        this.block = new HardenedBlock(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage());
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.block, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHasProperties() {
        Assert.That(this.block.Value, Is.EqualTo(1));
        Assert.That(this.block.Health, Is.EqualTo(2));
    }


    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.block.Health, Is.EqualTo(2));
        block.Hit();
        Assert.That(this.block.Health, Is.EqualTo(1));
    }

    [Test]
    public void TestSwitchesImage() {
        IBaseImage image = block.Image;
        Assert.That(this.block.Health, Is.EqualTo(2));
        block.Hit();
        Assert.That(this.block.Health, Is.EqualTo(1));
        Assert.That(block.Image, Is.Not.EqualTo(image));
    }

    [Test]
    public void TestIsDestroyed() {
        Assert.That(this.block.Health, Is.EqualTo(2));
        for (int i = 0; i < 2; i++) {
            block.Hit();

        }
        Assert.That(this.block.Health, Is.EqualTo(0));
        Assert.That(this.block.IsDeleted(), Is.EqualTo(true));
    }
}