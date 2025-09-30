using MyVectorStore.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configura DI, DbContext, clientes e serviços da aplicação
builder.Services.AddApplicationServices(builder.Configuration);

// Habilita Controllers (em vez de Minimal APIs)
builder.Services.AddControllers();

var app = builder.Build();

// Usa Controllers com rotas convencionais/atributos
app.MapControllers();

app.Run();
