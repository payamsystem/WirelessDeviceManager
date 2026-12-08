# Wireless Device Manager

A small Windows 11 utility for identifying wireless mouse receivers and inspecting their USB/HID capabilities.

## Scope

Keep the first version deliberately small:

- List connected USB/HID interfaces.
- Show VID, PID, manufacturer, product, usage and report sizes.
- Group interfaces belonging to the same physical receiver when Windows exposes reliable parent-device information.
- Refresh the list when a device is connected or removed.
- Export a simple diagnostic report.

## Non-goals for the first version

- No universal pairing claims.
- No driver installation or filter drivers.
- No firmware or EEPROM writes.
- No Output/Feature report commands.
- No plugin system, database, account system, or complex architecture.

Pairing support may be considered later for a specifically identified and verified receiver protocol.

## Technology

- C# / WPF
- .NET 10 (Windows x64)
- Windows SetupAPI and HID APIs

## Development status

Initial repository. Build and hardware validation have not yet been completed.

## Safety

Discovery is read-only. Device strings and identifiers are treated as untrusted input. The application must not interfere with normal mouse or keyboard operation.


## Build

On Windows 11 with the .NET 10 SDK installed:

```powershell
dotnet restore .\src\WirelessDeviceManager\WirelessDeviceManager.csproj
dotnet build .\src\WirelessDeviceManager\WirelessDeviceManager.csproj -c Release
```

GitHub Actions also builds and publishes a self-contained Windows x64 artifact on pushes and pull requests to `main`.

## Current implementation limits

The first implementation lists Windows PnP devices in the HID class through WMI. It does not yet read raw HID report descriptors, group physical USB parents, or implement pairing. A listed HID interface is not necessarily a separate physical receiver.
