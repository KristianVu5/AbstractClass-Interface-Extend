namespace Zadacha_2
{
    internal class Program
    {
        static void Main()
        {

            Developer develper = new Developer(1, "Ivan Ivanov", 1200, 4, 250);

            Employee[] employees = {
                develper,
                new ProjectManager(2, "Petar Petrov", 1500, 3, 500),
                new Tester(3, "Georgi Georgiev", 1000, 2, 200)
            };

            Console.WriteLine(new string('-', 40));

            double maxSalary = double.MinValue;

            foreach (Employee employee in employees)
            {

                employee.DisplayInformation();
                double salary = employee.CalculateSalary();

                if (employee is IBonusEligible bonusEligible)
                {
                    Console.WriteLine($"Bonus: {bonusEligible.CalculateBonus():F2}lv.");
                }

                Console.WriteLine($"Total Salary: {salary:F2}lv.");

                if (employee is IReportable reportable)
                {
                    reportable.GenerateReport();
                }

                if (salary > maxSalary)
                {
                    maxSalary = salary;
                }

                Console.WriteLine(new string('-', 40));
            }


            foreach (Employee employee in employees)
            {
                if (employee.CalculateSalary() == maxSalary)
                {
                    Console.WriteLine($"Employee with the highest salary: {employee.Name}, Salary: {maxSalary:F2}lv.");
                }
            }

            Console.WriteLine(new string('-', 40));






            //Console.WriteLine(developer.GetInformation()); Не може да се компилира така. Трябва да се направи с променливи от съответните интерфейси

            IPersonalInformation personalInfo = develper;
            IWorkInformation workInfo = develper;

            Console.WriteLine(personalInfo.GetInformation());
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(workInfo.GetInformation());
            Console.WriteLine(new string('-', 40));


            //може да се направи и с явно преобразуване
            Console.WriteLine(((IPersonalInformation)develper).GetInformation());
            Console.WriteLine(new string('-', 40));

            Console.WriteLine(((IWorkInformation)develper).GetInformation());
        }
    }
}

