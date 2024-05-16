namespace Breakout.Blocks;

using Breakout.PowerUps;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class PowerUpBlock : Block {
    public PowerUpType PowerUpType {
        get;
    }
    public string PowerUpImagePath {
        get;
    }

    public PowerUpBlock(StationaryShape shape, string imagePath, char value, PowerUpType powerUpType, string PowerUpImagePath) : base(shape, imagePath, value) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = PowerUpImagePath;
    }

    public PowerUpBlock(StationaryShape shape, IBaseImage image, char value, PowerUpType powerUpType, string PowerUpImagePath) : base(shape, image, value) {
        this.PowerUpType = powerUpType;
        this.PowerUpImagePath = PowerUpImagePath;
    }

    public override void IsHit() {
        this.Health--;

        if (Health <= 0) {
            base.DeleteEntity();
        }
    }

    public PowerUp SpawnPowerUp() {
        return new PowerUp(this.Shape.Position, PowerUpType, PowerUpImagePath);
    }
}