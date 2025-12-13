using OOP_Database;
namespace OOP_Database;

public interface ISender
{
    SenderType Type { get; }
    void Send (string message, string recipient);
    bool Validate (string recipient);
}