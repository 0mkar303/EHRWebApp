using EHRWebApp.Data;
using Microsoft.EntityFrameworkCore;

// Program.cs configures the application pipeline
var builder = WebApplication.CreateBuilder(args);

// Enables Razor Pages support
builder.Services.AddRazorPages();



// Registers EF Core with SQL Server
builder.Services.AddDbContext<EHRDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EHR")
    )
);

var app = builder.Build();

// Production-safe error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Required to make Razor Pages routable
app.MapRazorPages();
app.Run();
