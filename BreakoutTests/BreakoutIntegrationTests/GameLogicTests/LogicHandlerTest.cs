namespace BreakoutTests.LogicHandlerTests;

public class LogicHandlerTests {
    private LogicHandler logicHandler = null!;
    private Player player = null!;
    private Ball ball = null!;
    private EntityContainer<Ball> balls = null!;
    private ILevelManager levelManager = null!;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        this.player = new Player(new NoImage());
        this.balls = new EntityContainer<Ball>();
        this.ball = new Ball(new NoImage());
        this.balls.AddEntity(ball);
        this.levelManager = new LevelManager();
        this.logicHandler = new LogicHandler();
    }

    [Test]
    public void BallHitsBlockTopOrBottom() {
        // Pre conditions
        Assert.That(ball.Shape.AsDynamicShape().Direction.Y, Is.GreaterThan(0));
        for (int i = 0; i < 50; i++) {
            this.logicHandler.Update(ref this.player, ref this.balls, levelManager);
        }
        // Post conditions
        Assert.That(ball.Shape.AsDynamicShape().Direction.Y, Is.LessThan(0));

        // Actual assert
        foreach (Block block in levelManager.ActiveLevel.MapEntities) {
            Assert.That(block.Health, Is.EqualTo(1));
        };
    }

    [Test]
    public void BallHitsBlockOnSide() {
        Block block = new(new StationaryShape(0.3f, 0.3f, 0.1f, 0.1f), new NoImage());
        this.ball.Shape.AsDynamicShape().Position = new Vec2F(0.2f, 0.3f);
        this.ball.Shape.AsDynamicShape().ChangeDirection(new Vec2F(1.0f, 0.0f));
        levelManager.ActiveLevel.MapEntities.AddEntity(block);

        for (int i = 0; i < 4; i++) {
            this.logicHandler.Update(ref this.player, ref this.balls, levelManager);
        }

        // Post conditions
        Assert.That(ball.Shape.AsDynamicShape().Direction.X, Is.LessThan(0));

        // Actual assert
        Assert.That(block.Health, Is.EqualTo(0));
    }

    [Test]
    public void BallHitsPlayerRightSide() {
        this.ball.Shape.AsDynamicShape().Position = new Vec2F(0.55f, 0.2f);
        this.ball.Shape.AsDynamicShape().ChangeDirection(new Vec2F(0.0f, -0.01f));
        this.player.Shape.Position = new Vec2F(0.4f, 0.1f);


        for (int i = 0; i < 20; i++) {
            this.logicHandler.Update(ref this.player, ref this.balls, levelManager);
        }

        // Actual Assert
        Assert.That(ball.Shape.AsDynamicShape().Direction.Y, Is.GreaterThan(0));
        Assert.That(ball.Shape.AsDynamicShape().Direction.X, Is.GreaterThan(0));
    }

    [Test]
    public void BallHitsPlayerLeftSide() {
        this.ball.Shape.AsDynamicShape().Position = new Vec2F(0.45f, 0.2f);
        this.ball.Shape.AsDynamicShape().ChangeDirection(new Vec2F(0.0f, -0.01f));
        this.player.Shape.Position = new Vec2F(0.4f, 0.1f);

        for (int i = 0; i < 20; i++) {
            this.logicHandler.Update(ref this.player, ref this.balls, levelManager);
        }

        // Actual Assert
        Assert.That(ball.Shape.AsDynamicShape().Direction.Y, Is.GreaterThan(0));
        Assert.That(ball.Shape.AsDynamicShape().Direction.X, Is.LessThan(0));
    }

    [Test]
    public void WhenNoBallsIsLeftDecrementHealth() {
        this.ball.Shape.AsDynamicShape().Position = new Vec2F(0.1f, 0.1f);
        this.ball.Shape.AsDynamicShape().Direction = new Vec2F(0.0f, -1.0f);

        for (int i = 0; i < 20; i++) {
            this.logicHandler.Update(ref this.player, ref this.balls, levelManager);
        }
        Assert.That(this.ball.IsDeleted(), Is.True);
        Assert.That(this.player.Health, Is.EqualTo(2));
        foreach (Ball ball in balls) {
            Assert.That(this.ball, Is.Not.EqualTo(ball));
        }
    }

    [Test]
    public void LevelIsDoneWhenNoKillableBlocksLeftInMap() {
        this.levelManager.ActiveLevel.MapEntities.AddEntity(new UnbreakableBlock(new StationaryShape(0.1f, 0.1f, 0.1f, 0.1f), new NoImage()));
        Assert.That(this.levelManager.ActiveLevel.MapEntities.CountEntities(), Is.EqualTo(2));

        foreach (Block block in this.levelManager.ActiveLevel.MapEntities) {
            if (block is UnbreakableBlock)
                continue;
            while (block.Health > 0) {
                block.Hit();
            }
        }
        this.logicHandler.Update(ref player, ref balls, levelManager);
        Assert.That(this.levelManager.ActiveLevel.MapEntities.CountEntities(), Is.GreaterThan(1));
    }

    [Test]
    public void SwitchToMainMenuWhenCompleted() {
        foreach (Block block in this.levelManager.ActiveLevel.MapEntities) {
            if (block is not UnbreakableBlock) {
                while (block.Health > 0) {
                    block.Hit();
                }
            }
        }
        this.logicHandler.Update(ref player, ref balls, levelManager);
        foreach (Block block in this.levelManager.ActiveLevel.MapEntities) {
            if (block is not UnbreakableBlock) {
                while (block.Health > 0) {
                    block.Hit();
                }
            }
        }
        this.logicHandler.Update(ref player, ref balls, levelManager);
        Assert.That(this.levelManager.ActiveLevel.MapEntities.CountEntities(), Is.EqualTo(0));
    }

    [Test]
    public void TestGameOverWhenPlayerHealthIsZero() {
        while (player.Health > 0) {
            this.player.DecrementHealth();
        }
        this.logicHandler.Update(ref player, ref balls, levelManager);
        Assert.That(this.logicHandler.IsGameOver, Is.True);
    }

    [Test]
    public void TestBallIsSpawnedWhenNoneLeft() {
        this.balls.ClearContainer();
        this.logicHandler.Update(ref player, ref balls, levelManager);
        Assert.That(this.balls.CountEntities(), Is.EqualTo(1));
    }

    [Test]
    public void TestTimeIsOverSwitchesToGameOver() {
        while (levelManager.ActiveLevel.TimeInLevel >= 10) {
            levelManager.ActiveLevel.DecrementTime();
        }
        Assert.That(levelManager.ActiveLevel.IsTimeOver(), Is.True);

        this.logicHandler.Update(ref player, ref balls, levelManager);

        Assert.That(this.logicHandler.IsGameOver, Is.True);
    }
}