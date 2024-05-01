namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class UnbreakableBlock : Block {

    public UnbreakableBlock(StationaryShape shape, string imagePath, char value) : base(shape, imagePath, value) { }
    public UnbreakableBlock(StationaryShape shape, IBaseImage image, char value) : base(shape, image, value) { }

    public override void IsHit() {
    }
}