using System.Collections.Generic;
using System;
using TMPro;
using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    [Serializable]
    public abstract class InteractionBase : MonoBehaviour
    {
        public InteractionTrigger2D interactionTrigger;

        public List<ConditionalReaction> conditionalReactions = new List<ConditionalReaction>();
        public string interactionPrompt = "E";
        public bool oneTimeInteraction;
        public bool reverseInteraction;
        public float interactionRadius = 2f;
        public CanvasGroup interactionPromptCanvasGroup;
        public TextMeshProUGUI interactionPromptText;
        
        [Header("Interaction Settings")]
        public InteractionType interactionType = InteractionType.Input;
        public List<string> autoInteractionTags = new List<string>();
        
        [Header("Collider Settings")]
        public bool useTrigger = true;
        public ColliderType2D colliderType = ColliderType2D.Circle;
        
        private bool hasInteracted;
        private ConditionalReaction currentReaction;
        protected List<GameObject> interactors = new();
        
        public event Action<InteractionBase> OnInteractionCompleted;

        public virtual void TryInteract(GameObject interactor = null)
        {
            if(interactor == null)
            {
                Debug.LogWarning("Interactor is null. Cannot perform interaction.");
                return;
            }
            if (oneTimeInteraction && hasInteracted)
            {
                Debug.Log("Already interacted");
                return;
            }
            
            foreach (var conditionalReaction in conditionalReactions)
            {
                if (conditionalReaction == null || !conditionalReaction.AreConditionsMet(interactor))
                {
                    continue;
                }
                currentReaction = conditionalReaction;
                currentReaction.OnAllReactionsCompleted += OnConditionalReactionCompleted;
                currentReaction.ExecuteReactions(interactor);
                break;
            }

            if (interactionType is InteractionType.Input or InteractionType.Both)
            {
                if (interactor.CompareTag("Player"))
                    HidePrompt();
            }

            interactor.GetComponent<Interactor>().HasInteracted();
            Debug.Log("Interacting with " + gameObject.name);
        }
        
        public virtual void TryReverseInteract(GameObject interactor = null)
        {
            if (interactor == null)
            {
                Debug.LogWarning("Interactor is null. Cannot perform reverse interaction.");
                return;
            }

            if (!reverseInteraction)
            {
                Debug.Log("Reverse interaction is not enabled for this interaction.");
                return;
            }

            foreach (var conditionalReaction in conditionalReactions)
            {
                if (conditionalReaction == null || !conditionalReaction.AreConditionsMet(interactor))
                {
                    continue;
                }
                conditionalReaction.ExecuteReverseReactions(interactor);
                break;
            }
        }

        public virtual void TryAutoInteract(GameObject interactor)
        {
            if (interactionType == InteractionType.Input)
            {
                Debug.Log("Auto interaction not allowed for Input type interactions");
                return;
            }
            if (oneTimeInteraction && hasInteracted)
            {
                Debug.Log("Already interacted, skipping auto interaction");
                return;
            }
            
            var interactorComponent = interactor.GetComponent<Interactor>();
            if (interactorComponent == null)
            {
                Debug.Log("Returning because interactor does not have Interactor component");
                return;
            }
            
            if (!interactorComponent.HasAnyTag(autoInteractionTags))
            {
                Debug.Log($"Interactor does not have any of the required tags: {string.Join(", ", autoInteractionTags)}");
                return;
            }

            Debug.Log("Interacting");
            TryInteract(interactor);
            interactors ??= new List<GameObject>();
            if (!interactors.Contains(interactor))
            {
                interactors.Add(interactor);
            }
        }

        protected virtual void OnConditionalReactionCompleted()
        {
            if (oneTimeInteraction)
            {
                hasInteracted = true;
            }
            if(currentReaction == null)
            {
                OnInteractionCompleted?.Invoke(this);
                return;
            }
            currentReaction.OnAllReactionsCompleted -= OnConditionalReactionCompleted;
            currentReaction = null;
            OnInteractionCompleted?.Invoke(this);
        }

        public virtual void ResetInteraction()
        {
            hasInteracted = false;
            if (currentReaction != null)
            {
                currentReaction.OnAllReactionsCompleted -= OnConditionalReactionCompleted;
                currentReaction = null;
            }
        }

        protected virtual void ShowPrompt()
        {
            if (interactionPromptCanvasGroup != null && interactionPromptText != null)
            {
                interactionPromptCanvasGroup.alpha = 1f;
                interactionPromptText.text = interactionPrompt;
            }
            else
            {
                Debug.LogWarning("Interaction prompt UI is not set up correctly.");
            }
        }

        protected virtual void HidePrompt()
        {
            if (interactionPromptCanvasGroup != null && interactionPromptText != null)
            {
                interactionPromptCanvasGroup.alpha = 0f;
                interactionPromptText.text = string.Empty;
            }
            else
            {
                Debug.LogWarning("Interaction prompt UI is not set up correctly.");
            }
        }
        
    }
}