using FactoryMethod.Application;
using FactoryMethod.Infrastructure;
using Microsoft.OpenApi;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(IPAddress.Loopback, 5291);
    options.Listen(IPAddress.Loopback, 5292);
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Factory Method - Hotel Room Billing API",
        Version = "v1",
        Description = "API de diárias e consumos hoteleros usando o padrão Factory Method."
    });
});

var mongoOptions = builder.Configuration.GetSection("MongoDB").Get<MongoDbOptions>() ?? new MongoDbOptions();
builder.Services.AddSingleton(mongoOptions);
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddSingleton<IRoomRepository, MongoRoomRepository>();
builder.Services.AddSingleton<IStayRepository, MongoStayRepository>();
builder.Services.AddSingleton<IProductRepository, MongoProductRepository>();
builder.Services.AddSingleton<IChargeRepository, MongoChargeRepository>();
builder.Services.AddSingleton<HotelBillingService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Connection.LocalPort == 5291)
    {
        if (HttpMethods.IsGet(context.Request.Method) && context.Request.Path == "/health")
        {
            await context.Response.WriteAsJsonAsync(new { status = "healthy" });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Factory Method API v1");
        options.RoutePrefix = "swagger";
    });
}

app.MapControllers();

app.Run();
