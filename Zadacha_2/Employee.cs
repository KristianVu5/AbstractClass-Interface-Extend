using System;
using System.Collections.Generic;
using System.Text;

namespace Zadacha_2
{
    abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        
        public Employee(int id, string name, double baseSalary)
        {
            Id = id;
            Name = name;
            BaseSalary = baseSalary;
        }

        public abstract double CalculateSalary();

        public virtual void DisplayInformation()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Base Salary: {BaseSalary}");
        }

    }
}
