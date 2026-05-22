namespace C_IntermediatePractice;

public abstract class DBConnection
{
    private string _connectionString;
    private TimeSpan _timeout;

    public DBConnection(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException("Connection string cannot be null or empty.");
        }
        _connectionString = connectionString;
    }

    public abstract void Connect();

    public abstract void Disconnect();
}