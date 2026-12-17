The purpose of this app is to edit an xml file with fixed schema with an advanced mode. An example of the schema is here "Schema/TestCampaign.save".

Create a user control based on the file of "Schema/TestCampaign.save" as EditorForm/GameSaveEditorForm (with appropriate  file name extensions)
Populate the tag names as "Labels" or "Section titles". 
Populate the array items as editable lists, these list shall be flexible regarding the number of the items in them.


Place this usercontrol onthe TabView in place of the "document" textbox.
When the application opens a document it shall be parsed into the usercontrol. Also the application shall be able to save the edited data back to the file keeping the structure, or schema.
