using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace TeamCrackin.Interaction_System
{
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }

        public InteractionBase selectedInteraction;
        [SerializeField] private List<InteractionBase> activeInteractions = new List<InteractionBase>();

        public event Action<InteractionBase> OnInteractionSelected;
        public event Action<InteractionBase> OnInteractionDeselected;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InputHandler.Instance.InteractInput += HandleInteractInput;
        }

        private void OnDisable()
        {
            InputHandler.Instance.InteractInput -= HandleInteractInput;
        }

        public void HandleInteractInput()
        {
            if (selectedInteraction != null)
            {
                TryInteract(selectedInteraction);
            }
        }

        public void SetSelectedInteraction(InteractionBase interaction)
        {
            if (selectedInteraction == interaction) return;
            
            var previousInteraction = selectedInteraction;
            selectedInteraction = interaction;
            

            if (previousInteraction != null)
            {
                OnInteractionDeselected?.Invoke(previousInteraction);
            }

            if (interaction == null) return;
            OnInteractionSelected?.Invoke(interaction);
        }

        public void RemoveSelectedInteraction(InteractionBase interaction)
        {
            if (selectedInteraction != interaction) return;
            
            SetSelectedInteraction(null);
        }

        private void TryInteract(InteractionBase interaction)
        {
            if (!activeInteractions.Contains(interaction))
            {
                activeInteractions.Add(interaction);
                interaction.OnInteractionCompleted += HandleInteractionCompleted;
            }
            
            interaction.TryInteract(InputHandler.Instance.gameObject);
        }

        private void HandleInteractionCompleted(InteractionBase completedInteraction)
        {
            completedInteraction.OnInteractionCompleted -= HandleInteractionCompleted;
            activeInteractions.Remove(completedInteraction);
        }

        public bool IsInteractionActive(InteractionBase interaction)
        {
            return activeInteractions.Contains(interaction);
        }

        public void ResetInteractions()
        {
            foreach (var interaction in activeInteractions)
            {
                interaction.OnInteractionCompleted -= HandleInteractionCompleted;
                interaction.ResetInteraction();
            }
            activeInteractions.Clear();
            SetSelectedInteraction(null);
        }
    }
}