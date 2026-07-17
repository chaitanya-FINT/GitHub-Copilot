# AI Testing Submission

## Assignment overview

This submission documents an AI-assisted testing workflow for the eShopOnWeb repository. The goal was to analyze the existing solution structure, create repository-specific testing documentation, and generate representative unit, integration, and Playwright tests aligned with the project’s conventions.

## Repository used

Repository: eShopOnWeb

Key areas reviewed:
- [src/ApplicationCore](src/ApplicationCore)
- [src/Infrastructure](src/Infrastructure)
- [src/Web](src/Web)
- [src/PublicApi](src/PublicApi)
- [tests/UnitTests](tests/UnitTests)
- [tests/IntegrationTests](tests/IntegrationTests)
- [tests/EndToEndTests](tests/EndToEndTests)

## Documentation created

The following documentation was created or updated:
- [docs/testing/setup-notes.md](docs/testing/setup-notes.md)
- [docs/testing/test-strategy.md](docs/testing/test-strategy.md)
- [docs/testing/test-data.md](docs/testing/test-data.md)
- [docs/testing/defect-analysis.md](docs/testing/defect-analysis.md)
- [docs/testing/copilot-review-checklist.md](docs/testing/copilot-review-checklist.md)
- [docs/ai-workflow/prompts.md](docs/ai-workflow/prompts.md)
- [docs/ai-workflow/ai-responses.md](docs/ai-workflow/ai-responses.md)
- [.github/copilot-instructions.md](.github/copilot-instructions.md)

## Unit tests added

Added repository-style xUnit test classes for order-related business logic:
- [tests/UnitTests/ApplicationCore/Entities/OrderTests/OrderTotalWithMultipleItems.cs](tests/UnitTests/ApplicationCore/Entities/OrderTests/OrderTotalWithMultipleItems.cs)
- [tests/UnitTests/ApplicationCore/Entities/OrderTests/OrderTotalWithNoItems.cs](tests/UnitTests/ApplicationCore/Entities/OrderTests/OrderTotalWithNoItems.cs)

## Integration test added

Added an integration test for repository behavior:
- [tests/IntegrationTests/Repositories/OrderRepositoryTests/GetByIdReturnsNullWhenOrderDoesNotExist.cs](tests/IntegrationTests/Repositories/OrderRepositoryTests/GetByIdReturnsNullWhenOrderDoesNotExist.cs)

## Playwright tests added

Added Playwright specs for browser-based validation:
- [tests/e2e/catalog.spec.ts](tests/e2e/catalog.spec.ts)
- [tests/e2e/basket.spec.ts](tests/e2e/basket.spec.ts)

## GitHub Copilot usage

GitHub Copilot was used to:
- Review repository structure and existing test patterns
- Generate repository-specific test documentation
- Create xUnit test examples aligned with the existing conventions
- Draft Playwright scenarios using semantic, user-facing locators
- Prepare review guidance for validating AI-generated tests

## Manual improvements made after AI generation

The generated content was adjusted to better align with the repository’s architecture and conventions by:
- Reusing the existing builder and test structure patterns already present in the repository
- Favoring realistic business scenarios over generic examples
- Ensuring the Playwright tests use user-facing locators and avoid hardcoded waits
- Rewriting the defect analysis as a realistic architectural risk rather than an invented functional bug

## Test execution summary

The repository setup and test workflow were documented based on the project’s current structure, including:
- .NET 10 SDK expectations from [global.json](global.json)
- Solution build and test commands from [eShopOnWeb.slnx](eShopOnWeb.slnx)
- Playwright setup guidance from [tests/EndToEndTests/README.md](tests/EndToEndTests/README.md)

## Final conclusion

The AI-assisted workflow produced a useful set of repository-specific test documentation and example tests for unit, integration, and Playwright layers. The work remains aligned with the existing eShopOnWeb architecture and provides a strong foundation for further test expansion and review.
