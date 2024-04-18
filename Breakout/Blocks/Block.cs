namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Block : Entity {
    public char Value { get; }
    protected int health;
    public bool PowerUp { get; private set; }
    
    public Block(StationaryShape shape, IBaseImage image, char value) : base(shape, image) {
        this.health = 6;
        this.Value = value;
        this.PowerUp = false;
    }

    public Block(StationaryShape shape, IBaseImage image, char value, bool PowerUp) : base(shape, image) {
        this.health = 6;
        this.Value = value;
        this.PowerUp = PowerUp;
    }
    
    public virtual void isHit() {
        health -= 2;
        if (health <= 0) {
            base.DeleteEntity();
        }
    }

    public void AddPowerUp() {
        this.PowerUp = true;
    }
}