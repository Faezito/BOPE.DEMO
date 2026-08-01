using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using Z5.API.Repository;
using Z5.API.Repository.Database;
using Z5.API.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IProducaoDapper>(x =>
{
    string strProv = "Microsoft.Data.SqlClient";

    string strConn =
        builder.Configuration
        .GetConnectionString("PRODUCAO")
        ?? throw new InvalidOperationException();

    DbProviderFactories.RegisterFactory(
        strProv,
        Microsoft.Data.SqlClient.SqlClientFactory.Instance);

    return new ProducaoDapper(
        strProv,
        strConn);
});

builder.Services.AddScoped<IBackupDapper>(x =>
{
    string strProv = "Microsoft.Data.SqlClient";

    string strConn =
        builder.Configuration
        .GetConnectionString("BACKUP")
        ?? throw new InvalidOperationException();

    DbProviderFactories.RegisterFactory(
        strProv,
        Microsoft.Data.SqlClient.SqlClientFactory.Instance);

    return new BackupDapper(
        strProv,
        strConn);
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var strConn = builder.Configuration.GetValue<string>("ConnectionStrings:BACKUP");

    if (string.IsNullOrWhiteSpace(strConn))
    {
        throw new InvalidOperationException(
            "A variável de ambiente para o banco de dados não está definida."
        );
    }

    options.UseSqlServer(strConn);
});

builder.Services.AddScoped<IDapper, DapperDatabase>(x =>
{
    string strProv = "Microsoft.Data.SqlClient";
    string strConn = builder.Configuration.GetValue<string>("ConnectionStrings:BACKUP");

    if (string.IsNullOrWhiteSpace(strConn))
    {
        throw new InvalidOperationException(
            "A variável de ambiente para o banco de dados não está definida."
        );
    }

    DbProviderFactories.RegisterFactory(strProv, Microsoft.Data.SqlClient.SqlClientFactory.Instance);
    return new DapperDatabase(strProv, strConn);
});

builder.Services.AddScoped<IBackupServices, BackupServices>();
builder.Services.AddScoped<IBackupRepository, BackupRepository>();
builder.Services.AddScoped<IProducaoRepository, ProducaoRepository>();

builder.Services.AddScoped<IGeminiServicos, GeminiServicos>();
builder.Services.AddScoped<IAPIsServicos, APIsServicos>();
builder.Services.AddScoped<IAPIsDataAccess, APIsDataAccess>();
builder.Services.AddScoped<IPessoaServices, PessoaServices>();
builder.Services.AddScoped<IPessoaInteressadaServices, PessoaInteressadaServices>();
builder.Services.AddScoped<IEnderecoServices, EnderecoServices>();
builder.Services.AddScoped(typeof(ICRUDGenerico<>), typeof(CRUDGenerico<>));

builder.Services.AddMemoryCache(); // serve para guardar os dados na memória

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();