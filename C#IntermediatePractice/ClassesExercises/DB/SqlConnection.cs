namespace C_IntermediatePractice;

public class SQLConnection : DBConnection
{
    public SQLConnection(string connectionString) : base(connectionString)
    {
    }

    public override void Connect()
    {
        Console.WriteLine("Connecting to SQL database...");
    }

    public override void Disconnect()
    {
        Console.WriteLine("Disconnecting from SQL database...");
    }
}