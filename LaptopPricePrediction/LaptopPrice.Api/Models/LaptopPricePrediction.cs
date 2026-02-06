using Microsoft.ML.Data;

namespace LaptopPrice.Api.Models;

public class LaptopPricePrediction
{
    [ColumnName("Score")]
    public float Price { get; set; }
}