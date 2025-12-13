namespace OOP_Database;

public interface ITransportProvider
{
    (decimal, double) Calculate(double distance, double weight);
}