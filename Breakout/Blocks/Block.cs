namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;

public class Block : Entity, IGameEventProcessor {
    public char Char {
        get;
    }
    public int Health {
        get; protected set;
    }
    public bool PowerUp {
        get; private set;
    }
    protected string imagePath;
    public int Value {
        protected set; get;
    }

    public Block(StationaryShape shape, string imagePath, char character) : base(shape, new Image(imagePath)) {
        this.Health = 2;
        this.Char = character;
        this.PowerUp = false;
        this.imagePath = imagePath;
        this.Value = 1;
    }

    public Block(StationaryShape shape, string imagePath, char character, bool powerUp) : base(shape, new Image(imagePath)) {
        this.Health = 6;
        this.Char = character;
        this.PowerUp = powerUp;
        this.imagePath = imagePath;
        this.Value = 1;
    }

    public Block(StationaryShape shape, IBaseImage image, char character) : base(shape, image) {
        this.Health = 2;
        this.Char = character;
        this.PowerUp = false;
        this.imagePath = "";
        this.Value = 1;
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
