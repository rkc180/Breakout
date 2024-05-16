namespace Breakout;

using System;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

public class Player : Entity, IGameEventProcessor {
    private float moveLeft;
    private float moveRight;
    public int Health {
        get; private set;
    }
    private const int MAX_HEALTH = 3;
    private const float MOVEMENT_SPEED = 0.04f;

    public Player(IBaseImage image) : base(
        new DynamicShape(new Vec2F(0.40f, 0.1f), new Vec2F(0.2f, 0.04f)), image) {
        this.moveLeft = 0.0f;
        this.moveRight = 0.0f;
        this.Health = MAX_HEALTH;
    }

    public void DecrementHealth() {
        if (this.Health > 0) {
            this.Health--;
        }
    }

    public void IncrementHealth() {
        if (this.Health < MAX_HEALTH) {
            this.Health++;
        }
    }

    public void Render() {
        this.RenderEntity();
        Image filledHeart = new(Path.Combine("Assets", "Images", "heart_filled.png"));
        Image emptyHeart = new(Path.Combine("Assets", "Images", "heart_empty.png"));
        for (int i = 0; i < Health; i++) {
            new Entity(
                new StationaryShape(new Vec2F(0.93f - 0.06f * i + 0.01f, 0.01f), new Vec2F(0.05f, 0.05f)),
                filledHeart
            ).RenderEntity();
        }
        for (int i = Health; i < MAX_HEALTH; i++) {
            new Entity(
                new StationaryShape(new Vec2F(0.93f - 0.06f * i + 0.01f, 0.01f), new Vec2F(0.05f, 0.05f)),
                emptyHeart
            ).RenderEntity();
        }
    }

    public void Move() {
        this.Shape.Move();
        this.Shape.Position.X = Math.Clamp(this.Shape.Position.X, 0.0f, 1.0f - this.Shape.Extent.X);
    }

    private void SetMoveLeft(bool val) {
        if (val) {
            this.moveLeft = -MOVEMENT_SPEED;
        } else {
            this.moveLeft = 0.0f;
        }
        this.UpdateDirection();
    }

    private void SetMoveRight(bool val) {
        if (val) {
            this.moveRight = MOVEMENT_SPEED;
        } else {
            this.moveRight = 0.0f;
        }
        this.UpdateDirection();
    }

    private void UpdateDirection() {
        this.Shape.AsDynamicShape().ChangeDirection(new Vec2F(this.moveLeft + this.moveRight, 0.0f));
    }

    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.PlayerEvent:
                switch (gameEvent.Message) {
                    case "MOVE_LEFT":
                        this.SetMoveLeft(true);
                        break;
                    case "MOVE_RIGHT":
                        this.SetMoveRight(true);
                        break;
                    case "STOP_MOVE_LEFT":
                        this.SetMoveLeft(false);
                        break;
                    case "STOP_MOVE_RIGHT":
                        this.SetMoveRight(false);
                        break;
                }
                break;
        }
    }
}