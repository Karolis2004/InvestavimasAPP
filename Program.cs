using Investavimas.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var isMalformed = context.ModelState.Keys.Any(key => key == "" || key.StartsWith('$'));
            var status = isMalformed ? StatusCodes.Status400BadRequest : StatusCodes.Status422UnprocessableEntity;

            var problem = new ValidationProblemDetails(context.ModelState)
            {
                Status = status,
                Title = isMalformed ? "Neteisingas užklausos formatas." : "Duomenų validacijos klaida."
            };
            return new ObjectResult(problem) { StatusCode = status };
        };
    });

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
