using ArrowPath.Utils;
using State_Machine.States;
using UnityEngine;

namespace State_Machine.Super_States
{
    public class PlayerInAirState : PlayerState
    {
        [Header("States")]
        public PlayerJumpState jumpState;
        public PlayerFallState fallState;
        
        private bool JumpInput => input.JumpInput;
        private Vector2 MoveInput => input.MoveInput;

        private bool canJump = true;
        
        
        public override void Do()
        {
            base.Do();
            
            var animationTime = Helpers.Map(body.linearVelocityY, core.jumpForce, core.jumpForce, 0f, 1f);
            
            core.animator.Play("jump", 0, animationTime);
        }

        public override void FixedDo()
        {
            // Movement in-air
            core.body.linearVelocity = new Vector2(MoveInput.x * core.moveSpeed, core.body.linearVelocity.y);
            
            HandleJump();

            if (core.groundSensor.IsGrounded && time > 0.5f)
            {
                isComplete = true;
                canJump = true;
            }
        }

        private void HandleJump()
        {
            if (JumpInput && canJump && core.groundSensor.IsGrounded)
            {
                Set(jumpState);
                canJump = false;
            }

            if (state == jumpState && state.isComplete)
            {
                Debug.Log("Jump state completed, transitioning to fall state");
                Set(fallState);
            }
            
        }
    }
}