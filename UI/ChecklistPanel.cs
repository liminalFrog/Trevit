using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.UI;
using Trevit.Models;
using Trevit.Services;

namespace Trevit.UI
{
    public class ChecklistPanel : UserControl
    {
        private List<ChecklistItem> _checklistItems;
        private UIApplication _uiApplication;
        private DataGridView _dataGridView;
        private ToolStrip _toolStrip;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel;
        private ToolStripStatusLabel _progressLabel;
        private ToolStripButton _btnAdd, _btnEdit, _btnDelete, _btnMoveUp, _btnMoveDown, _btnImport, _btnExport, _btnSave;
        
        // Debouncing for save operations
        private Timer _saveTimer;
        private bool _pendingSave = false;
        private bool _isInitialized = false;
        private bool _hasPendingChanges = false;

        public ChecklistPanel()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ChecklistPanel: Starting initialization");
                
                InitializeComponent();
                _checklistItems = new List<ChecklistItem>();
                
                System.Diagnostics.Debug.WriteLine("ChecklistPanel: InitializeComponent completed");
                
                // Initialize save timer for debouncing
                _saveTimer = new Timer();
                _saveTimer.Interval = 1000; // 1 second delay
                _saveTimer.Tick += SaveTimer_Tick;
                
                System.Diagnostics.Debug.WriteLine("ChecklistPanel: About to load default checklist");
                LoadDefaultChecklist();
                _isInitialized = true;
                
