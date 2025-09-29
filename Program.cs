using Api_Spotify_29_09_25.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração da conexão com o banco (verifique seu appsettings.json)
builder.Services.AddDbContext<SpotifyDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);

// Configurar CORS para permitir qualquer origem, método e header (ideal para desenvolvimento)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Adicionar controllers
builder.Services.AddControllers();

// Swagger (opcional, mas recomendado para testes)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

// Middleware de desenvolvimento - Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Servir arquivos estáticos da pasta wwwroot (para arquivos mp3, imagens, etc)
app.UseStaticFiles();

// Aplicar política CORS
app.UseCors("PermitirTudo");

app.UseAuthorization();

app.MapControllers();

app.Run();


builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseStaticFiles();
app.UseCors("PermitirTudo"); // ATIVE O CORS AQUI
app.UseAuthorization();
app.MapControllers();
app.Run();

