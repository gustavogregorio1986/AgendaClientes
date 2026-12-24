using AgendaClientes.API.Configuration;
using AgendaClientes.API.Data;
using AgendaClientes.Application.Services;
using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Infrastructure.Data;
using AgendaClientes.Infrastructure.Repositories;
using AgendaClientes.Repository;
using AgendaClientes.Repository.Interfaces;
using AgendaClientes.Repository.Repositories;
using AgendaClientes.Service;
using AgendaClientes.Service.Gemini;
using AgendaClientes.Services;
using AgendaClientes.Services.Interfaces;
using AgendaClientes.Services.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Service;
using System.Text.Json.Serialization;




var builder = WebApplication.CreateBuilder(args);

const string FrontPolicy = "AllowFrontend";

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddDbContext<AgendaClientesDbContext>(options =>
    options.UseSqlServer(connectionString));



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });


builder.Services.AddCors(options =>
{
    options.AddPolicy(name: FrontPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:4200") // ajuste para a URL do seu front
              .AllowAnyHeader()
              .AllowAnyMethod();
        // .AllowCredentials(); // use apenas se enviar cookies ou credenciais específicas
    });
});
//repository
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IEnderecoRepository, EnderecoRepository>();
builder.Services.AddScoped<ITelefoneRepository, TelefoneRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
builder.Services.AddScoped<IEventoAgendaProcessadoRepository, EventoAgendaProcessadoRepository>();
//Service 
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IEnderecoService, EnderecoService>();
builder.Services.AddScoped<ITelefoneService, TelefoneService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ViaCepService, ViaCepService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();
builder.Services.AddScoped<IGeminiService, GeminiService>();
builder.Services.AddScoped<IEventoAgendaIdempotenciaService, EventoAgendaIdempotenciaService>();

builder.Services.Configure<GeminiOptions>(
    builder.Configuration.GetSection("Gemini"));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AgendaClientesDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = async context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            mensagem = "Não autorizo usar o CRUD quando não está autenticado no endpoint."
        });
    };

    options.Events.OnRedirectToAccessDenied = async context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            mensagem = "Não autorizo usar o CRUD sem permissão neste endpoint."
        });
    };
});

builder.Services.AddHttpClient("ViaCep", client =>
{
    client.BaseAddress = new Uri("https://viacep.com.br/ws/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AgendaClientesDbContext>();
    await db.Database.EnsureCreatedAsync();
    await IdentitySeed.SeedRolesAndAdminAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseCors(FrontPolicy);

app.MapControllers();

app.Run();
