Class Character
{
	public string Name;
	//public int Health = 100;

	public Character(string name)
	{
		Name= name;
	}
}

public int Health =100;

public int Health {get; private set; } = 100;

public void Takedamage(int damage)
{ 
	if (damage <=0 ) return;
	Health -= damage;
}

public virtual void Attack ()
 console.writeline($"{Name} attack!");

public void Attack(int power)
 console.writeline($"{Name} deals {power} dmg!");