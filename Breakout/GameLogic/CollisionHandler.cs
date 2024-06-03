namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Blocks;
using Breakout.Level.Level;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Physics;

/// <summary> 
/// A class for handling collisions in the game Breakout.
/// </summary>
public class CollisionHandler : ICollisionHandler {
    private readonly IEffectHandler effectHandler = new EffectHandler();

    /// <summary>
    /// Handles all collisions in the game.
    /// </summary>
    /// <param name="level">The current game level.</param>
    /// <param name="player">The player entity.</param>
    /// <param name="balls">The container of balls.</param>
    /// <param name="specialEffects">The container of special effects.</param>
    public void HandleCollision(ILevel level, Player player, EntityContainer<Ball> balls, EntityContainer<Entity> specialEffects) {
        balls.Iterate(ball => {
            BlockCollisions(ball, level);
            PlayerCollision(ball, player);
        });
        SpecialEffectCollision(specialEffects, player, level, balls);
    }

    /// <summary>
    /// Handles collision between balls and block.
    /// </summary>
    /// <param name="ball">a ball.</param>
    /// <param name="level">The current game level.</param>
    public void BlockCollisions(Ball ball, ILevel level) {
        level.MapEntities.Iterate(block => {
            CollisionData collision = CollisionDetection.Aabb(ball.Shape.AsDynamicShape(), block.Shape);
            if (collision.Collision) {
                Block curBlock = (Block) block;
                curBlock.Hit();
                if (curBlock is PowerUpBlock block1 && curBlock.Health == 0) {
                    level.SpecialEffectEntities.AddEntity(block1.SpawnSpecialEffect());
                } else if (curBlock is HazardBlock block2 && curBlock.Health == 0) {
                    level.SpecialEffectEntities.AddEntity(block2.SpawnSpecialEffect());
                }

                switch (collision.CollisionDir) {
                    case CollisionDirection.CollisionDirDown:
                    case CollisionDirection.CollisionDirUp:
                        ball.CollideY();
                        break;
                    case CollisionDirection.CollisionDirLeft:
                    case CollisionDirection.CollisionDirRight:
                        ball.CollideX();
                        break;
                }
            }
        });
    }

    /// <summary>
    /// Handles collision between the ball and the player.
    /// </summary>
    /// <param name="ball">a ball.</param>
    /// <param name="player">The player.</param>
    public void PlayerCollision(Ball ball, Player player) {
        DynamicShape ballShape = ball.Shape.AsDynamicShape();
        if (CollisionDetection.Aabb(ballShape, player.Shape).Collision) {
            float ballMiddle = ballShape.Position.X + ballShape.Extent.X / 2.0f;
            float playerMiddle = player.Shape.Position.X + player.Shape.Extent.X / 2.0f;

            float distFromMiddle = ballMiddle - playerMiddle;
            ball.CollideY(distFromMiddle);
        }
    }

    /// <summary>
    /// Moves special effects (powerups and hazards) and then handles collisions between special effects (powerups and hazards) and player in the game.
    /// </summary>
    /// <param name="specialEffects">The container of special effects.</param>
    /// <param name="player">The player.</param>
    /// <param name="level">The current level.</param>
    /// <param name="balls">The ball container.</param>
    public void SpecialEffectCollision(EntityContainer<Entity> specialEffects, Player player, ILevel level, EntityContainer<Ball> balls) {
        specialEffects.Iterate(specialEffect => {
            DynamicShape specialEffectShape = specialEffect.Shape.AsDynamicShape();
            if (specialEffect is PowerUp powerUp) {
                powerUp.Move();
            } else if (specialEffect is Hazard hazard) {
                hazard.Move();
            }

            if (CollisionDetection.Aabb(specialEffectShape, player.Shape).Collision) {
                effectHandler.HandleSpecialEffects(specialEffect, player, balls, level);
                specialEffect.DeleteEntity();
            }
        });
    }
}