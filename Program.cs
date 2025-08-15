using InsuranceAPI.Data;
using Microsoft.EntityFrameworkCore;
using InsuranceAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<InsuranceDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Insurance")));


// Add services to the container.




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
