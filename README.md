# SftTabs/NET Samples

C# and VB.NET sample projects for **SftTabs/NET 3.0**, a Windows Forms tab control for .NET 10 and the .NET Framework, with tabs on any side, one scrollable row or multiple rows, and eight looks.

![The SftTabs/NET DemoSample](images/sfttabs-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftTabs%20NET%203%200?ProductId=3133)** · **[Documentation](https://softelvdm.com/Documentation/SftTabs%20NET%203%200)**

## What SftTabs/NET does

- Tabs on the top, bottom, left or right side of the control
- Eight looks: the current Windows theme, classic three-dimensional, flat, buttons, underline, document, rounded and pills
- One scrollable row of tabs or multiple rows, with several row layouts
- Tabs built from parts: text, images, buttons, check boxes, radio buttons and progress bars, with horizontal or vertical text
- Tab pages hosting the controls of each tab, or just the row of tabs without pages
- Close buttons on tabs, Close, Minimize and Restore buttons, and tabs the user reorders by dragging
- Tabs saved and loaded as XML documents
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftTabs/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | An overview of the tab control, with options that change its look, tab position, rows, buttons and other properties |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events the tab control raises |

The documentation's [Samples](https://softelvdm.com/Documentation/SftTabs%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftTabs/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftTabs%20NET%203%200?ProductId=3133); the free trial works. Setup installs the control in `C:\Program Files (x86)\Softelvdm\SftTabs NET 3.0\Bin`, where the sample projects look for it.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the control is installed in another folder, set the `SftTabsNETBin` environment variable to its `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftTabsNET` NuGet package that Setup installs, as described in [Using SftTabs/NET with .NET 10](https://softelvdm.com/Documentation/SftTabs%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftTabs/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftTabs/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
