namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;


/// <summary>
/// A class for a hazard effect.
/// </summary>
public class Hazard : Entity {
    /// <summary>
    /// The type of this hazard.
    /// </summary>
    public HazardType hazardType;

    public Hazard(Vec2F position, HazardType hazardType, string hazardImage) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new Image("Assets/Images/" + hazardImage + ".png")) {
        this.hazardType = hazardType;
    }

    public Hazard(Vec2F position, HazardType hazardType) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new NoImage()) {
        this.hazardType = hazardType;
    }

    /// <summary>
    /// A method for moving the hazard downwards.
    /// </summary>
    public void Move() {
        this.Shape.Move();
        if (this.Shape.Position.Y < 0.0f) {
            this.DeleteEntity();
        }
    }
}