using libCompEmp;
namespace CEConsole;
public class Menu
{
    private readonly Repository _repo;
    private bool _running = true;

    public Menu(Repository repo) => _repo = repo;

    public void Run()
    {
        while (_running)
        {
            ShowMainMenu();
            try
            {
                switch (ConsoleInput.ReadInt("Выбор: "))
                {
                    case 1: CompaniesMenu(); break;
                    case 2: EmployeesMenu(); break;
                    case 3: ViewAll(); break;
                    case 4: ClearAll(); break;
                    case 0: _running = false; break;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\n=== Главное меню ===");
        Console.WriteLine("1. Компании\n2. Сотрудники\n3. Просмотр данных\n4. Очистка всех данных\n0. Выход");
    }

    private void CompaniesMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Компании ---");
            Console.WriteLine("1. Добавить\n2. Обновить\n3. Удалить\n4. Список\n5. Найти по ID\n0. Назад");
            switch (ConsoleInput.ReadInt("Выбор: "))
            {
                case 1: var c1 = _repo.AddCompany(ConsoleInput.ReadNonEmptyString("Название: ")); Console.WriteLine(c1 != null ? $"Добавлено. ID: {c1.Id}" : "Ошибка."); break;
                case 2: var id = ConsoleInput.ReadInt("ID компании: "); if (_repo.GetCompany(id) != null) { _repo.UpdateCompany(new Company(ConsoleInput.ReadNonEmptyString("Новое название: "), id)); Console.WriteLine("Обновлено."); } else Console.WriteLine("Не найдено."); break;
                case 3: var rem = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: ")); if (rem != null) { _repo.RemoveCompany(rem); Console.WriteLine("Удалено."); } else Console.WriteLine("Не найдено."); break;
                case 4: ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                case 5: ViewUtils.PrintCompany(_repo.GetCompany(ConsoleInput.ReadInt("ID компании: "))); break;
                case 0: back = true; break;
            }
        }
    }

    private void EmployeesMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Сотрудники ---");
            Console.WriteLine("1. Добавить\n2. Список\n3. Найти\n4. Обновить\n5. Удалить\n0. Назад");
            switch (ConsoleInput.ReadInt("Выбор: "))
            {
                case 1: var compId = ConsoleInput.ReadInt("ID компании: "); var e1 = _repo.AddEmployee(ConsoleInput.ReadNonEmptyString("Имя: "), compId); Console.WriteLine(e1 != null ? $"Добавлено. ID: {e1.Id}" : "Ошибка."); break;
                case 2: ViewUtils.PrintEmployees(_repo.GetCompany(ConsoleInput.ReadInt("ID компании: "))); break;
                case 3: ViewUtils.PrintEmployee(_repo.GetEmployee(ConsoleInput.ReadInt("ID сотрудника: "), ConsoleInput.ReadInt("ID компании: "))); break;
                case 4: 
                    var empId = ConsoleInput.ReadInt("ID сотрудника: "); var comp = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
                    if (comp != null && comp.Employees.Any(e => e.Id == empId)) { _repo.UpdateEmployee(new Employee(ConsoleInput.ReadNonEmptyString("Новое имя: "), empId, comp.Id), comp); Console.WriteLine("Обновлено."); } else Console.WriteLine("Не найдено."); break;
                case 5: 
                    var rEmpId = ConsoleInput.ReadInt("ID сотрудника: "); var rComp = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
                    var existing = rComp?.Employees.FirstOrDefault(e => e.Id == rEmpId);
                    if (existing != null && rComp != null) { _repo.RemoveEmployee(existing, rComp); Console.WriteLine("Удалено."); } else Console.WriteLine("Не найдено."); break;
                case 0: back = true; break;
            }
        }
    }

    private void ViewAll()
    {
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0) { Console.WriteLine("Нет данных."); return; }
        foreach (var c in companies) { ViewUtils.PrintCompany(c); ViewUtils.PrintEmployees(c); Console.WriteLine(); }
    }

    private void ClearAll()
    {
        foreach (var c in _repo.GetCompanies().ToList()) _repo.RemoveCompany(c);
        Console.WriteLine("Все данные очищены.");
    }
}