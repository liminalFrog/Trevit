using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;
using Trevit.UI;

namespace Trevit
{
    public class Application : IExternalApplication
    {
        private static ChecklistDockablePane checklistPane;
        private static DockablePaneId checklistPaneId = new DockablePaneId(new Guid("12345678-1234-1234-1234-123456789ABC"));
        private static UIApplication lastUIApplication;

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                CreateRibbonTab(application);
                RegisterDockablePanes(application);
                
                // Subscribe to document events to refresh checklist when documents change
                application.ControlledApplication.DocumentOpened += OnDocumentOpened;
                application.ControlledApplication.DocumentClosed += OnDocumentClosed;
                
                // Subscribe to document save events to automatically save checklist
                application.ControlledApplication.DocumentSaving += OnDocumentSaving;
                application.ControlledApplication.DocumentSaved += OnDocumentSaved;
                
                // Subscribe to document changed events as additional save opportunity
                application.ControlledApplication.DocumentChanged += OnDocumentChanged;
                
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to load Trevit: {ex.Message}");
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                // Unsubscribe from events
                application.ControlledApplication.DocumentOpened -= OnDocumentOpened;
                application.ControlledApplication.DocumentClosed -= OnDocumentClosed;
                application.ControlledApplication.DocumentSaving -= OnDocumentSaving;
                application.ControlledApplication.DocumentSaved -= OnDocumentSaved;
                application.ControlledApplication.DocumentChanged -= OnDocumentChanged;
            }
            catch
            {
                // Ignore errors during shutdown
            }
            
