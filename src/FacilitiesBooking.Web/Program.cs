using FacilitiesBooking.Web.Data;
using FacilitiesBooking.Web.Models;
using FacilitiesBooking.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

if(builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseInMemoryDatabase("FacilitiesBookingDb")
    );
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));
}

builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

var app = builder.Build();

// Seed Data
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

db.Database.EnsureCreated();

if (!db.Users.Any() && !db.Facilities.Any())
{
    db.Users.Add(
        new User { UserId = 1, Name = "Ho Sheng Jun", Email = "shengjunho@gmail.com" }
    );

    db.Facilities.AddRange(
        new Facility { FacilityId = 1, Name = "Meeting Room A", FacilityType = FacilityType.MeetingRoom, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        new Facility { FacilityId = 2, Name = "Facility A", FacilityType = FacilityType.Facility, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
    );

    db.Bookings.AddRange(
        new Booking
        {
            UserId = 1,
            FacilityId = 1,
            StartDateTime = DateTime.Now.Date.AddHours(DateTime.Now.Hour),
            EndDateTime = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 2),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        }
    );

    db.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Booking}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
