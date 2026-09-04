namespace Game.PureData.Example
{
    public class MagicalWeaponExample
    {
        MagicalWeaponsStats wand = new WandsStats("Apprentice's Wand", 
            "A basic wooden wand used by apprentice wizards.", 5, 2
        );

        MagicalWeaponsStats ring = new RingsStats("Ring Of The Coward", 
            "An ancient ring belonging to the cowardly knight. 
            Using it allows you to teleport a few meters in the direction you are facing.", 30, 10
        );

        wand.Activate();
        ring.Activate
    }
}