                System.Diagnostics.Debug.WriteLine("ChecklistPanel: Initialization completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ChecklistPanel constructor error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"ChecklistPanel constructor stack trace: {ex.StackTrace}");
                MessageBox.Show($"Error initializing checklist panel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveTimer_Tick(object sender, EventArgs e)
        {
            _saveTimer.Stop();
            if (_pendingSave)
            {
                _pendingSave = false;
                PerformSave();
            }
        }

        private void ScheduleSave()
        {
            _pendingSave = true;
            _hasPendingChanges = true;
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        public bool SaveChecklistNow()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("SaveChecklistNow: Called");
                
                // Cancel any pending save and do it now
                _saveTimer.Stop();
                _pendingSave = false;
                
                var currentDoc = _uiApplication?.ActiveUIDocument?.Document;
                if (currentDoc == null)
                {
                    System.Diagnostics.Debug.WriteLine("SaveChecklistNow: No active document");
                    if (_statusLabel != null)
                        _statusLabel.Text = "No active document for saving";
                    return false;
                }

                if (currentDoc.IsReadOnly)
                {
                    System.Diagnostics.Debug.WriteLine("SaveChecklistNow: Document is read-only");
                    if (_statusLabel != null)
                        _statusLabel.Text = "Document is read-only - cannot save";
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"SaveChecklistNow: Attempting to save {_checklistItems?.Count ?? 0} items to {currentDoc.Title}");
                
                var success = ChecklistDataService.SaveChecklist(currentDoc, _checklistItems);

                if (_statusLabel != null)
                {
                    if (success)
                    {
                        _statusLabel.Text = $"Checklist saved to: {currentDoc.Title}";
                        _hasPendingChanges = false; // Reset pending changes flag
                    }
                    else
                    {
                        _statusLabel.Text = $"Failed to save checklist to: {currentDoc.Title}";
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"SaveChecklistNow: Save result = {success}");
                return success;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in SaveChecklistNow: {ex.Message}");
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error saving: {ex.Message}";
                return false;
            }
        }

        public void UpdateSaveStatus(string message)
        {
            try
            {
                if (_statusLabel != null)
                    _statusLabel.Text = message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating save status: {ex.Message}");
            }
        }

        private void PerformSave()
        {
            try
            {
                var currentDoc = _uiApplication?.ActiveUIDocument?.Document;
                if (currentDoc == null)
                {
                    if (_statusLabel != null)
                        _statusLabel.Text = "No active document for saving";
                    return;
                }

                if (currentDoc.IsReadOnly)
                {
                    if (_statusLabel != null)
                        _statusLabel.Text = "Document is read-only - cannot save";
                    return;
                }

                var success = ChecklistDataService.SaveChecklist(currentDoc, _checklistItems);

                if (_statusLabel != null)
                {
                    if (success)
                    {
                        _statusLabel.Text = $"Checklist saved to: {currentDoc.Title}";
                        _hasPendingChanges = false; // Reset pending changes flag
                    }
                    else
                    {
                        _statusLabel.Text = $"Checklist queued for next document save";
                    }
                }
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error saving: {ex.Message}";
            }
        }

        private void InitializeComponent()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("InitializeComponent: Starting");
                this.SuspendLayout();
                
                // Set up the main panel
                this.Dock = DockStyle.Fill;
                this.BackColor = Color.White;
                
                System.Diagnostics.Debug.WriteLine("InitializeComponent: Creating toolbar");
                // Create toolbar
                _toolStrip = new ToolStrip();
                _btnAdd = new ToolStripButton("Add") { ToolTipText = "Add new item" };
                _btnEdit = new ToolStripButton("Edit") { ToolTipText = "Edit selected item" };
                _btnDelete = new ToolStripButton("Delete") { ToolTipText = "Delete selected item" };
                _btnMoveUp = new ToolStripButton("?") { 
                    ToolTipText = "Move up",
                    Image = GetEmbeddedImage("Trevit.Resources.icons.Trevit-up-16.png"),
                    DisplayStyle = ToolStripItemDisplayStyle.Image,
                    ImageScaling = ToolStripItemImageScaling.None
                };
                _btnMoveDown = new ToolStripButton("?") { 
                    ToolTipText = "Move down",
                    Image = GetEmbeddedImage("Trevit.Resources.icons.Trevit-down-16.png"),
                    DisplayStyle = ToolStripItemDisplayStyle.Image,
                    ImageScaling = ToolStripItemImageScaling.None
                };
                _btnImport = new ToolStripButton("Import") { ToolTipText = "Import from CSV" };
                _btnExport = new ToolStripButton("Export") { ToolTipText = "Export to CSV" };
                _btnSave = new ToolStripButton("Save") { ToolTipText = "Save checklist to project now" };

                // Set text to empty for icon-only buttons
                _btnMoveUp.Text = "";
                _btnMoveDown.Text = "";

                _toolStrip.Items.AddRange(new ToolStripItem[] {
                    _btnAdd,
                    _btnEdit,
                    _btnDelete,
                    new ToolStripSeparator(),
                    _btnMoveUp,
                    _btnMoveDown,
                    new ToolStripSeparator(),
                    _btnImport,
                    _btnExport,
                    new ToolStripSeparator(),
                    _btnSave
                });

                // Wire up events
                _btnAdd.Click += BtnAdd_Click;
                _btnEdit.Click += BtnEdit_Click;
                _btnDelete.Click += BtnDelete_Click;
                _btnMoveUp.Click += BtnMoveUp_Click;
                _btnMoveDown.Click += BtnMoveDown_Click;
                _btnImport.Click += BtnImport_Click;
                _btnExport.Click += BtnExport_Click;
                _btnSave.Click += BtnSave_Click;

                System.Diagnostics.Debug.WriteLine("InitializeComponent: Creating DataGridView");
                // Create DataGridView for table-like editing
                _dataGridView = new DataGridView();
                _dataGridView.Dock = DockStyle.Fill;
                _dataGridView.BackgroundColor = Color.White;
                _dataGridView.BorderStyle = BorderStyle.Fixed3D;
                _dataGridView.AllowUserToAddRows = false;
                _dataGridView.AllowUserToDeleteRows = false;
                _dataGridView.AllowUserToResizeRows = false;
                _dataGridView.MultiSelect = false;
                _dataGridView.RowHeadersVisible = false;
                _dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                _dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // Change this to None
                _dataGridView.CellClick += DataGridView_CellClick;
                _dataGridView.CellValueChanged += DataGridView_CellValueChanged;
                _dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
                _dataGridView.SelectionChanged += DataGridView_SelectionChanged;
                _dataGridView.CellPainting += DataGridView_CellPainting;

                System.Diagnostics.Debug.WriteLine("InitializeComponent: Adding columns");
                // Add columns
                var checkboxColumn = new DataGridViewCheckBoxColumn
                {
                    Name = "IsChecked",
                    HeaderText = "?", // Use text fallback for now
                    Width = 30, // Increase width slightly for better visibility
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Resizable = DataGridViewTriState.False,
                    TrueValue = true,
                    FalseValue = false,
                    IndeterminateValue = false
                };
                _dataGridView.Columns.Add(checkboxColumn);

                // Set custom header for checkbox column
                try
                {
                    _dataGridView.ColumnHeadersHeight = 25; // Slightly larger header height
                    _dataGridView.EnableHeadersVisualStyles = false; // Allow custom painting
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error setting header properties: {ex.Message}");
                }

                var nameColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Name",
                    HeaderText = "Checklist Item",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                _dataGridView.Columns.Add(nameColumn);

                System.Diagnostics.Debug.WriteLine("InitializeComponent: Creating status strip");
                // Create status strip
                _statusStrip = new StatusStrip();
                _statusLabel = new ToolStripStatusLabel("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
                _progressLabel = new ToolStripStatusLabel("0/0 (0%)");
                _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _progressLabel });

                System.Diagnostics.Debug.WriteLine("InitializeComponent: Adding controls to panel");
                // Add controls to panel
                this.Controls.Add(_dataGridView);
                this.Controls.Add(_toolStrip);
                this.Controls.Add(_statusStrip);

                this.ResumeLayout(false);
                this.PerformLayout();
                
                System.Diagnostics.Debug.WriteLine("InitializeComponent: Updating button states and progress");
                UpdateButtonStates();
                UpdateProgress();
                
                System.Diagnostics.Debug.WriteLine("InitializeComponent: Completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"InitializeComponent error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"InitializeComponent stack trace: {ex.StackTrace}");
                MessageBox.Show($"Error in InitializeComponent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetUIApplication(UIApplication uiApp)
        {
            try
            {
                var previousDocument = _uiApplication?.ActiveUIDocument?.Document;
                _uiApplication = uiApp;
                var currentDocument = _uiApplication?.ActiveUIDocument?.Document;
                
                // Check if we need to reload checklist data
                bool shouldReload = false;
                
                if (currentDocument == null)
                {
                    if (_statusLabel != null)
                        _statusLabel.Text = "No active document";
                    return;
                }
                
                // Always reload if documents are different or if this is the first time
                if (previousDocument != currentDocument || !_isInitialized)
                {
                    shouldReload = true;
                }
                
                if (shouldReload)
                {
                    LoadChecklistFromProject();
                    if (_statusLabel != null)
                        _statusLabel.Text = $"Checklist loaded for: {currentDocument.Title}";
                }
                else if (_statusLabel != null)
                {
                    _statusLabel.Text = "Checklist ready";
                }
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error setting UI application: {ex.Message}";
            }
        }

        private bool ShouldReloadFromProject()
        {
            // Check if we should reload - for now, let's be conservative and keep current state
            // In the future, this could check if the document has changed
            return false;
        }

        private void LoadChecklistFromProject()
        {
            try
            {
                if (_uiApplication?.ActiveUIDocument?.Document == null)
                {
                    LoadDefaultChecklist();
                    if (_statusLabel != null)
                        _statusLabel.Text = "No document - using defaults";
                    return;
                }

                var currentDoc = _uiApplication.ActiveUIDocument.Document;
                var items = ChecklistDataService.LoadChecklist(currentDoc);
                
                // Always load what we get from the document, don't try to preserve current state
                _checklistItems = items;
                RefreshDataGrid();
                UpdateProgress();
                
                if (_statusLabel != null)
                {
                    if (items.Count > 0 && items.Any(x => x.IsChecked))
                    {
                        _statusLabel.Text = $"Checklist loaded from project: {currentDoc.Title}";
                    }
                    else
                    {
                        _statusLabel.Text = $"Default checklist loaded for: {currentDoc.Title}";
                    }
                }
            }
            catch (Exception ex)
            {
                LoadDefaultChecklist();
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error loading checklist: {ex.Message}";
            }
        }

        private void LoadDefaultChecklist()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadDefaultChecklist: Current items count: {_checklistItems?.Count ?? 0}");
                
                // Only load defaults if we don't have a checklist already
                if (_checklistItems == null || _checklistItems.Count == 0)
                {
                    _checklistItems = ChecklistDataService.GetDefaultChecklist();
                    System.Diagnostics.Debug.WriteLine($"LoadDefaultChecklist: Loaded {_checklistItems.Count} default items");
                    
                    // Fallback: if we still have no items, create a simple test item
                    if (_checklistItems.Count == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("LoadDefaultChecklist: No default items loaded, creating fallback");
                        _checklistItems.Add(new ChecklistItem("Test Item", false, 0));
                    }
                    
                    RefreshDataGrid();
                    UpdateProgress();
                    if (_statusLabel != null)
                        _statusLabel.Text = "Default checklist loaded";
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("LoadDefaultChecklist: Already have checklist items, skipping load");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadDefaultChecklist: Error: {ex.Message}");
                // Emergency fallback
                _checklistItems = new List<ChecklistItem>
                {
                    new ChecklistItem("Emergency Fallback Item", false, 0)
                };
                RefreshDataGrid();
                
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error loading default checklist: {ex.Message}";
            }
        }

        private void RefreshDataGrid()
        {
            try
            {
                if (_dataGridView == null) 
                {
                    System.Diagnostics.Debug.WriteLine("RefreshDataGrid: _dataGridView is null");
                    return;
                }
                
                System.Diagnostics.Debug.WriteLine($"RefreshDataGrid: Refreshing with {_checklistItems?.Count ?? 0} items");
                
                _dataGridView.Rows.Clear();
                
                if (_checklistItems == null || _checklistItems.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("RefreshDataGrid: No items to display");
                    return;
                }
                
                foreach (var item in _checklistItems.OrderBy(x => x.Order))
                {
                    try
                    {
                        var rowIndex = _dataGridView.Rows.Add();
                        var row = _dataGridView.Rows[rowIndex];
                        row.Cells["IsChecked"].Value = item.IsChecked;
                        row.Cells["Name"].Value = item.Name ?? "";
                        row.Tag = item;
                        System.Diagnostics.Debug.WriteLine($"RefreshDataGrid: Added row {rowIndex}: {item.Name}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"RefreshDataGrid: Error adding row for item {item.Name}: {ex.Message}");
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"RefreshDataGrid: Completed with {_dataGridView.Rows.Count} rows");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RefreshDataGrid: Error: {ex.Message}");
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error refreshing grid: {ex.Message}";
            }
        }

        private void SaveChecklistToProject()
        {
            // Use debounced save instead of immediate save
            ScheduleSave();
        }

        private void UpdateProgress()
        {
            try
            {
                if (_progressLabel == null) return;
                
                if (_checklistItems.Count == 0)
                {
                    _progressLabel.Text = "0/0 (0%)";
                    return;
                }

                var completed = _checklistItems.Count(x => x.IsChecked);
                var total = _checklistItems.Count;
                var percentage = (int)((double)completed / total * 100);
                
                _progressLabel.Text = $"{completed}/{total} ({percentage}%)";
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error updating progress: {ex.Message}";
            }
        }

        private void UpdateButtonStates()
        {
            try
            {
                if (_dataGridView == null || _btnEdit == null) return;
                
                var hasSelection = _dataGridView.SelectedRows.Count > 0;
                var selectedIndex = hasSelection ? _dataGridView.SelectedRows[0].Index : -1;
                
                System.Diagnostics.Debug.WriteLine($"UpdateButtonStates: hasSelection={hasSelection}, selectedIndex={selectedIndex}, itemCount={_checklistItems?.Count ?? 0}");
                
                _btnEdit.Enabled = hasSelection;
                _btnDelete.Enabled = hasSelection;
                _btnMoveUp.Enabled = hasSelection && selectedIndex > 0;
                _btnMoveDown.Enabled = hasSelection && selectedIndex >= 0 && selectedIndex < (_checklistItems?.Count ?? 0) - 1;
                
                System.Diagnostics.Debug.WriteLine($"UpdateButtonStates: MoveUp={_btnMoveUp.Enabled}, MoveDown={_btnMoveDown.Enabled}");
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error updating buttons: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"UpdateButtonStates error: {ex.Message}");
            }
        }

        public bool HasPendingChanges()
        {
            return _hasPendingChanges || _pendingSave;
        }

        // DataGridView event handlers
        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var columnName = _dataGridView.Columns[e.ColumnIndex].Name;
                    
                    // If clicking on the name column, enter edit mode
                    if (columnName == "Name")
                    {
                        _dataGridView.BeginEdit(true);
                    }
                }
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error in cell click: {ex.Message}";
            }
        }

