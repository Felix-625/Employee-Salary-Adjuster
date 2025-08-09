using System;
using System.Collections.Generic;


namespace Employee_Salary_Adjuster;

public static class Program
{
    public static void Main()
    {


        List<string> employeeNames = new List<string>();
        List<float> employeeSalaries = new List<float>();

        Console.Write("Enter number of employees: ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 1; i <= count; i++)
        {
            Console.Write($"\nEnter name of employee {i}: ");
            string name = Console.ReadLine().Trim();
            employeeNames.Add(name);

            Console.Write($"Enter salary of {name}: ");
            float salary = float.Parse(Console.ReadLine());
            employeeSalaries.Add(salary);
        }

        // Apply raise logic
        for (int i = 0; i < employeeSalaries.Count; i++)
        {
            if (employeeSalaries[i] < 15000)
            {
                employeeSalaries[i] += employeeSalaries[i] * 0.05f;
            }
            else if (employeeSalaries[i] >= 15000 && employeeSalaries[i] <= 30000)
            {
                employeeSalaries[i] += employeeSalaries[i] * 0.03f;
            }
            // else: no raise
        }

        Console.WriteLine("\nEmployees earning above 25,000 after adjustment:");
        bool found = false;
        for (int i = 0; i < employeeNames.Count; i++)
        {
            if (employeeSalaries[i] > 25000)
            {
                Console.WriteLine($"{employeeNames[i]} - {employeeSalaries[i]:F2}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("None");
        }
    }
}

