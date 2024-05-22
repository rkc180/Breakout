namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Hazard : Entity {
    public HazardType hazardType;

    public Hazard(Vec2F position, HazardType hazardType, string hazardImage) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new Image("Assets/Images/" + hazardImage + ".png")) {
        this.hazardType = hazardType;
    }

    public Hazard(Vec2F position, HazardType hazardType) : base(new DynamicShape(position, new Vec2F(0.05f, 0.05f), new Vec2F(0.0f, -0.01f)), new NoImage()) {
        this.hazardType = hazardType;
    }

    public void Move() {
        this.Shape.Move();
        if (this.Shape.Position.Y < 0.0f) {
            this.DeleteEntity();
        }
    }
}