const path = require("node:path");
const webpack = require("webpack");
const HtmlWebpackPlugin = require("html-webpack-plugin");
const root = path.resolve(__dirname, "..");
const fs = require("node:fs");
module.exports = (name, port) => (_env, argv) => ({
  mode: argv.mode || "development",
  entry: path.join(root, "apps", name, "src/main.tsx"),
  output: {
    path: path.join(root, "dist", name),
    filename: "[name].[contenthash].js",
    publicPath: "/",
    clean: true,
    uniqueName: name,
  },
  resolve: {
    extensions: [".tsx", ".ts", ".js"],
    alias: {
      ...Object.fromEntries(
        [
          "design-tokens",
          "auth",
          "api-client",
          "contracts",
          "observability",
          "feature-flags",
        ].map((p) => [
          "@ecommerce/" + p + "$",
          path.join(root, "packages", p, "src/index.ts"),
        ]),
      ),
      "@ecommerce/ui$": path.join(root, "packages/ui/src/index.tsx"),
      "@ecommerce/design-tokens/styles$": path.join(
        root,
        "packages/design-tokens/src/tokens.css",
      ),
      "@ecommerce/catalog$": path.join(root, "remotes/catalog/src/index.ts"),
    },
  },
  module: {
    rules: [
      {
        test: /\.tsx?$/,
        exclude: /node_modules/,
        use: { loader: "ts-loader", options: { transpileOnly: true } },
      },
      { test: /\.css$/, use: ["style-loader", "css-loader"] },
    ],
  },
  plugins: [
    {
      apply(compiler) {
        compiler.hooks.thisCompilation.tap("RuntimeConfig", (compilation) => {
          compilation.hooks.processAssets.tap(
            {
              name: "RuntimeConfig",
              stage: webpack.Compilation.PROCESS_ASSETS_STAGE_ADDITIONAL,
            },
            () => {
              compilation.emitAsset(
                "runtime-config.json",
                new webpack.sources.RawSource(
                  fs.readFileSync(
                    path.join(root, "apps", name, "public/runtime-config.json"),
                  ),
                ),
              );
            },
          );
        });
      },
    },
    new HtmlWebpackPlugin({
      template: path.join(root, "apps", name, "index.html"),
    }),
    new webpack.container.ModuleFederationPlugin({
      name: name.replaceAll("-", "_"),
      remotes: {},
      exposes: {},
      shared: {
        react: { singleton: true, requiredVersion: "19.3.1" },
        "react-dom": { singleton: true, requiredVersion: "19.3.1" },
      },
    }),
  ],
  devtool: argv.mode === "production" ? false : "source-map",
  devServer: {
    host: "127.0.0.1",
    port,
    historyApiFallback: true,
    hot: false,
    client: false,
    static: { directory: path.join(root, "apps", name, "public") },
    proxy: [{ context: ["/api", "/health"], target: "http://127.0.0.1:6020" }],
    headers: {
      "X-Content-Type-Options": "nosniff",
      "Content-Security-Policy":
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self'; connect-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'",
    },
  },
  performance: { hints: "warning" },
});
