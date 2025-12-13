namespace OOP_Database;

public class AirProvider : TransportBase
{
    public AirProvider(decimal rate, double speed)
    {
        BaseRate = rate;
        Speed = speed;
    }
    
    public override (decimal, double) Calculate(double distance, double weight)
    {
        //Если вес > 50 кг, добавляется налог за перегруз (+20% к стоимости)
        // cost and hours
        var hours = distance / Speed;
        var cost = (decimal)hours * BaseRate ;
        if (weight > 50)
            return (cost * 1.2m, hours);
        return (cost, hours);
    }

    public override string ToString()
    {
       return $"Speed: {Speed} m/h \nType of transport is Plane ";
    }
}