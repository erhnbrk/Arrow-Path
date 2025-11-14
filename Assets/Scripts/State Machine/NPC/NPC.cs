using System;
using State_Machine.NPC.States;

namespace State_Machine.NPC
{
    public class NPC : Core
    {
        public Patrol patrol;

        private void Awake()
        {
            SetupInstances();
            Set(patrol);
        }

        private void Update()
        {
            if (state.isComplete)
            {
                
            }

            state?.DoBranch();
        }

        private void FixedUpdate()
        {
            state?.FixedDoBranch();
        }
    }
}