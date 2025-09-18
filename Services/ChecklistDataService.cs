using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Trevit.Models;

namespace Trevit.Services
{
    public class ChecklistDataService
    {
        private static readonly Guid SchemaGuid = new Guid("87654321-4321-4321-4321-210987654321");
        private const string SchemaName = "TrevitChecklistData";
        
        private static readonly List<string> DefaultItems = new List<string>
        {
            "Project Information & Save",
            "Grid Lines",
            "Levels",
            "Exterior Walls",
            "Doors",
            "Windows",
            "Slab",
            "Roof",
            "Awning & Columns",
            "Trim & Gutters",
            "Create Downspouts",
            "Interior Walls",
            "Stairs",
            "Flooring",
            "Ceilings",
            "Cabinetry",
            "Fixtures & Panels",
            "Sheets"
        };

        public static List<ChecklistItem> LoadChecklist(Document doc)
        {
            try
            {
                if (doc == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadChecklist: Document is null");
                    return GetDefaultChecklist();
                }
                
                if (doc.IsReadOnly)
                {
                    System.Diagnostics.Debug.WriteLine($"LoadChecklist: Document '{doc.Title}' is read-only");
                    return GetDefaultChecklist();
                }

                System.Diagnostics.Debug.WriteLine($"LoadChecklist: Loading from document '{doc.Title}'");

                var schema = GetOrCreateSchema();
                var projectInfo = doc.ProjectInformation;
                
                if (projectInfo == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadChecklist: ProjectInformation is null");
                    return GetDefaultChecklist();
                }

                var entity = projectInfo.GetEntity(schema);
                
                if (!entity.IsValid())
                {
                    System.Diagnostics.Debug.WriteLine($"LoadChecklist: No saved data found in '{doc.Title}', returning defaults");
                    return GetDefaultChecklist();
                }

                var names = entity.Get<IList<string>>("ItemNames");
                var checkedStates = entity.Get<IList<bool>>("CheckedStates");
                var orders = entity.Get<IList<int>>("Orders");

                if (names == null || checkedStates == null || orders == null || 
                    names.Count != checkedStates.Count || names.Count != orders.Count)
                {
                    System.Diagnostics.Debug.WriteLine("LoadChecklist: Invalid saved data structure");
                    return GetDefaultChecklist();
                }

                var items = new List<ChecklistItem>();
                for (int i = 0; i < names.Count; i++)
                {
                    items.Add(new ChecklistItem(names[i], checkedStates[i], orders[i]));
                }

                System.Diagnostics.Debug.WriteLine($"LoadChecklist: Successfully loaded {items.Count} items from '{doc.Title}'");
                return items.OrderBy(x => x.Order).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadChecklist error: {ex.Message}");
                return GetDefaultChecklist();
            }
        }

        public static bool SaveChecklist(Document doc, List<ChecklistItem> items)
        {
            try
            {
                if (doc == null)
                {
                    System.Diagnostics.Debug.WriteLine("SaveChecklist: Document is null");
                    return false;
                }
                
                if (doc.IsReadOnly)
                {
                    System.Diagnostics.Debug.WriteLine($"SaveChecklist: Document '{doc.Title}' is read-only");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"SaveChecklist: Attempting to save {items.Count} items to '{doc.Title}', IsModifiable: {doc.IsModifiable}");

                // During document save events, the document might be in a special state
                // Try SubTransaction first if document is modifiable, then Transaction
                if (doc.IsModifiable)
                {
                    System.Diagnostics.Debug.WriteLine("SaveChecklist: Document is modifiable, trying SubTransaction first");
                    var subResult = TrySaveWithSubTransaction(doc, items);
                    if (subResult)
                    {
                        return true;
                    }
                    System.Diagnostics.Debug.WriteLine("SaveChecklist: SubTransaction failed, falling back to Transaction");
                }

                // Try regular Transaction
                try
                {
                    using (var transaction = new Transaction(doc, "Save Trevit Checklist"))
                    {
                        var result = transaction.Start();
                        if (result != TransactionStatus.Started)
                        {
                            System.Diagnostics.Debug.WriteLine($"SaveChecklist: Could not start transaction: {result}");
                            return false;
                        }

                        try
                        {
                            var success = SaveChecklistData(doc, items);
                            if (success)
                            {
                                var commitResult = transaction.Commit();
                                success = commitResult == TransactionStatus.Committed;
                                
                                if (success)
                                {
                                    System.Diagnostics.Debug.WriteLine($"SaveChecklist: Successfully saved to '{doc.Title}' using Transaction");
                                }
                                else
                                {
                                    System.Diagnostics.Debug.WriteLine($"SaveChecklist: Failed to commit transaction: {commitResult}");
                                }
                            }
                            else
                            {
                                transaction.RollBack();
                            }
                            
                            return success;
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"SaveChecklist transaction error: {ex.Message}");
                            transaction.RollBack();
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SaveChecklist: Transaction approach failed: {ex.Message}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveChecklist error: {ex.Message}");
                return false;
            }
        }

        private static bool TrySaveWithSubTransaction(Document doc, List<ChecklistItem> items)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("SaveChecklist: Trying SubTransaction");
                using (var subTransaction = new SubTransaction(doc))
                {
                    var result = subTransaction.Start();
                    if (result != TransactionStatus.Started)
                    {
                        System.Diagnostics.Debug.WriteLine($"SaveChecklist: Could not start subtransaction: {result}");
                        return false;
                    }

                    try
                    {
                        var success = SaveChecklistData(doc, items);
                        if (success)
                        {
                            var commitResult = subTransaction.Commit();
                            success = commitResult == TransactionStatus.Committed;
                            
                            if (success)
                            {
                                System.Diagnostics.Debug.WriteLine($"SaveChecklist: Successfully saved to '{doc.Title}' using SubTransaction");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"SaveChecklist: Failed to commit subtransaction: {commitResult}");
                            }
                        }
                        else
                        {
                            subTransaction.RollBack();
                        }
                        
                        return success;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"SaveChecklist subtransaction error: {ex.Message}");
                        subTransaction.RollBack();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveChecklist: SubTransaction failed: {ex.Message}");
                return false;
            }
        }

