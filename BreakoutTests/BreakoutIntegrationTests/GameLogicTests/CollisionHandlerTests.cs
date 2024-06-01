namespace BreakoutTests.GameLogicTests;

public class CollisionHandlerTests {
    private Player player = null!;
    private CollisionHandler collisionHandler = null!;
    private EntityContainer<Ball> balls = null!;
    private ILevelManager levelManager = null!;
    private EntityContainer<Entity> specialEffects = null!;


    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        player = new Player(new NoImage());
        collisionHandler = new CollisionHandler();
        balls = new EntityContainer<Ball>();
        balls.AddEntity(new Ball(new NoImage()));
        levelManager = new LevelManager();
        specialEffects = new EntityContainer<Entity>();
    }

    [Test]
    public void TestSpecialEffectCollisionPowerUp() {
        int oldHealth = player.Health;
        player.DecrementHealth();
        PowerUp powerUp = new(new Vec2F(0.5f, 0.15f), PowerUpType.LifePickUp);

        specialEffects.AddEntity(powerUp);
        collisionHandler.SpecialEffectCollision(specialEffects, player, levelManager.ActiveLevel, balls);

        Assert.That(powerUp.IsDeleted, Is.True);
        Assert.That(player.Health, Is.EqualTo(oldHealth));
    }

    [Test]
    public void TestSpecialEffectCollisionHazard() {
        int oldHealth = player.Health;
        Hazard hazard = new(new Vec2F(0.5f, 0.15f), HazardType.LoseLife);

        specialEffects.AddEntity(hazard);
        collisionHandler.SpecialEffectCollision(specialEffects, player, levelManager.ActiveLevel, balls);

        Assert.That(hazard.IsDeleted, Is.True);
        Assert.That(player.Health, Is.EqualTo(oldHealth - 1));
    }

    [Test]
    public void TestBlockCollisionHazard() {
        HazardBlock hazardBlock = new(new StationaryShape(new Vec2F(0.4f, 0.3f), new Vec2F(0.1f, 0.1f)), new NoImage(), HazardType.LoseLife, "ball");
        levelManager.ActiveLevel.MapEntities.AddEntity(hazardBlock);
        int oldAmount = levelManager.ActiveLevel.SpecialEffectEntities.CountEntities();
        collisionHandler.BlockCollisions(new Ball(new NoImage(), new Vec2F(0.4f, 0.26f), new Vec2F(0.0f, 0.01f)), levelManager.ActiveLevel);

        Assert.That(levelManager.ActiveLevel.SpecialEffectEntities.CountEntities(), Is.EqualTo(oldAmount + 1));
    }

    [Test]
    public void TestBlockCollisionPowerUp() {
        PowerUpBlock powerUpBlock = new(new StationaryShape(new Vec2F(0.4f, 0.3f), new Vec2F(0.1f, 0.1f)), new NoImage(), PowerUpType.LifePickUp, "ball");
        levelManager.ActiveLevel.MapEntities.AddEntity(powerUpBlock);
        int oldAmount = levelManager.ActiveLevel.SpecialEffectEntities.CountEntities();
        collisionHandler.BlockCollisions(new Ball(new NoImage(), new Vec2F(0.4f, 0.26f), new Vec2F(0.0f, 0.01f)), levelManager.ActiveLevel);

        Assert.That(levelManager.ActiveLevel.SpecialEffectEntities.CountEntities(), Is.EqualTo(oldAmount + 1));
    }

}