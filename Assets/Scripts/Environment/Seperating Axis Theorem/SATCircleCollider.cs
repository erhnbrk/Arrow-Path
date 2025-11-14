using System;
using UnityEngine;

namespace Environment.Seperating_Axis_Theorem
{
    public class SATCircleCollider : SATCollider
    {
        public float radius;
        public override void SetSize(float radius)
        {
            throw new System.NotImplementedException();
        }
        

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}