namespace Breakout.Blocks;

using DIKUArcade.Math;
using DIKUArcade.Entities;

public class BlockFactory : IBlockFactory {
    public Block CreateBlock(Vec2F pos, Vec2F extent, string imagePath, char value, Dictionary<string, string> metaData) {
        if (metaData.ContainsKey("Hardened") && metaData["Hardened"].Equals(value.ToString())) {
            return new HardenedBlock(new StationaryShape(pos, extent), imagePath, value);
        } else if (metaData.ContainsKey("Unbreakable") && metaData["Unbreakable"].Equals(value.ToString())) {
            return new UnbreakableBlock(new StationaryShape(pos, extent), imagePath, value);
        } else {
            return new Block(new StationaryShape(pos, extent), imagePath, value);
        }
    }
}