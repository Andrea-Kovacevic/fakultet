using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Observer;
public class ActionObserver : IObserver
{
    private readonly Action _action;
    public ActionObserver(Action action) => _action = action;
    public void Update() => _action();
}
