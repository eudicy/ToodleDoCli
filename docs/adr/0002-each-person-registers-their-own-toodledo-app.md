# Each person registers their own Toodledo App

Toodledo requires a client ID and a client secret for every token request,
and any signed-in person can register a **Toodledo App** for free. The
project ships no shared client ID or secret: each person registers their own
**Toodledo App** and gives its client ID and secret to `toodledocli login`.
A secret published in an open-source repository could be reused by anyone,
and all users would share whatever limits Toodledo sets per **Toodledo
App**. With their own **Toodledo App**, all access stays inside the person's
**Account**, which fits the promise that users can check what the tool does
with it.

## Considered Options

- **One project-owned Toodledo App, secret shipped in the repository**:
  easiest setup, rejected for the reasons above.

## Consequences

- Setup takes an extra step, so the docs must walk through the registration,
  including the redirect URL to enter for the paste-back **Login**.
- The client secret is stored next to the refresh token in the credentials
  file, which is written with mode `0600`.
