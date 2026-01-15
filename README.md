# Matching Engine Automation - Technical Assessment

Hi there! Welcome to the automated test suite for the **Spanish Point Automation Technical Assessment**.

This project implements the required automation solution using **Selenium WebDriver with C#**.

---

## 📋 Assessment Requirements Implemented

This solution fulfills the following requirements:

1.  **Visit Website**: Navigates to `https://www.matchingengine.com/`.
2.  **Navigate Menu**: Expands **'Modules'** in the header and clicks **'Repertoire Management Module'**.
3.  **Scroll & Interact**: Scrolls to the **'Additional Features'** section and clicks **'Products Supported'**.
4.  **Assert**: Verifies the list of supported products under the heading *'There are several types of Product Supported:'*.
5.  **Browser**: Runs successfully in **Google Chrome**.

---

## 🚀 Getting Started

To run these tests on your machine, you'll need a few things set up:

### Prerequisites
1.  **.NET 10.0 SDK**: The project runs on the latest .NET.
    *   [Download .NET 10](https://dotnet.microsoft.com/download)
2.  **Google Chrome**: The automation uses Chrome.
3.  **VS Code Extensions** (Optional but recommended):
    *   **C# Dev Kit**
    *   **C#**

### 🏃‍♂️ How to Run the Tests

You can run the tests directly from the terminal:
```bash
dotnet test
```

Or use the **Testing** tab in VS Code to run/debug interactively.

---

## 📂 Project Structure

*   **Features/**: `MatchingEngine.feature` contains the test scenarios written in Gherkin.
*   **Steps/**: `MatchingEngineSteps.cs` executes the steps defined in the feature file.
*   **Pages/**: Page Object Model (POM) implementation (`HomePage`, `RepertoireManagementPage`) to handle UI interactions.
*   **Drivers/**: `BrowserDriver.cs` manages the Chrome browser instance and lifecycle.
*   **Hooks/**: `Hooks.cs` handles setup and teardown (closing the browser).

---

## 🛠️ Tech Stack

*   **Language**: C# (.NET 10)
*   **Browser Automation**: Selenium WebDriver
*   **BDD Framework**: Reqnroll (SpecFlow)
*   **Test Runner**: NUnit
*   **Assertions**: FluentAssertions

---

## 🙌 Acknowledgement

**Thanks to Spanish Point for giving me this assignment!**

I enjoyed working on this automation challenge and demonstrating how to build a clean, maintainable BDD framework with Selenium and C#.

Happy Testing! 🧪
