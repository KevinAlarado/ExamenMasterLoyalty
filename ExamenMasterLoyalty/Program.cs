using Microsoft.EntityFrameworkCore;
using MasterLoyaltyModel.DBContext;
using MasterLoyaltyData;
using MasterLoyaltyBusiness;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddControllers();



builder.Services.AddDbContext<MasterLoyaltyContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MasterLoyalty")));


builder.Services.AddDataLayer();
builder.Services.AddBusinessLayer();

var app = builder.Build();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Master Loyalty API v1");
    });
}



app.UseCors("AngularPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
