namespace Breakout.Balls;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Ball : Entity, IGameEventProcessor {
    public static float ballSpeed = 0.02f;

    public static void ResetBallSpeed() {
        ballSpeed = 0.02f;
    }

    public Ball(IBaseImage image) : base(new DynamicShape(new Vec2F(0.5f, 0.15f), new Vec2F(0.04f, 0.04f), new Vec2F(0.0f, ballSpeed)), image) { }

    public void CollideX() {
        DynamicShape shape = this.Shape.AsDynamicShape();
        shape.ChangeDirection(new Vec2F(-shape.Direction.X, shape.Direction.Y));
    }

    public void CollideY() {
        DynamicShape shape = this.Shape.AsDynamicShape();
        shape.ChangeDirection(new Vec2F(shape.Direction.X, -shape.Direction.Y));
    }

    public void CollideY(float distFromMiddle) {
        DynamicShape shape = this.Shape.AsDynamicShape();
        distFromMiddle *= 12.0f;
        float directionX = distFromMiddle * 0.02f == 0.0f ? 0.002f : distFromMiddle * 0.02f;
        Vec2F direction = new Vec2F(shape.Direction.X + directionX, -shape.Direction.Y);
        // Vector = (Wanted length / new length) * new vec
        Vec2F vector = ballSpeed / VecLength(direction) * direction;
        shape.ChangeDirection(vector);
    }

    public void Move() {
        DynamicShape shape = this.Shape.AsDynamicShape();
        if (shape.Position.Y + shape.Extent.Y <= 0.0f) {
            this.DeleteEntity();
        }
        if (shape.Position.X <= 0.0f || shape.Position.X + shape.Extent.X >= 1.0f) {
            this.CollideX();
        }
        if (shape.Position.Y + shape.Extent.Y >= 1.0f) {
            this.CollideY();
        }
        shape.Move();
    }

    private static float VecLength(Vec2F vec) {
        return (float) Math.Sqrt(Math.Pow(vec.X, 2) + Math.Pow(vec.Y, 2));
    }

    public void ProcessEvent(GameEvent gameEvent) {
        if (gameEvent.EventType == GameEventType.TimedEvent) {
            switch (gameEvent.Message) {
                case "DOUBLE_BALL_SPEED":
                    ballSpeed *= 2.0f;
                    Console.WriteLine(ballSpeed);
                    break;
                case "HALF_BALL_SPEED":
                    ballSpeed /= 2.0f;
                    break;
            }
        }
    }
}