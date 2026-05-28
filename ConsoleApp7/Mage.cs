namespace ConsoleApp7;

public class Mage : Characcter
{
    public int Mana { get; set; }
    public int MagicDamege { get; set; }
    
    public Mage()
    {

    }
// Constructor    
    public Mage(string id, string name, int level, int health,int mana,int magicDamege) : base(id, name, level, health)
    {
        Mana = mana;
        MagicDamege = magicDamege;
    }
// Nhap thong tin 
    public override void Input()
    {
        base.Input();
        Console.Write("Nha mana : ");
        Mana = int.Parse(Console.ReadLine());
        Console.Write("Nha Magic Damege : ");
        MagicDamege = int.Parse(Console.ReadLine());
    }
// hien thi thong tin 
    public override void Display()
    {
        Console.WriteLine("===Mage=== ");
        base.Display();
        Console.WriteLine($"Mana : {Mana}");
        Console.WriteLine($"Magic Damege : {MagicDamege}");
        Console.WriteLine($"Power: {GetPower()}");
    }
// Tinh suc manh
    public override int GetPower()
    {
        return Level * MagicDamege;
    }

}