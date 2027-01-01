namespace coursework.Services;

// Shares the search text between the search bar at the top and the Students page.
public class SearchState
{
    public string Text { get; private set; } = "";

    public event Action? Changed;

    public void Update(string text)
    {
        Text = text;
        Changed?.Invoke();
    }
}
