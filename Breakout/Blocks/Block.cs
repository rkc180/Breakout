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

    public Block(StationaryShape shape, IBaseImage image, char value) : base(shape, image) {
        this.Health = 6;
        this.Value = value;
        this.PowerUp = false;
    }

    public Block(StationaryShape shape, IBaseImage image, char value, bool powerUp) : base(shape, image) {
        this.Health = 6;
        this.Value = value;
        this.PowerUp = PowerUp;
    }

    public virtual void IsHit() {
        Health -= 2;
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