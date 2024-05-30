namespace Breakout.Blocks;

using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Math;

/// <summary> 
/// A block factory for creating blocks in the game Breakout.
/// </summary>
public class BlockFactory : IBlockFactory {
    private readonly ISpecialEffectFactory<PowerUpType> powerUpFactory = new PowerUpFactory();
    private readonly ISpecialEffectFactory<HazardType> hazardFactory = new HazardFactory();

    /// <summary> Creates a desired block. </summary>
    /// <param name="pos">The position to spawn the block at.</param>
    /// <param name="extent">The extent of the block.</param>
    /// <param name="imagePath">The filepath to the image of the block.</param>
    /// <param name="value">The value of the block.</param>
    /// <param name="metaData">The metadata from the map.</param>
    /// <returns> The block that is created. </returns>
    public Block CreateBlock(Vec2F pos, Vec2F extent, string imagePath, char value, Dictionary<string, string> metaData) {
        if (metaData.ContainsKey("Hardened") && metaData["Hardened"].Equals(value.ToString())) {
            return new HardenedBlock(new StationaryShape(pos, extent), imagePath);
        } else if (metaData.ContainsKey("Unbreakable") && metaData["Unbreakable"].Equals(value.ToString())) {
            return new UnbreakableBlock(new StationaryShape(pos, extent), imagePath);
        } else if (metaData.ContainsKey("PowerUp") && metaData["PowerUp"].Equals(value.ToString())) {
            PowerUpType powerUp = powerUpFactory.CreateSpecialEffect(metaData.ContainsKey("Time"));
            return new PowerUpBlock(new StationaryShape(pos, extent), imagePath, powerUp, powerUpFactory.CreateSpecialEffectImage(powerUp));
        } else {
            Random rand = new();
            if (rand.Next(0, 9) == 0) {
                HazardType hazard = hazardFactory.CreateSpecialEffect(metaData.ContainsKey("Time"));
                return new HazardBlock(new StationaryShape(pos, extent), imagePath, hazard, hazardFactory.CreateSpecialEffectImage(hazard));
            }
            return new Block(new StationaryShape(pos, extent), imagePath);
        }
    }
}