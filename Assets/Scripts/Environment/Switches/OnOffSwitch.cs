
using System;
using System.Collections;
using System.Collections.Generic;
using Environment.Interfaces;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Environment.Switches
{
    public class OnOffSwitch : MonoBehaviour
    {
        public UnityEvent onToggleOn;
        public UnityEvent onToggleOff;
        [SerializeField] private Vector2Int onOffDirection = Vector2Int.zero;
        [SerializeField] private bool startOn = false;

        private Vector2 onPosition;
        private Vector2 offPosition;
        
        private bool isOn
        {
            get => startOn;
            set
            {
                startOn = value;
                if (startOn)
                {
                    onToggleOn?.Invoke();
                    StopAllCoroutines();
                    StartCoroutine(SwitchEffect());
                }
                else
                {
                    onToggleOff?.Invoke();
                    StopAllCoroutines();
                    StartCoroutine(SwitchEffect());
                }
            }
        
        }

        private void Start()
        {
            onPosition = (Vector2) transform.position + (Vector2) onOffDirection * 0.25f;
            offPosition = (Vector2) transform.position - (Vector2) onOffDirection * 0.25f;

            transform.position = startOn ? onPosition : offPosition;
        }

        public void Toggle()
        {
            isOn = !isOn;
        }
        
        private IEnumerator SwitchEffect()
        {
            var _originalPosition = transform.position;

            var _targetPosition = isOn ? onPosition : offPosition;
            
            var _duration = 0.5f;
            var _elapsedTime = 0f;

            while (_elapsedTime < _duration)
            {
                transform.position = Vector3.Lerp(_originalPosition, _targetPosition, _elapsedTime / _duration);
                _elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
    }
}