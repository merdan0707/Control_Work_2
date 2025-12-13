using System.ComponentModel.Design;
using OOP_Database;
namespace OOP_Database;

public class EmailSender: SenderBase
{
    public EmailSender()
    {
       Type =  SenderType.Email;
    }
    
    public override void Send(string message, string recipient)
    {
        if (Validate(recipient))
            Console.WriteLine($"Recipient: {recipient}\n Message: {message}\n");
        else 
            throw new Exception("Email sent to...");
    }
    
    public override bool Validate(string recipient)
    {
        if (recipient.Contains("@"))
            return true;
        else
            return false; 
    }
}