import { defineConfig } from "vitest/config";
import { fileURLToPath } from "node:url";
export default defineConfig({
  resolve: {
    alias: {
      "@ecommerce/api-client": fileURLToPath(
        new URL("./packages/api-client/src/index.ts", import.meta.url),
      ),
    },
  },
  test: {
    include: [
      "packages/**/src/**/*.test.ts",
      "remotes/**/src/**/*.test.{ts,tsx}",
    ],
  },
});
