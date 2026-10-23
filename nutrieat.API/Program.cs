using nutrieat.API.src.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.AddApiConfig()
.AddSwaggerConfig()
.AddDbContextConfig()
.AddOpenAPIConfig()
.AddIdentityConfig()
.AddHealthControllerConfig()
.AddCorsConfig();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("Development");
}

app.MapGet("/", () =>
{
    return new Dictionary<string, string>
    {
        {"message", "Acces /swagger to more informations"}
    };
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
