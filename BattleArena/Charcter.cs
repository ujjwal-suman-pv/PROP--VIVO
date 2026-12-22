class Character
{
    public string Name;
    //public int Health = 100;
    public Character(string name)
    {
        Name = name;
    }



    public int Health { get; public set; } = 100;

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }
        Health -= damage;
    }

}






