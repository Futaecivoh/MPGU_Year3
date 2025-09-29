public class Sensor
{
    public string Id { get; set; }
    public bool Active { get; set; }
    public Sensor(string id, bool active)
    {
        Id = id;
        Active = active;
    }

    public void Activate()
    {
        Active = true;
    }
    public void Deactivate()
    {
        Active = false;
    }
    public void Info()
    {

    }

    public string Id
    {
        if(Id == null)
        {
            throw new ArgumentException(GroupIsEmpty);
        }
    }

    private string id;
    private bool active;
    private const string GroupIsEmpty = "Id не может быть пустым, умник";
   
}