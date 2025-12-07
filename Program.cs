//using Microsoft.Extensions.Options;
//using MongoDB.Driver;
//using WebApplication1.Models;
//using WebApplication1.Services;

//var builder = WebApplication.CreateBuilder(args);
//builder.Services.Configure<UserDataBaseSettings>(
//    builder.Configuration.GetSection(nameof(UserDataBaseSettings)));

//builder.Services.AddSingleton<IUserDataBaseSettings>(sp =>
//sp.GetRequiredService<IOptions<UserDataBaseSettings>>().Value);

//builder.Services.AddSingleton<IMongoClient>(s =>
//new MongoClient(builder.Configuration.GetValue<string>("UserDataBaseSettings:ConnectionString")));

//builder.Services.AddScoped<IUserServices, UserServices>();
//builder.Services.AddScoped<IProductServices, ProductServices>();
//// Add services to the container.

//builder.Services.AddControllers();
//// Configure CORS policy
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", builder =>
//    {
//        builder.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader();
//    });
//});

////app.UseCors("AllowAll");
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseCors("AllowAll");

//app.UseAuthorization();

//app.MapControllers();

//app.Run();



//using Microsoft.Extensions.Options;
//using MongoDB.Driver;
//using WebApplication1.Models;
//using WebApplication1.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Configuration for UserDataBaseSettings
//builder.Services.Configure<UserDataBaseSettings>(
//    builder.Configuration.GetSection(nameof(UserDataBaseSettings)));

//builder.Services.AddSingleton<IUserDataBaseSettings>(sp =>
//    sp.GetRequiredService<IOptions<UserDataBaseSettings>>().Value);

//// MongoDB client registration
//builder.Services.AddSingleton<IMongoClient>(s =>
//    new MongoClient(builder.Configuration.GetValue<string>("UserDataBaseSettings:ConnectionString")));

//// Register services
//builder.Services.AddScoped<IUserServices, UserServices>();
//builder.Services.AddScoped<IProductServices, ProductServices>();
//builder.Services.AddScoped<IFeedbackService, FeedbackService>(); // Registering FeedbackService

//// Add services to the container
//builder.Services.AddControllers();

//// Configure CORS policy
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", builder =>
//    {
//        builder.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader();
//    });
//});

//// Learn more about configuring Swagger/OpenAPI
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseCors("AllowAll");
//app.UseAuthorization();
//app.MapControllers();
//app.Run();



using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WebApplication1.Models;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration for UserDataBaseSettings
builder.Services.Configure<UserDataBaseSettings>(
    builder.Configuration.GetSection(nameof(UserDataBaseSettings)));

builder.Services.AddSingleton<IUserDataBaseSettings>(sp =>
    sp.GetRequiredService<IOptions<UserDataBaseSettings>>().Value);

// MongoDB client and database registration
builder.Services.AddSingleton<IMongoClient>(s =>
    new MongoClient(builder.Configuration.GetValue<string>("UserDataBaseSettings:ConnectionString")));

builder.Services.AddSingleton<IMongoDatabase>(s =>
{
    var client = s.GetRequiredService<IMongoClient>();
    var databaseName = builder.Configuration.GetValue<string>("UserDataBaseSettings:DatabaseName");
    return client.GetDatabase(databaseName);
});

// Register services
builder.Services.AddScoped<IUserServices, UserServices>();
builder.Services.AddScoped<IProductServices, ProductServices>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IOrderServices, OrderServices>();
builder.Services.AddScoped<ICategoriesServices, CategoriesServices>();// Registering FeedbackService
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IBagProductServices, BagProductServices>();
// Add services to the container
builder.Services.AddControllers();

// Configure CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Learn more about configuring Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();


