namespace BreakoutTests.GameLogicTests;

public class EffectHandlerTests {
    EffectHandler effectHandler = null!;
    Player player = null!;
    ILevelManager levelManager = null!;
    EntityContainer<Ball> balls = null!;

    [SetUp]
    public void Setup() {
        this.effectHandler = new EffectHandler();
        player = new(new NoImage());
        Window.CreateOpenGLContext();
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, player);
        levelManager = new LevelManager();
        balls = new EntityContainer<Ball>();
        balls.AddEntity(new Ball(new NoImage()));
    }

    [OneTimeSetUp]
    public void OneTimeSetup() {
        EventBus.GetBus().InitializeEventBus(new List<GameEventType> {
            GameEventType.PlayerEvent,
            GameEventType.GameStateEvent
        });
    }

    [Test]
    public void HandleClockDown() {
        Hazard hazard = new(new Vec2F(0.0f, 0.0f), HazardType.ClockDown, "ball");
        int? timeBefore = levelManager.ActiveLevel.TimeInLevel;
        this.effectHandler.HandleHazards(hazard, player, levelManager.ActiveLevel);
        Assert.That(levelManager.ActiveLevel.TimeInLevel, Is.EqualTo(timeBefore - 10f));
    }

    [Test]
    public void HandleSlowness() {
        Hazard hazard = new(new Vec2F(0.0f, 0.0f), HazardType.Slowness, "ball");

        float speedBefore = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());
        this.effectHandler.HandleHazards(hazard, player, levelManager.ActiveLevel);
        EventBus.GetBus().ProcessEventsSequentially();
        float speedAfter = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());
        Assert.That(speedAfter, Is.EqualTo(speedBefore / 2.0f));
    }

    [Test]
    public void HandleLoseLife() {
        Hazard hazard = new(new Vec2F(0.0f, 0.0f), HazardType.LoseLife, "ball");
        int healthBefore = player.Health;
        this.effectHandler.HandleHazards(hazard, player, levelManager.ActiveLevel);
        Assert.That(player.Health, Is.EqualTo(healthBefore - 1));
    }

    [Test]
    public void HandleClockUp() {
        PowerUp powerup = new(new Vec2F(0.0f, 0.0f), PowerUpType.ClockUp, "ball");
        int? timeBefore = levelManager.ActiveLevel.TimeInLevel;
        this.effectHandler.HandlePowerUps(powerup, player, balls, levelManager.ActiveLevel);
        Assert.That(levelManager.ActiveLevel.TimeInLevel, Is.EqualTo(timeBefore + 10f));
    }

    [Test]
    public void HandleWide() {
        PowerUp powerup = new(new Vec2F(0.0f, 0.0f), PowerUpType.Wide, "ball");
        float widthBefore = player.Shape.Extent.X;
        this.effectHandler.HandlePowerUps(powerup, player, balls, levelManager.ActiveLevel);
        EventBus.GetBus().ProcessEventsSequentially();
        Assert.That(player.Shape.Extent.X, Is.EqualTo(widthBefore * 2.0f));
    }

    [Test]
    public void HandleLifePickUp() {
        player.DecrementHealth();
        PowerUp powerup = new(new Vec2F(0.0f, 0.0f), PowerUpType.LifePickUp, "ball");
        int healthBefore = player.Health;
        this.effectHandler.HandlePowerUps(powerup, player, balls, levelManager.ActiveLevel);
        Assert.That(player.Health, Is.EqualTo(healthBefore + 1));
    }

    [Test]
    public void HandleSpeedPickUp() {
        PowerUp powerup = new(new Vec2F(0.0f, 0.0f), PowerUpType.SpeedPickUp, "ball");
        float speedBefore = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());
        this.effectHandler.HandlePowerUps(powerup, player, balls, levelManager.ActiveLevel);
        EventBus.GetBus().ProcessEventsSequentially();
        float speedAfter = Helper.HandleSpeedHelper(player.Shape.AsDynamicShape());
        Assert.That(speedAfter, Is.EqualTo(speedBefore * 2.0f));
    }

    [Test]
    public void HandleSplitPowerUp() {
        PowerUp powerup = new(new Vec2F(0.0f, 0.0f), PowerUpType.SplitPowerUp, "ball");
        int countBefore = balls.CountEntities();
        Assert.That(countBefore, Is.EqualTo(1));
        this.effectHandler.HandlePowerUps(powerup, player, balls, levelManager.ActiveLevel);
        Assert.That(balls.CountEntities(), Is.EqualTo(3));
    }
}