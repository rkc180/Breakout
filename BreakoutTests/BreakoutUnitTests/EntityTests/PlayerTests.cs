namespace BreakoutTests.EntityTests;

public class PlayerTests {
    private Player player = null!;

    [SetUp]
    public void Setup() {
        player = new Player(new NoImage());
    }

    [Test]
    public void TestStartingPosition() {
        Assert.Multiple(() => {
            Assert.That(player.Shape.Position.X + player.Shape.Extent.X / 2.0f, Is.EqualTo(0.5f));
            Assert.That(player.Shape.Position.Y + player.Shape.Extent.Y, Is.LessThan(0.5f));
        });
    }

    [Test]
    public void TestRectangular() {
        Assert.That(player.Shape.Extent.X, Is.GreaterThan(player.Shape.Extent.Y));
    }

    [Test]
    public void TestMoveLeft() {
        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.4f));

        player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_LEFT"
        });
        this.player.Move();

        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.36f).Within(0.0001f));
    }

    [Test]
    public void TestMoveRight() {
        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.4f));

        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_RIGHT"
        });
        this.player.Move();

        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.44f).Within(0.0001f));
    }

    [Test]
    public void TestIsEntity() {
        Assert.That(this.player, Is.InstanceOf<Entity>());
    }

    [Test]
    public void TestRightOutsideBounds() {
        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.4f));

        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_RIGHT"
        });

        for (int i = 1; i <= 100; i++) {
            this.player.Move();
        }

        Assert.That(this.player.Shape.Position.X + this.player.Shape.Extent.X, Is.EqualTo(1.0f));
    }

    [Test]
    public void TestLeftOutsideBounds() {
        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.4f));

        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_LEFT"
        });

        for (int i = 1; i <= 100; i++) {
            this.player.Move();
        }

        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.0f));
    }

    [Test]
    public void TestHealthNonNegative() {
        while (this.player.Health > 0) {
            this.player.DecrementHealth();
        }
        this.player.DecrementHealth();
        Assert.That(this.player.Health, Is.EqualTo(0));
    }

    [Test]
    public void TestMoveAndStopLeft() {
        Assert.That(player.Shape.Position.X + player.Shape.Extent.X / 2.0f, Is.EqualTo(0.5f));

        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_LEFT"
        });
        this.player.Move();
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "STOP_MOVE_LEFT"
        });
        this.player.Move();

        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.36f).Within(0.0001f));
    }

    [Test]
    public void TestMoveAndStopRight() {
        Assert.That(player.Shape.Position.X + player.Shape.Extent.X / 2.0f, Is.EqualTo(0.5f));

        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_RIGHT"
        });
        this.player.Move();
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "STOP_MOVE_RIGHT"
        });
        this.player.Move();

        Assert.That(this.player.Shape.Position.X, Is.EqualTo(0.44f).Within(0.0001f));
    }

    [Test]
    public void TestStopWidePlayer() {
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "START_WIDE_PLAYER"
        });
        float oldExtent = player.Shape.Extent.X;
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "STOP_WIDE_PLAYER"
        });
        float newExtent = player.Shape.Extent.X;
        Assert.That(oldExtent, Is.GreaterThan(newExtent));
    }

    [Test]
    public void TestResetSpeed() {
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "DOUBLE_PLAYER_SPEED"
        });
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "MOVE_RIGHT"
        });
        float oldSpeed = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());
        this.player.ProcessEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "RESET_PLAYER_SPEED"
        });
        float newSpeed = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());

        Assert.That(oldSpeed, Is.GreaterThan(newSpeed));
    }
}