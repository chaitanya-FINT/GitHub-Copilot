# AI Workflow Prompts

This file records the prompts used during the AI-assisted testing workflow for this repository.

## Task 1 - Setup Notes

@workspace

Generate the content for docs/testing/setup-notes.md.

Analyze this repository and include only repository-specific information.

The document should contain:

1. Required SDK versions
2. Prerequisites
3. Repository clone steps
4. Package restore command
5. Build command
6. Test execution command
7. Application run steps
8. Playwright browser installation steps (if applicable)
9. Common setup issues and their resolutions
10. Verification steps to confirm the application is running successfully

Use the existing solution structure and commands from this repository.

Return the content in Markdown format only.

## Task 2 - GitHub Copilot Instructions

@workspace

Generate .github/copilot-instructions.md for this repository.

The instructions should guide GitHub Copilot when generating tests.

Include:

- Repository coding standards
- Test naming conventions
- AAA (Arrange, Act, Assert) pattern
- Use existing builders and fixtures
- Use existing helper classes
- xUnit best practices
- NSubstitute mocking guidelines
- Playwright locator rules
- Avoid hardcoded waits
- Prefer getByRole(), getByLabel(), getByTestId() where applicable
- Keep tests readable and maintainable
- Always follow existing repository conventions
- Review generated code before accepting

Return Markdown only.

## Task 3 - Test Strategy

@workspace

Generate docs/testing/test-strategy.md for this repository.

Include:

- Testing scope
- Out of scope
- Unit testing strategy
- Integration testing strategy
- Playwright end-to-end testing strategy
- AI-assisted development guidelines
- Test prioritization
- High-risk business areas
- Assumptions
- Entry and exit criteria

Base the strategy on the actual architecture of this repository.

Return Markdown only.

## Task 4 - Test Data

@workspace

Generate docs/testing/test-data.md.

Include test data for:

- Products
- Basket
- Orders

Cover:

- Valid data
- Invalid data
- Boundary values
- Negative scenarios

Use realistic values based on this application.

Return Markdown only.

## Task 5 - Defect / Risk Analysis

@workspace

Generate docs/testing/defect-analysis.md for this repository.

The assignment requires documenting one possible defect or risk identified during testing.

If no confirmed functional defect is evident, document one realistic potential risk based on the repository architecture, application behavior, or testing observations.

Use the following structure:

# Defect / Risk Analysis

## Title

## Description

## Steps to Reproduce / Observation

## Expected Result

## Actual Result / Identified Risk

## Severity

## Impact

## Recommendation

Requirements:

- Do not invent unrealistic bugs.
- Prefer a genuine architectural or application risk over a fake functional defect.
- Base the content on this repository and its current implementation.
- Return the content in Markdown only and update docs/testing/defect-analysis.md.

## Task 6 - Copilot Review Checklist

@workspace

Generate docs/testing/copilot-review-checklist.md.

Create a checklist for reviewing AI-generated tests before submission.

Include:

- Naming conventions
- Assertions
- Code readability
- Test execution
- Code duplication
- Locator quality
- Repository standards
- Manual verification
- Documentation completed

Return Markdown only.

## Task 7 - AI Testing Submission Summary

@workspace

Generate README-AI-TESTING-SUBMISSION.md.

Summarize:

- Assignment overview
- Repository used
- Documentation created
- Unit tests added
- Integration test added
- Playwright tests added
- GitHub Copilot usage
- Manual improvements made after AI generation
- Test execution summary
- Final conclusion

Return Markdown only.

## Task 8 - Prompt History Capture

@workspace

update the docs/ai-workflow/prompts.md file with all the prompts I used in this chat.

for example:

# Task 1 - Setup Notes

@workspace

Generate the content for docs/testing/setup-notes.md.

Analyze this repository and include only repository-specific information.

The document should contain:

1. Required SDK versions
2. Prerequisites
3. Repository clone steps
4. Package restore command
5. Build command
6. Test execution command
7. Application run steps
8. Playwright browser installation steps (if applicable)
9. Common setup issues and their resolutions
10. Verification steps to confirm the application is running successfully

Use the existing solution structure and commands from this repository.

Return the content in Markdown format only.
