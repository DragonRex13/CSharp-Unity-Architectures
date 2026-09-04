namespace Game.PureData.Example
{
    public class MagicalWeaponExample
    {
        MagicalWeapon wand = new MagicalWeapon("Apprentice's Wand", 
            "A basic wooden wand used by apprentice wizards.", 5, 2
        );

        MagicalWeapon ring = new MagicalWeapon("Ring Of The Coward", 
            "An ancient ring belonging to the cowardly knight. 
            Using it allows you to teleport a few meters in the direction you are facing.", 30, 10
        );

        wand.Activate();
        ring.Activate();
    }
}