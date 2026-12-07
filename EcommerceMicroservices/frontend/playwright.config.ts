import { defineConfig } from "@playwright/test";
export default defineConfig({
  testDir: "./e2e",
  fullyParallel: false,
  use: { browserName: "chromium" },
  webServer: [
    {
      command: "npm run shop",
      url: "http://127.0.0.1:4200",
      reuseExistingServer: false,
      timeout: 120000,
    },
    {
      command: "npm run admin",
      url: "http://127.0.0.1:4201",
      reuseExistingServer: false,
      timeout: 120000,
    },
  ],
});
