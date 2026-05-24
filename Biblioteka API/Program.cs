using Microsoft.EntityFrameworkCore;
using System;
using System.Text.Json.Serialization;
using Biblioteka_API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
	.AddJsonOptions(options => {
		options.JsonSerializerOptions.NumberHandling =
			JsonNumberHandling.AllowReadingFromString;
	});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope()) {
	var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

	db.Database.EnsureDeleted(); // celowo, bo nie chcia³o mi siê co chwila usuwaæ bazy i updateowaæ :)
	db.Database.Migrate();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();