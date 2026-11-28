# Freelance Rate PRO — native Windows edition
C# / .NET 8 / WPF. No browser, WebView or JavaScript. Windows 10/11 x64 target.

Build on Windows with .NET 8 SDK: `dotnet publish FreelanceRatePRO.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish`.
Alternatively upload all files (including hidden .github folder) to a GitHub repository, open Actions > Build native Windows app > Run workflow, download the artifact and extract it. Run FreelanceRatePRO.exe. This is a portable build, not an installer or signed MSIX.

Testing: default plan should show 1196 annual billable hours, 99555.56 revenue and 83.24 hourly rate. Test zero tax, zero reserve, invalid hours, scenario save/restore, CSV, Print to PDF, theme and restart persistence. Currency labels do not convert values. Calculate & save before switching sections or exporting. Quotes and forecasts are session-only, not saved. Tax model is simplified.

Store submission: reserve product name; obtain Partner Center identity; create signed MSIX or appropriate Store installer; test on Windows and complete certification. No identity or signing credentials supplied. No trial licensing implemented. Build has not been executed in the authoring environment (Linux without .NET SDK).


Studio v1.1: replaces vertical navigation with horizontal command bar, adds overview workspace and ten embedded user-supplied illustrations. Expenses and reports shortcuts open the rate planner (not separate modules). Existing calculations and local data format retained. Native splash and multi-resolution icon included. Windows build/test still required. Upload Assets folder alongside source files. Keep your existing working build.yml; do not add a duplicate workflow if one already exists.


## v1.2 compact overview
Reduced banner and header, compact metrics and responsive 4/3/2-column workspace tiles. All existing assets and calculation code retained. Windows visual testing required.

## v1.3 Responsive Edition
Overview uses viewport height and width, adaptive 2–4 columns and a minimum height fallback for scrolling. Existing data location and calculation engine unchanged. Windows build and visual testing required.
