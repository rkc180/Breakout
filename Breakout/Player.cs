namespace Breakout;

using System;
using System.Collections.Generic;
using System.IO;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.Physics;
using DIKUArcade.Timers;

public class Player : Entity, IGameEventProcessor {
    private float moveLeft;
    private float moveRight;
    private const float MOVEMENT_SPEED = 0.01f;

    public Player() : base(
        new DynamicShape(new Vec2F(0.40f, 0.1f), new Vec2F(0.2f, 0.04f)), 
        new Image(Path.Combine("Assets", "Images", "player.png"))) {
        this.moveLeft = 0.0f;
        this.moveRight = 0.0f;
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