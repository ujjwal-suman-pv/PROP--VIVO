class Character
{
    public string Name;
    //public int Health = 100;
    public Character(string name)
    {
        Name = name;
    }



    public int Health { get;  set; } = 100;

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        Health -= damage;
    }


    public virtual void Attack() =>
        Console.WriteLine($"{Name} attacks");
    public void Attack(int power)
    {
        Console.WriteLine($"{Name} deals {power} dmg");
    }

}






