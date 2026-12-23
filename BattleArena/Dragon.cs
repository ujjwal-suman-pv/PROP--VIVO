class Dragon : Character, Iflyable
{

    public Dragon(String name) : base(name) { }

    public override void Attack()
    {
        Console.WriteLine($"{Name} breathes  Fire ");


    }

    public void Fly()
    {
        Console.WriteLine($"{Name} takes flight");

    }


}



