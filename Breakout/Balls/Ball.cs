namespace Breakout.Balls;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A ball class for representing the balls in the game.
/// </summary>
public class Ball : Entity {
    public static float ballSpeed = 0.02f;

    public Ball(IBaseImage image) : base(new DynamicShape(new Vec2F(0.5f, 0.15f), new Vec2F(0.04f, 0.04f), new Vec2F(0.0f, ballSpeed)), image) { }

    public Ball(IBaseImage image, Vec2F pos, Vec2F dir) : base(new DynamicShape(pos, new Vec2F(0.04f, 0.04f)), image) {
        Vec2F direction = ballSpeed / VecLength(dir) * dir;
        base.Shape.AsDynamicShape().Direction = direction;
    }

    /// <summary>
    /// A method for collinding with wall or blocks from the side.
    /// </summary>
    public void CollideX() {
        DynamicShape shape = this.Shape.AsDynamicShape();
        shape.ChangeDirection(new Vec2F(-shape.Direction.X, shape.Direction.Y));
    }

    /// <summary>
    /// A method for colliding with wall and blocks on the top or bottom.
    /// </summary>
    public void CollideY() {
        DynamicShape shape = this.Shape.AsDynamicShape();
        shape.ChangeDirection(new Vec2F(shape.Direction.X, -shape.Direction.Y));
    }

    /// <summary>
    /// A method for colliding with the player. The balls distance from the 
    /// middle of the player contributes to the exit angle to make sure the
    /// ball cannot get stuck in the same trajectory.
    /// </summary>
    /// <param name="distFromMiddle">The balls distance from the middle of the player.</param>
    public void CollideY(float distFromMiddle) {
        DynamicShape shape = this.Shape.AsDynamicShape();
        distFromMiddle *= 12.0f;
        // Calculate the new direction based on the distance from the middle.
        float directionX = distFromMiddle * 0.02f == 0.0f ? 0.002f : distFromMiddle * 0.02f;
        Vec2F direction = new Vec2F(shape.Direction.X + directionX, -shape.Direction.Y);
        // Make sure the ball cannot exceed the maximum speed.
        Vec2F vector = ballSpeed / VecLength(direction) * direction;
        shape.ChangeDirection(vector);
    }

    /// <summary>
    /// Moves the player in its direction.
    /// </summary>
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

    /// <summary>
    /// A method for calculating the euclidean norm of a vector.
    /// </summary>
    /// <param name="vec">The vector to calculate the euclidean norm of.</param>
    /// <returns>The euclidean norm of the vector.</returns>
    private static float VecLength(Vec2F vec) {
        return (float) Math.Sqrt(Math.Pow(vec.X, 2) + Math.Pow(vec.Y, 2));
    }
}