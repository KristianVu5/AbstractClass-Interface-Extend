using System;
using System.Collections.Generic;
using System.Text;

namespace Zadacha_2
{
    internal class Tester : Employee, IReportable, IBonusEligible
    {
        public int SuccssessfulTests { get; set; }
        public double BounusPerSuccessfulTest { get; set; }

        public Tester(int id, string name, double baseSalary, int successfulTests, double bonusPerSuccessfulTest)
            : base(id, name, baseSalary)
        {
            SuccssessfulTests = successfulTests;
            BounusPerSuccessfulTest = bonusPerSuccessfulTest;
        }

        public double CalculateBonus()
        {
            return SuccssessfulTests * BounusPerSuccessfulTest;
        }

        public override double CalculateSalary()
        {
            return BaseSalary + CalculateBonus();
        }

        public override void DisplayInformation()
        {
            base.DisplayInformation();
            Console.WriteLine($"Position: Tester, Successful Tests: {SuccssessfulTests}");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"Tester Report for:\n" +
                $" Name: {Name};\n" +
                $"Successful Tests: {SuccssessfulTests}");
        }
    }
}
