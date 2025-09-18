using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace Trevit
{
    [Transaction(TransactionMode.Manual)]
    public class TrevitApplication : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Create the Trevit ribbon tab
            application.CreateRibbonTab("Trevit");

            // Create the ribbon panel
            RibbonPanel panel = application.CreateRibbonPanel("Trevit", "Checklist Tools");

            // Add Generate Checklist button
            PushButtonData generateButtonData = new PushButtonData(
                "GenerateChecklist", 
                "Generate\nChecklist", 
                Assembly.GetExecutingAssembly().Location, 
                "Trevit.GenerateChecklistCommand");
            
            PushButton generateButton = panel.AddItem(generateButtonData) as PushButton;
            generateButton.ToolTip = "Generate or open the project checklist";
            generateButton.LargeImage = GetEmbeddedImage("Trevit.Resources.checklist_32.png");

            // Add Toggle Visibility button
            PushButtonData toggleButtonData = new PushButtonData(
                "ToggleChecklist", 
                "Toggle\nVisibility", 
                Assembly.GetExecutingAssembly().Location, 
                "Trevit.ToggleChecklistCommand");
            
            PushButton toggleButton = panel.AddItem(toggleButtonData) as PushButton;
            toggleButton.ToolTip = "Show or hide the checklist window";
            toggleButton.LargeImage = GetEmbeddedImage("Trevit.Resources.visibility_32.png");

            // Add separator
            panel.AddSeparator();

            // Add Import CSV button
            PushButtonData importButtonData = new PushButtonData(
                "ImportChecklist", 
                "Import\nCSV", 
                Assembly.GetExecutingAssembly().Location, 
                "Trevit.ImportChecklistCommand");
            
            PushButton importButton = panel.AddItem(importButtonData) as PushButton;
            importButton.ToolTip = "Import checklist items from CSV file";
            importButton.LargeImage = GetEmbeddedImage("Trevit.Resources.import_32.png");

            // Add Export CSV button
            PushButtonData exportButtonData = new PushButtonData(
                "ExportChecklist", 
                "Export\nCSV", 
                Assembly.GetExecutingAssembly().Location, 
                "Trevit.ExportChecklistCommand");
            
            PushButton exportButton = panel.AddItem(exportButtonData) as PushButton;
            exportButton.ToolTip = "Export checklist items to CSV file";
            exportButton.LargeImage = GetEmbeddedImage("Trevit.Resources.export_32.png");

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            // Close any open checklist windows
            ChecklistManager.Instance.CloseWindow();
            return Result.Succeeded;
        }

        private BitmapImage GetEmbeddedImage(string resourceName)
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream != null)
                {
                    var bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                    return bitmapImage;
                }
            }
            catch { }
            
            return null; // Return null if image not found, Revit will use default
        }
    }
}
