using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using SchoolProject.Infrustructure.Data;
using SchoolProject.Infrustructure;
using SchoolProject.Service;
using SchoolProject.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SchoolProject API", Version = "v1" }));

//Connection to sql server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbcontext")));

#region dependencies Injection
builder.Services.AddInfrastructureDependencies().AddServicesDependencies()
    .AddCoreDependencies();

#endregion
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
// Learning Git and GitHub