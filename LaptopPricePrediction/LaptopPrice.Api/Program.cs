using LaptopPrice.Api.ML;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<PricePredictionService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy => policy
            .WithOrigins("http://localhost:7001")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();


app.UseCors("AllowBlazor");


//var trainer = new ModelTrainer();

//trainer.TrainAndSave(
//    "Data/laptops.csv",
//    "MLModels/laptop_price_model.zip"
//);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
