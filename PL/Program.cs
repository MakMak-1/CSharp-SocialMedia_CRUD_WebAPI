using BLL.Interfaces;
using BLL.Services;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using PL.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();

// Swagger 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DATABASE CONFIGURATION (DAL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SocialNetworkContext>(options =>
    options.UseSqlServer(connectionString));

// DEPENDENCY INJECTION 
// Register DAL
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register BLL
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IFriendshipService, FriendshipService>();

var app = builder.Build();

// THE PIPELINE
app.UseSwagger();
app.UseSwaggerUI();


// Register our Custom Middleware BEFORE Controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();