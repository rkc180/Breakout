namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A class that represents a non-special "normal" block in the game Breakout.
/// </summary>
public class Block : Entity {

    /// <summary> Integer representing the blocks health. </summary>
    public int Health {
        get; protected set;
    }

    /// <summary> string representing the filapath to its image. </summary>
    protected string imagePath;

    /// <summary> 
    /// Integer representing the blocks value. It is not used since we 
    /// did not implement a score for the player.
    /// </summary>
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

    /// <summary>
    /// Decreases the health of the PowerUpBlock and deletes it if the health reaches zero.
    /// </summary>
    public virtual void Hit() {
        Health--;
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }
}
