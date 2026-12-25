# Healing AutoCancel (SPT 5.0)

Makes healing less dumb: when a healing item has finished its job, the client cancels the animation instead of making you wait for it to run out.

**Compatible with:** SPT 5.0.x (EFT 1.3.5, BepInEx 6 / IL2CPP)

## Features

- Automatically cancels the med animation once the targeted body part is at full health and nothing is bleeding.
- Cancels when a medkit has no HP resource left.
- Toggle in the BepInEx config (`EnableAutoHealCanceling`).

Works well alongside Continuous Healing, which chains healing across limbs.

## Installation

1. Download the latest release zip.
2. Extract it into your SPT root folder so the file ends up at:

   ```
   BepInEx/plugins/HealingAutoCancel.dll
   ```

3. Launch the game. The config file is created on first run in `BepInEx/config`.

This build will not work on 4.x.!!! For 4.x, use an older release.

## Building from source

Requirements: Visual Studio 2022+ (or the .NET 10 SDK).

1. Clone the repo.
2. Restore and build in Release. Packages come from the SP-Tushonka NuGet feed configured in `NuGet.Config`. No game install is needed to compile.
3. Output: `bin/Release/net10.0/HealingAutoCancel.dll`.

## Credits

- Original mod by [minihazel](https://github.com/minihazel/HealingAutoCancel).
- Forge version by IhanaMies, with SPT 4.0 update by Devraccoon.
- SPT 5.0 port by VRDoktor.

## License

See [LICENSE.txt](LICENSE.txt).
