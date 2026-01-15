using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MatchingEngineAutomation.Drivers
{
    // Manages the Selenium WebDriver instance with Singleton pattern
    public class BrowserDriver : IDisposable
    {
        private IWebDriver? _currentWebDriver;

        // Gets the current lazy-loaded WebDriver instance
        public IWebDriver Current
        {
            get
            {
                if (_currentWebDriver == null)
                {
                    _currentWebDriver = CreateWebDriver();
                }
                return _currentWebDriver;
            }
        }

        // Creates and configures a new ChromeDriver instance
        private IWebDriver CreateWebDriver()
        {
            var options = new ChromeOptions();
            // Start maximized to ensure elements are visible
            options.AddArgument("--start-maximized");
            // Performance optimizations for CI/CD environments
            options.AddArgument("--disable-gpu");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            // Normal strategy waits for the 'load' event
            options.PageLoadStrategy = PageLoadStrategy.Normal;
            return new ChromeDriver(options);
        }

        // Closes and disposes of the WebDriver instance
        public void Dispose()
        {
            if (_currentWebDriver != null)
            {
                _currentWebDriver.Quit();
                _currentWebDriver.Dispose();
                _currentWebDriver = null;
            }
        }
    }
}
