using System;

public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        return DamageModifier?.Invoke(baseDamage) ?? baseDamage;
    }
}

class Program
{
    static void Main()
    {
        Weapon weapon = new Weapon();

        weapon.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(weapon.Attack(10));

        weapon.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(weapon.Attack(10));
    }
}
