using Dapper;
using MISA.Core.Services;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;
using MISAQuanLyTaiSan.Core.Services;
using MISAQuanLyTaiSan.Infrastructure.Respository;
using MISAQuanLyTaiSan.Infrastructure.TypeHandlers;


var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new GuidTypeHandler());

// 1. Thêm dịch vụ CORS vào Container
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      builder =>
                      {
                         
                          builder.WithOrigins(
                                              "http://localhost:5173"
                                              )
                                 .AllowAnyHeader() // Cho phép tất cả các header
                                 .AllowAnyMethod(); // Cho phép các phương thức GET, POST, PUT, DELETE
                      });
});
// Add services to the container.
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetService, AssetService>();

builder.Services.AddScoped<IAssetTypeRepository, AssetTypeRepository>();
builder.Services.AddScoped<IAssetTypeService, AssetTypeService>();

builder.Services.AddScoped<IBaseService<AssetType, AssetTypeDto>, AssetTypeService>();

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(MyAllowSpecificOrigins);
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
