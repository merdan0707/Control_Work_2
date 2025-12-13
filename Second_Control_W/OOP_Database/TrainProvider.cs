namespace OOP_Database;

public class TrainProvider : TransportBase
{
    public TrainProvider(decimal rate, double speed)
    {
        BaseRate = rate;
        Speed = speed;
    }

    public override (decimal, double) Calculate(double distance, double weight)
    {
        var hours = distance / Speed;
        var cost = (decimal)hours *  BaseRate ;
        return (cost, hours);
    }

    public override string ToString()
    {
        return $"Speed: {Speed} m/h \nType of transport is Train ";
    }
}