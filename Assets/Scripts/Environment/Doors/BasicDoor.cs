using System.Collections;
using UnityEngine;

namespace Environment.Doors
{
    public class BasicDoor : MonoBehaviour
    {
        public enum DoorState
        {
            Open,
            Closed,
            Locked
        }

        [SerializeField] private DoorState _state = DoorState.Closed;

        public DoorState State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    _state = value;
                    OnStateChanged();
                }
            }
        }

        [SerializeField] private Vector2 openDoorScale = new Vector2(1f, 1f);
        [SerializeField] private Vector2 closedDoorScale = new Vector2(0.5f, 1f);
        [SerializeField] private float doorOpenTime = 1f;

        private void OnStateChanged()
        {
            // Handle state change logic here, e.g., play animations, update visuals, etc.
            switch (_state)
            {
                case DoorState.Open:
                    StopAllCoroutines();
                    StartCoroutine(OpenDoor());
                    break;
                case DoorState.Closed:
                    StopAllCoroutines();
                    StartCoroutine(CloseDoor());
                    break;
                case DoorState.Locked:
                    break;
            }
        }

        private IEnumerator OpenDoor()
        {
            Debug.Log("Door opening");
            var startScale = transform.localScale;
            var elapsedTime = 0f;
            while (elapsedTime < doorOpenTime)
            {
                elapsedTime += Time.deltaTime;
                var t = Mathf.Clamp01(elapsedTime / doorOpenTime);
                transform.localScale = Vector2.Lerp(startScale, openDoorScale, t);
                yield return null;
            }

        }

        private IEnumerator CloseDoor()
        {
            var startScale = transform.localScale;
            var elapsedTime = 0f;
            while (elapsedTime < doorOpenTime)
            {
                elapsedTime += Time.deltaTime;
                var t = Mathf.Clamp01(elapsedTime / doorOpenTime);
                transform.localScale = Vector2.Lerp(startScale, closedDoorScale, t);
                yield return null;
            }
        }

        public void ToggleDoor()
        {
            if (_state == DoorState.Open)
            {
                State = DoorState.Closed;
            }
            else if (_state == DoorState.Closed)
            {
                State = DoorState.Open;
            }
            // If locked, do nothing
        }
    }
}