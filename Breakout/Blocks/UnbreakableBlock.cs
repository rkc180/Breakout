namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class UnbreakableBlock : Block {

    public UnbreakableBlock(StationaryShape shape, string imagePath) : base(shape, imagePath) { }
    public UnbreakableBlock(StationaryShape shape, IBaseImage image) : base(shape, image) { }

    public override void IsHit() {
    }
}