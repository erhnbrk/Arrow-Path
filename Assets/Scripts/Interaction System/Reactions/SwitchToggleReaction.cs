using Environment.Switches;
using UnityEngine;

namespace TeamCrackin.Interaction_System
{
    public class SwitchToggleReaction : Reaction
    {
        [SerializeField] private OnOffSwitch onOffSwitch;
        public override void Execute(GameObject interactor)
        {
            onOffSwitch.Toggle();
            CompleteReaction();
        }

        public override void ExecuteReverse(GameObject interactor)
        {
            onOffSwitch.Toggle();
            CompleteReaction();
        }
    }
}