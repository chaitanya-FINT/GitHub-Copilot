# Copilot Review Checklist

Use this checklist before submitting AI-generated tests for this repository.

## Naming conventions

- [ ] Test names are clear, descriptive, and follow the repository’s xUnit style.
- [ ] Names reflect the business behavior being verified.
- [ ] No vague or overly generic names were used.

## Assertions

- [ ] Assertions validate user-visible or business-relevant behavior.
- [ ] Assertions are specific and avoid weak checks.
- [ ] The test verifies the intended outcome rather than implementation details.

## Code readability

- [ ] The test is easy to read and understand.
- [ ] Arrange, Act, and Assert sections are clearly separated.
- [ ] Variable names are meaningful and consistent with repository conventions.

## Test execution

- [ ] The test can run in the intended test project.
- [ ] The test does not rely on hardcoded sleeps or fragile timing assumptions.
- [ ] The test is deterministic and can be executed repeatedly.

## Code duplication

- [ ] The test does not duplicate existing coverage unnecessarily.
- [ ] Existing builders, fixtures, and helper classes were reused where appropriate.
- [ ] No redundant scaffolding or duplicate test logic was introduced.

## Locator quality

- [ ] Playwright tests use robust locators such as `getByRole()`, `getByLabel()`, or `getByTestId()` where applicable.
- [ ] Brittle CSS selectors or XPath-based locators were avoided when semantic locators are available.
- [ ] Locators target user-observable behavior.

## Repository standards

- [ ] The test follows the existing .NET, C#, and xUnit conventions used in this repository.
- [ ] The test is placed in the correct project and folder structure.
- [ ] Namespace, naming, and organizational patterns match the existing repository style.

## Manual verification

- [ ] The scenario was reviewed manually for realism and business relevance.
- [ ] The test aligns with the actual application flow and current UI behavior.
- [ ] Any assumptions about the app state were validated.

## Documentation completed

- [ ] The generated test is supported by any needed documentation or setup notes.
- [ ] Any required test data, setup steps, or known limitations are documented.
- [ ] The test submission includes enough context for future maintainers.
