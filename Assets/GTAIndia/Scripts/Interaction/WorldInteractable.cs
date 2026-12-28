using UnityEngine;

namespace GTAIndia.Interaction
{
    public abstract class WorldInteractable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Interact(GameObject actor);
    }
}
