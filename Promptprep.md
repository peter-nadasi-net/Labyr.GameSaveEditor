The purpose of this app is to edit an xml file with fixed schema with an advanced mode. An example of the schema is here "Schema/TestCampaign.save". - DONE

Create a user control based on the file of "Schema/TestCampaign.save" as EditorForm/GameSaveEditorForm (with appropriate  file name extensions)
Populate the tag names as "Labels" or "Section titles". 
Populate the array items as editable lists, these list shall be flexible regarding the number of the items in them. - DONE


Place this usercontrol onthe TabView in place of the "document" textbox.
When the application opens a document it shall be parsed into the usercontrol. Also the application shall be able to save the edited data back to the file keeping the structure, or schema. - DONE


I placed a Settings.json into the "Data" folder. The path with the "CurrentRootPath" key shall be used for the next steps.
Important Note: when building, compiling this app, the "Data" folder shall be copied beside to the new .exe file. (kinda ship with the build)  - DONE

Create an additional main menu item: "Data", under that a "Refresh" submenu item.  - DONE

Create a function for the Refresh submenu functionality: this function shall 
read the list of "*.asset" files from the "$CurrentRootPath/PrisonersData" folder, and write the file names into the file wihtout their extensions under this project: "Data/Prisoners.txt".   - DONE


Change the Form editor a bit: take a look at "EscapedPrisoners" section. 
Instead of "add-remove string" feature (remove it) I need a list of checkbox with the names from the Prisoners.txt - it shall be flexible: the prisoners list may change in the Prisoners.txt.
Of course, the checkbox means whether the actual prisoners name should be written to the edited "save" file, or skipped at file save. - DONE




