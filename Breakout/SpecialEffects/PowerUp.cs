namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A class for a powerup effect.
/// </summary>
public class PowerUp : Entity {
    /// <summary>
    /// The type of this powerup.
    /// </summary>
    public PowerUpType powerUpType;

    public PowerUp(Vec2F position, PowerUpType powerUpType, string powerUpImage) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new Image("Assets/Images/" + powerUpImage + ".png")) {
        this.powerUpType = powerUpType;
    }

    public PowerUp(Vec2F position, PowerUpType powerUpType) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new NoImage()) {
        this.powerUpType = powerUpType;
    }

    /// <summary>
    /// A method for moving the powerup downwards.
    /// </summary>
    public void Move() {
        this.Shape.Move();
        if (this.Shape.Position.Y < 0.0f) {
            this.DeleteEntity();
        }
    }
}