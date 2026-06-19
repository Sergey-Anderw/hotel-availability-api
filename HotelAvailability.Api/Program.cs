using HotelAvailability.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplicationServices();

var app = builder.Build();

app.Run();

public partial class Program;
