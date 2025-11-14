using ArrowPath.Utils;
using State_Machine.Super_States;
using UnityEngine;

namespace State_Machine.States
{
    public class PlayerJumpState : PlayerState
    {
        private bool JumpInput => input.JumpInput;
        private bool IsGrounded => core.groundSensor.IsGrounded;
        
        [SerializeField] private float maxJumpTime = 0.5f; // Maximum time the player can hold the jump button
        
        public override void FixedDo()
        {
            if(JumpInput && time < maxJumpTime)
            {
                core.body.linearVelocity = new Vector2(core.body.linearVelocity.x, core.jumpForce);
            } 
            
            if (!JumpInput || time >= maxJumpTime || (IsGrounded && time > .1f))
            {
                core.body.linearVelocity = new Vector2(core.body.linearVelocityX, core.body.linearVelocityY / 2); // Stop upward movement when jump is released or max time reached
                isComplete = true;
            }
        }
    }
}