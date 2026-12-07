export async function loadConfig(): Promise<{
  application: string;
  release: string;
}> {
  const response = await fetch("/runtime-config.json", { cache: "no-store" });
  if (!response.ok) throw new Error("Application configuration unavailable.");
  const value: unknown = await response.json();
  if (
    !value ||
    typeof value !== "object" ||
    !("application" in value) ||
    value.application !== "admin-shell" ||
    !("release" in value) ||
    typeof value.release !== "string"
  )
    throw new Error("Invalid application configuration.");
  return { application: value.application, release: value.release };
}
