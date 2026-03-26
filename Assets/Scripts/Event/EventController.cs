using System;

public class EventController
{
    public event Action baseEvent;

    public void InvokeEvent() => this.baseEvent?.Invoke();
    public void AddListener(Action listener) => this.baseEvent += listener;
    public void RemoveListener(Action listener) => this.baseEvent -= listener;
}
