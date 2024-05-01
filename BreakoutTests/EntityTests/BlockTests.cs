namespace BreakoutTests.EntityTests;

using Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Math;

public class BlockTests {
    private Block block = null!;
    private UnbreakableBlock unbreakBlock = null!;
    private HardenedBlock hardenedBlock = null!;

    [SetUp]
    public void Setup() {
        this.block = new Block(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'k');
        this.unbreakBlock = new UnbreakableBlock(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'c');
        this.hardenedBlock = new HardenedBlock(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'h');
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.block, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHasProperties() {
        Assert.That(this.block.Value, Is.EqualTo('k'));
        Assert.That(this.block.Health, Is.EqualTo(2));
    }

    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.block.Health, Is.EqualTo(2));
        block.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        Assert.That(this.block.Health, Is.EqualTo(1));
    }

    [Test]
    public void TestHealthDecrementHardened() {
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(4));
        hardenedBlock.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(3));
    }

    [Test]
    public void TestHardenedSwitchesImage() {
        IBaseImage image = hardenedBlock.Image;
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(4));
        hardenedBlock.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        hardenedBlock.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(2));
        Assert.That(hardenedBlock.Image, Is.Not.EqualTo(image));
    }

    [Test]
    public void TestHealthDecrementUnbreakable() {
        Assert.That(this.unbreakBlock.Health, Is.EqualTo(2));
        unbreakBlock.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        Assert.That(this.unbreakBlock.Health, Is.EqualTo(2));
    }

    [Test]
    public void TestBlockIsDestroyed() {
        Assert.That(this.block.Health, Is.EqualTo(2));
        for (int i = 0; i < 2; i++) {
            block.ProcessEvent(new GameEvent {
                EventType = GameEventType.InputEvent,
                Message = "TAKE_DAMAGE"
            });

        }
        Assert.That(this.block.Health, Is.EqualTo(0));
        Assert.That(this.block.IsDeleted(), Is.EqualTo(true));
    }

    [Test]
    public void TestHardenedBlockIsDestroyed() {
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(4));
        for (int i = 0; i < 4; i++) {
            hardenedBlock.ProcessEvent(new GameEvent {
                EventType = GameEventType.InputEvent,
                Message = "TAKE_DAMAGE"
            });

        }
        Assert.That(this.hardenedBlock.Health, Is.EqualTo(0));
        Assert.That(this.hardenedBlock.IsDeleted(), Is.EqualTo(true));
    }

    [Test]
    public void TestPowerUp() {
        Assert.That(this.block.PowerUp, Is.EqualTo(false));
        block.AddPowerUp();
        Assert.That(this.block.PowerUp, Is.EqualTo(true));
    }
}