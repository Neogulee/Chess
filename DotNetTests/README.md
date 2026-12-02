# .NET rules tests

Compiles the game rules (`Assets/Scripts`, without views) on plain .NET and runs the
EditMode tests in `Assets/Tests/EditMode` against them. No Unity installation or license is needed.

```sh
dotnet test DotNetTests/Chess.Tests/Chess.Tests.csproj
```

- `Chess.Core` targets .NET Standard 2.1 with C# 9, like Unity 6, so API or syntax that Unity
  would reject is also rejected here.
- `UnityShim` replaces the UnityEngine types the rules use. `Resources` reads the real
  `.asset` files from `Assets/Resources`, so tests use the actual game data.
- Scripts that need the engine (views, MonoBehaviours, scenes) are listed in
  `Chess.Core.csproj` and are only compiled by the Unity CI job. `UnityScriptSyntaxTests` still
  parses them (and editor scripts) as C# 9, so syntax errors are caught here; type errors are not.
