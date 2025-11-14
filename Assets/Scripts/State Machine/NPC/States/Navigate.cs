using UnityEngine;

namespace State_Machine.NPC.States
{
    public class Navigate : BaseState
    {
        public Vector2 destination;
        public float speed = 2f;
        public float threshold = 0.1f;
        public BaseState animation;

        public override void Enter()
        {
            Set(animation, true);
        }

        public override void Do()
        {
            if(Vector2.Distance(core.transform.position, destination) < threshold)
            {
                isComplete = true;
            }
            core.transform.localScale = new Vector3(Mathf.Sign(body.linearVelocityX), 1, 1);
        }
        
        public override void FixedDo()
        {
            if (isComplete) return;

            var direction = (destination - (Vector2)core.transform.position).normalized;
            body.linearVelocity = new Vector2(direction.x * speed, body.linearVelocityY);
        }
    }
}