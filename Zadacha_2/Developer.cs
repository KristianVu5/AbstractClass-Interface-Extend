using System;
using System.Collections.Generic;
using System.Text;

namespace Zadacha_2
{
    internal class Developer : Employee, IReportable, IBonusEligible, IWorkInformation, IPersonalInformation
    {
        public int CompletedProjects { get; set; }
        public double BonusPerProject { get; set; }

        public Developer( int id,string name, double baseSalary, int completedProjects, double bonusPerProject)
            : base(id, name, baseSalary)
        {
            CompletedProjects = completedProjects;
            BonusPerProject = bonusPerProject;
        }

        public double CalculateBonus()
        {
            return CompletedProjects * BonusPerProject;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + CalculateBonus();
        }

        public override void DisplayInformation()
        {
          base.DisplayInformation();
            Console.WriteLine($"Position: Developer, Finished Projects: {CompletedProjects}");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"Developer Report for:\n" +
                $" Name: {Name};\n" +
                $"Completed Projects: {CompletedProjects}");
        }

        string IPersonalInformation.GetInformation()
        {
            return $"Personal Information for Developer:\n" +
                $"ID: {Id};\n"+
                $"Name: {Name};\n" +
                $"Base Salary: {BaseSalary}";
        }

        string IWorkInformation.GetInformation()
        {
            return $"Work Information for Developer:\n" +
                $"Completed Projects: {CompletedProjects}";
        }
        

        
    }
}
