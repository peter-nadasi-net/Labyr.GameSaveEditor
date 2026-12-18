The purpose of this app is to edit an xml file with fixed schema with an advanced mode. An example of the schema is here "Schema/TestCampaign.save". - DONE

Create a user control based on the file of "Schema/TestCampaign.save" as EditorForm/GameSaveEditorForm (with appropriate  file name extensions)
Populate the tag names as "Labels" or "Section titles". 
Populate the array items as editable lists, these list shall be flexible regarding the number of the items in them. - DONE


Place this usercontrol onthe TabView in place of the "document" textbox.
When the application opens a document it shall be parsed into the usercontrol. Also the application shall be able to save the edited data back to the file keeping the structure, or schema. - DONE


I placed a Settings.json into the "Data" folder. The path with the "CurrentRootPath" key shall be used for the next steps.
Important Note: when building, compiling this app, the "Data" folder shall be copied beside to the new .exe file. (kinda ship with the build)

Create an additional main menu item: "Data", under that a "Refresh" submenu item.

Create a function for the Refresh submenu functionality: this function shall 
read the list of "*.asset" files from the "$CurrentRootPath/PrisonersData" folder, and write the file names into the file under this project: "Data/Prisoner.txt". 


