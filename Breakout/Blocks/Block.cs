namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Block : Entity {
    public int Health {
        get; protected set;
    }
    protected string imagePath;
    public int Value {
        protected set; get;
    }

    public Block(StationaryShape shape, string imagePath) : base(shape, new Image(imagePath)) {
        this.Health = 1;
        this.imagePath = imagePath;
        this.Value = 1;
    }

    public Block(StationaryShape shape, IBaseImage image) : base(shape, image) {
        this.Health = 1;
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
