![Ancients-Select-all preview](assets/preview.webp)

# Ancients-Select-all

[한국어](README.ko.md)

A Slay the Spire 2 mod that shows every currently valid relic choice for supported Ancient events and keeps the list scrollable inside the original 3-choice UI area.

[Download](https://github.com/chocotea1008/STS2-Ancients-Select-All/releases)

## Features

- Shows all currently valid relic options instead of only 3.
- Keeps scrolling inside the original Ancient choice box.
- Supports per-Ancient JSON toggles.
- Includes a best-effort compatibility path for updated or modded Ancients through `AdditionalEnabledAncients`.

## Supported built-in Ancients

- `Neow`
- `Pael`
- `Tanx`
- `Vakuu`
- `Darv`
- `Orobas`
- `Tezcatara`
- `Nonupeipe`

## Install the built version

1. Copy the folder inside `release/ancient_all_relics_scroll/` to your `Slay the Spire 2/mods/` directory.
2. The final path should be `Slay the Spire 2/mods/ancient_all_relics_scroll/`.
3. Start the game with mod loading enabled.

You can also use `release/ancient_all_relics_scroll.zip`.

## Configuration

Edit `ancient_all_relics_scroll.config.json` inside the mod folder.

Default behavior:

- `Neow` is `true`
- Every other built-in Ancient is `false`

Example:

```json
{
  "Neow": true,
  "Pael": false,
  "Tanx": false,
  "Vakuu": false,
  "Darv": false,
  "Orobas": false,
  "Tezcatara": false,
  "Nonupeipe": false,
  "AdditionalEnabledAncients": []
}
```

`AdditionalEnabledAncients` accepts either an Ancient event id or a class name.

The internal mod id and file names stay as `ancient_all_relics_scroll` for compatibility.

## Build from source

1. Clone this repository into `Slay the Spire 2/_mod_sources/STS2-Ancients-Select-All`.
2. Run `dotnet build STS2-Ancients-Select-All.csproj -c Release`.
3. The project copies the dll, manifest, and config to `Slay the Spire 2/mods/ancient_all_relics_scroll`.

The source code uses the `AncientsSelectAll` namespace.

## Notes

- Generic compatibility works best when the Ancient uses the standard game pattern with `AllPossibleOptions` and lock state handling.
- The source project is included at the repository root.
- The ready-to-install build is included in `release/`.
