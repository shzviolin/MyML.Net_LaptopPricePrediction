using Microsoft.ML.Data;
using System.ComponentModel.DataAnnotations;

namespace LaptopPrice.Api.Models;

public class LaptopData
{
    [Required(ErrorMessage = "CPU is required")]
    [LoadColumn(0)] public string Cpu { get; set; } = string.Empty;

    [Range(0.5, 6.0, ErrorMessage = "CPU Speed must be between 0.5 and 6 GHz")]
    [LoadColumn(1)] public float CpuSpeed { get; set; }

    [Required(ErrorMessage = "GPU is required")]
    [LoadColumn(2)] public string Gpu { get; set; } = string.Empty;

    [Required(ErrorMessage = "RAM Type is required")]
    [LoadColumn(3)] public string RamType { get; set; } = string.Empty;

    [Range(2, 128, ErrorMessage = "RAM must be between 2 and 128 GB")]
    [LoadColumn(4)] public float RamGb { get; set; }

    [Range(10, 20, ErrorMessage = "Screen size must be between 10 and 20 inches")]
    [LoadColumn(5)] public float ScreenSize { get; set; }

    [Range(64, 4000, ErrorMessage = "Storage must be between 64 and 4000 GB")]
    [LoadColumn(6)] public float StorageGb { get; set; }
    [LoadColumn(7)] public bool IsSSD { get; set; }

    [Range(0.5, 7.0, ErrorMessage = "Weight must be between 0.5 and 7 kg")]
    [LoadColumn(8)] public float Weight { get; set; }

    [LoadColumn(9), ColumnName("Label")]
    public float Price { get; set; }
}