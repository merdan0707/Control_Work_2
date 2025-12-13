using OOP_Database;
namespace OOP_Database;

public static class SenderExtensions
{
    public static void Broadcast(this ISender sender, string msq, List<string> recipients)
    {
        for (int i=0; i<recipients.Count; i++)
        {
            Console.WriteLine($"Recipient: {recipients[i]} \nMessage:{msq}");
        }
    }
}