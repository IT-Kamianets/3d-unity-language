# 3d-unity-language

The language of a game, English and Ukrainian. The English sentence is the key, so code reads as plain English, and a missing translation shows English instead of nothing.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-language.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-language": "https://github.com/IT-Kamianets/3d-unity-language.git#v0.1.0"
  }
}
```

The versions are listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-language/releases) with their changelog. Unity needs 6000.7 or newer.

### Logic

- `Say.Begin("coffee-shop", Ukrainian.Texts)`: once, before the first text. A package with its own texts gives a second book, for example `SimUiTexts.Ukrainian`.
- `Say.It("Day {0}", 4)`: a text in the language of the player.
- `Say.Load()` at the start, `Say.Choose(language)` in the settings. The choice stays on the device.
- `SignText`: a `TextMesh` in the world that changes with the language.
- `MissingTexts.In(files, known)`: for a test. It finds sentences of the code that nobody translated.

### Status

Used by Coffee Shop Business Simulator.
