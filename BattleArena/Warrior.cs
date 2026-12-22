class Mage : Character
{

    public Mage(string name) : base(name) { }

    public void CasteFireball() =>
        Console.WriteLine($"{Name} uses fire ball");

}
