# TwitterClone2

Open `Twitter Clone.sln` with the .NET 10 SDK. The solution contains the API,
application, domain, infrastructure, utilities, demo, and domain tests.

```sh
dotnet run --project TwitterClone.Api
dotnet test "Twitter Clone.sln"
```

- User and tweet endpoints are under `/api/v2`; tweet IDs are GUIDs.
- Bookmarks, follows, likes, retweets, messages, and notifications are also
  available from the API host.
- The React demo is in `frontend/` (`npm ci`, then `npm run dev`) and uses
  local demo data.
