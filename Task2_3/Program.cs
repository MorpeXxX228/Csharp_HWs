using System;

class Monster
{
    public string Name;
    public int HP;

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (HP <= 0)
            return;

        HP -= damage;

        if (HP < 0)
            HP = 0;

        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}

class Program
{
    static void Main()
    {
        Monster monster = new Monster("Гоблин", 30);

        monster.Died += name =>
        {
            Console.WriteLine($"[Лог] Монстр {name} убит");
        };

        monster.Died += name =>
        {
            Console.WriteLine($"[Опыт] +50 за {name}");
        };

        monster.TakeDamage(15);
        monster.TakeDamage(20);
    }
}