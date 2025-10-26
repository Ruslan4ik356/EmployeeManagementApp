namespace EmployeeManagementApp;

public class Manager : Employee, IReportable
{
    public Manager(string name, decimal salary) : base(name, salary) { }

    public override decimal CalculateBonus() => Salary * 0.2m;

    public string GenerateReport() =>
        $"Manager Report: {Name}, Salary: {Salary:C}, Bonus: {CalculateBonus():C}";
}