namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class HardenedBlock : Block {
    private readonly int maxHealth;
    private readonly IBaseImage damagedImage;

    public HardenedBlock(StationaryShape shape, string imagePath, char value) : base(shape, imagePath, value) {
        this.Health *= 2;
        base.Value *= 2;
        this.maxHealth = this.Health;
        this.damagedImage = new Image(imagePath.Replace(".png", "") + "-damaged.png");
    }

    public HardenedBlock(StationaryShape shape, IBaseImage image, char value) : base(shape, image, value) {
        this.Health *= 2;
        this.maxHealth = this.Health;
        this.damagedImage = new NoImage();
    }

    public override void IsHit() {
        this.Health--;
        if (this.Health <= this.maxHealth / 2) {
            this.Image = damagedImage;
        }
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }
}
