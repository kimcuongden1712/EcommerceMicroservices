import { createRoot } from "react-dom/client";
import { App } from "./routes";
import { loadConfig } from "./config";
import { ErrorBoundary } from "@ecommerce/ui";
import "@ecommerce/design-tokens/styles";
const root = createRoot(document.getElementById("root")!);
root.render(<p role="status">Loading application…</p>);
loadConfig()
  .then((config) =>
    root.render(
      <ErrorBoundary>
        <App release={config.release} />
      </ErrorBoundary>,
    ),
  )
  .catch(() =>
    root.render(
      <main role="alert">
        <h1>Application unavailable</h1>
        <p>Configuration could not be loaded.</p>
        <button onClick={() => location.reload()}>Try again</button>
      </main>,
    ),
  );
