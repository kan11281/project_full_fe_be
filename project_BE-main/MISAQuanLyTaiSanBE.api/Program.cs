using Dapper;
using MISA.Core.Services;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;
using MISAQuanLyTaiSan.Infrastructure.Respository;
using MISAQuanLyTaiSan.Infrastructure.TypeHandlers;

var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new GuidTypeHandler());
// Add services to the container.
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetService, AssetService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
