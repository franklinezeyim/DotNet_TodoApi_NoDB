using TodoApi.Endpoints;


// program.cs
var builder = WebApplication.CreateBuilder(args);


// builder.Services.AddEndpointsApiExplorer();
builder.Services.AddValidation();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

app.MapTodosEndpoints();

app.Run();