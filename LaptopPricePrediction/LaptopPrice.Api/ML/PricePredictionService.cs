using LaptopPrice.Api.Models;
using Microsoft.ML;

namespace LaptopPrice.Api.ML;

public class PricePredictionService
{
    private readonly PredictionEngine<LaptopData, LaptopPricePrediction> _engine;

    public PricePredictionService()
    {
        var mlContext = new MLContext();
        var model = mlContext.Model.Load(
            "MLModels/laptop_price_model.zip",
            out _);

        _engine = mlContext.Model.CreatePredictionEngine<LaptopData, LaptopPricePrediction>(model);
    }

    public float Predict(LaptopData data)
    {
        return _engine.Predict(data).Price;
    }
}
