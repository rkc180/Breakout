namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class HardenedBlock : Block {
    public HardenedBlock(StationaryShape shape, IBaseImage image, char value) : base(shape, image, value) { }

    public override void IsHit() {
        health--;
        if (health <= 0) {
            base.DeleteEntity();
        }
    }
}