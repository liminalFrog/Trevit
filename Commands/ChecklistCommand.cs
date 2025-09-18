using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Trevit.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class ChecklistCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                UIApplication uiApp = commandData.Application;
                
                if (Application.IsChecklistVisible(uiApp))
                {
                    // Close the checklist
                    Application.HideChecklist(uiApp);
                }
                else
                {
                    // Open the checklist
                    Application.ShowChecklist(uiApp);
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("Error", $"Failed to toggle checklist: {ex.Message}");
                return Result.Failed;
            }
        }
    }
}