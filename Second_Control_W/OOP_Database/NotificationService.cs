using OOP_Database;
namespace OOP_Database;

public class NotificationService
{
    private Dictionary<SenderType, ISender> _senders;

    public NotificationService(List<ISender> senders)
    {
        _senders = new Dictionary<SenderType, ISender>();
        for (int i = 0; i < senders.Count; i++)
        {
            var sender = senders[i];
            if (sender != null)
            {
                _senders.Add(sender.Type, sender);
            }
        }
    }

    public void Notify(SenderType type, string message, string recipient)
    {
       Console.WriteLine($"Type of message: {type} \nMessage: {message} \nRecipient: {recipient}");
    }
}