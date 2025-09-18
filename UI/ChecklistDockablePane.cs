using System;
using System.Windows.Forms;
using Autodesk.Revit.UI;

namespace Trevit.UI
{
    public class ChecklistDockablePane : IDockablePaneProvider
    {
        private ChecklistPanel _checklistPanel;

        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElementCreator = new FrameworkElementCreator(this);
            data.InitialState = new DockablePaneState
            {
                DockPosition = DockPosition.Right,
                MinimumWidth = 250,
                MinimumHeight = 400
            };
        }

        public ChecklistDockablePane()
        {
            _checklistPanel = new ChecklistPanel();
        }

        public void SetUIApplication(UIApplication uiApp)
        {
            _checklistPanel.SetUIApplication(uiApp);
        }

        public bool SaveChecklistNow()
        {
            return _checklistPanel?.SaveChecklistNow() ?? false;
        }

        public bool HasPendingChanges()
        {
            return _checklistPanel?.HasPendingChanges() ?? false;
        }

        public void UpdateSaveStatus(string message)
        {
            _checklistPanel?.UpdateSaveStatus(message);
        }

        public class FrameworkElementCreator : IFrameworkElementCreator
        {
            private ChecklistDockablePane _parent;

            public FrameworkElementCreator(ChecklistDockablePane parent)
            {
                _parent = parent;
            }

            public System.Windows.FrameworkElement CreateFrameworkElement()
            {
                // Create a WindowsFormsHost to host the WinForms control
                var host = new System.Windows.Forms.Integration.WindowsFormsHost();
                host.Child = _parent._checklistPanel;
                return host;
            }
        }
    }
}