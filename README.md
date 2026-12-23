# TwitterClone2

The original TwitterClone2 solution stays at the repository root. The imported
TwitrerClone coursework is a separate solution, so the two APIs and domain
models can be built and run independently.

| Project | Location | Requirements |
| --- | --- | --- |
| TwitterClone2 | `Twitter Clone.sln` | .NET 10 SDK |
| TwitrerClone coursework | `coursework/TwitrerClone/TwitterClone.sln` | .NET 8 SDK and runtime |
| Coursework React frontend | `coursework/TwitrerClone/frontend/` | Node.js version compatible with the locked Vite dependencies |

Run the coursework tests from the repository root:

```sh
dotnet test coursework/TwitrerClone/TwitterClone.sln
```

For the frontend, change into `coursework/TwitrerClone/frontend` and run
`npm ci` followed by `npm run dev`.

Imported from [shovo896/TwitrerClone at `8f8fe12`](https://github.com/shovo896/TwitrerClone/tree/8f8fe12ace61693983898546536c76352dbd81b7).
