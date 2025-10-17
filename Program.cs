using Microsoft.EntityFrameworkCore;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;
using Piece_Of_Art.Repo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContxt>(c => c.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
builder.Services.AddScoped(typeof(IGenricRepo<>), typeof(GenricRepo<>));
builder.Services.AddScoped<ICustomer, CustomerRepo>();
builder.Services.AddScoped<ICategory,CategoryRepo>();
builder.Services.AddScoped<IArtPieces,ArtPieceRepo>();
builder.Services.AddScoped<ILoyaltyCard,LoyaltyCardRepo>();
    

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
