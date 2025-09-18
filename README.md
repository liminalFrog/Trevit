# Trevit - Revit Enhancement Add-in

Trevit is a powerful add-in for Autodesk Revit 2026 that provides additional tools and functionality to enhance your workflow.

## Features

- **Custom Trevit Tab**: A dedicated tab in the Revit ribbon with organized panels
- **Trevit Panel**: Contains the About button with information about the add-in
- **Checklist Panel**: Contains a dockable checklist panel for project management
- **Clash Panel**: Contains a clash toggle button for marking elements with clash status

## Quick Start

### Prerequisites

1. Autodesk Revit 2026 installed
2. Visual Studio 2019 or later (or .NET Framework 4.8 SDK)
3. .NET Framework 4.8

### Easy Installation (Recommended)

1. **Build the project:**
   - Run `build.bat` (or `build.ps1` for PowerShell)
   - This will automatically update the project file and build the add-in

2. **Install the add-in:**
   - **Close Revit first** (if running) to unlock the DLL file
   - Run `install.bat` as Administrator
   - This will copy the files to the correct Revit add-ins directory

3. **Start Revit** and look for the new "Trevit" tab in the ribbon

### Manual Build and Installation

#### Building

1. Replace `Trevit.csproj` with the content of `Trevit_New.csproj`
2. Update the Revit API reference paths in the project file if needed:
   ```xml
   <Reference Include="RevitAPI">
     <HintPath>C:\Program Files\Autodesk\Revit 2026\RevitAPI.dll</HintPath>
     <Private>False</Private>
   </Reference>
   <Reference Include="RevitAPIUI">
     <HintPath>C:\Program Files\Autodesk\Revit 2026\RevitAPIUI.dll</HintPath>
     <Private>False</Private>
   </Reference>
   ```
3. Build the solution in Release mode

