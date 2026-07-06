using Microsoft.EntityFrameworkCore;
using WeatherApp.DataContext;
var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var useSqlLite = config.GetValue<bool>("UseSqlLite");
//Console.WriteLine($"UseSqlLite = {useSqlLite}");
//if (useSqlLite)
//{
    builder.Services.AddDbContext<EmployeeDbContext>(options =>
        options.UseSqlite(config.GetConnectionString("DefaultConnection")));
//}
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

























//namespace WeatherApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);
//            builder.Services.AddControllers();

//            builder.Services.AddOpenApi();
//            builder.Services.AddSwaggerGen();

//            var app = builder.Build();
//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI();
//            }
//            app.UseHttpsRedirection();

//            app.UseAuthorization();
//            app.MapControllers();
//            app.Run();
//        }
//    }
//}
