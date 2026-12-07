using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly ApplicationContext _context;
    private readonly Repository _repository;

    public Menu(ApplicationContext context, Repository repository)
    {
        _context = context;
        _repository = repository;
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("========== ГЛАВНОЕ МЕНЮ ==========");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр всех данных");
            Console.WriteLine("4. Очистить все данные");
            Console.WriteLine("0. Выход");
            Console.WriteLine("==================================");

            try
            {
                int choice = ConsoleInput.ReadInt("Выберите пункт меню: ");
                switch (choice)
                {
                    case 1: CompanyMenu(); break;
                    case 2: EmployeeMenu(); break;
                    case 3: ViewAllData(); break;
                    case 4: ClearAllData(); break;
                    case 0: exit = true; break;
                    default: Console.WriteLine("Неверный пункт меню."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ОШИБКА]: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }

    private void CompanyMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            Console.WriteLine("--- ПОДМЕНЮ КОМПАНИЙ ---");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Обновить название компании");
            Console.WriteLine("3. Удалить компанию");
            Console.WriteLine("4. Найти компанию по ID");
            Console.WriteLine("0. Назад");

            try
            {
                int choice = ConsoleInput.ReadInt("Выберите действие: ");
                switch (choice)
                {
                    case 1:
                        string name = ConsoleInput.ReadString("Введите название компании: ");
                        var company = _repository.AddCompany(name);
                        Console.WriteLine($"Компания успешно создана! ID: {company?.Id}");
                        break;
                    case 2:
                        int updateId = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
                        var compToUpdate = _repository.GetCompany(updateId);
                        if (compToUpdate != null)
                        {
                            string newName = ConsoleInput.ReadString("Введите новое название: ");
                            compToUpdate.Name = newName;
                            _repository.UpdateCompany(compToUpdate);
                            Console.WriteLine("Название обновлено.");
                        }
                        else Console.WriteLine("Компания не найдена.");
                        break;
                    case 3:
                        int removeId = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                        var compToRemove = _repository.GetCompany(removeId);
                        if (compToRemove != null)
                        {
                            _repository.RemoveCompany(compToRemove);
                            Console.WriteLine("Компания удалена.");
                        }
                        else Console.WriteLine("Компания не найдена.");
                        break;
                    case 4:
                        int findId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var found = _repository.GetCompany(findId);
                        if (found != null)
                        {
                            ViewUtils.PrintCompanies(new[] { found });
                        }
                        else Console.WriteLine("Компания не найдена.");
                        break;
                    case 0: back = true; break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ОШИБКА]: {ex.Message}");
            }

            if (!back) { Console.WriteLine("\nНажмите любую клавишу..."); Console.ReadKey(); }
        }
    }

    private void EmployeeMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            Console.WriteLine("--- ПОДМЕНЮ СОТРУДНИКОВ ---");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Обновить имя сотрудника");
            Console.WriteLine("3. Удалить сотрудника");
            Console.WriteLine("4. Показать сотрудников компании");
            Console.WriteLine("0. Назад");

            try
            {
                int choice = ConsoleInput.ReadInt("Выберите действие: ");
                switch (choice)
                {
                    case 1:
                        int compId = ConsoleInput.ReadInt("Введите ID компании: ");
                        string empName = ConsoleInput.ReadString("Введите имя сотрудника: ");
                        var emp = _repository.AddEmployee(empName, compId);
                        if (emp != null) Console.WriteLine($"Сотрудник добавлен! ID: {emp.Id}");
                        else Console.WriteLine("Ошибка: Компания не найдена.");
                        break;
                    case 2:
                        int cId = ConsoleInput.ReadInt("Введите ID компании: ");
                        int eId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                        var company = _repository.GetCompany(cId);
                        var employee = _repository.GetEmployee(eId, cId);

                        if (company != null && employee != null)
                        {
                            string newEmpName = ConsoleInput.ReadString("Введите новое имя: ");
                            employee.Name = newEmpName;
                            _repository.UpdateEmployee(employee, company);
                            Console.WriteLine("Имя сотрудника обновлено.");
                        }
                        else Console.WriteLine("Компания или сотрудник не найдены.");
                        break;
                    case 3:
                        int delCId = ConsoleInput.ReadInt("Введите ID компании: ");
                        int delEId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                        var delCompany = _repository.GetCompany(delCId);
                        var delEmployee = _repository.GetEmployee(delEId, delCId);

                        if (delCompany != null && delEmployee != null)
                        {
                            _repository.RemoveEmployee(delEmployee, delCompany);
                            Console.WriteLine("Сотрудник удален.");
                        }
                        else Console.WriteLine("Компания или сотрудник не найдены.");
                        break;
                    case 4:
                        int viewCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var viewCompany = _repository.GetCompany(viewCompId);
                        if (viewCompany != null)
                        {
                            ViewUtils.PrintEmployees(viewCompany);
                        }
                        else Console.WriteLine("Компания не найдена.");
                        break;
                    case 0: back = true; break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ОШИБКА]: {ex.Message}");
            }

            if (!back) { Console.WriteLine("\nНажмите любую клавишу..."); Console.ReadKey(); }
        }
    }

    private void ViewAllData()
    {
        Console.Clear();
        var companies = _repository.GetCompanies();
        ViewUtils.PrintCompanies(companies);

        foreach (var company in companies)
        {
            ViewUtils.PrintEmployees(company);
        }

        Console.WriteLine("\nНажмите любую клавишу...");
        Console.ReadKey();
    }

    private void ClearAllData()
    {
        Console.Write("Вы уверены, что хотите удалить ВСЕ данные? (y/n): ");
        string? confirm = Console.ReadLine();
        if (confirm?.ToLower() == "y")
        {
            _context.Companies.Clear();
            Console.WriteLine("Все данные успешно очищены.");
        }
        else
        {
            Console.WriteLine("Очистка отменена.");
        }
        Console.ReadKey();
    }
}
