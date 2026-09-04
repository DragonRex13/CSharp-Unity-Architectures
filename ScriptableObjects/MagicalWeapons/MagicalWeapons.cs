// This script is a base abstract template for all data-driven magical weapons.

// This part of the code defines what libraries are being used in this script.
using Game.SO.Managers;
using Game.SO.Effects;
using System.Collections;
using UnityEngine;

// Namespaces act as virtual folders to organize code architecture, 
// prevent name collisions, and cleanly group related scripts.
namespace Game.SO.MagicalWeapons
{
    // MagicalWeapons is a class that inherits from ScriptableObject, which allows you to create custom assets in Unity.
    // It also implements the IActivatable interface, which means it must provide an implementation for the Activate method defined in that interface.
    // The class is marked as abstract, which means it cannot be instantiated directly and must be inherited by other classes.
    public abstract class MagicalWeapon : ScriptableObject, IActivatable
    {
        // Variables
        [Header("Weapon Properties")]
        public string weaponName;
        public string description;
        public int manaCost;
        protected bool isReady = true;
        public float cooldown;

        public abstract void Activate(GameObject user);
        // The Activate method is an abstract method, which means that it does not have an implementation in this class.
        // it also is an obligatory method because it is defined in the IActivatable interface.

        protected IEnumerator Cooldown()
        // An IEnumerator method is a special type of method that can pause the execution of the code and resume it later.
        // This method is protected, which means it can only be accessed by this class and its subclasses.
        {
            isReady = false;
            yield return new WaitForSeconds(cooldown);
            // Yield return is a statement that pauses the execution of the code for a specified event or condition.
            isReady = true;
        }
    }
}