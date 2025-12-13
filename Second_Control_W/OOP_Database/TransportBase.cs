namespace OOP_Database;

public abstract class TransportBase : ITransportProvider
{
    public decimal BaseRate { get; set; }
    public double Speed { get; set; }

    public abstract (decimal, double) Calculate(double distance, double weight);

    public abstract string ToString();
}