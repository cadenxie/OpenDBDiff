using Essy.Tools.InputBox;
using Microsoft.Data.SqlClient;
using OpenDBDiff.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OpenDBDiff.UI
{
    public delegate void ListProjectHandler(Project itemSelected);

    public sealed partial class ListProjectsForm : Form
    {
        private static readonly string[] ColumnTitles = { "项目名称", "源服务器", "源数据库", "目标服务器", "目标数据库", "保存时间" };

        public event ListProjectHandler OnSelect;

        public event ListProjectHandler OnDelete;

        public event ListProjectHandler OnRename;

        private IList<Project> Projects { get; }

        private int sortColumn = -1;

        private bool sortAscending = true;

        public ListProjectsForm(IEnumerable<Project> projects)
        {
            InitializeComponent();

            Projects = projects.ToList();

            ProjectsListView.Items.Clear();

            if (Projects.Any())
            {
                foreach (var p in Projects)
                    ProjectsListView.Items.Add(CreateItem(p));
            }
            else
            {
                ProjectsListView.Items.Add(new ListViewItem("没有已保存的项目。"));
            }

            UpdateStatus();
            UpdateButtons();
        }

        /// <summary>
        /// Sorts the projects by the clicked column and rebuilds the list,
        /// keeping the selected project selected.
        /// </summary>
        private void ProjectsListView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column < 0 || e.Column >= ColumnTitles.Length)
                return;

            if (e.Column == sortColumn)
                sortAscending = !sortAscending;
            else
            {
                sortColumn = e.Column;
                sortAscending = true;
            }

            var selectedId = GetSelectedProject()?.Id;

            var sorted = SortProjects(Projects, sortColumn, sortAscending).ToList();
            Projects.Clear();
            foreach (var p in sorted)
                Projects.Add(p);

            ProjectsListView.Items.Clear();
            ListViewItem selectedItem = null;
            foreach (var p in Projects)
            {
                var item = CreateItem(p);
                ProjectsListView.Items.Add(item);
                if (selectedId.HasValue && p.Id == selectedId.Value)
                    selectedItem = item;
            }

            if (selectedItem != null)
            {
                selectedItem.Selected = true;
                selectedItem.EnsureVisible();
            }

            for (int i = 0; i < ColumnTitles.Length; i++)
            {
                ProjectsListView.Columns[i].Text = i == sortColumn
                    ? ColumnTitles[i] + (sortAscending ? " ▲" : " ▼")
                    : ColumnTitles[i];
            }

            UpdateButtons();
        }

        private static IEnumerable<Project> SortProjects(IEnumerable<Project> projects, int column, bool ascending)
        {
            Func<Project, string> key;
            switch (column)
            {
                case 0:
                    key = p => p.ProjectName ?? string.Empty;
                    break;
                case 1:
                    key = p => DescribeConnection(p.ConnectionStringSource).Server;
                    break;
                case 2:
                    key = p => DescribeConnection(p.ConnectionStringSource).Database;
                    break;
                case 3:
                    key = p => DescribeConnection(p.ConnectionStringDestination).Server;
                    break;
                case 4:
                    key = p => DescribeConnection(p.ConnectionStringDestination).Database;
                    break;
                case 5:
                    return ascending
                        ? projects.OrderBy(p => p.SavedDateTime)
                        : projects.OrderByDescending(p => p.SavedDateTime);
                default:
                    return projects;
            }

            return ascending
                ? projects.OrderBy(p => key(p), StringComparer.CurrentCultureIgnoreCase)
                : projects.OrderByDescending(p => key(p), StringComparer.CurrentCultureIgnoreCase);
        }

        private static ListViewItem CreateItem(Project project)
        {
            var source = DescribeConnection(project.ConnectionStringSource);
            var destination = DescribeConnection(project.ConnectionStringDestination);

            var item = new ListViewItem(new string[]
            {
                project.ProjectName ?? string.Empty,
                source.Server,
                source.Database,
                destination.Server,
                destination.Database,
                project.SavedDateTime == default(DateTime) ? string.Empty : project.SavedDateTime.ToString("yyyy-MM-dd HH:mm")
            }, imageIndex: 0);

            item.Tag = project;
            item.ToolTipText = string.Format(
                "{0}{1}源：{2} / {3}（{4}）{1}目标：{5} / {6}（{7}）",
                project.ProjectName, Environment.NewLine,
                source.Server, source.Database, source.User,
                destination.Server, destination.Database, destination.User);

            return item;
        }

        /// <summary>
        /// Reads the server, the database and the user of a connection string.
        /// The password is never displayed.
        /// </summary>
        private static ConnectionInfo DescribeConnection(string connectionString)
        {
            var info = new ConnectionInfo();

            if (string.IsNullOrWhiteSpace(connectionString))
                return info;

            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                info.Server = builder.DataSource;
                info.Database = builder.InitialCatalog;
                info.User = builder.IntegratedSecurity ? "Windows 身份验证" : builder.UserID;
            }
            catch (Exception)
            {
                // 无效的连接字符串：原样显示，避免信息丢失
                info.Server = connectionString;
            }

            return info;
        }

        private Project GetSelectedProject()
        {
            if (ProjectsListView.SelectedItems.Count == 0)
                return null;

            return ProjectsListView.SelectedItems[0].Tag as Project;
        }

        private void OpenProject()
        {
            try
            {
                var selected = GetSelectedProject();

                if (selected == null)
                    return;

                var item = new Project
                {
                    Id = selected.Id,
                    ConnectionStringDestination = selected.ConnectionStringDestination,
                    ConnectionStringSource = selected.ConnectionStringSource,
                    ProjectName = selected.ProjectName,
                    Options = selected.Options,
                    Type = selected.Type,
                };

                OnSelect?.Invoke(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameProject()
        {
            try
            {
                var selected = GetSelectedProject();

                if (selected == null)
                    return;

                var newName = InputBox.ShowInputBox("请输入项目名称。", selected.ProjectName?.Trim() ?? string.Empty, false)?.Trim();

                if (string.IsNullOrWhiteSpace(newName) || newName == selected.ProjectName)
                    return;

                selected.ProjectName = newName;
                ProjectsListView.SelectedItems[0].Text = newName;
                OnRename?.Invoke(selected);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteProject()
        {
            try
            {
                var selected = GetSelectedProject();

                if (selected == null)
                    return;

                if (MessageBox.Show(this,
                                    "确定要删除该项目吗？",
                                    "确认删除项目", MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OnDelete?.Invoke(selected);
                    Projects.Remove(selected);
                    ProjectsListView.Items.Remove(ProjectsListView.SelectedItems[0]);
                    UpdateStatus();
                    UpdateButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtons()
        {
            var hasSelection = GetSelectedProject() != null;

            btnOpen.Enabled = hasSelection;
            btnRename.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            OpenToolStripMenuItem.Enabled = hasSelection;
            RenameToolStripMenuItem.Enabled = hasSelection;
            DeleteToolStripMenuItem.Enabled = hasSelection;
        }

        private void UpdateStatus()
        {
            if (Projects.Count == 0)
                toolStripStatusLabel1.Text = "当前没有已保存的项目。";
            else
                toolStripStatusLabel1.Text = string.Format("共 {0} 个项目。双击项目即可打开，或选中后点「打开」。", Projects.Count);
        }

        private void mnuItemRename_Click(object sender, EventArgs e)
        {
            RenameProject();
        }

        private void mnuItemOpen_Click(object sender, EventArgs e)
        {
            OpenProject();
            Close();
        }

        private void mnuItemDelete_Click(object sender, EventArgs e)
        {
            DeleteProject();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenProject();
            Close();
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            RenameProject();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteProject();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ProjectsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void ProjectsListView_DoubleClick(object sender, EventArgs e)
        {
            // 双击空白处不应关闭窗口
            if (ProjectsListView.SelectedItems.Count == 0)
                return;

            OpenProject();
            Close();
        }

        private void ListProjectsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e != null)
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
                if (e.KeyCode == Keys.Enter)
                {
                    OpenProject();
                    Close();
                }
                if (e.KeyCode == Keys.Delete)
                    DeleteProject();
            }
        }

        private class ConnectionInfo
        {
            public string Server { get; set; }

            public string Database { get; set; }

            public string User { get; set; }
        }
    }
}
