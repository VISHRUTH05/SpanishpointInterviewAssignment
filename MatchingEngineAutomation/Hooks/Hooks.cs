using MatchingEngineAutomation.Drivers;
using Reqnroll;

namespace MatchingEngineAutomation.Hooks
{
    // Reqnroll hooks to handle test lifecycle events
    [Binding]
    public class Hooks
    {
        private readonly BrowserDriver _browserDriver;

        // Initializes the Hooks class with the BrowserDriver dependency
        public Hooks(BrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
        }

        // Runs after every scenario to ensure the browser is closed

        [AfterScenario]
        public void AfterScenario()
        {
            _browserDriver.Dispose();
        }
    }
}
