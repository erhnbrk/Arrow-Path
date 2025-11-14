using UnityEngine;

namespace State_Machine.States
{
    public class PlayerRunState : PlayerState
    { 
        private Vector2 MoveInput => input.MoveInput;
        public override void Enter()
        {
            base.Enter();
            core.animator?.Play("walk");
        }

        public override void FixedDo()
        {
            core.body.linearVelocity = new Vector2(MoveInput.x * core.moveSpeed, core.body.linearVelocity.y);
            
            core.FaceDirection(MoveInput);
        }

        public override void Exit()
        {
            base.Exit();
            core.body.linearVelocityX *= .5f;

        }
    }
}