export function App({ release }: { release: string }) {
  return (
    <>
      <a className="skip-link" href="#content">
        Skip to content
      </a>
      <header>
        <a href="/">Ecommerce · Administration</a>
        <span className="muted">Public platform foundation</span>
      </header>
      <main id="content" tabIndex={-1}>
        <h1>Administration</h1>
        <p>
          Administration is not available until the identity and authorization
          design is approved.
        </p>
        <small className="muted">Release {release}</small>
      </main>
    </>
  );
}
