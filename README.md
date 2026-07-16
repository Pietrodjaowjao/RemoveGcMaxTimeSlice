# Remove GC Max Time Slice

A BepInEx IL2CPP plugin. It removes the `gc-max-time-slice=...` entry from the game's `boot.config`.

## Install

Build in Release mode, then copy `RemoveGcMaxTimeSlice.Plugin.dll` to `BepInEx/plugins/`.

On the first launch, the plugin updates `boot.config` and closes the game because Unity has already read the old configuration. Launch the game again to use the change. Once the entry is absent, the plugin leaves both the file and game untouched.

## License

This project is licensed under the [MIT License](LICENSE).
