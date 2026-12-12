using Microsoft.AspNetCore.Identity;
using nutrieat.dir.src.nutrieat.Api.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.AddApiConfig()
.AddSwaggerConfig()
.AddDbContextConfig()
.AddOpenAPIConfig()
.AddIdentityConfig()
.AddHealthControllerConfig()
.AddCorsConfig()
.AddExceptionHandlerConfig()
.AddGenerateTokenService()
.AddAuthDependence();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roles.RoleExistsAsync("Admin"))
    {
        var result = await roles.CreateAsync(new IdentityRole("Admin"));

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("Development");
}

app.MapGet("/", () => Results.Redirect("/swagger"));

app.UseHttpsRedirection();


app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
