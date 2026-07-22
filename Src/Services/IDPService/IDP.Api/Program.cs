using Asp.Versioning;
using Auth;
using IDP.Application.Command.User;
using IDP.Domain.IRepository.Command;
using IDP.Domain.IRepository.Query;
using IDP.Infra.Data;
using IDP.Infra.Repository;
using IDP.Infra.Repository.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UserCommand).Assembly));
builder.Services.AddScoped<IUserCommandRepository, UserRepository>();
builder.Services.AddScoped<IUserQueryRepository, UserQueryRepository>();
builder.Services.AddScoped<IOtpRedisRepository, OtpRedisRepository>();
builder.Services.AddDbContext<ShopQueryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QueryDBConnection")));
builder.Services.AddDbContext<ShopCommandDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CommandDBConnection")));
builder.Services.AddStackExchangeRedisCache(opition =>
{
    opition.Configuration = builder.Configuration.GetValue<string>("CashSetting:RedisUrl");
});
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1);
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version"));
})
.AddMvc() // This is needed for controllers
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddJwt(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
