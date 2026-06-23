using System.ComponentModel.DataAnnotations;

namespace AutoCatalog.Models;

public class Trim
{
    public Guid Id { get; set; }
    [Required] 
    public string Name { get; set; } = null!;
    public int? Hp { get; set; }
    public int? Torque { get; set; }
    public int? FcUrban { get; set; }
    public int? FcExtraUrban { get; set; }
    public int? FcCombined { get; set; }
    public string? FuelType { get; set; }
    public int? AccelerationKm { get; set; }
    public int? AccelerationM { get; set; }
    public int? MaximumSpeed { get; set; }
    public string? EngineCode { get; set; }
}