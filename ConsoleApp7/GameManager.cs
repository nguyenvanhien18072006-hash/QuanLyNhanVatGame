using System.IO;
namespace ConsoleApp7;

public class GameManager
{
    private List<Characcter> characcters = new List<Characcter>();
    // Them nhan vat 
    public void AddCharaccter()
    {
        Console.WriteLine("1. Warrior");
        Console.WriteLine("2. Mage");
        
        Console.Write("Choose: ");
        int choice = int.Parse(Console.ReadLine());

        Characcter c = null;
        if (choice == 1)
        {
            c = new Warrior();
        }
        else if (choice == 2)
        {
            c = new Mage();
        }

        if (c != null)
        {
            c.Input();
            characcters.Add(c);
            Console.WriteLine("Added Characcter");
            
        }
    }
    // Hien thi danh sach
    public void ShowCharaccters()
    {
        if (characcters.Count == 0)
        {
            Console.WriteLine("No Characcters!");
            return;
        }

        foreach (Characcter c in characcters)
        {
            c.Display();
            Console.WriteLine();
        }
    }
    // Tim theo ID
    public void FindCharaccterByID()
    {
        Console.WriteLine("Nhap ID can tim: ");
        string id = Console.ReadLine();
        foreach (Characcter c in characcters)
        {
            if (c.Id == id)
            {
                c.Display();
                return;
            }
        }
        Console.WriteLine("Khong tim thay!");
    }
    // Sap xep theo suc manh
    public void SortByPower()
    {
        characcters.Sort((a, b) => b.GetPower().CompareTo(a.GetPower()));

        Console.WriteLine("Da sap xep!");
    }
// Luu file 
    public void SaveToFile()
    {
        StreamWriter sw = new StreamWriter("characcters.txt");

        foreach (Characcter c in characcters)
        {
            // Neu la Warrior
            if (c is Warrior)
            {
                Warrior w = (Warrior)c;
                sw.WriteLine( $"Warrior|{w.Id}|{w.Name}|{w.Level}|{w.Health}|{w.AttackDamage}|{w.Weapon}");
            }
            else if (c is Mage)
            {
                Mage m = (Mage)c;
                sw.WriteLine($"Mage|{m.Id}|{m.Name}|{m.Level}|{m.Health}|{m.Mana}|{m.MagicDamege}");
            }
        }
        sw.Close();

        Console.WriteLine("Saved to file!");
    }
// Doc File
    public void LoadFromFile()
    {
        // Kiem tra file ton tai
        if (!File.Exists("characcters.txt"))
        {
            Console.WriteLine("File not found!");
            return;
        }

        // Xoa danh sach cu
        characcters.Clear();

        // Doc tat ca dong
        string[] lines = File.ReadAllLines("characcters.txt");

        foreach (string line in lines)
        {
            // Tach du lieu
            string[] data = line.Split('|');

            // Neu la Warrior
            if (data[0] == "Warrior")
            {
                Warrior w = new Warrior(
                    data[1],                 // Id
                    data[2],                 // Name
                    int.Parse(data[3]),      // Level
                    int.Parse(data[4]),      // Health
                    int.Parse(data[5]),      // AttackDamage
                    data[6]                  // Weapon
                );

                characcters.Add(w);
            }

            // Neu la Mage
            else if (data[0] == "Mage")
            {
                Mage m = new Mage(
                    data[1],                 // Id
                    data[2],                 // Name
                    int.Parse(data[3]),      // Level
                    int.Parse(data[4]),      // Health
                    int.Parse(data[5]),      // Mana
                    int.Parse(data[6])       // MagicDamage
                );

                characcters.Add(m);
            }
        }

        Console.WriteLine("Loaded from file!!");
    }
}