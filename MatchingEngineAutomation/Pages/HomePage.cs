using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace MatchingEngineAutomation.Pages
{
    // Page Object for the Landing Page of the Matching Engine application
    public class HomePage
    {
        private readonly IWebDriver _driver;
        private const string Url = "https://www.matchingengine.com/";
        
        // Locator Strings defined as constants for easier maintenance
        private const string CookieDenyButtonSelector = "//button[@id='CybotCookiebotDialogBodyButtonDecline']";
        private const string ModulesMenuLinkText = "Modules";
        private const string RepertoireManagementLinkXPath = "//a[text()='Repertoire Management Module']";

        public HomePage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Element Properties using Locators to find elements dynamically
        private IWebElement CookieDenyButton => _driver.FindElement(By.XPath(CookieDenyButtonSelector));
        private IWebElement ModulesMenu => _driver.FindElement(By.LinkText(ModulesMenuLinkText));
        private IWebElement RepertoireManagementLink => _driver.FindElement(By.XPath(RepertoireManagementLinkXPath));

        // Navigates to the base URL of the application

        public void Navigate()
        {
            _driver.Navigate().GoToUrl(Url);
        }

        // Attempts to close the cookie consent banner if it appears

        public void ClickCookieDeny()
        {
            try {
                
                if(CookieDenyButton.Displayed)
                {
                    CookieDenyButton.Click();
                }
            } catch (NoSuchElementException) {
                
            }
        }

        // Hovers over the 'Modules' menu to reveal the dropdown options
        public void ExpandModulesMenu()
        {
            

            Actions action = new Actions(_driver);
            action.MoveToElement(ModulesMenu).Perform();
        }

        public void ClickRepertoireManagement()
        {
             RepertoireManagementLink.Click();
        }
    }
}
