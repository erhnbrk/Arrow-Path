using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class AlwaysTrueCondition : Condition
    {
        protected override bool CheckCondition(GameObject interactor)
        {
            return true;
        }
    }
}