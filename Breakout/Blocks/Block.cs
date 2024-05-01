namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;

public class Block : Entity, IGameEventProcessor {
    public char Value {
        get;
    }
    public int Health {
        get; protected set;
    }
    public bool PowerUp {
        get; private set;
    }
    protected string imagePath;

    public Block(StationaryShape shape, string imagePath, char value) : base(shape, new Image(imagePath)) {
        this.Health = 2;
        this.Value = value;
        this.PowerUp = false;
        this.imagePath = imagePath;
    }

    public Block(StationaryShape shape, string imagePath, char value, bool powerUp) : base(shape, new Image(imagePath)) {
        this.Health = 6;
        this.Value = value;
        this.PowerUp = powerUp;
        this.imagePath = imagePath;
    }

    public Block(StationaryShape shape, IBaseImage image, char value) : base(shape, image) {
        this.Health = 2;
        this.Value = value;
        this.PowerUp = false;
        this.imagePath = "";
    }

    public virtual void IsHit() {
        Health--;
        if (Health <= 0) {
            base.DeleteEntity();
        }
    }

    public void AddPowerUp() {
        this.PowerUp = true;
    }

    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.InputEvent:
                switch (gameEvent.Message) {
                    case "TAKE_DAMAGE":
                        this.IsHit();
                        break;
                }
                break;
        }
    }
}