namespace ConsoleApp7;

public class Characcter
{
    // Property
    public string Id {get; set;}
    public string Name {get; set;}
    public int Level {get; set;}
    public int Health {get; set;}

    public Characcter()
    {
        
    }
    // Contructor co tham so 
    public Characcter(string id, string name, int level, int health)
    {
        Id = id;
        Name = name;
        Level = level;
        Health = health;
    }
// Nhap thong tin 
    public virtual void Input()
    {
        Console.Write("Nhap ID: ");
        Id = Console.ReadLine();
        Console.Write("Nhap Name: ");
        Name = Console.ReadLine();
        Console.Write("Nhap Level: ");
        Level = int.Parse(Console.ReadLine());
        Console.Write("Nhap Hp: ");
        Health = int.Parse(Console.ReadLine());
    }
// Hien thi thi thong tin 
    public virtual void Display()
    {
        Console.WriteLine($"Nhap ID: {Id}");
        Console.WriteLine($"Nhap Name: {Name}");
        Console.WriteLine($"Nhap Level: {Level}");
        Console.WriteLine($"Nhap Hp: {Health}");
    }
// Tinh suc manh     
    public virtual int GetPower()
    {
        return 0;
    }
    
}