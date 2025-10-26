namespace EmployeeManagementApp;

public class Developer : Employee
{
    public Developer(string name, decimal salary) : base(name, salary) { }

    public override decimal CalculateBonus() => Salary * 0.1m;
}