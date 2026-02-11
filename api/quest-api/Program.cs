using Microsoft.EntityFrameworkCore;
using quest_api.Data;
using quest_api.Models;
using quest_api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Quest")));
builder.Services.AddScoped<IQuestServices, QuestServices>();
builder.Services.AddScoped<IPlayerServices, PlayerServices>();
builder.AddQuestDb();
builder.AddPlayerDb();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MigrateDatabase();
app.UseHttpsRedirection();
app.UseCors("AllowReact");
app.MapControllers();


app.Run();