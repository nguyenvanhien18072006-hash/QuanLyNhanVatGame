namespace  ConsoleApp7
{
  class Program
  {
    static void Main(string[] args)
    {
      GameManager gameManager = new GameManager();

      while (true)
      {
        Console.WriteLine("=== GAME CHARACTER MANAGER ===");
        Console.WriteLine("1. Add Character");
        Console.WriteLine("2. Show Character List");
        Console.WriteLine("3. Find Character By ID");
        Console.WriteLine("4. Sort By Power");
        Console.WriteLine("5. Save To File");
        Console.WriteLine("6. Load From File");
        Console.WriteLine("7. Exit");
        Console.WriteLine("================================");

        Console.Write("Choose: ");

        int choice = int.Parse(Console.ReadLine());
        switch (choice)
        {
          case 1:
            gameManager.AddCharaccter();
            break;
          case 2:
            gameManager.ShowCharaccters();
            break;
          case 3:
            gameManager.FindCharaccterByID();
            break;
          case 4:
            gameManager.SortByPower();  
            break;
          case 5:
            gameManager.SaveToFile();
            break;
          case 6:
            gameManager.LoadFromFile();
            break;
          case 7:
            Console.WriteLine("Exit Program!");
            return;

          default:
            Console.WriteLine("Invalid choice!");
            break;
        }
        Console.WriteLine();
      }
    }
  }
}