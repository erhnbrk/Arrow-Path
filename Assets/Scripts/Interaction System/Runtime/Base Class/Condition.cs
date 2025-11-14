using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public abstract class Condition : MonoBehaviour
    {
        [SerializeField]
        private bool invertResult = false;

        protected abstract bool CheckCondition(GameObject interactor);

        public bool Check(GameObject interactor)
        {
            var result = CheckCondition(interactor);
            return invertResult ? !result : result;
        }
    }
}