namespace WinCore.Dependency
{
    partial class EntryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EntryForm));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.commonSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managedSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nativeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.treeViewModule = new System.Windows.Forms.TreeView();
            this.imageListIcon24 = new System.Windows.Forms.ImageList(this.components);
            this.textBoxDetail = new System.Windows.Forms.TextBox();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moduleListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.tableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.optionsToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1388, 33);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.toolStripSeparator1,
            this.closeToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 29);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("newToolStripMenuItem.Image")));
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.newToolStripMenuItem.Text = "&New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Image = global::WinCore.Dependency.Properties.Resources.file_open;
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.openToolStripMenuItem.Text = "&Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(267, 6);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Image = global::WinCore.Dependency.Properties.Resources.file_close;
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.closeToolStripMenuItem.Text = "Clos&e";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.commonSettingsToolStripMenuItem,
            this.managedSettingsToolStripMenuItem,
            this.nativeToolStripMenuItem});
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(92, 29);
            this.optionsToolStripMenuItem.Text = "&Options";
            // 
            // commonSettingsToolStripMenuItem
            // 
            this.commonSettingsToolStripMenuItem.Image = global::WinCore.Dependency.Properties.Resources.options;
            this.commonSettingsToolStripMenuItem.Name = "commonSettingsToolStripMenuItem";
            this.commonSettingsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.commonSettingsToolStripMenuItem.Text = "&Common settings...";
            this.commonSettingsToolStripMenuItem.Click += new System.EventHandler(this.commonSettingsToolStripMenuItem_Click);
            // 
            // managedSettingsToolStripMenuItem
            // 
            this.managedSettingsToolStripMenuItem.Image = global::WinCore.Dependency.Properties.Resources.managed_anycpu;
            this.managedSettingsToolStripMenuItem.Name = "managedSettingsToolStripMenuItem";
            this.managedSettingsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.managedSettingsToolStripMenuItem.Text = "&Managed settings...";
            this.managedSettingsToolStripMenuItem.Click += new System.EventHandler(this.managedSettingsToolStripMenuItem_Click);
            // 
            // nativeToolStripMenuItem
            // 
            this.nativeToolStripMenuItem.Image = global::WinCore.Dependency.Properties.Resources.native_anycpu;
            this.nativeToolStripMenuItem.Name = "nativeToolStripMenuItem";
            this.nativeToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.nativeToolStripMenuItem.Text = "Na&tive settings...";
            this.nativeToolStripMenuItem.Click += new System.EventHandler(this.nativeToolStripMenuItem_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel,
            this.toolStripProgressBar,
            this.toolStripStatusLabel1,
            this.toolStripSplitButton1});
            this.statusStrip.Location = new System.Drawing.Point(0, 840);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1388, 32);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(1174, 25);
            this.toolStripStatusLabel.Spring = true;
            this.toolStripStatusLabel.Text = "Ready";
            this.toolStripStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripProgressBar
            // 
            this.toolStripProgressBar.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripProgressBar.Name = "toolStripProgressBar";
            this.toolStripProgressBar.Size = new System.Drawing.Size(150, 24);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 25);
            // 
            // toolStripSplitButton1
            // 
            this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
            this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton1.Name = "toolStripSplitButton1";
            this.toolStripSplitButton1.Size = new System.Drawing.Size(45, 29);
            this.toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 1;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.Controls.Add(this.treeViewModule, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.textBoxDetail, 0, 1);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 33);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 2;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel.Size = new System.Drawing.Size(1388, 807);
            this.tableLayoutPanel.TabIndex = 2;
            // 
            // treeViewModule
            // 
            this.treeViewModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewModule.ImageIndex = 0;
            this.treeViewModule.ImageList = this.imageListIcon24;
            this.treeViewModule.Location = new System.Drawing.Point(3, 3);
            this.treeViewModule.Name = "treeViewModule";
            this.treeViewModule.SelectedImageIndex = 0;
            this.treeViewModule.ShowNodeToolTips = true;
            this.treeViewModule.Size = new System.Drawing.Size(1382, 770);
            this.treeViewModule.TabIndex = 0;
            this.treeViewModule.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeViewModule_BeforeExpand);
            this.treeViewModule.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewModule_AfterSelect);
            // 
            // imageListIcon24
            // 
            this.imageListIcon24.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListIcon24.ImageStream")));
            this.imageListIcon24.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListIcon24.Images.SetKeyName(0, "unknow.png");
            this.imageListIcon24.Images.SetKeyName(1, "constract.png");
            this.imageListIcon24.Images.SetKeyName(2, "managed-anycpu.png");
            this.imageListIcon24.Images.SetKeyName(3, "managed-x64.png");
            this.imageListIcon24.Images.SetKeyName(4, "managed-x86.png");
            this.imageListIcon24.Images.SetKeyName(5, "native-anycpu.png");
            this.imageListIcon24.Images.SetKeyName(6, "native-x64.png");
            this.imageListIcon24.Images.SetKeyName(7, "native-x86.png");
            this.imageListIcon24.Images.SetKeyName(8, "mixed-anycpu.png");
            this.imageListIcon24.Images.SetKeyName(9, "mixed-x64.png");
            this.imageListIcon24.Images.SetKeyName(10, "mixed-x86.png");
            this.imageListIcon24.Images.SetKeyName(11, "unmatch-anycpu.png");
            this.imageListIcon24.Images.SetKeyName(12, "unmatch-x64.png");
            this.imageListIcon24.Images.SetKeyName(13, "unmatch-x86.png");
            // 
            // textBoxDetail
            // 
            this.textBoxDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.textBoxDetail.Location = new System.Drawing.Point(3, 779);
            this.textBoxDetail.Name = "textBoxDetail";
            this.textBoxDetail.ReadOnly = true;
            this.textBoxDetail.Size = new System.Drawing.Size(1382, 25);
            this.textBoxDetail.TabIndex = 1;
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moduleListToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // moduleListToolStripMenuItem
            // 
            this.moduleListToolStripMenuItem.Name = "moduleListToolStripMenuItem";
            this.moduleListToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
            this.moduleListToolStripMenuItem.Size = new System.Drawing.Size(281, 34);
            this.moduleListToolStripMenuItem.Text = "&Module list...";
            // 
            // EntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 872);
            this.Controls.Add(this.tableLayoutPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.Name = "EntryForm";
            this.Text = "Dependency";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.TreeView treeViewModule;
        private System.Windows.Forms.TextBox textBoxDetail;
        private System.Windows.Forms.ImageList imageListIcon24;
        private System.Windows.Forms.ToolStripMenuItem nativeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managedSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem commonSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton1;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem moduleListToolStripMenuItem;
    }
}

