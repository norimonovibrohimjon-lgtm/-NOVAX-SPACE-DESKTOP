# NOVAX SPACE

A Windows desktop workspace for file management, storage monitoring, duplicate detection and ZIP backups.

**Preview:** 0.1.0  
**Platform target:** Windows 7 SP1 / Windows 10 / Windows 11  
**Technology:** C# WinForms, .NET Framework 4.8

## Source package

The complete source files are stored directly in this repository. Clone or download the repository, open `NOVAX-SPACE.sln` in Visual Studio, and build the `Release` configuration.

## Features in Preview 0.1.0

- Browse folders and open files with their default Windows application.
- Search names in the current folder.
- Rename items and move items to the Windows Recycle Bin.
- View connected drive capacity.
- Find exact duplicate files using SHA-256.
- Create ZIP backups of selected folders.
- Dark NOVAX interface.

Duplicate detection is report-only: the app does not automatically delete duplicates. Files are processed locally.

## Build

Requires .NET Framework 4.8 Developer Pack and Visual Studio/MSBuild. To build the installer, install Inno Setup 6 and compile `installer/NOVAX-Space.iss`.

GitHub Actions workflow: `.github/workflows/build.yml`.

## Compatibility note

Windows 7 requires Service Pack 1 and .NET Framework 4.8 prerequisites. Compatibility must be verified on an actual Windows 7 installation before release.

## License

MIT.
