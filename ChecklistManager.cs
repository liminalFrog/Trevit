using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Microsoft.Win32;

namespace Trevit
{
    public class ChecklistManager
    {
        private static ChecklistManager _instance;
        private ChecklistWindow _window;
        private static readonly Guid SchemaGuid = new Guid("A1B2C3D4-E5F6-7890-1234-567890ABCDEF");
        private static readonly string SchemaName = "TrevitChecklist";

        public static ChecklistManager Instance => _instance ?? (_instance = new ChecklistManager());

        private ChecklistManager() { }

        public void ShowWindow(Document document)
        {
            if (_window == null || !_window.IsLoaded)
            {
                var items = LoadChecklistFromProject(document);
                _window = new ChecklistWindow(items, document);
                _window.Closed += (s, e) => _window = null;
            }
            
            _window.Show();
            _window.Activate();
        }

        public void ToggleWindow(Document document)
        {
            if (_window != null && _window.IsVisible)
            {
                _window.Hide();
            }
            else
            {
                ShowWindow(document);
            }
        }

        public void CloseWindow()
        {
            _window?.Close();
            _window = null;
        }

        public ObservableCollection<ChecklistItem> LoadChecklistFromProject(Document document)
        {
            var items = new ObservableCollection<ChecklistItem>();
            
            try
            {
                var schema = GetOrCreateSchema();
                var projectInfo = document.ProjectInformation;
                var entity = projectInfo.GetEntity(schema);

                if (entity.IsValid())
                {
                    var descriptions = entity.Get<IList<string>>("Descriptions");
                    var checkedStates = entity.Get<IList<int>>("CheckedStates");
                    var orders = entity.Get<IList<int>>("Orders");

                    for (int i = 0; i < descriptions.Count; i++)
                    {
                        items.Add(new ChecklistItem
                        {
                            Description = descriptions[i],
                            IsChecked = checkedStates[i] == 1,
                            Order = orders[i]
                        });
                    }
                }
                else
                {
                    // Add default items if no data exists
                    items.Add(new ChecklistItem("Review architectural drawings", false, 1));
                    items.Add(new ChecklistItem("Check structural requirements", false, 2));
                    items.Add(new ChecklistItem("Verify MEP coordination", false, 3));
                    items.Add(new ChecklistItem("Quality control review", false, 4));
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to load checklist data: {ex.Message}");
            }

            return items;
        }

        public void SaveChecklistToProject(Document document, ObservableCollection<ChecklistItem> items)
        {
            try
            {
                using (var transaction = new Transaction(document, "Save Checklist"))
                {
                    transaction.Start();

                    var schema = GetOrCreateSchema();
                    var projectInfo = document.ProjectInformation;
                    
                    var descriptions = items.Select(item => item.Description).ToList();
                    var checkedStates = items.Select(item => item.IsChecked ? 1 : 0).ToList();
                    var orders = items.Select(item => item.Order).ToList();

                    var entityBuilder = new Entity(schema);
                    entityBuilder.Set("Descriptions", descriptions);
                    entityBuilder.Set("CheckedStates", checkedStates);
                    entityBuilder.Set("Orders", orders);

                    projectInfo.SetEntity(entityBuilder);

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to save checklist data: {ex.Message}");
            }
        }

        public void ImportFromCSV(Document document)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Import Checklist from CSV"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var items = new ObservableCollection<ChecklistItem>();
                    var lines = File.ReadAllLines(dialog.FileName);
                    
                    for (int i = 0; i < lines.Length; i++)
                    {
                        var line = lines[i].Trim();
                        if (!string.IsNullOrEmpty(line))
                        {
                            var parts = line.Split(',');
                            var description = parts[0].Trim('"');
                            var isChecked = parts.Length > 1 && parts[1].Trim().ToLower() == "true";
                            
                            items.Add(new ChecklistItem(description, isChecked, i + 1));
                        }
                    }

                    SaveChecklistToProject(document, items);
                    
                    if (_window != null)
                    {
                        _window.RefreshItems(items);
                    }

                    TaskDialog.Show("Import Complete", $"Successfully imported {items.Count} checklist items.");
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Import Error", $"Failed to import CSV file: {ex.Message}");
                }
            }
        }

        public void ExportToCSV(ObservableCollection<ChecklistItem> items)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Export Checklist to CSV",
                FileName = "checklist.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("Description,Checked");
                    
                    foreach (var item in items.OrderBy(x => x.Order))
                    {
                        csv.AppendLine($"\"{item.Description}\",{item.IsChecked}");
                    }

                    File.WriteAllText(dialog.FileName, csv.ToString());
                    TaskDialog.Show("Export Complete", $"Successfully exported {items.Count} checklist items to {dialog.FileName}");
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Export Error", $"Failed to export CSV file: {ex.Message}");
                }
            }
        }

        private Schema GetOrCreateSchema()
        {
            var schema = Schema.Lookup(SchemaGuid);
            if (schema != null)
                return schema;

            var schemaBuilder = new SchemaBuilder(SchemaGuid);
            schemaBuilder.SetSchemaName(SchemaName);
            schemaBuilder.SetDocumentation("Stores checklist data for Trevit addin");

            schemaBuilder.AddArrayField("Descriptions", typeof(string));
            schemaBuilder.AddArrayField("CheckedStates", typeof(int));
            schemaBuilder.AddArrayField("Orders", typeof(int));

            return schemaBuilder.Finish();
        }
    }
}
