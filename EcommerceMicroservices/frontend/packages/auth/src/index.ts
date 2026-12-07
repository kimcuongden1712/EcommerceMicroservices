// Anonymous-only foundation. Provider/token lifecycle requires ADR-MFE-010 approval.
export interface Session {
  readonly authenticated: false;
}
export const anonymousSession: Session = Object.freeze({
  authenticated: false,
});
