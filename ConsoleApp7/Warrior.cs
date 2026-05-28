namespace ConsoleApp7;

public class Warrior : Characcter
{
    public int AttackDamage{get; set;} // Sat thuong tan cong
    public string Weapon{get; set;} // Vu khi 
    
    public Warrior()
    {

    }
// Constructor    
    public Warrior(string id, string name, int level, int health,int attackDamage, string weapon ) : base(id, name, level, health)
    {
        AttackDamage = attackDamage;
        Weapon = weapon;
    }
// Nhap thong tin 
    public override void Input()
    {
        base.Input();
        Console.Write("Nhap Attack Damage: ");
        AttackDamage = int.Parse(Console.ReadLine());
        Console.Write("Nhap Weapon: ");
        Weapon = Console.ReadLine();
    }
// hien thi thong tin 
    public override void Display()
    {
    Console.WriteLine("===Warrior===");
    base.Display();
    Console.WriteLine($"Attack Damag: {AttackDamage} ");
    Console.WriteLine($"Weapon: {Weapon} ");
    Console.WriteLine($"Power: {GetPower()} ");
    }
// Tinh suc manh 
    public override int GetPower()
    {

        return Level * AttackDamage;
        
    }
}