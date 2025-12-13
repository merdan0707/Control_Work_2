using OOP_Database;
namespace OOP_Database;


public class SmsSender: SenderBase
{
    public SmsSender()
    {
        Type =  SenderType.Sms;
    }
    
    public override void Send(string message, string recipient)
    {
        if (Validate(message))
            Console.WriteLine($"Recipient: {recipient}\n Message: {message}\n");
        else
        {
            var result = message.Substring(0, 140);
            Console.WriteLine($"Recipient: {recipient}\n Message: {result}\n");
        }
            
    }
    
    public override bool Validate(string message)
    {
        if (message.Length<=140) 
            return true;
        else 
            return false;
    }
}