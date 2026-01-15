using FluentAssertions;
using MatchingEngineAutomation.Drivers;
using MatchingEngineAutomation.Pages;
using Reqnroll;

namespace MatchingEngineAutomation.Steps
{
    // Step Definitions for the Matching Engine feature

    [Binding]
    public class MatchingEngineSteps
    {
        private readonly HomePage _homePage;
        private readonly RepertoireManagementPage _repertoirePage;

        // Constructor injection of BrowserDriver provided by Reqnroll dependency injection
        // Constructor utilizing Dependency Injection to get the shared Driver instance

        public MatchingEngineSteps(BrowserDriver driver)
        {
            _homePage = new HomePage(driver.Current);
            _repertoirePage = new RepertoireManagementPage(driver.Current);
        }

        // Navigates to the Matching Engine website
        [Given(@"I navigate to the Matching Engine website")]
        public void GivenINavigateToTheMatchingEngineWebsite()
        {
            _homePage.Navigate();
            _homePage.ClickCookieDeny();
        }

        // Expands the Modules menu
        [When(@"I expand the Modules menu")]
        public void WhenIExpandTheModulesMenu()
        {
            _homePage.ExpandModulesMenu();
        }

        // Clicks on the Repertoire Management Module link
        [When(@"I click on Repertoire Management Module")]
        public void WhenIClickOnRepertoireManagementModule()
        {
            _homePage.ClickRepertoireManagement();
        }

        // Scrolls to the 'Additional Features' section
        [When(@"I scroll to the 'Additional Features' section")]
        public void WhenIScrollToTheAdditionalFeaturesSection()
        {
            _repertoirePage.ScrollToAdditionalFeatures();
        }

        // Clicks on the 'Products Supported' link
        [When(@"I click on 'Products Supported'")]
        public void WhenIClickOnProductsSupported()
        {
            _repertoirePage.ClickProductsSupported();
        }

        // Verifies the list of supported products is displayed
        [Then(@"I should see the list of supported products")]
        public void ThenIShouldSeeTheListOfSupportedProducts()
        {
            var products = _repertoirePage.GetSupportedProducts();
            
            Console.WriteLine("Found products: ");
            foreach(var p in products)
            {
                Console.WriteLine($"- {p}");
            }

            // Assert that the list is not empty using FluentAssertions
            products.Should().NotBeEmpty("because the Supported Products list should contain items");
        }
    }
}
