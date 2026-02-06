using LaptopPrice.Api.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace LaptopPrice.Api.ML;

public class ModelTrainer
{
    private readonly MLContext _mlContext;

    public ModelTrainer()
    {
        _mlContext = new MLContext(seed: 1);
    }

    public void TrainAndSave(string csvPath, string modelPath)
    {
        // 1. Load CSV
        var data = _mlContext.Data.LoadFromTextFile<LaptopData>(
            csvPath,
            hasHeader: true,
            separatorChar: ',');

        // 2. Split
        var split = _mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

        // 3. Pipeline
        var pipeline = _mlContext.Transforms
            .Categorical.OneHotEncoding(new[]
            {
                new InputOutputColumnPair("CpuEncoded", "Cpu"),
                new InputOutputColumnPair("GpuEncoded", "Gpu"),
                new InputOutputColumnPair("RamTypeEncoded", "RamType"),
            })

    .Append(_mlContext.Transforms.Conversion.ConvertType(
        outputColumnName: "IsSSD_Float",
        inputColumnName: "IsSSD",
        outputKind: DataKind.Single))

    .Append(_mlContext.Transforms.Concatenate(
        "Features",
        "CpuEncoded",
        "GpuEncoded",
        "RamTypeEncoded",
        "CpuSpeed",
        "RamGb",
        "ScreenSize",
        "StorageGb",
        "IsSSD_Float",
        "Weight"))

    .Append(_mlContext.Regression.Trainers.FastTree());


        // 4. Train
        var model = pipeline.Fit(split.TrainSet);

        // 5. Evaluate
        var predictions = model.Transform(split.TestSet);
        var metrics = _mlContext.Regression.Evaluate(predictions);

        Console.WriteLine($"R2: {metrics.RSquared}");
        Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError}");

        // 6. Save
        _mlContext.Model.Save(model, data.Schema, modelPath);
    }
}
