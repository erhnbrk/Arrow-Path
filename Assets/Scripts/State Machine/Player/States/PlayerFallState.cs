using UnityEngine;

namespace State_Machine.States
{
    public class PlayerFallState : PlayerState
    {
        public float maxFallSpeed = 15;
        public float fallMultiplier = 1.5f;

        public override void Enter()
        {
            base.Enter();
            core.body.gravityScale = fallMultiplier; // Increase gravity scale to make falling faster
        }

        public override void Exit()
        {
            base.Exit();
            
            core.body.gravityScale = 1f; // Reset gravity scale when exiting fall state
        }

        public override void FixedDo()
        {
            base.FixedDo();
            if (core.body.linearVelocity.y < -maxFallSpeed)
            {
                core.body.linearVelocity = new Vector2(core.body.linearVelocityX, -maxFallSpeed);
            }
        }
    }
}