namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

/// <summary>
/// A class that represents a special unbreakable block in the game Breakout.
/// </summary>
public class UnbreakableBlock : Block {

    public UnbreakableBlock(StationaryShape shape, string imagePath) : base(shape, imagePath) { }
    public UnbreakableBlock(StationaryShape shape, IBaseImage image) : base(shape, image) { }

    /// <summary> 
    /// A method that is called when the block is hit by a ball. It does nothing
    /// since it should not take damage when hit.
    /// </summary>
    public override void Hit() {
    }
}