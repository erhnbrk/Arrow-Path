using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class Interaction2D : InteractionBase
    {
        private BoxCollider2D boxCollider;
        private void OnValidate()
        {
            // SetupCollider();
        }
        
        private void Awake()
        {
            // Ensure collider is set up at runtime
            // SetupCollider();
        }
        /*
        private void SetupCollider()
        {
            // Remove existing colliders if type changed
            RemoveExistingColliders();
            
            // Add appropriate collider based on type
            switch (colliderType)
            {
                case ColliderType2D.Circle:
                    if (GetComponent<CircleCollider2D>() == null)
                    {
                        var circleCollider = gameObject.AddComponent<CircleCollider2D>();
                        circleCollider.radius = interactionRadius;
                        circleCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType2D.Box:
                    if (GetComponent<BoxCollider2D>() == null)
                    {
                        var boxCollider = gameObject.AddComponent<BoxCollider2D>();
                        boxCollider.size = Vector2.one * (interactionRadius * 2);
                        boxCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType2D.Capsule:
                    if (GetComponent<CapsuleCollider2D>() == null)
                    {
                        var capsuleCollider = gameObject.AddComponent<CapsuleCollider2D>();
                        capsuleCollider.size = new Vector2(interactionRadius * 2, interactionRadius * 2);
                        capsuleCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType2D.Polygon:
                    if (GetComponent<PolygonCollider2D>() == null)
                    {
                        var polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
                        polygonCollider.isTrigger = useTrigger;
                    }
                    break;
            }
        }
        
        private void RemoveExistingColliders()
        {
            // Only remove colliders that don't match the current type
            if (colliderType != ColliderType2D.Circle)
            {
                var circles = GetComponents<CircleCollider2D>();
                foreach (var circle in circles)
                {
                    if (Application.isPlaying)
                        Destroy(circle);
                    else
                        DestroyImmediate(circle);
                }
            }
            
            if (colliderType != ColliderType2D.Box)
            {
                var boxes = GetComponents<BoxCollider2D>();
                foreach (var box in boxes)
                {
                    if (Application.isPlaying)
                        Destroy(box);
                    else
                        DestroyImmediate(box);
                }
            }
            
            if (colliderType != ColliderType2D.Capsule)
            {
                var capsules = GetComponents<CapsuleCollider2D>();
                foreach (var capsule in capsules)
                {
                    if (Application.isPlaying)
                        Destroy(capsule);
                    else
                        DestroyImmediate(capsule);
                }
            }
            
            if (colliderType != ColliderType2D.Polygon)
            {
                var polygons = GetComponents<PolygonCollider2D>();
                foreach (var polygon in polygons)
                {
                    if (Application.isPlaying)
                        Destroy(polygon);
                    else
                        DestroyImmediate(polygon);
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (useTrigger)
                HandleInteractionEnter(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (useTrigger)
                HandleInteractionExit(other);
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!useTrigger)
                HandleInteractionEnter(collision.collider);
        }
        
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!useTrigger)
                HandleInteractionExit(collision.collider);
        }
        */
        public void HandleInteractionEnter(Collider2D other)
        {
            var interactor = other.GetComponent<Interactor>();
            if (interactor == null) return;
            
            // Handle auto interactions
            if (interactionType is InteractionType.Auto or InteractionType.Both)
            {
                TryAutoInteract(other.gameObject);
            }

            if (interactionType is not (InteractionType.Input or InteractionType.Both)) return;
            if (!other.CompareTag("Player")) return;
            InteractionManager.Instance.SetSelectedInteraction(this);
            ShowPrompt();
        }
        
        public void HandleInteractionExit(Collider2D other)
        {
            var interactor = other.GetComponent<Interactor>();
            if (interactor == null) return;
            if (!interactors.Contains(other.gameObject)) return;

            if (interactionType is InteractionType.Input or InteractionType.Both)
            {
                if (other.CompareTag("Player"))
                {
                    InteractionManager.Instance.RemoveSelectedInteraction(this);
                    HidePrompt();
                }
            }

            TryReverseInteract(other.gameObject);
            interactors.Remove(other.gameObject);
        }
    }

}