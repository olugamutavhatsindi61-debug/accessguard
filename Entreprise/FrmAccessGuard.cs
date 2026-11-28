using Engine.Services;
using Enterprise;
using Enterprise.Decorators;
using Enterprise.Observers;
using Enterprise.Services;
using Foundation.Data;
using Foundation.Models;
using System.Drawing;
using System.Windows.Forms;

namespace Entreprise
{
    public partial class FrmAccessGuard : Form
    {
        private static readonly string[] PermissionNames =
            { "Read", "Write", "Delete", "Export", "ManageUsers" };

        private readonly List<User> _users;
        private RolePermission _engine;
        private readonly AuditLog _audit;
        private readonly LoggingPermissionDecorator _decorated;
        private readonly CsvExporter _exporter;

        public FrmAccessGuard()
        {
            InitializeComponent();

            _users = DataManager.SeedUsers.ToList();
            _audit = new AuditLog();
            _engine = RolePermission.CreateDefault(_users);
            _decorated = new LoggingPermissionDecorator(_engine, _audit);
            _exporter = new CsvExporter(_decorated);

            _audit.EntryAdded += entry =>
            {
                if (lstAuditLogs.InvokeRequired)
                    lstAuditLogs.Invoke(() => AppendAudit(entry.ToString()));
                else
                    AppendAudit(entry.ToString());
            };

            StyleGrid();

            btnRefresh.Click += (_, _) => RefreshMatrix();
            btnExport.Click += (_, _) => ExportAudit();
            btnEdit.Click += (_, _) => OpenEditDialog();

            RefreshMatrix();
        }

        private void RefreshMatrix()
        {
            _engine = RolePermission.CreateDefault(_users);

            dgvPermissions.Columns.Clear();
            dgvPermissions.Rows.Clear();

            dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID", Width = 40 });
            dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn { Name = "User", HeaderText = "User", Width = 110 });
            dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "Role", Width = 95 });

            foreach (var perm in PermissionNames)
                dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = perm,
                    HeaderText = perm,
                    Width = 95,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 13f, FontStyle.Bold) }
                });

            foreach (var user in _users)
            {
                var values = new List<object> { user.Id, user.Name, user.Role };
                foreach (var perm in PermissionNames)
                    values.Add(_engine.HasPermission(user, perm) ? "✓" : "✗");

                int idx = dgvPermissions.Rows.Add(values.ToArray());
                DataGridViewRow row = dgvPermissions.Rows[idx];

                for (int i = 0; i < PermissionNames.Length; i++)
                {
                    bool granted = (string)values[3 + i] == "✓";
                    row.Cells[3 + i].Style.BackColor = granted ? Color.FromArgb(200, 230, 201) : Color.FromArgb(255, 204, 204);
                    row.Cells[3 + i].Style.ForeColor = granted ? Color.FromArgb(27, 94, 32) : Color.FromArgb(183, 28, 28);
                }
            }
        }

        // EDIT DIALOG

        private void OpenEditDialog()
        {
            using var dlg = new UserManagementForm(_users);
            dlg.ShowDialog(this);
            RefreshMatrix();
        }

        // EXPORT

        private void ExportAudit()
        {
            using var save = new SaveFileDialog
            {
                Title = "Export Audit Log",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "audit_log.csv"
            };
            if (save.ShowDialog() != DialogResult.OK) return;
            _exporter.ExportAuditLog(_audit.Entries, save.FileName);
            MessageBox.Show($"Audit log saved to:\n{save.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // HELPERS

        private void AppendAudit(string line)
        {
            lstAuditLogs.Items.Add(line);
            lstAuditLogs.TopIndex = lstAuditLogs.Items.Count - 1;
        }

        private void StyleGrid()
        {
            dgvPermissions.ReadOnly = true;
            dgvPermissions.AllowUserToAddRows = false;
            dgvPermissions.AllowUserToDeleteRows = false;
            dgvPermissions.AllowUserToResizeRows = false;
            dgvPermissions.RowHeadersVisible = false;
            dgvPermissions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPermissions.BackgroundColor = Color.White;
            dgvPermissions.BorderStyle = BorderStyle.None;
            dgvPermissions.RowTemplate.Height = 36;
            dgvPermissions.Font = new Font("Segoe UI", 10f);
            dgvPermissions.GridColor = Color.FromArgb(220, 220, 230);
            dgvPermissions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvPermissions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPermissions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvPermissions.EnableHeadersVisualStyles = false;
            dgvPermissions.ColumnHeadersHeight = 34;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {

        }
    }
}
