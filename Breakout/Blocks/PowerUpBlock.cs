namespace Breakout.Blocks;

using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class PowerUpBlock : Block, ISpecialEffect<PowerUp> {
    public PowerUpType PowerUpType {
        get;
    }
    public string PowerUpImagePath {
        get;
    }

    public PowerUpBlock(StationaryShape shape, string imagePath, char value, PowerUpType powerUpType, string powerUpImagePath) : base(shape, imagePath, value) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = powerUpImagePath;
    }

    public PowerUpBlock(StationaryShape shape, IBaseImage image, char value, PowerUpType powerUpType, string powerUpImagePath) : base(shape, image, value) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = powerUpImagePath;
    }

    public override void IsHit() {
        this.Health--;

        if (Health <= 0) {
            base.DeleteEntity();
        }
    }

    public PowerUp SpawnSpecialEffect() {
        return new PowerUp(this.Shape.Position, PowerUpType, PowerUpImagePath);
    }
}