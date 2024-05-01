namespace Breakout.Blocks;

using DIKUArcade.Entities;

public class UnbreakableBlock : Block {

    public UnbreakableBlock(StationaryShape shape, string imagePath, char value) : base(shape, imagePath, value) { }

    public override void IsHit() {
    }
}