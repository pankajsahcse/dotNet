using System;
using System.IO;
using System.Text.Json;

namespace Assignment_Serialize_2_Objects_and_Deserialize
{
    internal class Program
    {
        static string filepath = @"D:\GIT\.Net\CSharpSolution\Assignment_Serialize_2_Objects_and_Deserialize\Data\data.json";

        static void Main(string[] args)
        {
            // Creating Employee Object
            Emp emp = new Emp()
            {
                Id = 101,
                Name = "Raaz",
                Address = "Bihar"
            };

            // Creating Book Object
            Book book = new Book()
            {
                BookId = 201,
                Title = "Java",
                Author = "James Gosling"
            };

            // Creating Common Object
            DataContainer container = new DataContainer()
            {
                Employee = emp,
                Book = book
            };

            // Serialization
            string jsonData = JsonSerializer.Serialize(container);

            Directory.CreateDirectory(Path.GetDirectoryName(filepath));

            File.WriteAllText(filepath, jsonData);

            Console.WriteLine("Serialization Done!");

            // Deserialization
            string data = File.ReadAllText(filepath);

            DataContainer result =
                JsonSerializer.Deserialize<DataContainer>(data);

            // Getting Employee Data
            Console.WriteLine("\nEmployee Details:");
            Console.WriteLine(result.Employee.Id);
            Console.WriteLine(result.Employee.Name);
            Console.WriteLine(result.Employee.Address);

            // Getting Book Data
            Console.WriteLine("\nBook Details:");
            Console.WriteLine(result.Book.BookId);
            Console.WriteLine(result.Book.Title);
            Console.WriteLine(result.Book.Author);
        }
    }

    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
    }

    public class DataContainer
    {
        public Emp Employee { get; set; }
        public Book Book { get; set; }
    }
}