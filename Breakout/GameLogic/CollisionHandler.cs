namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Blocks;
using Breakout.Level;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Physics;

public class CollisionHandler {
    private readonly EffectHandler effectHandler = new();

    public void BlockCollisions(Ball ball, ILevel level) {
        level.MapEntities.Iterate(block => {
            CollisionData collision = CollisionDetection.Aabb(ball.Shape.AsDynamicShape(), block.Shape);
            if (collision.Collision) {
                Block curBlock = (Block) block;
                curBlock.IsHit();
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

    public void PlayerCollision(Ball ball, Player player) {
        DynamicShape ballShape = ball.Shape.AsDynamicShape();
        if (CollisionDetection.Aabb(ballShape, player.Shape).Collision) {
            float ballMiddle = ballShape.Position.X + ballShape.Extent.X / 2.0f;
            float playerMiddle = player.Shape.Position.X + player.Shape.Extent.X / 2.0f;

            float distFromMiddle = ballMiddle - playerMiddle;
            ball.CollideY(distFromMiddle);
        }
    }

    public void SpecialEffectCollision(EntityContainer<Entity> specialEffects, Player player, ILevel level, EntityContainer<Ball> balls) {
        specialEffects.Iterate(specialEffect => {
            DynamicShape specialEffectShape = specialEffect.Shape.AsDynamicShape();
            if (specialEffect is PowerUp powerUp) {
                powerUp.Move();
            } else if (specialEffect is Hazard hazard) {
                hazard.Move();
            }

            if (CollisionDetection.Aabb(specialEffectShape, player.Shape).Collision) {
                if (specialEffect is Hazard hazard1) {
                    effectHandler.HandleHazards(hazard1, player, level);
                }

                if (specialEffect is PowerUp powerUp1) {
                    effectHandler.HandlePowerUps(powerUp1, player, balls, level);
                }
                specialEffect.DeleteEntity();
            }
        });
    }
}