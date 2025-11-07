using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;   
using OpenQA.Selenium.Chrome;
using SeleniumExtras.WaitHelpers;

Console.OutputEncoding = System.Text.Encoding.UTF8;



var driver = new ChromeDriver();

var url = "https://infoshina.com.ua/uk";

try
{
    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

    driver.Navigate().GoToUrl(url);
    Console.WriteLine("Page title is: " + driver.Title);

    var pageTitle = driver.Title;
    Console.WriteLine("Page title is " + pageTitle);

    var searchButton = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-cy='open-search-btn']")));
    searchButton.Click();
    Console.WriteLine("Search button clicked");

    var searchInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-cy='SearchWindow-input']")));
    var searchText = "45520";
    foreach (var character in searchText)
    {
        searchInput.SendKeys(character.ToString());
        System.Threading.Thread.Sleep(100); // Simulate typing delay
    }
    searchInput.SendKeys(Keys.Enter);
    Console.WriteLine($"Search input '{searchText}' entered");

    try
    {
        var closeButton = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("div[id='ish-game-close-id']")));
        closeButton.Click();
    }
    catch (StaleElementReferenceException)
    {
        Console.WriteLine("Close button nit clickable yet, retrying...");
        System.Threading.Thread.Sleep(1000);
    }
    catch (WebDriverTimeoutException)
    {
        Console.WriteLine("No pop-up appeared, continuing...");
    }


    for (int i = 0; i < 5; i++)
    {
        try
        {
            var buyButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("button[title='Купити']")));
            buyButton.Click();
            Console.WriteLine("Buy button clicked");
            break;
        }
        catch (StaleElementReferenceException)
        {
            Console.WriteLine("Buy button nit clickable yet, retrying..");
            System.Threading.Thread.Sleep(1000);
        }
    }
var checkoutButton = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("a[class*='CartDesktop_cart-button']")));
    checkoutButton.Click();
    Console.WriteLine("Checkout button clicked");

    var name = "Andrii Radilov";
    var phone = "0671234567";
    var email = "test@email.com";


    var nameInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[name='full_name']")));
    foreach (var character in name)
    {
        nameInput.SendKeys($"{character}");
        System.Threading.Thread.Sleep(100); // Simulate typing delay
    }
    Console.WriteLine($"Name '{name}' entered");

    var phoneInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[name='phone'")));
    foreach (var character in phone)
    {
        phoneInput.SendKeys($"{character}");
        System.Threading.Thread.Sleep(100); // Simulate typing delay
    }
    Console.WriteLine($"Phone '{phone}' entered");

    var emailInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[name='email'")));
    foreach (var character in email)
    {
        emailInput.SendKeys($"{character}");
        System.Threading.Thread.Sleep(100); // Simulate typing delay
    }
    Console.WriteLine($"Email '{email}' entered");

    Console.WriteLine("Press any key to exit...");
    Console.ReadLine();

}
catch (Exception ex)
{
    Console.WriteLine("An error occurred: " + ex.Message);
}
finally
{
    driver.Quit();
}
