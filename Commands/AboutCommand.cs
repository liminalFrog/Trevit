using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Trevit.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class AboutCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                TaskDialog dialog = new TaskDialog("About Trevit");
                dialog.MainInstruction = "Trevit - Revit Enhancement Add-in";
                dialog.MainContent = "Trevit is a powerful add-in for Autodesk Revit that provides additional tools and functionality to enhance your workflow.\n\n" +
                                   "Version: 1.0.0\n" +
                                   "Target: Revit 2026\n" +
                                   "Framework: .NET 4.8";
                dialog.CommonButtons = TaskDialogCommonButtons.Ok;
                dialog.DefaultButton = TaskDialogResult.Ok;
                
                dialog.Show();
                
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}