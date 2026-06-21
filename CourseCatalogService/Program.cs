using CourseCatalogService.Data;
using CourseCatalogService.Interfaces;
using CourseCatalogService.Repositories;
using CourseCatalogService.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// שליפת הגדרות חיבור לצורך רישום ה-Health Checks
var connectionString = builder.Configuration.GetConnectionString("MongoConnection") 
                       ?? "mongodb://localhost:27017";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. רישום שכבת התשתית (Infrastructure)
builder.Services.AddSingleton<MongoDbContext>();

// 2. רישום שכבת הגישה לנתונים (Data Access Layer) אל מול הממשקים שלהן
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ILecturerRepository, LecturerRepository>();

// 3. רישום שכבת הלוגיקה העסקית (Business Logic Layer) אל מול הממשקים שלהן
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILecturerService, LecturerService>();

// 4. הגדרת מערך ה-Health Checks של המיקרוסרביס
builder.Services.AddHealthChecks()
    .AddMongoDb(
        mongodbConnectionString: connectionString,
        name: "mongodb-check",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "ready" }
    );

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 5. חשיפת נתיבי בדיקת התקינות עבור Docker / Kubernetes
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false // מחזיר תמיד OK כל עוד האפליקציה מסוגלת לרוץ
});

app.Run();