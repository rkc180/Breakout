namespace Breakout.Blocks;

using DIKUArcade.Math;

/// <summary>
/// A interface for a block factory.
/// </summary>
public interface IBlockFactory {
    /// <summary> Creates a desired block. </summary>
    /// <param name="pos">The position to spawn the block at.</param>
    /// <param name="extent">The extent of the block.</param>
    /// <param name="imagePath">The filepath to the image of the block.</param>
    /// <param name="value">The value of the block.</param>
    /// <param name="metaData">The metadata from the map.</param>
    /// <returns> The block that is created. </returns>
    Block CreateBlock(Vec2F pos, Vec2F extent, string imagePath, char value, Dictionary<string, string> metaData);
}

