using libCompEmp;
namespace CEConsole;
public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        var list = companies.ToList();
        if (list.Count == 0) { Console.WriteLine("Нет компаний."); return; }
        Console.WriteLine("=== Компании ===");
        foreach (var c in list)
            Console.WriteLine($"ID: {c.Id}, Название: {c.Name}, Сотрудников: {c.Employees.Count}");
    }

    public static void PrintEmployees(Company? company)
    {
        if (company is null) { Console.WriteLine("Компания не найдена."); return; }
        Console.WriteLine($"=== Сотрудники компании '{company.Name}' (ID: {company.Id}) ===");
        if (company.Employees.Count == 0) { Console.WriteLine("Нет сотрудников."); return; }
        foreach (var e in company.Employees)
            Console.WriteLine($"  ID: {e.Id}, Имя: {e.Name}, CompanyId: {e.CompanyId}");
    }

    public static void PrintCompany(Company? company)
    {
        if (company is null) Console.WriteLine("Компания не найдена.");
        else Console.WriteLine($"ID: {company.Id}, Название: {company.Name}, Сотрудников: {company.Employees.Count}");
    }

    public static void PrintEmployee(Employee? employee)
    {
        if (employee is null) Console.WriteLine("Сотрудник не найден.");
        else Console.WriteLine($"ID: {employee.Id}, Имя: {employee.Name}, CompanyId: {employee.CompanyId}");
    }
}