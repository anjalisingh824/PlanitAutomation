# Planit Automation Assessment

This project contains Selenium automation tests for the Jupiter Toys website using C#, NUnit and the Page Object Model.

## Technologies Used
- C# / .NET 10
- Selenium WebDriver
- NUnit
- Page Object Model (POM)
- GitHub Actions

## Test Scenarios
1. Verify mandatory field validation on the Contact page.
2. Verify successful Contact form submission, repeated five times.
3. Add 2 Stuffed Frogs, 5 Fluffy Bunnies and 3 Valentine Bears to the cart and verify the prices, subtotals and total.

## How to Run

Run all tests locally:

`dotnet test`

Run tests in headless Chrome:

`CI=true dotnet test`

## CI/CD

GitHub Actions is configured to run the Selenium tests automatically whenever changes are pushed to the repository. The tests run using headless Chrome.
