namespace AutoCatalog.Models;

public class Car
{
    public Guid Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public List<Body> Bodies { get; set; }
    public List<Generation> Generations { get; set; }
    
}