namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class HardenedBlock : Block {
    private readonly int maxHealth;

    public HardenedBlock(StationaryShape shape, string imagePath, char value) : base(shape, imagePath, value) {
        this.Health *= 2;
        this.maxHealth = this.Health;
    }

    public override void IsHit() {
        this.Health--;
        if (this.Health <= this.maxHealth / 2) {
            this.Image = new Image(imagePath.Replace(".png", "") + "-damaged.png");
        }
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }
}