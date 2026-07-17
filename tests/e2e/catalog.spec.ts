import { test, expect } from '@playwright/test';

const baseUrl = process.env.BASE_URL ?? 'https://localhost:5001';

test('catalog page loads and displays products', async ({ page }) => {
  await page.goto(baseUrl);

  await expect(page).toHaveTitle(/Catalog/i);
  await expect(page.getByRole('heading', { name: /catalog/i })).toBeVisible();

  await expect(page.getByRole('button', { name: /add to basket/i }).first()).toBeVisible();
  await expect(page.getByText('SQL Server').first()).toBeVisible();
  await expect(page.getByText('Visual Studio').first()).toBeVisible();
});
