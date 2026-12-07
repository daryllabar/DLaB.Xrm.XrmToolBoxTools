# DLaB.Xrm.XrmToolBoxTools [![Build](https://github.com/daryllabar/DLaB.Xrm.XrmToolBoxTools/actions/workflows/build.yml/badge.svg)](https://github.com/daryllabar/DLaB.Xrm.XrmToolBoxTools/actions/workflows/build.yml)

[![Join the chat at https://gitter.im/daryllabar/DLaB.Xrm.XrmToolBoxTools](https://badges.gitter.im/Join%20Chat.svg)](https://gitter.im/daryllabar/DLaB.Xrm.XrmToolBoxTools?utm_source=badge&utm_medium=badge&utm_campaign=pr-badge&utm_content=badge)

This repository contains multiple plugins for the [XrmToolBox](https://www.XrmToolBox.com).  

## XrmToolBox Plugins
* [Early Bound Generator](https://github.com/daryllabar/DLaB.Xrm.XrmToolBoxTools/wiki/Early-Bound-Generator) - Extends and automates the creation of Early Bound Xrm classes
* [Attribute Manager](https://github.com/daryllabar/DLaB.Xrm.XrmToolBoxTools/wiki/Attribute-Manager) **BETA!!!** - Allows the addition/editing of attributes, including renaming and changing Attribute Types.  This will eventually replace the [Local to Global Option Set Converter](https://xrmoptionsetconverter.codeplex.com/).  **This is not production ready!  It is released with exactly zero warranty or support. If it deletes files or kills your family pet, you have been warned. It might work great, and it might not. It hasn't been tested against all CRM versions and entity scenarios, but it works on my machine/environment for the tasks that I have used it for.**
* Visual Studio Solution Accelerator - Setups a C# Solution (or adds to your existing solution) with the appropriate projects and shared proejcts to create Dataverse plugins, with optional unit testing build int.
* Outlook Timesheet Calculator - An app to create timesheets by sucking hours out of Outlook (Has nothing to do with Dataverse)

### Early Bound Generator V2 line endings

The global **Line Ending** setting controls generated source files and `builderSettings.json`. Choose `LF` or `CRLF`, or leave it at `Default` to retain the existing platform behavior. In the generator settings XML, it is stored inside `ExtensionConfig`:

```xml
<LineEnding>LF</LineEnding>
```

For direct Model Builder use, set `"lineEnding": "LF"` in the `dLaB.ModelBuilder` object of `builderSettings.json`. When updating that JSON file from the generator is disabled, configure it separately there.
