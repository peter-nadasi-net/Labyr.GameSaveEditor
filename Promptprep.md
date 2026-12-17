Please, generate the boilerplate of empty .NET (dotnet) project that will use c#, and the latest WinUI as dev platform.
This will be a desktop application. - DONE

Please add a File main menu item to the mainwindow, and under it Open submenu item. Clicking that 'Open' menu item shall open a standard file browser. The file browser shall filter for files with ".save" file extension. - DONE

After the user selects the file, there shall be a new child window open with the content of the file, like a Notepad, with multiline, full paged, vertically scrollable textbox. The filename shall be appear on the top of this new window. - DONE

Let's change the direction of the GUI development: instead of using child-window (can be removed from the code), lets use tabview:
shall be able to display multiple file at once, but still opening them one by one. The tabview "pages" shall contain a the vertically scrollable stretchet multiline textbox which displays the file contents. - DONE
If there is an attribute for word-wrap, then set it to true, otherwise DON'T start to iterate this function. - DONE

The changes shall be saved on keystroke of "CTRL+S". - DONE

