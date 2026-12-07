using System;
using System.Collections.Generic;
using System.Text;

namespace Zadacha_2
{
    internal class ProjectManager : Employee, IBonusEligible, IReportable
    {
        public int ManagedProjects { get; set; }
        public double BonusPerProject { get; set; }

        public ProjectManager(int id, string name, double baseSalary, int managedProjects, double bonusPerProject)
            : base(id, name, baseSalary)
        {
            ManagedProjects = managedProjects;
            BonusPerProject = bonusPerProject;
        }

        public double CalculateBonus()
        {
            return ManagedProjects * BonusPerProject;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + CalculateBonus();
        }

        public override void DisplayInformation()
        {
            base.DisplayInformation();
            Console.WriteLine($"Position: Project Manager, Managed Projects: {ManagedProjects}");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"Project Manager Report for:\n" +
                $" Name: {Name};\n" +
                $"Managed Projects: {ManagedProjects}");
        }

    }
}
