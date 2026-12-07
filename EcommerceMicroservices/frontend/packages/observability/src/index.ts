export interface Metric {
  name: "route-load" | "api-duration" | "module-failure";
  durationMs?: number;
  outcome: "success" | "failure";
}
export function recordMetric(metric: Metric) {
  // Explicit allowlist: never serialize errors, URLs, credentials or user payloads.
  performance.mark("ecommerce:" + metric.name + ":" + metric.outcome);
}
