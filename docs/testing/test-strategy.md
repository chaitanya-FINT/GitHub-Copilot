# Test Strategy

This strategy is tailored to the eShopOnWeb repository structure and its existing test projects.

## Testing scope

The test strategy covers the core business flows implemented across the solution:

- Catalog browsing and product display
- Basket creation, updates, and item quantity handling
- Checkout and order creation workflows
- Public API contract behavior
- Web application behavior through functional and browser-based tests

The implementation is organized around the following layers:

- Domain logic in [src/ApplicationCore](../../src/ApplicationCore)
- Data access and persistence in [src/Infrastructure](../../src/Infrastructure)
- Web UI and pages in [src/Web](../../src/Web)
- Public API in [src/PublicApi](../../src/PublicApi)

## Out of scope

The following are not the primary focus of this test strategy:

- Exhaustive UI layout testing for every page variant
- Exhaustive permutation testing for all pricing, discount, or validation combinations
- Large-scale performance or load testing
- Broad infrastructure deployment validation beyond the application behavior covered by the existing test suites

## Unit testing strategy

Unit tests should focus on the smallest meaningful behaviors in the domain and application services.

### Primary targets

- Domain entities such as basket, basket items, catalog items, and orders
- Application services such as basket and order processing
- Specifications used to query domain objects
- Simple view-model or helper logic where it is isolated and testable

### Guidelines

- Use the existing unit test project at [tests/UnitTests](../../tests/UnitTests)
- Prefer xUnit and NSubstitute, consistent with existing examples such as [tests/UnitTests/ApplicationCore/Services/BasketServiceTests/AddItemToBasket.cs](../../tests/UnitTests/ApplicationCore/Services/BasketServiceTests/AddItemToBasket.cs)
- Use builders where they already exist, especially for domain objects in [tests/UnitTests/Builders](../../tests/UnitTests/Builders)
- Keep tests focused on one behavior per test and use the Arrange, Act, Assert structure

## Integration testing strategy

Integration tests should validate that persistence and repository behaviors work correctly with the application infrastructure.

### Primary targets

- Repository behavior against the EF Core-backed data layer
- Data access and persistence flows that involve baskets and orders
- Infrastructure interactions that are not fully covered by pure unit tests

### Guidelines

- Use [tests/IntegrationTests](../../tests/IntegrationTests) for repository-focused integration coverage
- Use [tests/PublicApiIntegrationTests](../../tests/PublicApiIntegrationTests) for API-level contract and behavior validation
- Favor realistic data flows over isolated mocks where persistence behavior is the subject under test

## Playwright end-to-end testing strategy

Playwright should be used for high-value user journeys that verify that the application is wired correctly from the user perspective.

### Scope of Playwright coverage

- Home page loads and seeded catalog items are visible
- Catalog browsing and add-to-basket flow
- Basket-related user-visible outcomes
- Critical checkout-related flow validation where appropriate

### Principles

- Keep Playwright tests focused on critical journeys rather than exhaustive business-rule permutations
- Use semantic locators such as `getByRole()`, `getByLabel()`, or `getByTestId()` where available
- Prefer assertions on visible user outcomes rather than internal implementation details
- Use the existing Playwright fixture and page-object pattern in [tests/EndToEndTests/Playwright](../../tests/EndToEndTests/Playwright)

### Test artifacts

When failures occur, capture and review Playwright artifacts such as screenshots, traces, and videos under the Playwright artifact output directory configured by [tests/EndToEndTests/Playwright/BrowserFixture.cs](../../tests/EndToEndTests/Playwright/BrowserFixture.cs).

## AI-assisted development guidelines

AI-assisted authoring should be used to accelerate test creation while preserving human review.

### Recommended workflow

1. Ask the agent to explore the catalog and basket flows and propose candidate scenarios.
2. Classify each scenario as smoke, critical journey, or lower-level test candidate.
3. Draft a targeted test in the appropriate test project.
4. Review the result for repository fit, readability, and test intent.
5. Run targeted tests before broad suite execution.
6. Inspect artifacts and failure output when a test fails.

### Review expectations

- Preserve the original user intent
- Avoid brittle selectors and hardcoded waits
- Keep the solution aligned with the repository’s current conventions
- Refactor generated tests into maintainable, intent-based test code

## Test prioritization

Priority should be assigned by business risk and user impact:

1. High priority: basket modification, checkout, order creation, and core catalog rendering
2. Medium priority: authentication-related flows and public API behaviors
3. Lower priority: cosmetic UI details, non-critical navigation, or low-risk helper logic

## High-risk business areas

The highest-risk areas in this repository are:

- Basket state transitions and quantity updates
- Checkout and order creation paths
- Catalog item selection and display consistency
- Public API interactions that support the admin and web experience

These areas are particularly important because they directly affect user purchase flow and application data integrity.

## Assumptions

- The repository will be tested as a .NET 10 solution using the existing solution file [eShopOnWeb.slnx](../../eShopOnWeb.slnx).
- The Web application will be exercised locally at `https://localhost:5001` during Playwright runs.
- Existing test infrastructure and naming conventions remain the baseline for any new tests.
- The solution continues to use xUnit for automated tests and Playwright for browser-driven coverage.

## Entry criteria

Testing should begin when:

- The repository has been restored and built successfully
- The relevant application projects can run locally
- The target test project is available and dependencies are installed

## Exit criteria

Testing can be considered complete when:

- All relevant tests for the changed behavior pass
- Coverage exists for the core business flow under test
- No new brittle or low-value tests have been introduced
- Any failures are investigated and resolved or explicitly documented
