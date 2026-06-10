using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=orders.db"));


builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthorization(); 

app.MapControllers();

app.Run();
