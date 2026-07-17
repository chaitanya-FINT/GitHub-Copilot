# GitHub Copilot Instructions for eShopOnWeb Tests

Use these instructions when generating or modifying tests for this repository.

## Repository coding standards

- Follow the existing .NET and C# conventions already used in this repository.
- Keep code consistent with the surrounding project structure under `src/` and `tests/`.
- Prefer simple, explicit, and readable implementations over clever abstractions.
- Preserve the current namespace patterns and project organization.
- Always follow existing repository conventions before introducing new patterns.

## Test naming conventions

- Use clear, intent-based test names that describe the behavior being verified.
- Prefer names that read like a specification, such as `HomePage_ShowsExpectedProductData` or `AddItemToBasket_UpdatesBasketState`.
- Keep test names descriptive, concise, and aligned with the existing xUnit style in the repository.

## Test structure: AAA pattern

- Structure tests using the Arrange, Act, Assert pattern.
- Keep setup steps in Arrange, the action under test in Act, and the verification in Assert.
- Avoid mixing setup, execution, and verification in a single block.

## Reuse existing builders and fixtures

- Reuse the existing builders, test helpers, and fixtures whenever possible.
- Prefer the existing builder patterns in `tests/UnitTests/Builders/` for domain objects.
- Reuse shared fixtures such as the Playwright browser fixture in `tests/EndToEndTests/Playwright/BrowserFixture.cs` for browser-based tests.
- Do not create duplicate test scaffolding when a repository helper already exists.

## Use existing helper classes

- Look for and reuse existing helper classes and page objects before introducing new abstractions.
- For Playwright tests, reuse page object helpers under `tests/EndToEndTests/Playwright/Pages/` where applicable.
- Keep helper usage focused on readability and maintainability.

## xUnit best practices

- Use xUnit attributes such as `Fact` and `Theory` consistently.
- Keep tests isolated and independent.
- Avoid state leakage between tests.
- Prefer small, focused tests that verify one behavior at a time.
- Assert only the behavior that matters for the scenario.

## NSubstitute mocking guidelines

- Use `NSubstitute` consistently for mock creation in unit tests.
- Prefer mocking interfaces and collaborators rather than creating overly complex fakes.
- Use `Arg.Any<T>()` and `Received()` only when they improve clarity and verify the intended interaction.
- Keep mocks minimal and focused on the behavior under test.
- Do not over-specify interactions unless the test purpose requires it.

## Playwright locator rules

- Prefer user-facing locators such as `getByRole()`, `getByLabel()`, and `getByTestId()`.
- Avoid brittle CSS selectors and XPath-based locators where a semantic locator is available.
- Keep Playwright tests aligned with the repository’s current page object approach.
- Prefer assertions on visible, user-observable behavior.

## Avoid hardcoded waits

- Do not introduce hardcoded sleeps or arbitrary waits.
- Prefer explicit waits such as waiting for the relevant UI state, DOM load, or locator visibility.
- Use Playwright’s built-in waiting semantics instead of timing-based delays.

## Maintainability and readability

- Keep tests readable and easy to understand for future maintainers.
- Favor clear variable names and direct assertions.
- Avoid unnecessary helper extraction when a small test is clearer.
- Preserve the intent of the original scenario while improving clarity.

## Review generated code before accepting

- Review all generated test code before accepting it.
- Verify that the test is aligned with repository conventions and does not introduce brittle assertions or unnecessary complexity.
- Ensure the test is maintainable, deterministic, and appropriate for the target layer (unit, integration, functional, or end-to-end).
- If the generated code does not fit the repository style, refine it before finalizing.
