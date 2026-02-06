using LaptopPrice.Api.ML;
using LaptopPrice.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaptopPrice.Api.Controllers;

[ApiController]
[Route("api/predict")]
public class PredictController : ControllerBase
{
    private readonly PricePredictionService _service;

    public PredictController(PricePredictionService service)
    {
        _service = service;
    }

    [HttpPost]
    public ActionResult<float> Predict(LaptopData data)
    {
        var price = _service.Predict(data);
        return Ok(price);
    }
}