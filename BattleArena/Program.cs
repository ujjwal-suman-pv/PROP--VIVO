//Character hero1 = new Character();
//hero1.Name = "UJJWAL";


//Character hero2 = new Character();
//hero2.Name = "UJJWAL2";


//Console.WriteLine($"{hero1.Name} - HP : {hero1.Health}");
//Console.WriteLine($"{hero2.Name} - HP : {hero2.Health}");

Character hero3 = new Character("arjun");
//Console.WriteLine($"{hero3.Name} - HP : {hero3.Health}");


//hero3.TakeDamage(20);
hero3.Health = 999;
Console.WriteLine(hero3.Health);





Warrior w = new("Thor");
Mage m = new("merlin");
w.HeavySlash();
m.CasteFireball();
w.Attack(40);
w.Attack();




Dragon d = new("nightfury");

d.Fly();




List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("merlin"),
    new Dragon("smaug")
};



foreach (Character c in squad)
{
    c.Attack();
    if (c is Iflyable flyer) flyer.Fly();
    c.TakeDamage(25);
    Console.WriteLine($"hp left :{c.Health}");
}

//Let's break it down:

//if – Checks a condition.

//c – Current character.

//is – Checks whether an object is compatible with a particular type.

//IFlyable – Interface.

//flyer – New variable that stores the current object if it implements IFlyable.