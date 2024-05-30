namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

/// <summary>
/// A class that represents a special hardened block in the game Breakout.
/// </summary>
public class HardenedBlock : Block {
    /// <summary> Integer representing the blocks maximum health. </summary>
    private readonly int maxHealth;

    /// <summary> 
    /// The blocks damaged image when its health is below half of its maximum health.
    /// </summary>
    private readonly IBaseImage damagedImage;

    public HardenedBlock(StationaryShape shape, string imagePath) : base(shape, imagePath) {
        this.Health *= 2;
        base.Value *= 2;
        this.maxHealth = this.Health;
        this.damagedImage = new Image(imagePath.Replace(".png", "") + "-damaged.png");
    }

    public HardenedBlock(StationaryShape shape, IBaseImage image) : base(shape, image) {
        this.Health *= 2;
        this.maxHealth = this.Health;
        this.damagedImage = new NoImage();
    }

    /// <summary>
    /// Decreases the health of the block by one and updates the image if the health is below half of the maximum health.
    /// Deletes the entity if the health reaches zero.
    /// </summary>
    public override void Hit() {
        this.Health--;
        if (this.Health <= this.maxHealth / 2) {
            this.Image = damagedImage;
        }
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }
}