        public static bool SaveChecklistData(Document doc, List<ChecklistItem> items)
        {
            try
            {
                var schema = GetOrCreateSchema();
                var projectInfo = doc.ProjectInformation;
                
                if (projectInfo == null)
                {
                    System.Diagnostics.Debug.WriteLine("ProjectInformation is null");
                    return false;
                }

                var entity = new Entity(schema);
                
                var names = items.Select(x => x.Name ?? "").ToList();
                var checkedStates = items.Select(x => x.IsChecked).ToList();
                var orders = items.Select(x => x.Order).ToList();

                entity.Set("ItemNames", names);
                entity.Set("CheckedStates", checkedStates);
                entity.Set("Orders", orders);

                projectInfo.SetEntity(entity);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveChecklistData error: {ex.Message}");
                return false;
            }
        }

        public static List<ChecklistItem> GetDefaultChecklist()
        {
            try
            {
                var items = new List<ChecklistItem>();
                System.Diagnostics.Debug.WriteLine($"GetDefaultChecklist: Creating {DefaultItems.Count} default items");
                
                for (int i = 0; i < DefaultItems.Count; i++)
                {
                    var item = new ChecklistItem(DefaultItems[i], false, i);
                    items.Add(item);
                    System.Diagnostics.Debug.WriteLine($"GetDefaultChecklist: Added item {i}: {DefaultItems[i]}");
                }
                
                System.Diagnostics.Debug.WriteLine($"GetDefaultChecklist: Returning {items.Count} items");
                return items;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDefaultChecklist error: {ex.Message}");
                return new List<ChecklistItem>();
            }
        }

        public static bool ExportToCsv(List<ChecklistItem> items, string filePath)
        {
            try
            {
                var csv = new StringBuilder();
                csv.AppendLine("Name,IsChecked,Order");

                foreach (var item in items.OrderBy(x => x.Order))
                {
                    var name = EscapeCsvField(item.Name);
                    csv.AppendLine($"{name},{item.IsChecked},{item.Order}");
                }

                File.WriteAllText(filePath, csv.ToString());
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExportToCsv error: {ex.Message}");
                return false;
            }
        }

        public static List<ChecklistItem> ImportFromCsv(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                if (lines.Length < 2) // Header + at least one data row
                    return null;

                var items = new List<ChecklistItem>();
                
                for (int i = 1; i < lines.Length; i++) // Skip header
                {
                    var parts = ParseCsvLine(lines[i]);
                    if (parts.Length >= 2)
                    {
                        var name = parts[0];
                        var isChecked = parts.Length > 1 && bool.TryParse(parts[1], out var check) && check;
                        var order = parts.Length > 2 && int.TryParse(parts[2], out var ord) ? ord : i - 1;
                        
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            items.Add(new ChecklistItem(name.Trim(), isChecked, order));
                        }
                    }
                }

                // Ensure proper ordering
                for (int i = 0; i < items.Count; i++)
                {
                    items[i].Order = i;
                }

                return items;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ImportFromCsv error: {ex.Message}");
                return null;
            }
        }

        private static Schema GetOrCreateSchema()
        {
            var schema = Schema.Lookup(SchemaGuid);
            if (schema != null)
                return schema;

            var schemaBuilder = new SchemaBuilder(SchemaGuid);
            schemaBuilder.SetSchemaName(SchemaName);
            schemaBuilder.SetDocumentation("Trevit Checklist Data Storage");

            schemaBuilder.AddArrayField("ItemNames", typeof(string));
            schemaBuilder.AddArrayField("CheckedStates", typeof(bool));
            schemaBuilder.AddArrayField("Orders", typeof(int));

            return schemaBuilder.Finish();
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }

            return field;
        }

        private static string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var inQuotes = false;
            var field = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                var c = line[i];

                if (c == '"' && inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    // Escaped quote
                    field.Append('"');
                    i++; // Skip next quote
                }
                else if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }

            result.Add(field.ToString());
            return result.ToArray();
        }
    }
}