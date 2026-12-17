# Labyr.GameSaveEditor

A WinUI 3 desktop application targeting .NET 10 and Windows App SDK 2.7.2.

## Build and run

On Windows, install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
and the [Windows App SDK 2.7 runtime](https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads)
for your architecture. Then run:

```powershell
dotnet build .\Labyr.GameSaveEditor.csproj -p:Platform=x64
dotnet run --project .\Labyr.GameSaveEditor.csproj -p:Platform=x64
```

Use the matching platform (`x64`, `x86`, or `ARM64`) for your machine. The app
is unpackaged and does not have MSIX package identity.

Use **File > Open** to open `.save` files in tabs, one at a time. Edit the
active tab and press **Ctrl+S** to save. An asterisk marks unsaved changes;
closing a modified tab or the app prompts to save or discard them.
Text encoding and the first line-ending style are preserved when saving;
mixed line endings are normalized to the first style.
