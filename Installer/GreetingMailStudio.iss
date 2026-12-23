[Setup]
AppName=GreetingMail Studio
AppVersion=1.3.0
AppPublisher=OpenSource (Nasuh AKAY)
DefaultDirName={autopf}\GreetingMailStudio
OutputBaseFilename=GreetingMail_Studio_Setup_1.3.0
Compression=lzma
SolidCompression=yes

[Files]
Source: "..\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\GreetingMail Studio"; Filename: "{app}\GreetingMailStudio.exe"
Name: "{autodesktop}\GreetingMail Studio"; Filename: "{app}\GreetingMailStudio.exe"
