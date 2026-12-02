using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Services;

var builder = WebApplication.CreateBuilder(args);

// Controladores da API (a validação dos campos é feita manualmente em cada rota)
builder.Services.AddControllers(opcoes =>
{
    opcoes.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Sessão com tempo de expiração (30 minutos sem uso)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opcoes =>
{
    opcoes.IdleTimeout = TimeSpan.FromMinutes(30);
    opcoes.Cookie.HttpOnly = true;
    opcoes.Cookie.IsEssential = true;
});

// Conexão com o banco e serviços
builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddSingleton<ServicoCriptografia>();
builder.Services.AddSingleton<RegraAgendamento>();

var app = builder.Build();

// A tela inicial do sistema é a de login
var arquivoInicial = new DefaultFilesOptions();
arquivoInicial.DefaultFileNames.Clear();
arquivoInicial.DefaultFileNames.Add("login.html");

app.UseDefaultFiles(arquivoInicial);
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllers();

app.Run();
