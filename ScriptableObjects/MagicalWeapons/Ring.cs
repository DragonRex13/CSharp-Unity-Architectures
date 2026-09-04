// This script is a base abstract template for all data-driven rings.

// This part of the code defines what libraries are being used in this script.
using UnityEngine;

// Namespaces act as virtual folders to organize code architecture, 
// prevent name collisions, and cleanly group related scripts.
namespace Game.SO.MagicalWeapons
{
    // Create asset menu is an attribute that allows you to decide where to create instances of an object (ScriptableObject) in the Unity Editor.
    // It specifies the default file name and the menu path where the asset can be created.
    [CreateAssetMenu(fileName = "NewRing", menuName = "Magic/Weapons/Ring")]
    public class Ring : MagicalWeapon
    // Inheritance allows the child class to use the properties and methods of the parent class.
    {
        // Variables

        // Methods and functions
        public override void Activate(GameObject user)
        // The Activate method is overridden to provide specific functionality for the Ring class.
        {
            if (!isReady) return;

            MonoBehaviour userContext = user.GetComponent<MonoBehaviour>();
            if (userContext != null) userContext.StartCoroutine(Cooldown());
            // We start the cooldown timer
        }
    }
}