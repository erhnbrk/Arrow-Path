using System.Collections.Generic;
using UnityEngine;
using System;

namespace TeamCrackin.Interaction_System
{
    public class ConditionalReaction : MonoBehaviour
    {
        public string Name;
        public string description;
        public List<Condition> conditionChecks = new List<Condition>();
        public List<Reaction> reactionExecutes = new List<Reaction>();

        public event Action OnAllReactionsCompleted;

        private int completedReactions = 0;

        private void Awake()
        {
            foreach (var reaction in reactionExecutes)
            {
                reaction.OnReactionCompleted += OnReactionCompleted;
            }
        }

        private void OnDestroy()
        {
            foreach (var reaction in reactionExecutes)
            {
                reaction.OnReactionCompleted -= OnReactionCompleted;
            }
        }

        public bool AreConditionsMet(GameObject interactor)
        {
            if (conditionChecks.Count == 0) return true;

            foreach (var condition in conditionChecks)
            {
                if (!condition.Check(interactor))
                {
                    return false;
                }
            }
            return true;
        }

        public void ExecuteReactions(GameObject interactor)
        {
            completedReactions = 0;
            foreach (var reaction in reactionExecutes)
            {
                reaction.Execute(interactor);
            }
        }
        
        public void ExecuteReverseReactions(GameObject interactor)
        {
            foreach (var reaction in reactionExecutes)
            {
                if (reaction.reversible)
                {
                    reaction.ExecuteReverse(interactor);
                }
            }
        }

        private void OnReactionCompleted(Reaction completedReaction)
        {
            completedReactions++;
            if (completedReactions == reactionExecutes.Count)
            {
                OnAllReactionsCompleted?.Invoke();
            }
        }

        public void Reset()
        {
            completedReactions = 0;
            foreach (var reaction in reactionExecutes)
            {
                reaction.Reset();
            }
        }
    }
}