            return Result.Succeeded;
        }

        private void RegisterDockablePanes(UIControlledApplication application)
        {
            try
            {
                // Create and register the checklist dockable pane
                checklistPane = new ChecklistDockablePane();
                application.RegisterDockablePane(checklistPaneId, "Trevit Checklist", checklistPane);
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to register dockable panes: {ex.Message}");
            }
        }

        public static void ShowChecklist(UIApplication uiApp)
        {
            try
            {
                if (checklistPane != null)
                {
                    // Always set UI application to ensure we're working with the current document
                    checklistPane.SetUIApplication(uiApp);
                    lastUIApplication = uiApp;
                    
                    var dockablePane = uiApp.GetDockablePane(checklistPaneId);
                    dockablePane.Show();
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to show checklist: {ex.Message}");
            }
        }

        public static void HideChecklist(UIApplication uiApp)
        {
            try
            {
                var dockablePane = uiApp.GetDockablePane(checklistPaneId);
                dockablePane.Hide();
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to hide checklist: {ex.Message}");
            }
        }

        public static bool IsChecklistVisible(UIApplication uiApp)
        {
            try
            {
                var dockablePane = uiApp.GetDockablePane(checklistPaneId);
                return dockablePane.IsShown();
            }
            catch
            {
                return false;
            }
        }

        private void CreateRibbonTab(UIControlledApplication application)
        {
            // Create the Trevit tab
            string tabName = "Trevit";
            application.CreateRibbonTab(tabName);

            // Create the Trevit ribbon panel (first on the left)
            RibbonPanel trevitPanel = application.CreateRibbonPanel(tabName, "Trevit");
            
            // Create the Checklist ribbon panel
            RibbonPanel checklistPanel = application.CreateRibbonPanel(tabName, "Checklist");

            // Create the Clash ribbon panel
            RibbonPanel clashPanel = application.CreateRibbonPanel(tabName, "Clash");

            // Add About button to Trevit panel
            CreateAboutButton(trevitPanel);

            // Add Checklist toggle button to Checklist panel
            CreateChecklistButton(checklistPanel);

            // Add Clash toggle button to Clash panel
            CreateClashButton(clashPanel);
        }

        private void CreateAboutButton(RibbonPanel panel)
        {
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            
            PushButtonData aboutButtonData = new PushButtonData(
                "AboutButton",
                "About",
                assemblyPath,
                "Trevit.Commands.AboutCommand")
            {
                LargeImage = GetEmbeddedImage("Trevit.Resources.icons.Trevit-32.png"),
                Image = GetEmbeddedImage("Trevit.Resources.icons.Trevit-16.png"),
                ToolTip = "About Trevit"
            };

            panel.AddItem(aboutButtonData);
        }

        private void CreateChecklistButton(RibbonPanel panel)
        {
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            
            PushButtonData checklistButtonData = new PushButtonData(
                "ChecklistButton",
                "Toggle Checklist",
                assemblyPath,
                "Trevit.Commands.ChecklistCommand")
            {
                LargeImage = GetEmbeddedImage("Trevit.Resources.icons.Trevit-checklist-32.png"),
                Image = GetEmbeddedImage("Trevit.Resources.icons.Trevit-checklist-16.png"),
                ToolTip = "Toggle the Trevit checklist panel"
            };

            panel.AddItem(checklistButtonData);
        }

        private void CreateClashButton(RibbonPanel panel)
        {
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            
            PushButtonData clashButtonData = new PushButtonData(
                "ClashButton",
                "Clash",
                assemblyPath,
                "Trevit.Commands.ClashCommand")
            {
                LargeImage = GetEmbeddedImage("Trevit.Resources.icons.Trevit-clash-32.png"),
                Image = GetEmbeddedImage("Trevit.Resources.icons.Trevit-clash-16.png"),
                ToolTip = "Toggle clash status for selected elements"
            };

            panel.AddItem(clashButtonData);
        }

        private BitmapImage GetEmbeddedImage(string resourceName)
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                Stream stream = assembly.GetManifestResourceStream(resourceName);
                
                if (stream == null)
                    return null;

                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = stream;
                image.EndInit();
                
                return image;
            }
            catch
            {
                return null;
            }
        }

        private void OnDocumentOpened(object sender, Autodesk.Revit.DB.Events.DocumentOpenedEventArgs e)
        {
            try
            {
                // Refresh checklist if it's visible and we have a UI application
                if (lastUIApplication != null && IsChecklistVisible(lastUIApplication))
                {
                    checklistPane?.SetUIApplication(lastUIApplication);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnDocumentOpened: {ex.Message}");
            }
        }

        private void OnDocumentClosed(object sender, Autodesk.Revit.DB.Events.DocumentClosedEventArgs e)
        {
            try
            {
                // Refresh checklist if it's visible and we have a UI application
                if (lastUIApplication != null && IsChecklistVisible(lastUIApplication))
                {
                    checklistPane?.SetUIApplication(lastUIApplication);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnDocumentClosed: {ex.Message}");
            }
        }

        private void OnDocumentSaving(object sender, Autodesk.Revit.DB.Events.DocumentSavingEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"OnDocumentSaving: Document {e.Document.Title} is being saved");
                
                // Save checklist when document is being saved
                if (checklistPane != null && lastUIApplication != null)
                {
                    var success = checklistPane.SaveChecklistNow();
                    System.Diagnostics.Debug.WriteLine($"Checklist save result during document save: {success}");
                    
                    if (success)
                    {
                        System.Diagnostics.Debug.WriteLine($"Checklist successfully saved during document save: {e.Document.Title}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Checklist save failed during document save: {e.Document.Title}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("OnDocumentSaving: checklistPane or lastUIApplication is null");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnDocumentSaving: {ex.Message}");
            }
        }

        private void OnDocumentSaved(object sender, Autodesk.Revit.DB.Events.DocumentSavedEventArgs e)
        {
            try
            {
                // Optionally refresh status after document is saved
                if (checklistPane != null && lastUIApplication != null && IsChecklistVisible(lastUIApplication))
                {
                    checklistPane.UpdateSaveStatus($"Document and checklist saved: {e.Document.Title}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnDocumentSaved: {ex.Message}");
            }
        }

        private void OnDocumentChanged(object sender, Autodesk.Revit.DB.Events.DocumentChangedEventArgs e)
        {
            try
            {
                // Check if we have pending checklist changes and the document is being modified
                // This gives us an opportunity to save the checklist along with other changes
                if (checklistPane != null && lastUIApplication != null)
                {
                    // Only try to save if the checklist panel indicates it has pending changes
                    var hasPendingChanges = checklistPane.HasPendingChanges();
                    if (hasPendingChanges)
                    {
                        System.Diagnostics.Debug.WriteLine($"OnDocumentChanged: Attempting to save pending checklist changes for {e.GetDocument().Title}");
                        checklistPane.SaveChecklistNow();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnDocumentChanged: {ex.Message}");
            }
        }
    }
}