using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IBeverage
{
    double GetCost();
    string GetDescription();
}
public class CoffeeBeverage : IBeverage
{
    public double GetCost()
    {
        return 5.0;
    }
    public string GetDescription()
    {
        return "Coffee";
    }
}
public class TeaBeverage : IBeverage
{
    public double GetCost()
    {
        return 4.0;
    }
    public string GetDescription()
    {
        return "Tea";
    }
}
public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;
    public BeverageDecorator(IBeverage beverage)
    {
        _beverage = beverage;
    }
    public virtual double GetCost()
    {
        return _beverage.GetCost();
    }
    public virtual string GetDescription()
    {
        return _beverage.GetDescription();
    }
}
public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.2;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + " with milk";
    }
}
public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.1;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", then adding sugar";
    }
}
public class ChocolateDecorator : BeverageDecorator
{
    public ChocolateDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.2;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", add chocolate";
    }
}
class Program
{
    static void Main(string[] args)
    {
        IBeverage coffee = new CoffeeBeverage();
        Console.WriteLine($"{coffee.GetDescription()}  || Cost: {coffee.GetCost()}");
        coffee = new ChocolateDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()}  || Cost: {coffee.GetCost()}");
        coffee = new MilkDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} || Cost: {coffee.GetCost()}");

        IBeverage tea = new TeaBeverage();
        Console.WriteLine($"{tea.GetDescription()}  || Cost: {tea.GetCost()}");
    }
}