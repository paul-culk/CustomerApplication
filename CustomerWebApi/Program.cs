using CustomerApi.Repositories;
using CustomerWebApi.Data;
using CustomerWebApi.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Configuration;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    //.Enrich.FromLogContext()
    //.Enrich.WithMachineName()
    //.Enrich.WithProcessId()
    //.Enrich.WithThreadId()
    //.WriteTo.Console()
    //.WriteTo.File(
    //    path: "logs/app-.log",
    //    rollingInterval: RollingInterval.Day,
    //    retainedFileCountLimit: 14,
    //    shared: true,
    //    flushToDiskInterval: TimeSpan.FromSeconds(1))
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// PostgreSQL + EF Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));


// Repository DI
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

var app = builder.Build();

////// Apply migrations automatically in dev (optional)
////using (var scope = app.Services.CreateScope())
////{
////    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
////    db.Database.Migrate();
////}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    //app.MapSwaggerUI();
    
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
