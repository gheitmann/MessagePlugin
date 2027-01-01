# MessagePlugin

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MessagePlugin/
- Original author(s): and-81
- Licence: No licence file in the fetched source; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Process plugin for MediaPortal 1.39 that bridges external Windows messages (`WM_APP` 0x8000, `WParam` 0x18, `LParam` = remote button code) into the MediaPortal input handler.

## Package

`dist/MessagePlugin_Titan.mpe1` (6,797 bytes, 2 files) installs:

- `MessagePlugin.dll` to `Plugins\process`
- `MessagePlugin.xml` (Microsoft MCE remote mapping) to `defaults\InputDeviceMappings`

Install from MediaPortal Configuration via *Extensions -> File -> Install package*. The plugin is a process plugin (`MediaPortal.Plugins.MessagePlugin`); configure it in MediaPortal Configuration under Plugins.

## Status

- Builds against MediaPortal 1.39 for x64 and x86 (MSBuild): 0 errors; AnyCPU.
- `CompatibleVersion` set to 1.39.0.0; removed obsolete `MediaPortal.Hardware` using directive.
- MPE1 static preflight: PASS (2 package files).
- Portable client smoke x64: PASS; plugin loaded, default input mapping loaded (`MAP: using default mappings for MessagePlugin`), process start and stop 0 errors.
- Portable client smoke x86: PASS.
- Not tested: sending an actual `WM_APP` Windows message from an external automation tool to trigger an input action.

## Building

Open `MessagePlugin/MessagePlugin.csproj` with .NET Framework 4.7.2 and MediaPortal 1.39 references.

## Origin and licence

See `NOTICE.md`.
