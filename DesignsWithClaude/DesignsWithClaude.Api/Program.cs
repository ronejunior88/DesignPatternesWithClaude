var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => TypedResults.Ok(new { status = "healthy" }))
    .WithName("HealthCheck")
    .WithSummary("Verifica se a API está disponível")
    .WithTags("Health")
    .Produces(StatusCodes.Status200OK);

app.Run();
