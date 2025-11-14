namespace State_Machine.NPC.States
{
    public class IdleState : BaseState
    {
        public BaseState animation;
        public override void Enter()
        {
            Set(animation, true);
            
            if(core.animator != null)
                core.animator.Play("idle");
        }
    }
}