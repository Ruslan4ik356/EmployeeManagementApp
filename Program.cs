namespace EmployeeManagementApp;

class Program
{
    static void Main()
    {
        var manager = new Manager("Іван Петренко", 50000);
        var developer = new Developer("Олена Сидоренко", 40000);

        Console.WriteLine($"Менеджер {manager.Name} отримує бонус: {manager.CalculateBonus():C}");
        Console.WriteLine($"Розробник {developer.Name} отримує бонус: {developer.CalculateBonus():C}");

        if (manager is IReportable reportableManager)
        {
            Console.WriteLine(reportableManager.GenerateReport());
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}