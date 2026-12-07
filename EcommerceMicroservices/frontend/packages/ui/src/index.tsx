import { Component, type ErrorInfo, type ReactNode } from "react";

export function Loading() {
  return <p role="status">Loading…</p>;
}
export class ErrorBoundary extends Component<
  { children: ReactNode },
  { failed: boolean }
> {
  state = { failed: false };
  static getDerivedStateFromError() {
    return { failed: true };
  }
  componentDidCatch(_error: Error, _info: ErrorInfo) {
    /* Report only sanitized events via observability integration. */
  }
  render() {
    return this.state.failed ? (
      <section role="alert">
        <h2>This page could not be displayed.</h2>
        <button onClick={() => this.setState({ failed: false })}>
          Try again
        </button>
      </section>
    ) : (
      this.props.children
    );
  }
}
