# Freelance Rate PRO — native Windows edition
C# / .NET 8 / WPF. No browser, WebView or JavaScript. Windows 10/11 x64 target.

Build on Windows with .NET 8 SDK: `dotnet publish FreelanceRatePRO.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish`.
Alternatively upload all files (including hidden .github folder) to a GitHub repository, open Actions > Build native Windows app > Run workflow, download the artifact and extract it. Run FreelanceRatePRO.exe. This is a portable build, not an installer or signed MSIX.

Testing: default plan should show 1196 annual billable hours, 99555.56 revenue and 83.24 hourly rate. Test zero tax, zero reserve, invalid hours, scenario save/restore, CSV, Print to PDF, theme and restart persistence. Currency labels do not convert values. Calculate & save before switching sections or exporting. Quotes and forecasts are session-only, not saved. Tax model is simplified.

Store submission: reserve product name; obtain Partner Center identity; create signed MSIX or appropriate Store installer; test on Windows and complete certification. No identity or signing credentials supplied. No trial licensing implemented. Build has not been executed in the authoring environment (Linux without .NET SDK).
