namespace Breakout;

using System;
using System.Net.Security;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;

/// <summary>
/// A class representing the player.
/// </summary>  
public class Player : Entity, IGameEventProcessor {
    private float moveLeft;
    private float moveRight;
    public int Health {
        get; private set;
    }
    private const int MAX_HEALTH = 3;
    private const float MOVEMENT_SPEED = 0.04f;
    private const float PLAYER_WIDTH = 0.2f;
    private float movementSpeed = MOVEMENT_SPEED;

    public Player(IBaseImage image) : base(
        new DynamicShape(new Vec2F(0.40f, 0.1f), new Vec2F(PLAYER_WIDTH, 0.04f)), image) {
        this.moveLeft = 0.0f;
        this.moveRight = 0.0f;
        this.Health = MAX_HEALTH;
    }

    /// <summary>
    /// Decrements the players health if player is alive.
    /// </summary>
    public void DecrementHealth() {
        if (this.Health > 0) {
            this.Health--;
        }
    }

    /// <summary>
    /// Increments the players health if the players health is less than maximum health.
    /// </summary>
    public void IncrementHealth() {
        if (this.Health < MAX_HEALTH) {
            this.Health++;
        }
    }

    /// <summary>
    /// Renders the player and its health.
    /// </summary>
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

    /// <summary>
    /// Moves the player. Bounds the player to be inside the game window.
    /// </summary>
    public void Move() {
        this.Shape.Move();
        this.Shape.Position.X = Math.Clamp(this.Shape.Position.X, 0.0f, 1.0f - this.Shape.Extent.X);
    }

    /// <summary>
    /// Sets the players movement in the left direction.
    /// </summary>
    private void SetMoveLeft(bool val) {
        if (val) {
            this.moveLeft = -movementSpeed;
        } else {
            this.moveLeft = 0.0f;
        }
        this.UpdateDirection();
    }

    /// <summary>
    /// Sets the players movement in the right direction.
    /// </summary>
    private void SetMoveRight(bool val) {
        if (val) {
            this.moveRight = movementSpeed;
        } else {
            this.moveRight = 0.0f;
        }
        this.UpdateDirection();
    }

    /// <summary>
    /// Updates the direction of the players DynamicShape.
    /// </summary>
    private void UpdateDirection() {
        this.Shape.AsDynamicShape().ChangeDirection(new Vec2F(this.moveLeft + this.moveRight, 0.0f));
    }

    /// <summary>
    /// Adjusts the movement speed of the player.
    /// </summary>
    /// <param name="speed">The speed to adjust the movement speed by.</param>
    private void AdjustMovementSpeed(float speed) {
        if (movementSpeed == MOVEMENT_SPEED) {
            movementSpeed = MOVEMENT_SPEED + speed;
        }
    }

    /// <summary>
    /// Processes the player events.
    /// </summary>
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
                    case "DOUBLE_PLAYER_SPEED":
                        AdjustMovementSpeed(0.02f);
                        break;
                    case "HALF_PLAYER_SPEED":
                        AdjustMovementSpeed(-0.02f);
                        break;
                    case "RESET_PLAYER_SPEED":
                        movementSpeed = MOVEMENT_SPEED;
                        break;
                    case "START_WIDE_PLAYER":
                        if (this.Shape.Extent.X == PLAYER_WIDTH) {
                            float newWidth = this.Shape.Extent.X * 2.0f;
                            this.Shape.Extent.X = newWidth;
                            this.Shape.Position.X = this.Shape.Position.X - (newWidth - this.Shape.Extent.X) / 2.0f;
                        }
                        break;
                    case "STOP_WIDE_PLAYER":
                        this.Shape.Extent.X = PLAYER_WIDTH;
                        this.Shape.Position.X = this.Shape.Position.X + PLAYER_WIDTH / 2.0f;
                        break;
                }
                break;
        }
    }
}