using System.Reflection.PortableExecutable;

class Warrior : Character
{

    public Warrior(string name) : base(name) { }

    public void HeavySlash() =>
        Console.WriteLine($"{Name} uses heavy slash");

    public override void Attack()
    {
        Console.WriteLine($"{Name} swings sword");
    }

}

