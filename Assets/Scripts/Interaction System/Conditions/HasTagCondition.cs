using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class HasTagCondition : Condition
    {
        [SerializeField] private string requiredTag = "Player";
        
        protected override bool CheckCondition(GameObject interactor)
        {
            return interactor.CompareTag(requiredTag);
        }
    }
}