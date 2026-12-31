# AI.md: 3d-unity-language (for coding agents)

`com.itkamianets.3d-unity-language`: namespace and assembly `ITKamianets.Engine.Language`. Depends on `3d-unity-core` (`EngineStorage`). Unity 6000.7.

| File | Public API |
| --- | --- |
| `Runtime/Say.cs` | `Language`, `Say`: `Begin(game, books)`, `Load`, `Choose`, `Use`, `Fixed`, `It`, `Has`, event `Changed` |
| `Runtime/SignText.cs` | `SignText.English` |
| `Editor/MissingTexts.cs` | `MissingTexts.In(files, known)` |

## Traps

- Call `Begin` in `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` and, for tests and tools, in `[InitializeOnLoadMethod]` too.
- The first book that has a text wins: give the book of the game first, so a game can word a text of a package in its own way.
- The choice is saved as `<game>.language`. Never change the name of the game there, or players lose their language.
- The namespace and the enum have the same name. In a file of another `ITKamianets.Engine` package write `Say.Language` or the full name of the enum.
