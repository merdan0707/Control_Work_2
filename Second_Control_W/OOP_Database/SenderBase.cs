using OOP_Database;
namespace OOP_Database;

public abstract class SenderBase : ISender
{
    protected string ApiKey;
    public SenderType Type { get; set; }

    public virtual void Send(string message, string recipient){}

    public virtual bool Validate(string recipient)
    {
        throw new NotImplementedException();
    }
}