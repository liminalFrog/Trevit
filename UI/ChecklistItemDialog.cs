using System;
using System.Drawing;
using System.Windows.Forms;

namespace Trevit.UI
{
    public partial class ChecklistItemDialog : Form
    {
        private TextBox txtItemName;
        private Button btnOK;
        private Button btnCancel;

        public string ItemName
        {
            get => txtItemName.Text;
            set => txtItemName.Text = value;
        }

        public ChecklistItemDialog()
        {
            InitializeComponent();
            txtItemName.Focus();
        }

        public ChecklistItemDialog(string initialName) : this()
        {
            ItemName = initialName;
            txtItemName.SelectAll();
        }

        private void InitializeComponent()
        {
            this.txtItemName = new TextBox();
            this.btnOK = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();
            
            // Form
            this.Text = "Checklist Item";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            // txtItemName
            this.txtItemName.Location = new Point(12, 30);
            this.txtItemName.Size = new Size(360, 100);
            this.txtItemName.Multiline = true;
            this.txtItemName.ScrollBars = ScrollBars.Vertical;
            
            // Label
            var label = new Label();
            label.Text = "Item Name:";
            label.Location = new Point(12, 9);
            label.Size = new Size(100, 18);
            
            // btnOK
            this.btnOK.Text = "OK";
            this.btnOK.Size = new Size(75, 23);
            this.btnOK.Location = new Point(216, 140);
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Click += BtnOK_Click;
            
            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Size = new Size(75, 23);
            this.btnCancel.Location = new Point(297, 140);
            this.btnCancel.DialogResult = DialogResult.Cancel;
            
            // Add controls
            this.Controls.AddRange(new Control[] { label, this.txtItemName, this.btnOK, this.btnCancel });
            
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            
            this.ResumeLayout(false);
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ItemName))
            {
                MessageBox.Show("Please enter an item name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}