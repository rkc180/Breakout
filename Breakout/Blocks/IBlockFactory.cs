namespace Breakout.Blocks;

using DIKUArcade.Math;

public interface IBlockFactory
{
    Block CreateBlock(Vec2F pos, Vec2F extent, string imagePath, char value, Dictionary<string, string> metaData);
}