#### Manual Installation
1. Copy `bin\Release\Trevit.dll` to `%ProgramData%\Autodesk\Revit\AddIns\2026\Trevit\`
2. Copy `Trevit.addin` to `%ProgramData%\Autodesk\Revit\AddIns\2026\`
3. Restart Revit

### Using the WiX Installer (Advanced)

1. Install WiX Toolset v3.11+
2. Build the `TrevitInstaller.wixproj` project
3. Run the generated MSI file
4. Restart Revit

## Project Structure

```
Trevit/
??? Application.cs              # Main application class that creates the ribbon
??? Commands/
?   ??? AboutCommand.cs         # About dialog command
?   ??? ChecklistCommand.cs     # Checklist toggle command
?   ??? ClashCommand.cs         # Clash status toggle command
??? Models/
?   ??? ChecklistItem.cs        # Data model for checklist items
??? Services/
?   ??? ChecklistDataService.cs # Data management for checklist storage
??? UI/
?   ??? ChecklistDockablePane.cs      # Dockable pane provider
?   ??? ChecklistPanel.cs             # Main checklist interface
?   ??? ChecklistItemDialog.cs        # Add/edit item dialog
??? Resources/
?   ??? icons/                  # Icon files for buttons (16px, 24px, 32px, 48px, 96px)
?       ??? Trevit-*.png        # Main Trevit icons
?       ??? Trevit-checklist-*.png  # Checklist icons
?       ??? Trevit-clash-*.png  # Clash icons
??? Installer/
?   ??? Product.wxs             # WiX installer definition
?   ??? TrevitInstaller.wixproj # Installer project file
??? Trevit.addin               # Revit add-in manifest
??? Trevit_New.csproj          # Updated project file with Revit references
??? build.bat / build.ps1      # Build scripts
??? install.bat                # Installation script
??? README.md                  # This file
```

## Usage

After installation, you'll see a new "Trevit" tab in the Revit ribbon with:

### 1. **Trevit Panel** (leftmost)
- **About Button**: Shows information about the add-in

### 2. **Checklist Panel**
- **Toggle Checklist Button**: Opens/closes the Trevit Checklist dockable panel
  
#### **Checklist Features:**
- **Dockable Panel**: Opens docked on the right side, similar to Properties panel
- **Default Items**: Comes pre-loaded with 18 standard project checklist items:
  - Project Information & Save
  - Grid Lines
  - Levels
  - Exterior Walls
  - Doors
  - Windows
  - Slab
  - Roof
  - Awning & Columns
  - Trim & Gutters
  - Create Downspouts
  - Interior Walls
  - Stairs
  - Flooring
  - Ceilings
  - Cabinetry
  - Fixtures & Panels
  - Sheets

- **Item Management**: 
  - ? **Check/Uncheck Items**: Click checkboxes to mark completion
  - ? **Add Items**: Create new checklist items
  - ?? **Edit Items**: Modify existing item names
  - ??? **Delete Items**: Remove unwanted items
  - ?? **Reorder Items**: Move items up/down to organize the list

- **Import/Export**:
  - ?? **Import CSV**: Load checklist from CSV file (overwrites current list)
  - ?? **Export CSV**: Save current checklist with completion status
  - CSV format: `Name,IsChecked,Order`

- **Data Storage**: 
  - Checklist is saved in the Revit project itself using ExtensibleStorage
  - Data persists with the project file
  - Each project maintains its own checklist state

- **Progress Tracking**: Status bar shows completion percentage (e.g., "12/18 (67%)")

### 3. **Clash Panel**
- **Clash Button**: Toggle clash status for selected elements
  - Select one or more elements in the model
  - Click the Clash button to toggle their clash status
  - The command will show a summary of how many elements were marked as having clashes

### Checklist Workflow

1. **Open the Checklist**: Click "Toggle Checklist" to open the dockable panel
2. **Use Default Items**: Start with the 18 pre-loaded standard items, or customize as needed
3. **Track Progress**: Check off items as you complete them - progress is automatically saved
4. **Customize**: Add project-specific items, reorder, or remove items that don't apply
5. **Import/Export**: Share checklists between projects or team members via CSV files
6. **Project Integration**: Checklist state is saved with the Revit project

### Clash Functionality

The Clash button allows you to mark elements as having clash issues:

- **Supported Elements**: Walls, floors, roofs, columns, structural framing, doors, windows, furniture, equipment, fixtures, pipes, ducts, cable trays, and conduits
- **Parameter**: Uses a custom parameter called "Trevit_HasClash" (if available)
- **Workflow**: 
  1. Select elements in the 3D view or any other view
  2. Click the Clash button
  3. Elements will toggle between "clash" and "no clash" status
  4. A dialog will show the results

**Note**: The clash functionality currently requires a custom parameter named "Trevit_HasClash" to be added to your project. In future versions, this may use graphics overrides or other visualization methods.

## Troubleshooting

### Build Issues
- Ensure Revit 2026 is installed in the default location
- Update the RevitAPI and RevitAPIUI reference paths in the project file if needed
- Make sure .NET Framework 4.8 is available

### Installation Issues
- **Close Revit completely** before running `install.bat` to unlock the DLL file
- Run `install.bat` as Administrator
- Manually check that files are copied to the correct locations
- Verify that the `Trevit.addin` file is in `%ProgramData%\Autodesk\Revit\AddIns\2026\`

### Add-in Not Loading
- Check Revit's Add-In Manager for error messages
- Verify all dependencies are available
- Check that the assembly is not blocked (right-click ? Properties ? Unblock)

### Checklist Issues
- If checklist doesn't save: Ensure you have write permissions to the project file
- If default items don't appear: The add-in will create them automatically on first use
- Import failures: Check CSV format and ensure file is not corrupted

### Clash Button Issues
- Ensure you have elements selected before clicking the Clash button
- Only certain categories of elements support clash parameters
- The "Trevit_HasClash" parameter must exist in your project template

## Development Notes

- The project targets .NET Framework 4.8 for compatibility with Revit 2026
- Icons are embedded as resources in the assembly
- The installer uses WiX to create an MSI package
- Use `Trevit_New.csproj` instead of the original `Trevit.csproj`
- The checklist uses Windows Forms with WindowsFormsHost for Revit integration
- Data is stored using Revit's ExtensibleStorage API for project persistence
- The clash functionality uses the Revit API's Transaction system for reliable parameter updates

## Future Enhancements

- Convert checklist UI to native WPF for better integration
- Add checklist templates for different project types
- Add graphics overrides for clash visualization
- Create custom project parameters automatically
- Add more tools and features to enhance the Revit workflow
- Expand the ribbon with additional panels and commands
- Add clash detection and reporting features
- Implement task assignments and due dates
- Add checklist sharing and synchronization capabilities

## License

[Add your license information here]