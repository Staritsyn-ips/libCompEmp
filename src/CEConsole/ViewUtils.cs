using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        var companyList = companies.ToList();
        if (!companyList.Any())
        {
            Console.WriteLine("Список компаний пуст.");
            return;
        }

        Console.WriteLine("\n=== Список компаний ===");
        Console.WriteLine($"{"ID",-5} | {"Название",-25} | {"Кол-во сотрудников",-20}");
        Console.WriteLine(new string('-', 55));

        foreach (var company in companyList)
        {
            Console.WriteLine($"{company.Id,-5} | {company.Name,-25} | {company.Employees.Count,-20}");
        }
    }

    public static void PrintEmployees(Company company)
    {
        if (company.Employees == null || !company.Employees.Any())
        {
            Console.WriteLine($"У компании '{company.Name}' нет сотрудников.");
            return;
        }

        Console.WriteLine($"\n=== Сотрудники компании: {company.Name} (ID: {company.Id}) ===");
        Console.WriteLine($"{"ID",-5} | {"Имя сотрудника",-30}");
        Console.WriteLine(new string('-', 40));

        foreach (var emp in company.Employees)
        {
            Console.WriteLine($"{emp.Id,-5} | {emp.Name,-30}");
        }
    }
}
