# NOVAX PC LAB

A Windows desktop diagnostics tool for reviewing system information, Windows event warnings/errors, device configuration status, startup entries and drive capacity.

**Preview:** 0.1.0  
**Platform target:** Windows 7 SP1 / Windows 10 / Windows 11  
**Technology:** C# WinForms, .NET Framework 4.8, WMI

## Features

- CPU, RAM, GPU and Windows version overview.
- Review recent Windows System event warnings and errors, including common power, hardware, graphics and storage event sources.
- Read Plug and Play device configuration errors from WMI.
- Inspect standard Windows startup Run entries (read-only).
- View drive capacity and free space.
- Export a local text diagnostic report.

## Safety and privacy

NOVAX PC LAB is an informational diagnostic utility. It does not automatically change registry entries, uninstall drivers, delete files, modify partitions, or run repair commands. It reads selected local Windows system information. Reports may contain the computer name, Windows username, device names, event messages and installed application startup commands. Review a report before sharing it.

## Build

Requires .NET Framework 4.8 Developer Pack and Visual Studio/MSBuild. Open `NOVAX-SPACE.sln` and build the Release configuration.

GitHub Actions builds Windows artifacts for the `novax-pc-lab` branch and `main`.

## Compatibility note

Windows 7 requires Service Pack 1 and .NET Framework 4.8 prerequisites. WMI and Event Log access can vary by Windows edition and account permissions. Compatibility must be checked on an actual Windows 7 system before public release.

## License

MIT.
