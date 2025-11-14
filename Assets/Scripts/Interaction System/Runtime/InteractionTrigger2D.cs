using System;
using UnityEngine;
using System.Collections.Generic;

namespace TeamCrackin.Interaction_System
{
    public class InteractionTrigger2D : MonoBehaviour
    {
        public Interaction2D interaction;
        private List<GameObject> interactors = new List<GameObject>();

        [Header("Collider Settings")]
        public bool useTrigger = true;
        public ColliderType2D colliderType2D = ColliderType2D.Circle;



        private void SetupCollider()
        {
            // Remove existing colliders
            RemoveExistingColliders();

            // Add appropriate collider based on type and dimension
            switch (colliderType2D)
            {
                case ColliderType2D.Circle:
                    gameObject.AddComponent<CircleCollider2D>().isTrigger = useTrigger;
                    break;
                case ColliderType2D.Box:
                    gameObject.AddComponent<BoxCollider2D>().isTrigger = useTrigger;
                    break;
                case ColliderType2D.Capsule:
                    gameObject.AddComponent<CapsuleCollider2D>().isTrigger = useTrigger;
                    break;
                case ColliderType2D.Polygon:
                    gameObject.AddComponent<PolygonCollider2D>().isTrigger = useTrigger;
                    break;
            }
            
        }

        private void RemoveExistingColliders()
        {
            Collider2D[] colliders2D = GetComponents<Collider2D>();
            foreach (Collider2D collider in colliders2D)
            {
                DestroyImmediate(collider);
            }

            Collider[] colliders3D = GetComponents<Collider>();
            foreach (Collider collider in colliders3D)
            {
                DestroyImmediate(collider);
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (interaction != null)
                interaction.HandleInteractionEnter(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (interaction != null)
                interaction.HandleInteractionExit(other);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (interaction != null)
                interaction.HandleInteractionEnter(collision.collider);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (interaction != null)
                interaction.HandleInteractionExit(collision.collider);
        }
        
        public bool HasInteractors()
        {
            return interactors.Count > 0;
        }

        private void Reset()
        {
            SetupCollider();
        }
    }
}