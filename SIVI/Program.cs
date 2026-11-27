using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Services;

var builder = WebApplication.CreateBuilder(args);

// Páginas Razor.
builder.Services.AddRazorPages();

// Banco de dados: a string de conexão "SIVI" fica no appsettings.json.
builder.Services.AddDbContext<SiviContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("SIVI")));

// Serviços com a regra de negócio. O ASP.NET entrega uma instância
// para cada página que pedir no construtor (injeção de dependência).
builder.Services.AddScoped<BuscaService>();
builder.Services.AddScoped<ComparacaoService>();

var app = builder.Build();

// Na primeira execução, grava o cenário de teste do TP3 no banco.
using (var escopo = app.Services.CreateScope())
{
    SiviContext contexto = escopo.ServiceProvider.GetRequiredService<SiviContext>();

    bool bancoCriado;
    try
    {
        bancoCriado = contexto.Database.GetAppliedMigrations().Any();
    }
    catch
    {
        bancoCriado = false;
    }

    if (!bancoCriado)
    {
        throw new InvalidOperationException(
            "O banco ainda não foi criado. No Console do Gerenciador de Pacotes, " +
            "rode Add-Migration Inicial e depois Update-Database.");
    }

    DadosIniciais.Popular(contexto);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
