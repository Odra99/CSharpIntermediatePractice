namespace C_IntermediatePractice;

public class StackOverFlowPost
{
    public string Title { get; set; }
    public string Content { get; set; }
    public int Upvotes { get; private set; }
    public int Downvotes { get; private set; }

    public StackOverFlowPost(string title, string content)
    {
        Title = title;
        Content = content;
        Upvotes = 0;
        Downvotes = 0;
    }

    public void Upvote()
    {
        Upvotes++;
    }

    public void Downvote()
    {
        Downvotes++;
    }

    public int GetScore()
    {
        return Upvotes - Downvotes;
    }

}