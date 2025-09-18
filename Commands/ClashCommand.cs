using System;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace Trevit.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ClashCommand : IExternalCommand
    {
        private const string CLASH_PARAMETER_NAME = "Trevit_HasClash";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                UIDocument uidoc = commandData.Application.ActiveUIDocument;
                Document doc = uidoc.Document;

                // Check if user has selected elements
                var selectedIds = uidoc.Selection.GetElementIds();
                
                if (selectedIds.Count == 0)
                {
                    // No selection, prompt user to select elements
                    TaskDialog selectDialog = new TaskDialog("Clash Toggle");
                    selectDialog.MainInstruction = "No Elements Selected";
                    selectDialog.MainContent = "Please select one or more elements to toggle clash status.";
                    selectDialog.CommonButtons = TaskDialogCommonButtons.Ok;
                    selectDialog.Show();
                    return Result.Cancelled;
                }

                // Process selected elements
                using (Transaction trans = new Transaction(doc, "Toggle Clash Status"))
                {
                    trans.Start();

                    int toggledCount = 0;
                    int clashCount = 0;
                    int noClashCount = 0;

                    foreach (ElementId id in selectedIds)
                    {
                        Element element = doc.GetElement(id);
                        if (element != null && CanElementHaveClashParameter(element))
                        {
                            bool currentClashStatus = GetClashStatus(element);
                            bool newClashStatus = !currentClashStatus;
                            
                            if (SetClashStatus(element, newClashStatus))
                            {
                                toggledCount++;
                                if (newClashStatus)
                                    clashCount++;
                                else
                                    noClashCount++;
                            }
                        }
                    }

                    trans.Commit();

                    // Show result dialog
                    string resultMessage = $"Clash status toggled for {toggledCount} element(s).\n\n";
                    if (clashCount > 0)
                        resultMessage += $"• {clashCount} element(s) marked as having clash\n";
                    if (noClashCount > 0)
                        resultMessage += $"• {noClashCount} element(s) marked as no clash";

                    TaskDialog resultDialog = new TaskDialog("Clash Toggle Complete");
                    resultDialog.MainInstruction = "Clash Status Updated";
                    resultDialog.MainContent = resultMessage;
                    resultDialog.CommonButtons = TaskDialogCommonButtons.Ok;
                    resultDialog.Show();
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        private bool CanElementHaveClashParameter(Element element)
        {
            // Only allow certain categories to have clash parameters
            // This prevents issues with annotations, views, etc.
            if (element.Category == null) return false;

            var category = element.Category.Id.Value;
            
            // Common categories that can have clashes
            var allowedCategories = new[]
            {
                (long)BuiltInCategory.OST_Walls,
                (long)BuiltInCategory.OST_Floors,
                (long)BuiltInCategory.OST_Roofs,
                (long)BuiltInCategory.OST_Columns,
                (long)BuiltInCategory.OST_StructuralColumns,
                (long)BuiltInCategory.OST_StructuralFraming, // Changed from OST_Beams
                (long)BuiltInCategory.OST_Doors,
                (long)BuiltInCategory.OST_Windows,
                (long)BuiltInCategory.OST_Furniture,
                (long)BuiltInCategory.OST_GenericModel,
                (long)BuiltInCategory.OST_MechanicalEquipment,
                (long)BuiltInCategory.OST_ElectricalEquipment,
                (long)BuiltInCategory.OST_ElectricalFixtures,
                (long)BuiltInCategory.OST_LightingFixtures,
                (long)BuiltInCategory.OST_PlumbingFixtures,
                (long)BuiltInCategory.OST_PipeCurves,
                (long)BuiltInCategory.OST_DuctCurves,
                (long)BuiltInCategory.OST_CableTray,
                (long)BuiltInCategory.OST_Conduit
            };

            return allowedCategories.Contains(category);
        }

        private bool GetClashStatus(Element element)
        {
            try
            {
                Parameter clashParam = element.LookupParameter(CLASH_PARAMETER_NAME);
                if (clashParam != null && clashParam.HasValue)
                {
                    return clashParam.AsInteger() == 1;
                }
                return false; // Default to no clash
            }
            catch
            {
                return false;
            }
        }

        private bool SetClashStatus(Element element, bool hasClash)
        {
            try
            {
                Parameter clashParam = element.LookupParameter(CLASH_PARAMETER_NAME);
                
                if (clashParam != null && !clashParam.IsReadOnly)
                {
                    clashParam.Set(hasClash ? 1 : 0);
                    return true;
                }
                else
                {
                    // Parameter doesn't exist or is read-only
                    // In a real implementation, you might want to create the parameter
                    // or use element graphics overrides instead
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}