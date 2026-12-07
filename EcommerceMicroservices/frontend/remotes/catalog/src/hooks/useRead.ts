import { useEffect, useState } from "react";
import { recordMetric } from "@ecommerce/observability";
export function useRead<T>(
  load: (signal: AbortSignal) => Promise<T>,
  key: string,
) {
  const [state, setState] = useState<{
    data?: T;
    error?: unknown;
    loading: boolean;
  }>({ loading: true });
  const [attempt, setAttempt] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    const start = performance.now();
    setState({ loading: true });
    load(controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) {
          setState({ data, loading: false });
          recordMetric({
            name: "api-duration",
            outcome: "success",
            durationMs: performance.now() - start,
          });
        }
      })
      .catch((error) => {
        if (!controller.signal.aborted) {
          setState({ error, loading: false });
          recordMetric({
            name: "api-duration",
            outcome: "failure",
            durationMs: performance.now() - start,
          });
        }
      });
    return () => controller.abort();
  }, [key, attempt]); // key explicitly identifies the request; retry owns its attempt counter.
  return { ...state, retry: () => setAttempt((value) => value + 1) };
}
