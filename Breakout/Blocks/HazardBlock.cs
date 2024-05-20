namespace Breakout.Blocks;

using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class HazardBlock : Block, ISpecialEffect<Hazard> {
    public HazardType HazardType {
        get;
    }
    public string HazardImagePath {
        get;
    }

    public HazardBlock(StationaryShape shape, string imagePath, HazardType hazardType, string hazardImagePath) : base(shape, imagePath) {
        this.HazardType = hazardType;
        this.HazardImagePath = hazardImagePath;
    }

    public HazardBlock(StationaryShape shape, IBaseImage image, HazardType hazardType, string hazardImagePath) : base(shape, image) {
        this.HazardType = hazardType;
        this.HazardImagePath = hazardImagePath;
    }

    public override void IsHit() {
        this.Health--;

        if (Health <= 0) {
            base.DeleteEntity();
        }
    }

    public Hazard SpawnSpecialEffect() {
        return new Hazard(this.Shape.Position, HazardType, HazardImagePath);
    }
}