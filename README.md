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
