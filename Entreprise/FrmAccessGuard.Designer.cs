namespace Entreprise
{
    partial class FrmAccessGuard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRefresh = new Button();
            btnEdit = new Button();
            btnExport = new Button();
            lblTitle = new Label();
            lblCaption = new Label();
            dgvPermissions = new DataGridView();
            lstAuditLogs = new ListBox();
            ((System.ComponentModel.ISupportInitialize)dgvPermissions).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(438, 311);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(166, 45);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(622, 311);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(166, 45);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit Permissions";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(438, 370);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(166, 45);
            btnExport.TabIndex = 2;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(93, 20);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "AccessGuard";
            // 
            // lblCaption
            // 
            lblCaption.AutoSize = true;
            lblCaption.Location = new Point(27, 46);
            lblCaption.Name = "lblCaption";
            lblCaption.Size = new Size(308, 20);
            lblCaption.TabIndex = 4;
            lblCaption.Text = "IzaPay Role-Based Access Control Dashboard";
            // 
            // dgvPermissions
            // 
            dgvPermissions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPermissions.Location = new Point(24, 86);
            dgvPermissions.Name = "dgvPermissions";
            dgvPermissions.RowHeadersWidth = 51;
            dgvPermissions.Size = new Size(764, 188);
            dgvPermissions.TabIndex = 6;
            // 
            // lstAuditLogs
            // 
            lstAuditLogs.FormattingEnabled = true;
            lstAuditLogs.Items.AddRange(new object[] { "Audit Logs" });
            lstAuditLogs.Location = new Point(27, 311);
            lstAuditLogs.Name = "lstAuditLogs";
            lstAuditLogs.Size = new Size(375, 104);
            lstAuditLogs.TabIndex = 7;
            // 
            // FrmAccessGuard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 454);
            Controls.Add(lstAuditLogs);
            Controls.Add(dgvPermissions);
            Controls.Add(lblCaption);
            Controls.Add(lblTitle);
            Controls.Add(btnExport);
            Controls.Add(btnEdit);
            Controls.Add(btnRefresh);
            Name = "FrmAccessGuard";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPermissions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        private Button btnEdit;
        private Button btnExport;
        private Label lblTitle;
        private Label lblCaption;
        private DataGridView dgvPermissions;
        private ListBox lstAuditLogs;
    }
}
