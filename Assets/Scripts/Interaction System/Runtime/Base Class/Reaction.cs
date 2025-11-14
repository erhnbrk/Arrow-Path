using System;
using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public abstract class Reaction : MonoBehaviour
    {
        public bool reversible = false;

        public event Action<Reaction> OnReactionCompleted;

        public abstract void Execute(GameObject interactor);
        public abstract void ExecuteReverse(GameObject interactor);

        public void CompleteReaction()
        {
            OnReactionCompleted?.Invoke(this);
        }

        public virtual void Reset() { }
    }
}