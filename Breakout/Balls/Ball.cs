namespace Breakout.Balls;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Ball : Entity {
    private static readonly float ballSpeed = 0.03f;

    public Ball(IBaseImage image) : base(new DynamicShape(new Vec2F(0.48f, 0.15f), new Vec2F(0.04f, 0.04f), new Vec2F(0.0f, ballSpeed)), image) { }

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
        if (shape.Position.X <= 0.0f || shape.Position.X + shape.Extent.X >= 1.0f) {
            this.CollideX();
        } else if (shape.Position.Y + shape.Extent.Y >= 1.0f) {
            this.CollideY();
        } else if (shape.Position.Y + shape.Extent.Y <= 0.0f) {
            this.DeleteEntity();
        }
        shape.Move();
    }

    private static float VecLength(Vec2F vec) {
        return (float) Math.Sqrt(Math.Pow(vec.X, 2) + Math.Pow(vec.Y, 2));
    }
}