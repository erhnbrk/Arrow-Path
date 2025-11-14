using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class HasComponentCondition : Condition
    {
        [SerializeField] private string componentName = "PlayerController";
        
        protected override bool CheckCondition(GameObject interactor)
        {
            return interactor.GetComponent(componentName) != null;
        }
    }
}