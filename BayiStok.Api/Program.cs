using System.Text.Encodings.Web;
using System.Text.Unicode;
using BayiStok.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Türkçe karakterler JSON çıktısında \u0131 gibi değil, olduğu gibi görünsün.
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All));

// Bağlantı bilgisi appsettings.json içindeki "BayiStokDb" satırından okunur.
builder.Services.AddDbContext<BayiStokDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("BayiStokDb")));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
