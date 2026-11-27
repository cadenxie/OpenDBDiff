using System.ComponentModel;
using System.Windows.Forms;

namespace OpenDBDiff.UI
{
    sealed partial class ListProjectsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListProjectsForm));
            this.ProjectsListView = new System.Windows.Forms.ListView();
            this.ProjectNameColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SourceServerColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SourceDatabaseColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DestinationServerColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DestinationDatabaseColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SavedDateTimeColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.IconsImageList = new System.Windows.Forms.ImageList(this.components);
            this.ActionsContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.OpenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RenameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.PanelActions = new System.Windows.Forms.Panel();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnRename = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ActionsContextMenuStrip.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.PanelActions.SuspendLayout();
            this.SuspendLayout();
            //
            // ProjectsListView
            //
            this.ProjectsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ProjectNameColumnHeader,
            this.SourceServerColumnHeader,
            this.SourceDatabaseColumnHeader,
            this.DestinationServerColumnHeader,
            this.DestinationDatabaseColumnHeader,
            this.SavedDateTimeColumnHeader});
            this.ProjectsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProjectsListView.FullRowSelect = true;
            this.ProjectsListView.GridLines = true;
            this.ProjectsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Clickable;
            this.ProjectsListView.HideSelection = false;
            this.ProjectsListView.LabelWrap = false;
            this.ProjectsListView.Location = new System.Drawing.Point(0, 0);
            this.ProjectsListView.MultiSelect = false;
            this.ProjectsListView.Name = "ProjectsListView";
            this.ProjectsListView.ShowItemToolTips = true;
            this.ProjectsListView.Size = new System.Drawing.Size(980, 358);
            this.ProjectsListView.SmallImageList = this.IconsImageList;
            this.ProjectsListView.TabIndex = 5;
            this.ProjectsListView.UseCompatibleStateImageBehavior = false;
            this.ProjectsListView.View = System.Windows.Forms.View.Details;
            this.ProjectsListView.SelectedIndexChanged += new System.EventHandler(this.ProjectsListView_SelectedIndexChanged);
            this.ProjectsListView.DoubleClick += new System.EventHandler(this.ProjectsListView_DoubleClick);
            this.ProjectsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ProjectsListView_ColumnClick);
            //
            // ProjectNameColumnHeader
            //
            this.ProjectNameColumnHeader.Text = "项目名称";
            this.ProjectNameColumnHeader.Width = 260;
            //
            // SourceServerColumnHeader
            //
            this.SourceServerColumnHeader.Text = "源服务器";
            this.SourceServerColumnHeader.Width = 140;
            //
            // SourceDatabaseColumnHeader
            //
            this.SourceDatabaseColumnHeader.Text = "源数据库";
            this.SourceDatabaseColumnHeader.Width = 140;
            //
            // DestinationServerColumnHeader
            //
            this.DestinationServerColumnHeader.Text = "目标服务器";
            this.DestinationServerColumnHeader.Width = 140;
            //
            // DestinationDatabaseColumnHeader
            //
            this.DestinationDatabaseColumnHeader.Text = "目标数据库";
            this.DestinationDatabaseColumnHeader.Width = 140;
            //
            // SavedDateTimeColumnHeader
            //
            this.SavedDateTimeColumnHeader.Text = "保存时间";
            this.SavedDateTimeColumnHeader.Width = 130;
            //
            // IconsImageList
            //
            this.IconsImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("IconsImageList.ImageStream")));
            this.IconsImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.IconsImageList.Images.SetKeyName(0, "database_yellow.png");
            //
            // ActionsContextMenuStrip
            //
            this.ActionsContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenToolStripMenuItem,
            this.RenameToolStripMenuItem,
            this.DeleteToolStripMenuItem});
            this.ActionsContextMenuStrip.Name = "ActionsContextMenuStrip";
            this.ActionsContextMenuStrip.Size = new System.Drawing.Size(118, 70);
            //
            // OpenToolStripMenuItem
            //
            this.OpenToolStripMenuItem.Name = "OpenToolStripMenuItem";
            this.OpenToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.OpenToolStripMenuItem.Text = "打开(&O)";
            this.OpenToolStripMenuItem.Click += new System.EventHandler(this.mnuItemOpen_Click);
            //
            // RenameToolStripMenuItem
            //
            this.RenameToolStripMenuItem.Name = "RenameToolStripMenuItem";
            this.RenameToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.RenameToolStripMenuItem.Text = "重命名(&R)";
            this.RenameToolStripMenuItem.Click += new System.EventHandler(this.mnuItemRename_Click);
            //
            // DeleteToolStripMenuItem
            //
            this.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem";
            this.DeleteToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.DeleteToolStripMenuItem.Text = "删除(&D)";
            this.DeleteToolStripMenuItem.Click += new System.EventHandler(this.mnuItemDelete_Click);
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 358);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(980, 22);
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            //
            // toolStripStatusLabel1
            //
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(214, 17);
            this.toolStripStatusLabel1.Text = "";
            //
            // PanelActions
            //
            this.PanelActions.Controls.Add(this.btnOpen);
            this.PanelActions.Controls.Add(this.btnRename);
            this.PanelActions.Controls.Add(this.btnDelete);
            this.PanelActions.Controls.Add(this.btnClose);
            this.PanelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PanelActions.Location = new System.Drawing.Point(0, 318);
            this.PanelActions.Name = "PanelActions";
            this.PanelActions.Size = new System.Drawing.Size(980, 40);
            this.PanelActions.TabIndex = 6;
            //
            // btnOpen
            //
            this.btnOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpen.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOpen.Location = new System.Drawing.Point(12, 7);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(100, 26);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "打开(&O)";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            //
            // btnRename
            //
            this.btnRename.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRename.Location = new System.Drawing.Point(120, 7);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(100, 26);
            this.btnRename.TabIndex = 1;
            this.btnRename.Text = "重命名(&R)";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            //
            // btnDelete
            //
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.Location = new System.Drawing.Point(228, 7);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 26);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "删除(&D)";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(866, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 26);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "关闭(&C)";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // ListProjectsForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 380);
            this.ContextMenuStrip = this.ActionsContextMenuStrip;
            this.Controls.Add(this.ProjectsListView);
            this.Controls.Add(this.PanelActions);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(820, 320);
            this.Name = "ListProjectsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "打开项目";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListProjectsForm_KeyDown);
            this.ActionsContextMenuStrip.ResumeLayout(false);
            this.ActionsContextMenuStrip.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.PanelActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ListView ProjectsListView;
        private ColumnHeader ProjectNameColumnHeader;
        private ColumnHeader SourceServerColumnHeader;
        private ColumnHeader SourceDatabaseColumnHeader;
        private ColumnHeader DestinationServerColumnHeader;
        private ColumnHeader DestinationDatabaseColumnHeader;
        private ColumnHeader SavedDateTimeColumnHeader;
        private ImageList IconsImageList;
        private ContextMenuStrip ActionsContextMenuStrip;
        private ToolStripMenuItem OpenToolStripMenuItem;
        private ToolStripMenuItem RenameToolStripMenuItem;
        private ToolStripMenuItem DeleteToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private Panel PanelActions;
        private Button btnOpen;
        private Button btnRename;
        private Button btnDelete;
        private Button btnClose;
    }
}
