namespace OOP_Database;

public class TruckProvider : TransportBase
{
    public TruckProvider(decimal rate, double speed)
    {
        Speed =  speed;
        BaseRate = rate;  
    }

    public override (decimal, double) Calculate(double distance, double weight)
    {
        // //Скорость зависит от расстояния
        // //(каждые 500 км скорость падает на 10 км/ч из-за усталости водителя,
        // //но не ниже 40 км/ч).
        // var cost=0m;
        // var hours=0.0;
        // var temp=distance;        
        //
        // if (distance >= 500)
        // {
        //     hours += 500 / Speed;
        //     Speed -= 10;
        //     temp -= 500;
        // }
        // if (Speed <= 40) return (cost, hours);
        // return (cost, hours);
        return (0m, 0.0);
    }

    public override string ToString()
    {
        return $"Speed: {Speed} m/h \nType of transport is Truck ";
    }
}