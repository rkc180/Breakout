namespace Breakout.Blocks;

using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A class that represents a special power up block in the game Breakout.
/// </summary>
public class PowerUpBlock : Block, ISpecialBlock<PowerUp> {
    /// <summary> 
    /// PowerUpType representing the powerup that should be spawned when the blocks is deleted.
    /// </summary>
    public PowerUpType PowerUpType {
        get;
    }

    /// <summary> The filepath to the image for the powerup. </summary>
    public string PowerUpImagePath {
        get;
    }

    public PowerUpBlock(StationaryShape shape, string imagePath, PowerUpType powerUpType, string powerUpImagePath) : base(shape, imagePath) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = powerUpImagePath;
    }

    public PowerUpBlock(StationaryShape shape, IBaseImage image, PowerUpType powerUpType, string powerUpImagePath) : base(shape, image) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = powerUpImagePath;
    }

    /// <summary> Spawns a powerup. </summary>
    /// <returns> The powerup that is spawned. </returns>
    public PowerUp SpawnSpecialEffect() {
        return new PowerUp(this.Shape.Position, PowerUpType, PowerUpImagePath);
    }
}