using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace TeamCrackin.Interaction_System
{
    public class MoveToPositionReaction : Reaction
    {
        [SerializeField] private GameObject targetObject;
        [SerializeField] private bool relative;
        [SerializeField] private Vector2 targetPosition;
        [SerializeField] private float moveInTime = 1f;
        private Vector2 _originalPosition;

        private void Start()
        {
            var _interactionBaseTransform = GetComponentInParent<InteractionBase>().transform;
            _originalPosition = targetObject != null ?  targetObject.transform.position : _interactionBaseTransform.position;
        }

        public override void Execute(GameObject interactor)
        {
            StartCoroutine(MoveToPosition(relative ? targetPosition + _originalPosition : targetPosition));
        }

        public override void ExecuteReverse(GameObject interactor)
        {
            StartCoroutine(MoveToPosition(_originalPosition));

        }

        private IEnumerator MoveToPosition(Vector2 _targetPosition)
        {
            var _selfObject = targetObject ??= GetComponentInParent<InteractionBase>()?.gameObject;
            if (_selfObject == null)
            {
                Debug.LogWarning("MoveToPositionReaction: No InteractionBase found in parent!");
                CompleteReaction();
                yield break;
            }
            Vector2 _startPosition = _selfObject.transform.position;
            var _elapsedTime = 0f;
            while (_elapsedTime < moveInTime)
            {
                _elapsedTime += Time.deltaTime;
                var _t = Mathf.Clamp01(_elapsedTime / moveInTime);
                _selfObject.transform.position = Vector3.Lerp(_startPosition, _targetPosition, _t);

                yield return null; // Wait for the next frame
            }
            _selfObject.transform.position = _targetPosition;
            CompleteReaction();
        }
    }
}