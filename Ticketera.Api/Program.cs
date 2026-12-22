using Microsoft.EntityFrameworkCore;
using Ticketera.Api.Data;
using Ticketera.Api.Services;
using Ticketera.Api.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TicketeraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Ticketera")));

builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualSimulado>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddExceptionHandler<ReglaNegocioExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
