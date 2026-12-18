namespace Core.Observer;

public class ActionObserver : IObserver
{
    private readonly Action _action;
    public ActionObserver(Action action) => _action = action;
    public void Update() => _action();
}
