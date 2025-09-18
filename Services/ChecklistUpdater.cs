using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Trevit.Models;

namespace Trevit.Services
{
    public class ChecklistUpdater : IUpdater
    {
        private static UpdaterId _updaterId = new UpdaterId(new AddInId(new Guid("6A6AAD4F-954B-4243-B541-6EF358F8159C")), new Guid("12345678-1234-1234-1234-123456789DEF"));
        private static List<ChecklistItem> _pendingItems = null;
        
        public static void RegisterUpdater(Document doc)
        {
            try
            {
                var updater = new ChecklistUpdater();
                UpdaterRegistry.RegisterUpdater(updater, doc);
                
                // Register for any element changes as a trigger
                var filter = new ElementClassFilter(typeof(Element));
                UpdaterRegistry.AddTrigger(_updaterId, filter, Element.GetChangeTypeAny());
                
                System.Diagnostics.Debug.WriteLine("ChecklistUpdater: Registered successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ChecklistUpdater: Registration failed: {ex.Message}");
            }
        }
        
        public static void UnregisterUpdater()
        {
            try
            {
                if (UpdaterRegistry.IsUpdaterRegistered(_updaterId))
                {
                    UpdaterRegistry.UnregisterUpdater(_updaterId);
                    System.Diagnostics.Debug.WriteLine("ChecklistUpdater: Unregistered successfully");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ChecklistUpdater: Unregistration failed: {ex.Message}");
            }
        }
        
        public static void QueueSave(List<ChecklistItem> items)
        {
            _pendingItems = new List<ChecklistItem>(items);
            System.Diagnostics.Debug.WriteLine($"ChecklistUpdater: Queued {items.Count} items for save");
        }
        
        public void Execute(UpdaterData data)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ChecklistUpdater: Execute called");
                
                if (_pendingItems != null && _pendingItems.Count > 0)
                {
                    var doc = data.GetDocument();
                    System.Diagnostics.Debug.WriteLine($"ChecklistUpdater: Saving {_pendingItems.Count} items to {doc.Title}");
                    
                    var success = ChecklistDataService.SaveChecklistData(doc, _pendingItems);
                    if (success)
                    {
                        System.Diagnostics.Debug.WriteLine("ChecklistUpdater: Save successful");
                        _pendingItems = null; // Clear pending items
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("ChecklistUpdater: Save failed");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ChecklistUpdater: Execute error: {ex.Message}");
            }
        }
        
        public string GetAdditionalInformation()
        {
            return "Trevit Checklist Auto-Saver";
        }
        
        public ChangePriority GetChangePriority()
        {
            return ChangePriority.FloorsRoofsStructuralWalls;
        }
        
        public UpdaterId GetUpdaterId()
        {
            return _updaterId;
        }
        
        public string GetUpdaterName()
        {
            return "Trevit Checklist Updater";
        }
    }
}