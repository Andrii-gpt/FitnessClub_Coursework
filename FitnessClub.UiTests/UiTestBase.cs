using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace FitnessClub.UiTests;

[Collection("UI")]
public abstract class UiTestBase : IDisposable
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected UiTestBase()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1400,1000");
        options.AddArgument("--lang=uk");
        if (Environment.GetEnvironmentVariable("UI_HEADLESS") == "1")
        {
            options.AddArgument("--headless=new");
        }

        Driver = new ChromeDriver(options);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    // Унікальний суфікс, щоб тести не залежали один від одного.
    protected static string Unique() => DateTime.Now.ToString("HHmmssfff");

    protected void Open(string path) => Driver.Navigate().GoToUrl(AppServerFixture.BaseUrl + path);

    protected void Type(string id, string text)
    {
        var input = Driver.FindElement(By.Id(id));
        input.Clear();
        input.SendKeys(text);
    }

    // Поле datetime-local заповнюється через JavaScript, бо формат введення залежить від мови браузера.
    protected void SetDateTime(string id, DateTime value) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].value = arguments[1];",
            Driver.FindElement(By.Id(id)), value.ToString("yyyy-MM-ddTHH:mm"));

    protected void Select(string id, string text) =>
        new SelectElement(Driver.FindElement(By.Id(id))).SelectByText(text);

    protected void SelectContaining(string id, string partOfText)
    {
        var select = new SelectElement(Driver.FindElement(By.Id(id)));
        var option = select.Options.First(o => o.Text.Contains(partOfText));
        select.SelectByValue(option.GetAttribute("value"));
    }

    // Натискає «Зберегти» і чекає, поки або завантажиться нова сторінка,
    // або браузер покаже помилку валідації без звернення до сервера.
    protected void Submit()
    {
        var oldPage = Driver.FindElement(By.TagName("html"));
        Driver.FindElement(By.Id("submit")).Click();
        Wait.Until(d => IsStale(oldPage) ||
            d.FindElements(By.CssSelector("span.field-validation-error")).Any(e => e.Text.Length > 0));
    }

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.Enabled;
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    protected string FieldError(string field) =>
        Wait.Until(d =>
        {
            var span = d.FindElement(By.CssSelector($"span[data-valmsg-for='{field}']"));
            return string.IsNullOrWhiteSpace(span.Text) ? null : span.Text;
        })!;

    protected string AlertText(string id) => Wait.Until(d => d.FindElement(By.Id(id))).Text;

    protected IWebElement RowContaining(string tableId, string text) =>
        Wait.Until(d => d.FindElements(By.CssSelector($"#{tableId} tbody tr"))
            .FirstOrDefault(r => r.Text.Contains(text)))!;

    protected bool TableContains(string tableId, string text) =>
        Driver.FindElements(By.CssSelector($"#{tableId} tbody tr")).Any(r => r.Text.Contains(text));

    protected void CreateTrainer(string name)
    {
        Open("/Trainers/Create");
        Type("FullName", name);
        Type("Specialization", "Кросфіт");
        Type("ExperienceYears", "4");
        Type("Email", $"trainer{Unique()}@fitclub.ua");
        Submit();
        Wait.Until(d => d.Url.EndsWith("/Trainers"));
    }

    protected void CreateWorkout(string title, string trainer, DateTime start, int duration = 60, int capacity = 10)
    {
        Open("/Workouts/Create");
        Type("Title", title);
        Select("TrainerId", trainer);
        SetDateTime("StartTime", start);
        Type("DurationMinutes", duration.ToString());
        Type("Capacity", capacity.ToString());
        Submit();
    }

    protected void CreateMember(string name)
    {
        Open("/Members/Create");
        Type("FullName", name);
        Type("Email", $"member{Unique()}@example.com");
        Type("Phone", "+380501234567");
        Submit();
        Wait.Until(d => d.Url.EndsWith("/Members"));
    }

    protected void Book(string member, string workoutTitle)
    {
        Open("/Bookings/Create");
        Select("MemberId", member);
        SelectContaining("WorkoutId", workoutTitle);
        Submit();
    }

    public void Dispose()
    {
        Driver.Quit();
        GC.SuppressFinalize(this);
    }
}
