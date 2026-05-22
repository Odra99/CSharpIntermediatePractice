
using C_IntermediatePractice;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Intermediate Practice");
        Console.WriteLine("Select an exercise:");
        Console.WriteLine("1. Stop Watch Exercise");
        Console.WriteLine("2. Stack OverFlow Post Exercise");
        Console.WriteLine("3. Stack Exercise - LIFO");
        Console.WriteLine("4. DB Exercise - Polymorphism");
        Console.WriteLine("5. Workflow Exercise - Interfaces and Polymorphism");
        string? option = Console.ReadLine();

        if (option != null && int.TryParse(option, out int optionNumber))
        {

            switch (optionNumber)
            {
                case 1:
                    StopWatchExercise stopWatchExercise = new StopWatchExercise();
                    Console.WriteLine("Stopwatch Exercise");
                    Console.WriteLine("Press Enter to start the stopwatch...");
                    Console.ReadLine();
                    stopWatchExercise.Start();
                    Console.WriteLine("Stopwatch started. Press Enter to stop it...");
                    Console.ReadLine();
                    stopWatchExercise.Stop();
                    TimeSpan elapsedTime = stopWatchExercise.GetElapsedTime();
                    Console.WriteLine($"Elapsed Time: {elapsedTime}");
                    break;
                case 2:                    
                    Console.WriteLine("Stack Overflow Post Exercise");
                    Console.WriteLine("Enter the title of the post:");
                    string? title = Console.ReadLine();
                    Console.WriteLine("Enter the description of the post:");
                    string? description = Console.ReadLine();
                    StackOverFlowPost stackOverFlowPost = new StackOverFlowPost(title ?? "Untitled", description ?? "No description");
                    Console.WriteLine("Post created successfully!");
                    Console.WriteLine($"For upvotes write 'u' and for downvotes write 'd'. Press Enter to finish voting.");
                    while (true)
                    {
                        string? input = Console.ReadLine();
                        if (string.IsNullOrEmpty(input))
                            break;
                        if (input.Equals("u", StringComparison.CurrentCultureIgnoreCase))
                            stackOverFlowPost.Upvote();
                        else if (input.Equals("d", StringComparison.CurrentCultureIgnoreCase))
                            stackOverFlowPost.Downvote();
                        else
                            Console.WriteLine("Invalid input. Please enter 'u' for upvote, 'd' for downvote, or press Enter to finish.");
                    }
                    Console.WriteLine($"Score: {stackOverFlowPost.GetScore()}");
                    break;
                case 3:
                    Console.WriteLine("Stack Exercise - LIFO");
                    var stack = new Stack();
                    stack.Push(1);
                    stack.Push(2);
                    stack.Push(3);

                    Console.WriteLine($"Popped item: {stack.Pop()}"); // Should print 3
                    Console.WriteLine($"Popped item: {stack.Pop()}"); // Should print 2
                    stack.Clear();
                    Console.WriteLine($"Popped item: {stack.Pop()}"); // Should throw an exception since the stack is empty
                    break;
                case 4:
                    Console.WriteLine("DB Exercise - Polymorphism");
                    DBConnection sqlConnection = new SQLConnection("Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;");
                    DBCommand sqlCommand = new DBCommand(sqlConnection, "SELECT * FROM Users");
                    sqlCommand.Execute();
                    DBConnection oracleConnection = new OracleConnection("Data Source=myOracleDB;User Id=myUsername;Password=myPassword;");
                    DBCommand oracleCommand = new DBCommand(oracleConnection, "SELECT * FROM Employees");
                    oracleCommand.Execute();
                    break;
                case 5:
                    Console.WriteLine("Workflow Exercise");
                    WorkflowEngine workflowEngine = new WorkflowEngine();
                    workflowEngine.AddWorkflow(new WorkflowA());
                    workflowEngine.AddWorkflow(new WorkflowB());
                    workflowEngine.AddWorkflow(new WorkflowC());
                    workflowEngine.Run();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please select a valid exercise.");
                    break;
            }
        }
    }
}
