// Base pure C# data template representing raw weapon statistics.
// Completely decoupled from Unity features, designed for memory-efficiency,
// instantiation and procedural content generation in RAM.

// Namespaces act as virtual folders to organize code architecture, 
// prevent name collisions, and cleanly group related scripts.
namespace Game.PureData
{
    protected class MagicalWeaponsStats
    // This class is protected, which means it can only be accessed by this class and its subclasses.
    {
        // Variables
        public string weaponName;
        public string description;
        public int manaCost;
        public float cooldown;

        // Methcods and Functions
        public MagicalWeaponsStats(string weaponName, int manaCost, float cooldown)
        // This is a constructor that recieves and assigns the data to the variables above.
        {
            this.weaponName = weaponName;
            this.manaCost = manaCost;
            this.cooldown = cooldown;
        }

        public abstract void Activate();
    }
}