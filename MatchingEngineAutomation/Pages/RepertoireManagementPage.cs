using OpenQA.Selenium;

namespace MatchingEngineAutomation.Pages
{
    // Page Object for the Repertoire Management module page
    public class RepertoireManagementPage
    {
        private readonly IWebDriver _driver;

       
        private const string AdditionalFeaturesSectionXPath = "//h2[text()='Additional Features']";
        private const string ProductsSupportedLinkXPath = "//span[text()='Products Supported']";
        private const string ProductListHeaderXPath = "//h3[text()='There are several types of Product Supported:']";
        private const string ProductListRelativeXPath = "./following::ul[1]";

        public RepertoireManagementPage(IWebDriver driver)
        {
            _driver = driver;
        }

        
        private IWebElement AdditionalFeaturesSection => _driver.FindElement(By.XPath(AdditionalFeaturesSectionXPath));
        private IWebElement ProductsSupportedLink => _driver.FindElement(By.XPath(ProductsSupportedLinkXPath));
        


        // Scrolls the 'Additional Features' section into view using JavaScript

        public void ScrollToAdditionalFeatures()
        {
            
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", AdditionalFeaturesSection);
            
            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(_driver, TimeSpan.FromSeconds(2));
            wait.Until(d => AdditionalFeaturesSection.Displayed);
        }

        // Clicks on the 'Products Supported' link

        public void ClickProductsSupported()
        {
            
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', inline: 'nearest'});", ProductsSupportedLink);
            
            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(_driver, TimeSpan.FromSeconds(2));
            wait.Until(d => ProductsSupportedLink.Displayed && ProductsSupportedLink.Enabled);
            
            ProductsSupportedLink.Click();
        }

        // Retrieves the list of supported products visible on the page

        public List<string> GetSupportedProducts()
        {
            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            
            var headerElement = wait.Until(d => d.FindElement(By.XPath(ProductListHeaderXPath)));

            
            var listContainer = headerElement.FindElement(By.XPath(ProductListRelativeXPath));
            
            
            var productElements = listContainer.FindElements(By.TagName("li"));
            return productElements.Select(e => e.Text).ToList();
        }
    }
}
