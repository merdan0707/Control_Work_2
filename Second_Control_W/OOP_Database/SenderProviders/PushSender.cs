using OOP_Database;
namespace OOP_Database;

public class PushSender: SenderBase
{
    public PushSender()
    {
        Type = SenderType.Push;
    }
    
    public override void Send(string message, string recipient)
    {
        Console.WriteLine($"to: {recipient}\n data: {message}");
    }
    
    public override bool Validate(string recipient)
    {
        return true;
    }
}