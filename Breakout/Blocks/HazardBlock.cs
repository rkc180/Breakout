namespace Breakout.Blocks;

using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A class that represents a special hazard block in the game Breakout.
/// </summary>
public class HazardBlock : Block, ISpecialBlock<Hazard> {
    /// <summary> 
    /// HazardType representing the hazard that should be spawned when the blocks is deleted.
    /// </summary>
    public HazardType HazardType {
        get;
    }

    /// <summary> The filepath to the image for the hazard. </summary>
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

    /// <summary> Spawns a hazard. </summary>
    /// <returns> The hazard that is spawned. </returns>
    public Hazard SpawnSpecialEffect() {
        return new Hazard(this.Shape.Position, HazardType, HazardImagePath);
    }
}