

Manager manager = new Manager();
Developer dev = new Developer();

manager.Salary = 9000.0m;
dev.Salary = 7000.0m;

Console.WriteLine("Manager: ");
Console.WriteLine(manager.GenerateReport());

Console.WriteLine("Developer: ");
Console.WriteLine($"Salary: {dev.Salary}\nBonus: {dev.CalculateBonus()}\nTotal: {dev.Salary + dev.CalculateBonus()}");


abstract class Employee
{
    protected string name = "";
    protected decimal salary;
    public string Name
    {
        get { return name; }
        set
        {
            if (value != null)
            {
                name = value;
            }
        }
    }
    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value > 0m)
            {
                salary = value;
            }
        }
    }
    public abstract decimal CalculateBonus();
}

interface IReportable
{
    string GenerateReport();
}

class Manager : Employee, IReportable
{
    public override decimal CalculateBonus()
    {
        return salary * 0.2m;
    }

    public string GenerateReport()
    {
        return $"Salary: {salary}\nBonus: {CalculateBonus()}\nTotal: {salary + CalculateBonus()}";
    }
}

class Developer : Employee
{
    public override decimal CalculateBonus()
    {
        return salary * 0.1m;
    }
}



