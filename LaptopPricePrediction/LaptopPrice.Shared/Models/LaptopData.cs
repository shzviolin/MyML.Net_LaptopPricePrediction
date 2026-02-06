namespace LaptopPrice.Shared.Models;

public class LaptopData
{
    public string Cpu { get; set; }
    public float CpuSpeed { get; set; }
    public string Gpu { get; set; }
    public string RamType { get; set; }
    public float RamGb { get; set; }
    public float ScreenSize { get; set; }
    public float StorageGb { get; set; }
    public bool IsSSD { get; set; }
    public float Weight { get; set; }
}