        private void DataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < _checklistItems.Count)
                {
                    var item = _checklistItems[e.RowIndex];
                    var columnName = _dataGridView.Columns[e.ColumnIndex].Name;
                    
                    if (columnName == "IsChecked")
                    {
                        var newValue = _dataGridView.Rows[e.RowIndex].Cells["IsChecked"].Value;
                        item.IsChecked = newValue != null && (bool)newValue;
                        UpdateProgress();
                        SaveChecklistToProject();
                        
                        if (_statusLabel != null)
                        {
                            var status = item.IsChecked ? "checked" : "unchecked";
                            _statusLabel.Text = $"Item {status} - saving...";
                        }
                    }
                    else if (columnName == "Name")
                    {
                        var newValue = _dataGridView.Rows[e.RowIndex].Cells["Name"].Value?.ToString();
                        if (!string.IsNullOrWhiteSpace(newValue))
                        {
                            item.Name = newValue;
                            SaveChecklistToProject();
                            
                            if (_statusLabel != null)
                                _statusLabel.Text = "Item name updated - saving...";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error updating item: {ex.Message}";
            }
        }

        private void DataGridView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            try
            {
                // Commit checkbox changes immediately
                if (_dataGridView.IsCurrentCellDirty && _dataGridView.CurrentCell.ColumnIndex == 0) // Checkbox column
                {
                    _dataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            }
            catch (Exception ex)
            {
                if (_statusLabel != null)
                    _statusLabel.Text = $"Error in dirty state change: {ex.Message}";
            }
        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void DataGridView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            try
            {
                // Paint custom header icon for checkbox column
                if (e.ColumnIndex == 0 && e.RowIndex == -1) // Header cell of checkbox column
                {
                    // Use smaller icon for header
                    var headerImage = GetEmbeddedImage("Trevit.Resources.icons.Trevit-checklist-16.png");
                    if (headerImage != null)
                    {
                        e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                        
                        // Scale down the icon to fit better (use 12x12 from 16x16)
                        var scaledSize = 12;
                        var iconX = e.CellBounds.X + (e.CellBounds.Width - scaledSize) / 2;
                        var iconY = e.CellBounds.Y + (e.CellBounds.Height - scaledSize) / 2;
                        
                        var destRect = new Rectangle(iconX, iconY, scaledSize, scaledSize);
                        e.Graphics.DrawImage(headerImage, destRect);
                        e.Handled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DataGridView_CellPainting: {ex.Message}");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var dialog = new ChecklistItemDialog();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var newItem = new ChecklistItem(dialog.ItemName, false, _checklistItems.Count);
                    _checklistItems.Add(newItem);
                    
                    RefreshDataGrid();
                    SaveChecklistToProject();
                    UpdateProgress();
                    if (_statusLabel != null)
                        _statusLabel.Text = "Item added";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dataGridView.SelectedRows.Count > 0)
                {
                    var rowIndex = _dataGridView.SelectedRows[0].Index;
                    if (rowIndex >= 0 && rowIndex < _checklistItems.Count)
                    {
                        // Just start editing the name cell directly
                        _dataGridView.CurrentCell = _dataGridView.Rows[rowIndex].Cells["Name"];
                        _dataGridView.BeginEdit(true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dataGridView.SelectedRows.Count > 0)
                {
                    var rowIndex = _dataGridView.SelectedRows[0].Index;
                    if (rowIndex >= 0 && rowIndex < _checklistItems.Count)
                    {
                        var item = _checklistItems[rowIndex];
                        var result = MessageBox.Show(
                            $"Are you sure you want to delete '{item.Name}'?",
                            "Confirm Delete",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            _checklistItems.RemoveAt(rowIndex);
                            
                            // Update order for remaining items
                            for (int i = 0; i < _checklistItems.Count; i++)
                            {
                                _checklistItems[i].Order = i;
                            }
                            
                            RefreshDataGrid();
                            SaveChecklistToProject();
                            UpdateProgress();
                            if (_statusLabel != null)
                                _statusLabel.Text = "Item deleted";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMoveUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dataGridView.SelectedRows.Count > 0)
                {
                    var selectedIndex = _dataGridView.SelectedRows[0].Index;
                    System.Diagnostics.Debug.WriteLine($"BtnMoveUp_Click: selectedIndex={selectedIndex}, itemCount={_checklistItems.Count}");
                    
                    if (selectedIndex > 0 && selectedIndex < _checklistItems.Count)
                    {
                        var item = _checklistItems[selectedIndex];
                        _checklistItems.RemoveAt(selectedIndex);
                        _checklistItems.Insert(selectedIndex - 1, item);
                        
                        // Update orders
                        for (int i = 0; i < _checklistItems.Count; i++)
                        {
                            _checklistItems[i].Order = i;
                        }
                        
                        RefreshDataGrid();
                        
                        // Restore selection to the new position
                        if (selectedIndex - 1 >= 0 && selectedIndex - 1 < _dataGridView.Rows.Count)
                        {
                            _dataGridView.ClearSelection();
                            _dataGridView.Rows[selectedIndex - 1].Selected = true;
                            _dataGridView.CurrentCell = _dataGridView.Rows[selectedIndex - 1].Cells[1]; // Select name cell
                        }
                        
                        UpdateButtonStates();
                        SaveChecklistToProject();
                        
                        if (_statusLabel != null)
                            _statusLabel.Text = "Item moved up";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BtnMoveUp_Click error: {ex.Message}");
                MessageBox.Show($"Error moving item up: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMoveDown_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dataGridView.SelectedRows.Count > 0)
                {
                    var selectedIndex = _dataGridView.SelectedRows[0].Index;
                    System.Diagnostics.Debug.WriteLine($"BtnMoveDown_Click: selectedIndex={selectedIndex}, itemCount={_checklistItems.Count}");
                    
                    if (selectedIndex >= 0 && selectedIndex < _checklistItems.Count - 1)
                    {
                        var item = _checklistItems[selectedIndex];
                        _checklistItems.RemoveAt(selectedIndex);
                        _checklistItems.Insert(selectedIndex + 1, item);
                        
                        // Update orders
                        for (int i = 0; i < _checklistItems.Count; i++)
                        {
                            _checklistItems[i].Order = i;
                        }
                        
                        RefreshDataGrid();
                        
                        // Restore selection to the new position
                        if (selectedIndex + 1 >= 0 && selectedIndex + 1 < _dataGridView.Rows.Count)
                        {
                            _dataGridView.ClearSelection();
                            _dataGridView.Rows[selectedIndex + 1].Selected = true;
                            _dataGridView.CurrentCell = _dataGridView.Rows[selectedIndex + 1].Cells[1]; // Select name cell
                        }
                        
                        UpdateButtonStates();
                        SaveChecklistToProject();
                        
                        if (_statusLabel != null)
                            _statusLabel.Text = "Item moved down";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BtnMoveDown_Click error: {ex.Message}");
                MessageBox.Show($"Error moving item down: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    Title = "Import Checklist"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var items = ChecklistDataService.ImportFromCsv(openFileDialog.FileName);
                    if (items != null && items.Count > 0)
                    {
                        _checklistItems = items;
                        RefreshDataGrid();
                        SaveChecklistToProject();
                        UpdateProgress();
                        if (_statusLabel != null)
                            _statusLabel.Text = $"Imported {items.Count} items";
                    }
                    else
                    {
                        if (_statusLabel != null)
                            _statusLabel.Text = "No valid items found in CSV file";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error importing: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    Title = "Export Checklist",
                    DefaultExt = "csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var success = ChecklistDataService.ExportToCsv(_checklistItems, saveFileDialog.FileName);
                    if (_statusLabel != null)
                    {
                        if (success)
                        {
                            _statusLabel.Text = "Checklist exported successfully";
                        }
                        else
                        {
                            _statusLabel.Text = "Export failed";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("BtnSave_Click: Manual save triggered");
                SaveChecklistNow();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving checklist: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _saveTimer?.Stop();
                _saveTimer?.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Drawing.Image GetEmbeddedImage(string resourceName)
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var stream = assembly.GetManifestResourceStream(resourceName);
                
                if (stream == null)
                    return null;

                return System.Drawing.Image.FromStream(stream);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEmbeddedImage error for {resourceName}: {ex.Message}");
                return null;
            }
        }
    }
}