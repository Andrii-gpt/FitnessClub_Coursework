using FitnessClub.Mvc.Data;
using FitnessClub.Mvc.Repositories;
using FitnessClub.Mvc.Services;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Статичні файли (jQuery, Bootstrap) у середовищі UiTest, як і в Development.
// Без цього стиснені версії скриптів віддавалися порожніми і валідація форм у браузері не працювала.
if (builder.Environment.IsEnvironment("UiTest"))
{
    builder.WebHost.UseStaticWebAssets();
}

builder.Services.AddControllersWithViews(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове");
    messages.SetMissingBindRequiredValueAccessor(_ => "Поле обов'язкове");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"Значення «{value}» некоректне");
    messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне");
    messages.SetValueMustBeANumberAccessor(_ => "Введіть число");
});

// Кирилиця у сторінках без перетворення на &#x...; коди.
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDbContext<FitnessDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("FitnessClub")));

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<IWorkoutRepository, WorkoutRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IBookingService, BookingService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FitnessDbContext>();
    if (app.Environment.IsEnvironment("UiTest"))
    {
        // Для UI-тестів база щоразу створюється заново з тими самими початковими даними.
        db.Database.EnsureDeleted();
    }

    db.Database.EnsureCreated();
    SeedData.Initialize(db, DateTime.Now);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }
