namespace BreakoutTests.EntityTests;

using Breakout;
using Breakout.Blocks;
using DIKUArcade.GUI;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using DIKUArcade.Entities;
using DIKUArcade.Math;

public class BlockTests {
    private Block block;

    [SetUp]
    public void Setup() {
        block = new Block(new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(0.0f, 0.0f)), new NoImage(), 'k');
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.block, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestHasProperties() {
        Assert.That(this.block.Value, Is.EqualTo('k'));
        Assert.That(this.block.Health, Is.EqualTo(6));
    }

    [Test]
    public void TestHealthDecrement() {
        Assert.That(this.block.Health, Is.EqualTo(6));
        block.ProcessEvent(new GameEvent {
            EventType = GameEventType.InputEvent,
            Message = "TAKE_DAMAGE"
        });
        Assert.That(this.block.Health, Is.EqualTo(4));
    }

    [Test]
    public void TestBlockIsDestroyed() {
        Assert.That(this.block.Health, Is.EqualTo(6));
        for(int i = 0; i < 3; i++) {
            block.ProcessEvent(new GameEvent {
                EventType = GameEventType.InputEvent,
                Message = "TAKE_DAMAGE"
            });
        
        }
        Assert.That(this.block.Health, Is.EqualTo(0));
        Assert.That(this.block.IsDeleted(), Is.EqualTo(true));
    }

    [Test]
    public void TestPowerUp() {
        Assert.That(this.block.PowerUp, Is.EqualTo(false));
        block.AddPowerUp();
        Assert.That(this.block.PowerUp, Is.EqualTo(true));
    }
}