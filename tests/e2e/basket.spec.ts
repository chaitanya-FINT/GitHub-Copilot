import { test, expect } from '@playwright/test';

const baseUrl = process.env.BASE_URL ?? 'https://localhost:5001';

test('basket shows the selected product after adding one item', async ({ page }) => {
  await page.goto(baseUrl);

  const addToBasketButton = page.getByRole('button', { name: /add to basket/i }).first();
  await expect(addToBasketButton).toBeVisible();
  await addToBasketButton.click();

  await page.getByRole('link', { name: /basket/i }).click();

  await expect(page).toHaveURL(/basket/i);
  await expect(page.getByText(/basket/i).first()).toBeVisible();
  await expect(page.getByText(/sql server/i).first()).toBeVisible();
});
