namespace C_IntermediatePractice;

public class DBCommand
{
    private string _commandText;
    private DBConnection _dBConnection;

    public DBCommand(DBConnection dBConnection, string commandText)
    {
        if(dBConnection == null)
        {
            throw new ArgumentNullException(nameof(dBConnection), "DBConnection cannot be null.");
        }
        if (string.IsNullOrEmpty(commandText))
        {
            throw new ArgumentException("Command text cannot be null or empty.");
        }
        _commandText = commandText;
        _dBConnection = dBConnection;
    }

    public void Execute()
    {
        _dBConnection.Connect();
        Console.WriteLine($"Executing command: {_commandText}");
        _dBConnection.Disconnect();
    }
}