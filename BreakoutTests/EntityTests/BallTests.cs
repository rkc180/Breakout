namespace Breakout.EntityTests;

using Breakout.Balls;
using Breakout.Blocks;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Math;

public class BallTests {
    private Ball ball1 = null!;
    private Ball ball2 = null!;

    [SetUp]
    public void Setup() {
        this.ball1 = new Ball(new NoImage());
        this.ball2 = new Ball(new NoImage());
    }

    [Test]
    public void BallLaunchesVertically() {
        Vec2F ball1Dir = ball1.Shape.AsDynamicShape().Direction;
        Assert.That(ball1Dir.Y, Is.GreaterThan(0));
        Assert.That(Math.Abs(ball1Dir.Y), Is.GreaterThan(Math.Abs(ball1Dir.X)));
    }

    [Test]
    public void BallLeavesAtTheBottom() {
        ball1.Shape.AsDynamicShape().ChangeDirection(new Vec2F(0.0f, -1.0f));
        for (int i = 0; i < 7; i++) {
            ball1.Move();
        }
        Assert.That(ball1.Shape.Position.Y, Is.LessThan(0.0f));
        Assert.That(ball1.IsDeleted(), Is.True);
    }

    [Test]
    public void BallDoesNotLeaveUpperScreen() {
        for (int i = 0; i < 29; i++) {
            ball1.Move();
        }
        Assert.That(ball1.Shape.AsDynamicShape().Direction.Y, Is.LessThan(0.0f));
        Assert.That(ball1.IsDeleted(), Is.False);
    }

    [TestCase(-0.03f)] // Towards Left side
    [TestCase(0.03f)] // Towards Right side
    public void BallDoesNotLeaveSideScreen(float direction) {
        ball1.Shape.AsDynamicShape().ChangeDirection(new Vec2F(direction, 0.0f));
        for (int i = 0; i < 18; i++) {
            ball1.Move();
        }
        Assert.That(ball1.Shape.AsDynamicShape().Direction.X + direction, Is.EqualTo(0).Within(0.0001f));
        Assert.That(ball1.IsDeleted(), Is.False);
    }

    [Test]
    public void BallsMoveAtSameSpeed() {
        Vec2F ball1Dir = ball1.Shape.AsDynamicShape().Direction;
        Vec2F ball2Dir = ball1.Shape.AsDynamicShape().Direction;
        Assert.That(VecLength(ball1Dir), Is.EqualTo(VecLength(ball2Dir)));
    }

    private static float VecLength(Vec2F vec) {
        return (float) Math.Sqrt(Math.Pow(vec.X, 2) + Math.Pow(vec.Y, 2));
    }
}