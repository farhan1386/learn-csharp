using System;

namespace Intermediate._01_ClassesAndObjects
{
    public class Properties
    {
        public static void Run()
        {
            var person = new Person
            {
                Id = 101,
                FirstName = "Farhan",
                LastName = "Ahmed",
                Age = 21
            };

            Console.WriteLine("[System Check] Attempting to set negative age value...");
            person.Age = -5;

            Console.WriteLine($"\nID      : {person.Id}");
            Console.WriteLine($"First Name: {person.FirstName}");
            Console.WriteLine($"Last Name : {person.LastName}");
            Console.WriteLine($"Full Name : {person.FullName}");
            Console.WriteLine($"Fixed Age : {person.Age}");

            Console.ReadLine();
        }
    }

    public class Person
    {
        private int _age;

        public int Id { get; init; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }

        public int Age
        {
            get => _age;
            set => _age = value < 0 ? 0 : value;
        }

        public string FullName => $"{FirstName} {LastName}";
    }
}