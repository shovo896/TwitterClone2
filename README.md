# TwitterClone2

Open `Twitter Clone.sln` with the .NET 10 SDK. It builds the original
projects alongside the imported domain, utilities, demos, and tests.
There is one API host:

```sh
dotnet run --project TwitterClone.Api
dotnet test "Twitter Clone.sln"
```

Before starting the API, set `Jwt__SigningKey` in your environment to a
unique, randomly generated secret (at least 32 characters). Do not commit it.
For local PowerShell testing, you can set a fresh key for the current session:

```powershell
$jwtKey = New-Object byte[] 32
$jwtRng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $jwtRng.GetBytes($jwtKey) } finally { $jwtRng.Dispose() }
$env:Jwt__SigningKey = [Convert]::ToBase64String($jwtKey)
```

Register at `POST /api/auth/register` with `firstName`, `lastName`, `email`,
and a password of at least 12 characters. Log in with `email` and `password`
at `POST /api/auth/login`. Send the returned access token in
`Authorization: Bearer <token>` to `GET /api/auth/me`.
Accounts use the existing in-memory repository and are reset on restart.
Use HTTPS outside loopback development.

The API requires a JWT signing key supplied outside source control. Set
`Jwt__SigningKey` to a randomly generated value of at least 32 characters
(for example, through .NET user-secrets or the deployment environment).
`Jwt__Issuer`, `Jwt__Audience`, and `Jwt__ExpirationMinutes` can optionally
override their defaults.

- Existing `/api/users` and integer-ID `/api/tweets` routes remain available.
- `/api/v2/users` and `/api/v2/tweets` expose the newer DTOs and GUID tweet
  workflow. The two user routes share a user repository. The original
  integer-ID tweet store remains separate for compatibility.
- Bookmarks, follows, likes, retweets, messages, and notifications use the
  same API host. Social actions on tweets use the GUID tweet API.
- The React demo is in `frontend/` (`npm ci`, then `npm run dev`); it uses
  local demo data. The earlier static pages are in `Class 8/`.

The coursework was imported from [TwitrerClone at `8f8fe12`](https://github.com/shovo896/TwitrerClone/tree/8f8fe12ace61693983898546536c76352dbd81b7).
