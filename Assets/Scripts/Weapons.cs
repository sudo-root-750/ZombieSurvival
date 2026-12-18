// Weapon definitions. Melee weapons use stamina, guns use ammo.
public enum WeaponType { Bat = 0, Machete = 1, Axe = 2, Pistol = 3, Shotgun = 4 }

public enum AmmoType { None, Pistol, Shells }

public class WeaponDef
{
    public string name;
    public string shortName;
    public bool ranged;
    public float damage;
    public float cooldown;     // seconds between attacks
    public float range;        // melee reach or bullet distance
    public float stamina;      // melee stamina cost
    public int pellets = 1;    // shotgun fires several
    public float spread;       // degrees
    public float knock = 6f;   // knockback force on zombies
    public AmmoType ammo = AmmoType.None;
}

public static class Weapons
{
    public static readonly WeaponDef[] All =
    {
        new WeaponDef { name = "Baseball Bat", shortName = "BAT", damage = 38f, cooldown = 0.6f,  range = 2.9f, stamina = 8f,  knock = 6f },
        new WeaponDef { name = "Machete",      shortName = "MACH", damage = 28f, cooldown = 0.38f, range = 2.7f, stamina = 5f,  knock = 4f },
        new WeaponDef { name = "Fire Axe",     shortName = "AXE", damage = 75f, cooldown = 0.95f, range = 2.8f, stamina = 16f, knock = 9f },
        new WeaponDef { name = "Pistol",       shortName = "9MM", ranged = true, damage = 40f, cooldown = 0.3f, range = 70f, pellets = 1, spread = 0.4f, knock = 3f, ammo = AmmoType.Pistol },
        new WeaponDef { name = "Shotgun",      shortName = "SG",  ranged = true, damage = 18f, cooldown = 0.9f, range = 25f, pellets = 8, spread = 5f,   knock = 5f, ammo = AmmoType.Shells }
    };

    public static WeaponDef Get(WeaponType t)
    {
        return All[(int)t];
    }
}
