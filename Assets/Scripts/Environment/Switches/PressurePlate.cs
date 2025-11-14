using System.Collections;
using Environment.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace Environment.Switches
{
    public class PressurePlate : MonoBehaviour, IToggleable
    {
        [SerializeField] private Vector2Int onOffDirection = Vector2Int.zero;

        private Vector2 _onPosition;
        private Vector2 _offPosition;
        
        public UnityEvent onToggleOn;
        public UnityEvent onToggleOff;
        public bool isOn { get; set; }
        public void Toggle()
        {
            isOn = !isOn;
            if (isOn)
            {
                // Logic for when the pressure plate is activated
                Activate();
            }
            else
            {
                // Logic for when the pressure plate is deactivated
                Deactivate();
            }
        }
        
        private void Activate()
        {
            StopAllCoroutines();
            StartCoroutine(ChangePosition(_onPosition));
        }
        
        private void Deactivate()
        {
            StopAllCoroutines();
            StartCoroutine(ChangePosition(_offPosition));
        }
        
        private IEnumerator ChangePosition(Vector2 targetPosition)
        {
            var _originalPosition = transform.position;
            var _elapsedTime = 0f;
            var _duration = 0.5f; // Duration of the transition

            while (_elapsedTime < _duration)
            {
                transform.position = Vector2.Lerp(_originalPosition, targetPosition, _elapsedTime / _duration);
                _elapsedTime += Time.deltaTime;
                yield return null;
            }
            transform.position = targetPosition; // Ensure final position is set
        }
    }
}