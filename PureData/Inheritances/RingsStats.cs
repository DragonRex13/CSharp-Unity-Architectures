// Base pure C# data template representing rings statistics.

// Namespaces act as virtual folders to organize code architecture, 
// prevent name collisions, and cleanly group related scripts.
namespace Game.PureData.MagicalWeapons
{
    public class RingsStats : MagicalWeaponsStats
    {
        // Extra Variables
        public int ringDurability;

        // Methcods and Functions
        public RingsStats(string weaponName, string description;, int manaCost, float cooldown, int ringDurability) : base(weaponName, description, manaCost, cooldown)
        // This is a constructor that recieves and assigns the data to the variables from its father and the extra ones you put avobe.
        {
            this.ringDurability = ringDurability;
        }
        
        public override void Activate()
        {
            Debug.Log(weaponName);
            Debug.Log(description);
            Debug.Log(manaCost);
            Debug.Log(cooldown);

            Debug.Log("");
            Debug.Log("{weaponName} used their ability");
        }
    }
}