namespace Breakout.Blocks;

using Breakout.PowerUps;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Block : Entity {
    public char Char {
        get;
    }
    public int Health {
        get; protected set;
    }
    protected string imagePath;
    public int Value {
        protected set; get;
    }

    public Block(StationaryShape shape, string imagePath, char character) : base(shape, new Image(imagePath)) {
        this.Health = 1;
        this.Char = character;
        this.imagePath = imagePath;
        this.Value = 1;
    }

    public Block(StationaryShape shape, IBaseImage image, char character) : base(shape, image) {
        this.Health = 1;
        this.Char = character;
        this.imagePath = "";
        this.Value = 1;
    }

    public virtual void IsHit() {
        Health--;
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }
}
