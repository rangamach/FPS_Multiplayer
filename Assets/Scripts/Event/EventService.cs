public class EventService
{
    public EventController OnHealthChange { get; private set; }
    public EventController OnTakeDamage { get;private set; }
    
    public EventService()
    {
        OnHealthChange = new EventController();
        OnTakeDamage = new EventController();
    }
}
