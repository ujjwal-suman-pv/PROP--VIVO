class Mage : Character
{

    public Mage(string name) : base(name) { }

    public void CasteFireball() =>
        Console.WriteLine($"{Name} uses fire ball");
    public override void Attack()
    {
        Console.WriteLine($"{Name} swings sword");
    }

}
