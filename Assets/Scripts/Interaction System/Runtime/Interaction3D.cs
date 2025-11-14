using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class Interaction3D : InteractionBase
    {
        [Header("3D Collider Settings")]
        public ColliderType3D colliderType3D = ColliderType3D.Sphere;
        
        private void OnValidate()
        {
#if UNITY_EDITOR
            // Delay the setup to avoid Unity Editor restrictions
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    SetupCollider();
                }
            }; 
#endif
            
        }
        
        private void Awake()
        {
            // Ensure collider is set up at runtime
            SetupCollider();
        }
        
        private void SetupCollider()
        {
            // Remove existing colliders if type changed
            RemoveExistingColliders();
            
            // Add appropriate collider based on type
            switch (colliderType3D)
            {
                case ColliderType3D.Sphere:
                    if (GetComponent<SphereCollider>() == null)
                    {
                        var sphereCollider = gameObject.AddComponent<SphereCollider>();
                        sphereCollider.radius = interactionRadius;
                        sphereCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType3D.Box:
                    if (GetComponent<BoxCollider>() == null)
                    {
                        var boxCollider = gameObject.AddComponent<BoxCollider>();
                        boxCollider.size = Vector3.one * (interactionRadius * 2);
                        boxCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType3D.Capsule:
                    if (GetComponent<CapsuleCollider>() == null)
                    {
                        var capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
                        capsuleCollider.radius = interactionRadius;
                        capsuleCollider.height = interactionRadius * 2;
                        capsuleCollider.isTrigger = useTrigger;
                    }
                    break;
                    
                case ColliderType3D.Mesh:
                    if (GetComponent<MeshCollider>() == null)
                    {
                        var meshCollider = gameObject.AddComponent<MeshCollider>();
                        meshCollider.convex = true; // Required for triggers
                        meshCollider.isTrigger = useTrigger;
                    }
                    break;
            }
        }
        
        private void RemoveExistingColliders()
        {
            // Only remove colliders that don't match the current type
            if (colliderType3D != ColliderType3D.Sphere)
            {
                var spheres = GetComponents<SphereCollider>();
                foreach (var sphere in spheres)
                {
                    if (Application.isPlaying)
                        Destroy(sphere);
                    else
                        DestroyImmediate(sphere);
                }
            }
            
            if (colliderType3D != ColliderType3D.Box)
            {
                var boxes = GetComponents<BoxCollider>();
                foreach (var box in boxes)
                {
                    if (Application.isPlaying)
                        Destroy(box);
                    else
                        DestroyImmediate(box);
                }
            }
            
            if (colliderType3D != ColliderType3D.Capsule)
            {
                var capsules = GetComponents<CapsuleCollider>();
                foreach (var capsule in capsules)
                {
                    if (Application.isPlaying)
                        Destroy(capsule);
                    else
                        DestroyImmediate(capsule);
                }
            }
            
            if (colliderType3D != ColliderType3D.Mesh)
            {
                var meshes = GetComponents<MeshCollider>();
                foreach (var mesh in meshes)
                {
                    if (Application.isPlaying)
                        Destroy(mesh);
                    else
                        DestroyImmediate(mesh);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (useTrigger)
                HandleInteractionEnter(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (useTrigger)
                HandleInteractionExit(other);
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (!useTrigger)
                HandleInteractionEnter(collision.collider);
        }
        
        private void OnCollisionExit(Collision collision)
        {
            if (!useTrigger)
                HandleInteractionExit(collision.collider);
        }
        
        private void HandleInteractionEnter(Collider other)
        {
            var interactor = other.GetComponent<Interactor>();
            if (interactor == null) return;
            
            // Handle auto interactions
            if (interactionType == InteractionType.Auto || interactionType == InteractionType.Both)
            {
                TryAutoInteract(other.gameObject);
            }
            
            // Handle input-based interactions
            if (interactionType == InteractionType.Input || interactionType == InteractionType.Both)
            {
                if (other.CompareTag("Player"))
                {
                    InteractionManager.Instance.SetSelectedInteraction(this);
                    ShowPrompt();
                }
            }
        }
        
        private void HandleInteractionExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            
            InteractionManager.Instance.RemoveSelectedInteraction(this);
            HidePrompt();
        }

    }

}
