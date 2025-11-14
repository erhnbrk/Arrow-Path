using Environment.Doors;
using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class OpenDoorReaction : Reaction
    {
        [SerializeField] private BasicDoor _door;
        public override void Execute(GameObject interactor)
        {
            _door.ToggleDoor();
            CompleteReaction();
        }

        public override void ExecuteReverse(GameObject interactor)
        {
            _door.ToggleDoor();
            CompleteReaction();
        }
    }
}