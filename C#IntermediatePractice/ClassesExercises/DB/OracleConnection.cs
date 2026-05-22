namespace C_IntermediatePractice;

public class OracleConnection : DBConnection
{
    public OracleConnection(string connectionString) : base(connectionString)
    {
    }

    public override void Connect()
    {
        Console.WriteLine("Connecting to Oracle database...");
    }

    public override void Disconnect()
    {
        Console.WriteLine("Disconnecting from Oracle database...");
    }
}