public interface IBeverage
{
    double GetCost();
    string GetDescription();
 }

public class Smoothy : IBeverage
{
 public double GetCost()
 {
     return 20.0;
  } 
  public string GetDescription()
  {
      return "Smoothy of heavenly delight, something you not only want BUT NEED";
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
    public MilkDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost()
    {
        return base.GetCost() + 5.0;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", with milk of devine angelness";
    }
}

public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage){}
    public override double GetCost()
    {
        return base.GetCost() + 0.0;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", with sugar that was hasrvested by angels from the heaven above";
    }


}

public class BitterChocolateDecorator : BeverageDecorator
{
    public BitterChocolateDecorator(IBeverage beverage) : base(beverage) { }
    public override double GetCost()
    {
        return base.GetCost() + 7.5;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", with bitter chocolate from that one very popular song from PJSekai";
    }
}

class Program

{

    static void Main(string[] args)

    {
        



        IBeverage beverage = new Smoothy();

        beverage = new MilkDecorator(beverage);
        beverage = new SugarDecorator(beverage);
        beverage = new BitterChocolateDecorator(beverage);

        

        beverage.GetCost();
        Console.WriteLine($"Description: {beverage.GetDescription()}");
        Console.WriteLine($"Total Cost: {beverage.GetCost()}");
       

    }

}