using ClassLibrary;
using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

class Program
{
    static string[] menuItems = { "ADD Car (POST)", "DELETE Car", "UPDATE Car (PUT)", "GET Car", "GET ALL Cars", "Exit" };

    static void Main()
    {
        int selectedIndex = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Əmrlər üçün yuxarı/aşağı oxları istifadə edin, Enter basın:\n");

            // Menu göstər
            for (int i = 0; i < menuItems.Length; i++)
            {
                if (i == selectedIndex) { 
                    Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(menuItems[i]);
                Console.ResetColor();
                    }
                else
                    Console.WriteLine(menuItems[i]);
            }

            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.UpArrow)
            {
                selectedIndex--;
                if (selectedIndex < 0) selectedIndex = menuItems.Length - 1;
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                selectedIndex++;
                if (selectedIndex >= menuItems.Length) selectedIndex = 0;
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                Console.Clear();
                if (selectedIndex == 0) AddCar();
                else if (selectedIndex == 1) DeleteCar();
                else if (selectedIndex == 2) UpdateCar();
                else if (selectedIndex == 3) GetCar();
                else if (selectedIndex == 4) GetAllCars();
                else if (selectedIndex == 5) break;

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey(true);
            }
        }
    }

    static void AddCar()
    {
        Console.Write("Car Id: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Make: ");
        string make = Console.ReadLine();
        Console.Write("Model: ");
        string model = Console.ReadLine();
        Console.Write("Year: ");
        ushort year = ushort.Parse(Console.ReadLine());
        Console.Write("VIN: ");
        string vin = Console.ReadLine();
        Console.Write("Color: ");
        string color = Console.ReadLine();

        SendCommand(new Command
        {
            Method = HttpMethods.POST,
            Car = new Car { Id = id, Make = make, Model = model, Year = year, VIN = vin, Color = color }
        });
    }

    static void DeleteCar()
    {
        Console.Write("Silmək istədiyiniz Car Id: ");
        int delId = int.Parse(Console.ReadLine());
        SendCommand(new Command
        {
            Method = HttpMethods.DELETE,
            Car = new Car { Id = delId }
        });
    }

    static void UpdateCar()
    {
        Console.Write("Yenilənəcək Car Id: ");
        int updId = int.Parse(Console.ReadLine());
        Console.Write("Make: ");
        string updMake = Console.ReadLine();
        Console.Write("Model: ");
        string updModel = Console.ReadLine();
        Console.Write("Year: ");
        ushort updYear = ushort.Parse(Console.ReadLine());
        Console.Write("VIN: ");
        string updVin = Console.ReadLine();
        Console.Write("Color: ");
        string updColor = Console.ReadLine();

        SendCommand(new Command
        {
            Method = HttpMethods.PUT,
            Car = new Car { Id = updId, Make = updMake, Model = updModel, Year = updYear, VIN = updVin, Color = updColor }
        });
    }

    static void GetCar()
    {
        Console.Write("Baxmaq istədiyiniz Car Id (bütün avtomobillər üçün boş buraxın): ");
        string input = Console.ReadLine();
        Car car = null;
        if (!string.IsNullOrWhiteSpace(input))
            car = new Car { Id = int.Parse(input) };

        SendCommand(new Command
        {
            Method = HttpMethods.GET,
            Car = car
        });
    }

    static void GetAllCars()
    {
        SendCommand(new Command
        {
            Method = HttpMethods.GET,
            Car = null
        });
    }

    static void SendCommand(Command cmd)
    {
        using TcpClient client = new TcpClient("127.0.0.1", 5000);
        var stream = client.GetStream();

        string json = JsonSerializer.Serialize(cmd);
        byte[] data = Encoding.UTF8.GetBytes(json);

        stream.Write(data, 0, data.Length);

        byte[] buffer = new byte[4096];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);
        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        Console.WriteLine("Server cavabı: " + response);
    }
}
