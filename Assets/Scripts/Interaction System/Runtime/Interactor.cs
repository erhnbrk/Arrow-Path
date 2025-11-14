using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace TeamCrackin.Interaction_System
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private List<string> interactorTags = new List<string>();
        [SerializeField] private bool interactOnce;
        
        private void Awake()
        {
            if (!string.IsNullOrEmpty(gameObject.tag) && !interactorTags.Contains(gameObject.tag))
            {
                interactorTags.Add(gameObject.tag);
            }
        }
        
        public bool HasAnyTag(List<string> tags)
        {
            if (tags == null || tags.Count == 0) return true; // If no specific tags required, accept any interactor

            return tags.Any(tag => interactorTags.Contains(tag));
        }

        public void HasInteracted()
        {
            if(interactOnce)
                Destroy(this); // Disable the interactor after interaction if interactOnce is true
        }
    }
}