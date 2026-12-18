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

Use **File > Open** to open XML `.save` files in tabs, one at a time. Edit the
fields in the form and use the add and remove buttons to edit lists. The
**EscapedPrisoners** checkboxes come from `Data\Prisoners.txt` beside the
application; checked names are saved as escaped prisoners. Names already in the
save but missing from that file remain available and are marked accordingly.
Use **Data > Refresh** to regenerate the list from the configured game assets
and update open forms; reopening a save also reads the current list. Turn on
**Advanced mode** to edit the XML directly; it must be well-formed and have a
`GameSaveData` root before switching back to the form or saving. The form
preserves XML elements and attributes it does not specifically recognize.
Press **Ctrl+S** to save the active tab. An asterisk marks unsaved changes;
closing a modified tab or the app prompts to save or discard them.
Text encoding and the first line-ending style are preserved when saving;
mixed line endings are normalized to the first style. If an XML declaration
specifies a different encoding from the file's actual encoding, it is corrected
when the file is saved. The form does not validate game-specific field values.
