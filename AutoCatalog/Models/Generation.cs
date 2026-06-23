namespace AutoCatalog.Models;

public class Generation
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Trim> Trims { get; set; }
}