namespace C_IntermediatePractice;

public interface IWorkflow
{
    void Execute();
}

public class WorkflowEngine
{

    private List<IWorkflow> _workflows;

    public WorkflowEngine()
    {
        _workflows = new List<IWorkflow>();
    }
    public void Run()
    {
        foreach (var workflow in _workflows)
        {
            workflow.Execute();
        }
    }

    public void AddWorkflow(IWorkflow workflow)
    {
        if(workflow == null)
        {
            throw new ArgumentNullException(nameof(workflow), "Workflow cannot be null.");
        }
        _workflows.Add(workflow);
    }


}

public class WorkflowA : IWorkflow
{
    public void Execute()
    {
        Console.WriteLine("Executing Workflow A");
    }
}

public class WorkflowB : IWorkflow
{
    public void Execute()
    {
        Console.WriteLine("Executing Workflow B");
    }
}

public class WorkflowC : IWorkflow
{
    public void Execute()
    {
        Console.WriteLine("Executing Workflow C");
    }
}