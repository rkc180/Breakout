namespace Breakout.Blocks;

using Breakout.PowerUps;
using DIKUArcade.Entities;
using DIKUArcade.Math;

public class BlockFactory : IBlockFactory {
    private readonly IPowerUpFactory powerUpFactory = new PowerUpFactory();
    public Block CreateBlock(Vec2F pos, Vec2F extent, string imagePath, char value, Dictionary<string, string> metaData) {
        if (metaData.ContainsKey("Hardened") && metaData["Hardened"].Equals(value.ToString())) {
            return new HardenedBlock(new StationaryShape(pos, extent), imagePath, value);
        } else if (metaData.ContainsKey("Unbreakable") && metaData["Unbreakable"].Equals(value.ToString())) {
            return new UnbreakableBlock(new StationaryShape(pos, extent), imagePath, value);
        } else if (metaData.ContainsKey("PowerUp") && metaData["PowerUp"].Equals(value.ToString())) {
            PowerUpType powerUp = powerUpFactory.CreatePowerUp(metaData.ContainsKey("Time"));
            return new PowerUpBlock(new StationaryShape(pos, extent), imagePath, value, powerUp, powerUpFactory.CreatePowerUpImage(powerUp));
        } else {
            return new Block(new StationaryShape(pos, extent), imagePath, value);
        }
    }
}