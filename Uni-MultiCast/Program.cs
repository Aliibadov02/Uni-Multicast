using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ClassLibrary;

class Program
{
    static List<Car> cars = new List<Car>
    {
        new Car { Id = 1, Make = "Toyota", Model = "Corolla", Year = 2020, VIN = "VIN001", Color = "Qara" },
        new Car { Id = 2, Make = "Honda", Model = "Civic", Year = 2019, VIN = "VIN002", Color = "Goy" },
        new Car { Id = 3, Make = "BMW", Model = "X5", Year = 2021, VIN = "VIN003", Color = "Qara" },
        new Car { Id = 4, Make = "Audi", Model = "A4", Year = 2018, VIN = "VIN004", Color = "Ag" },
        new Car { Id = 5, Make = "Mercedes", Model = "C-Class", Year = 2022, VIN = "VIN005", Color = "Boz" }
    };

    static void Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Server başladı...");

        while (true)
        {
            var client = listener.AcceptTcpClient();
            Console.WriteLine("Yeni client qoşuldu!");
            var stream = client.GetStream();

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Command command = JsonSerializer.Deserialize<Command>(json);

            string response = HandleCommand(command);

            byte[] respBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(respBytes, 0, respBytes.Length);
            client.Close();
        }
    }

    static string HandleCommand(Command cmd)
    {
        switch (cmd.Method)
        {
            case HttpMethods.GET:
                if (cmd.Car != null)
                {
                    var car = cars.Find(c => c.Id == cmd.Car.Id);
                    return car != null ? JsonSerializer.Serialize(car) : "Car not found";
                }
                else
                {
                    return JsonSerializer.Serialize(cars);
                }
            case HttpMethods.POST:
                if (cmd.Car != null)
                {
                    cars.Add(cmd.Car);
                    return "Car added";
                }
                return "Invalid Car data";
            case HttpMethods.PUT:
                var existing = cars.Find(c => c.Id == cmd.Car.Id);
                if (existing != null)
                {
                    existing.Make = cmd.Car.Make;
                    existing.Model = cmd.Car.Model;
                    existing.Year = cmd.Car.Year;
                    existing.VIN = cmd.Car.VIN;
                    existing.Color = cmd.Car.Color;
                    return "Car updated";
                }
                return "Car not found";
            case HttpMethods.DELETE:
                var carToRemove = cars.Find(c => c.Id == cmd.Car.Id);
                if (carToRemove != null)
                {
                    cars.Remove(carToRemove);
                    return "Car deleted";
                }
                return "Car not found";
            default:
                return "Unknown method";
        }
    }
}
