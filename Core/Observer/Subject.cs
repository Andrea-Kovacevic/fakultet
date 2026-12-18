namespace Core.Observer;

public class Subject
{
    private readonly List<IObserver> _observers = new();

    public void Subscribe(IObserver observer)
    {
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer) => _observers.Remove(observer);

    public void NotifyObservers()
    {
        // kopija liste - posmatrac sme da se odjavi u toku obavestavanja
        foreach (var observer in _observers.ToList())
            observer.Update();
    }
}
