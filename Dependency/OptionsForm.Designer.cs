namespace WinCore.Dependency
{
    partial class OptionsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OptionsForm));
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageCommon = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelApplicationPath = new System.Windows.Forms.Label();
            this.buttonBrowseAppoicationDirectory = new System.Windows.Forms.Button();
            this.textBoxApplicationPath = new System.Windows.Forms.TextBox();
            this.checkBoxEnableApplicationPath = new System.Windows.Forms.CheckBox();
            this.tabPageManaged = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.labelProbePath = new System.Windows.Forms.Label();
            this.checkBoxEnableProbePahts = new System.Windows.Forms.CheckBox();
            this.dataGridViewProbePaths = new System.Windows.Forms.DataGridView();
            this.labelSlaveProcessArchitecture = new System.Windows.Forms.Label();
            this.tabPageNative = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.textBoxCurrentPath = new System.Windows.Forms.TextBox();
            this.labelCurrentPath = new System.Windows.Forms.Label();
            this.buttonBroweCurrentPath = new System.Windows.Forms.Button();
            this.checkBoxEnableCurrentPath = new System.Windows.Forms.CheckBox();
            this.checkBoxEnablePaths = new System.Windows.Forms.CheckBox();
            this.dataGridViewPaths = new System.Windows.Forms.DataGridView();
            this.labelPathList = new System.Windows.Forms.Label();
            this.imageList32 = new System.Windows.Forms.ImageList(this.components);
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.labelApiConstract = new System.Windows.Forms.Label();
            this.dataGridViewApiSet = new System.Windows.Forms.DataGridView();
            this.comboBoxSaveProcessArchitecture = new System.Windows.Forms.ComboBox();
            this.tabControlMain.SuspendLayout();
            this.tabPageCommon.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabPageManaged.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProbePaths)).BeginInit();
            this.tabPageNative.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPaths)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewApiSet)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.tabControlMain, 6);
            this.tabControlMain.Controls.Add(this.tabPageCommon);
            this.tabControlMain.Controls.Add(this.tabPageManaged);
            this.tabControlMain.Controls.Add(this.tabPageNative);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.ImageList = this.imageList32;
            this.tabControlMain.Location = new System.Drawing.Point(3, 4);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(999, 529);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPageCommon
            // 
            this.tabPageCommon.Controls.Add(this.tableLayoutPanel1);
            this.tabPageCommon.ImageIndex = 0;
            this.tabPageCommon.Location = new System.Drawing.Point(4, 39);
            this.tabPageCommon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPageCommon.Name = "tabPageCommon";
            this.tabPageCommon.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPageCommon.Size = new System.Drawing.Size(991, 486);
            this.tabPageCommon.TabIndex = 0;
            this.tabPageCommon.Text = "Common";
            this.tabPageCommon.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.labelApplicationPath, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonBrowseAppoicationDirectory, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBoxApplicationPath, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.checkBoxEnableApplicationPath, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelApiConstract, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.dataGridViewApiSet, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 4);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(985, 478);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // labelApplicationPath
            // 
            this.labelApplicationPath.AutoSize = true;
            this.labelApplicationPath.Location = new System.Drawing.Point(3, 35);
            this.labelApplicationPath.Name = "labelApplicationPath";
            this.labelApplicationPath.Size = new System.Drawing.Size(204, 23);
            this.labelApplicationPath.TabIndex = 1;
            this.labelApplicationPath.Text = "Application directory: ";
            // 
            // buttonBrowseAppoicationDirectory
            // 
            this.buttonBrowseAppoicationDirectory.AutoSize = true;
            this.buttonBrowseAppoicationDirectory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonBrowseAppoicationDirectory.Location = new System.Drawing.Point(880, 39);
            this.buttonBrowseAppoicationDirectory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonBrowseAppoicationDirectory.Name = "buttonBrowseAppoicationDirectory";
            this.buttonBrowseAppoicationDirectory.Size = new System.Drawing.Size(102, 33);
            this.buttonBrowseAppoicationDirectory.TabIndex = 3;
            this.buttonBrowseAppoicationDirectory.Text = "Browse...";
            this.buttonBrowseAppoicationDirectory.UseVisualStyleBackColor = true;
            this.buttonBrowseAppoicationDirectory.Click += new System.EventHandler(this.buttonBrowseAppoicationDirectory_Click);
            // 
            // textBoxApplicationPath
            // 
            this.textBoxApplicationPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxApplicationPath.Location = new System.Drawing.Point(213, 39);
            this.textBoxApplicationPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxApplicationPath.Name = "textBoxApplicationPath";
            this.textBoxApplicationPath.Size = new System.Drawing.Size(661, 30);
            this.textBoxApplicationPath.TabIndex = 2;
            // 
            // checkBoxEnableApplicationPath
            // 
            this.checkBoxEnableApplicationPath.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.checkBoxEnableApplicationPath, 3);
            this.checkBoxEnableApplicationPath.Location = new System.Drawing.Point(3, 4);
            this.checkBoxEnableApplicationPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkBoxEnableApplicationPath.Name = "checkBoxEnableApplicationPath";
            this.checkBoxEnableApplicationPath.Size = new System.Drawing.Size(240, 27);
            this.checkBoxEnableApplicationPath.TabIndex = 0;
            this.checkBoxEnableApplicationPath.Text = "Enable application path";
            this.checkBoxEnableApplicationPath.UseVisualStyleBackColor = true;
            // 
            // tabPageManaged
            // 
            this.tabPageManaged.Controls.Add(this.tableLayoutPanel2);
            this.tabPageManaged.ImageIndex = 2;
            this.tabPageManaged.Location = new System.Drawing.Point(4, 39);
            this.tabPageManaged.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPageManaged.Name = "tabPageManaged";
            this.tabPageManaged.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPageManaged.Size = new System.Drawing.Size(991, 486);
            this.tabPageManaged.TabIndex = 1;
            this.tabPageManaged.Text = "Managed";
            this.tabPageManaged.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.labelProbePath, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.checkBoxEnableProbePahts, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.dataGridViewProbePaths, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.labelSlaveProcessArchitecture, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.comboBoxSaveProcessArchitecture, 1, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 4);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(985, 478);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // labelProbePath
            // 
            this.labelProbePath.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.labelProbePath, 2);
            this.labelProbePath.Location = new System.Drawing.Point(3, 35);
            this.labelProbePath.Name = "labelProbePath";
            this.labelProbePath.Size = new System.Drawing.Size(399, 23);
            this.labelProbePath.TabIndex = 1;
            this.labelProbePath.Text = "Probe paths (*bad items would be ignored):";
            // 
            // checkBoxEnableProbePahts
            // 
            this.checkBoxEnableProbePahts.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.checkBoxEnableProbePahts, 2);
            this.checkBoxEnableProbePahts.Location = new System.Drawing.Point(3, 4);
            this.checkBoxEnableProbePahts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkBoxEnableProbePahts.Name = "checkBoxEnableProbePahts";
            this.checkBoxEnableProbePahts.Size = new System.Drawing.Size(204, 27);
            this.checkBoxEnableProbePahts.TabIndex = 0;
            this.checkBoxEnableProbePahts.Text = "Enable probe paths";
            this.checkBoxEnableProbePahts.UseVisualStyleBackColor = true;
            // 
            // dataGridViewProbePaths
            // 
            this.dataGridViewProbePaths.AllowUserToResizeRows = false;
            this.dataGridViewProbePaths.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel2.SetColumnSpan(this.dataGridViewProbePaths, 2);
            this.dataGridViewProbePaths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewProbePaths.Location = new System.Drawing.Point(3, 62);
            this.dataGridViewProbePaths.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewProbePaths.Name = "dataGridViewProbePaths";
            this.dataGridViewProbePaths.RowHeadersVisible = false;
            this.dataGridViewProbePaths.RowHeadersWidth = 62;
            this.dataGridViewProbePaths.RowTemplate.Height = 27;
            this.dataGridViewProbePaths.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProbePaths.Size = new System.Drawing.Size(979, 373);
            this.dataGridViewProbePaths.TabIndex = 2;
            // 
            // labelSlaveProcessArchitecture
            // 
            this.labelSlaveProcessArchitecture.AutoSize = true;
            this.labelSlaveProcessArchitecture.Location = new System.Drawing.Point(3, 439);
            this.labelSlaveProcessArchitecture.Name = "labelSlaveProcessArchitecture";
            this.labelSlaveProcessArchitecture.Size = new System.Drawing.Size(335, 23);
            this.labelSlaveProcessArchitecture.TabIndex = 3;
            this.labelSlaveProcessArchitecture.Text = "Priority probing process architecture:";
            // 
            // tabPageNative
            // 
            this.tabPageNative.Controls.Add(this.tableLayoutPanel3);
            this.tabPageNative.ImageIndex = 1;
            this.tabPageNative.Location = new System.Drawing.Point(4, 39);
            this.tabPageNative.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabPageNative.Name = "tabPageNative";
            this.tabPageNative.Size = new System.Drawing.Size(991, 486);
            this.tabPageNative.TabIndex = 2;
            this.tabPageNative.Text = "Native";
            this.tabPageNative.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel3.Controls.Add(this.textBoxCurrentPath, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.labelCurrentPath, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.buttonBroweCurrentPath, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxEnableCurrentPath, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxEnablePaths, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.dataGridViewPaths, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.labelPathList, 0, 3);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(991, 486);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // textBoxCurrentPath
            // 
            this.textBoxCurrentPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCurrentPath.Location = new System.Drawing.Point(181, 39);
            this.textBoxCurrentPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxCurrentPath.Name = "textBoxCurrentPath";
            this.textBoxCurrentPath.Size = new System.Drawing.Size(699, 30);
            this.textBoxCurrentPath.TabIndex = 2;
            // 
            // labelCurrentPath
            // 
            this.labelCurrentPath.AutoSize = true;
            this.labelCurrentPath.Location = new System.Drawing.Point(3, 35);
            this.labelCurrentPath.Name = "labelCurrentPath";
            this.labelCurrentPath.Size = new System.Drawing.Size(172, 23);
            this.labelCurrentPath.TabIndex = 1;
            this.labelCurrentPath.Text = "Current directory: ";
            // 
            // buttonBroweCurrentPath
            // 
            this.buttonBroweCurrentPath.AutoSize = true;
            this.buttonBroweCurrentPath.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonBroweCurrentPath.Location = new System.Drawing.Point(886, 39);
            this.buttonBroweCurrentPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonBroweCurrentPath.Name = "buttonBroweCurrentPath";
            this.buttonBroweCurrentPath.Size = new System.Drawing.Size(102, 33);
            this.buttonBroweCurrentPath.TabIndex = 5;
            this.buttonBroweCurrentPath.Text = "Browse...";
            this.buttonBroweCurrentPath.UseVisualStyleBackColor = true;
            this.buttonBroweCurrentPath.Click += new System.EventHandler(this.buttonBroweCurrentPath_Click);
            // 
            // checkBoxEnableCurrentPath
            // 
            this.checkBoxEnableCurrentPath.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.checkBoxEnableCurrentPath, 3);
            this.checkBoxEnableCurrentPath.Location = new System.Drawing.Point(3, 4);
            this.checkBoxEnableCurrentPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkBoxEnableCurrentPath.Name = "checkBoxEnableCurrentPath";
            this.checkBoxEnableCurrentPath.Size = new System.Drawing.Size(245, 27);
            this.checkBoxEnableCurrentPath.TabIndex = 0;
            this.checkBoxEnableCurrentPath.Text = "Enable current directory";
            this.checkBoxEnableCurrentPath.UseVisualStyleBackColor = true;
            // 
            // checkBoxEnablePaths
            // 
            this.checkBoxEnablePaths.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.checkBoxEnablePaths, 3);
            this.checkBoxEnablePaths.Location = new System.Drawing.Point(3, 80);
            this.checkBoxEnablePaths.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkBoxEnablePaths.Name = "checkBoxEnablePaths";
            this.checkBoxEnablePaths.Size = new System.Drawing.Size(901, 27);
            this.checkBoxEnablePaths.TabIndex = 3;
            this.checkBoxEnablePaths.Text = "Enable enviroment variant %path% (*Disable it would obtain from windows variant a" +
    "utomatically)";
            this.checkBoxEnablePaths.UseVisualStyleBackColor = true;
            // 
            // dataGridViewPaths
            // 
            this.dataGridViewPaths.AllowUserToResizeRows = false;
            this.dataGridViewPaths.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel3.SetColumnSpan(this.dataGridViewPaths, 3);
            this.dataGridViewPaths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPaths.Location = new System.Drawing.Point(3, 138);
            this.dataGridViewPaths.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewPaths.Name = "dataGridViewPaths";
            this.dataGridViewPaths.RowHeadersVisible = false;
            this.dataGridViewPaths.RowHeadersWidth = 62;
            this.dataGridViewPaths.RowTemplate.Height = 27;
            this.dataGridViewPaths.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPaths.Size = new System.Drawing.Size(985, 344);
            this.dataGridViewPaths.TabIndex = 5;
            // 
            // labelPathList
            // 
            this.labelPathList.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.labelPathList, 3);
            this.labelPathList.Location = new System.Drawing.Point(3, 111);
            this.labelPathList.Name = "labelPathList";
            this.labelPathList.Size = new System.Drawing.Size(458, 23);
            this.labelPathList.TabIndex = 4;
            this.labelPathList.Text = "Path variant values (*bad item would be ignored): ";
            // 
            // imageList32
            // 
            this.imageList32.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList32.ImageStream")));
            this.imageList32.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList32.Images.SetKeyName(0, "options.png");
            this.imageList32.Images.SetKeyName(1, "native-anycpu.png");
            this.imageList32.Images.SetKeyName(2, "managed-anycpu.png");
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 6;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel4.Controls.Add(this.tabControlMain, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.buttonOK, 4, 1);
            this.tableLayoutPanel4.Controls.Add(this.buttonCancel, 5, 1);
            this.tableLayoutPanel4.Controls.Add(this.buttonSave, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.buttonLoad, 1, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1005, 585);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // buttonOK
            // 
            this.buttonOK.AutoSize = true;
            this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOK.Image = global::WinCore.Dependency.Properties.Resources.okButton;
            this.buttonOK.Location = new System.Drawing.Point(802, 541);
            this.buttonOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(82, 40);
            this.buttonOK.TabIndex = 3;
            this.buttonOK.Text = "&OK";
            this.buttonOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.AutoSize = true;
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Image = global::WinCore.Dependency.Properties.Resources.cancelButton;
            this.buttonCancel.Location = new System.Drawing.Point(890, 541);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(112, 40);
            this.buttonCancel.TabIndex = 4;
            this.buttonCancel.Text = "&Cancel";
            this.buttonCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.AutoSize = true;
            this.buttonSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonSave.Image = global::WinCore.Dependency.Properties.Resources.saveButton;
            this.buttonSave.Location = new System.Drawing.Point(663, 541);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(111, 38);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "&Save...";
            this.buttonSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonLoad
            // 
            this.buttonLoad.AutoSize = true;
            this.buttonLoad.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonLoad.Image = global::WinCore.Dependency.Properties.Resources.file_open;
            this.buttonLoad.Location = new System.Drawing.Point(545, 541);
            this.buttonLoad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(112, 38);
            this.buttonLoad.TabIndex = 1;
            this.buttonLoad.Text = "&Load...";
            this.buttonLoad.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // labelApiConstract
            // 
            this.labelApiConstract.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelApiConstract, 3);
            this.labelApiConstract.Location = new System.Drawing.Point(3, 76);
            this.labelApiConstract.Name = "labelApiConstract";
            this.labelApiConstract.Size = new System.Drawing.Size(245, 23);
            this.labelApiConstract.TabIndex = 4;
            this.labelApiConstract.Text = "Windows API Set contract:";
            // 
            // dataGridViewApiSet
            // 
            this.dataGridViewApiSet.AllowUserToResizeRows = false;
            this.dataGridViewApiSet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.dataGridViewApiSet, 3);
            this.dataGridViewApiSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewApiSet.Location = new System.Drawing.Point(3, 102);
            this.dataGridViewApiSet.Name = "dataGridViewApiSet";
            this.dataGridViewApiSet.RowHeadersVisible = false;
            this.dataGridViewApiSet.RowHeadersWidth = 62;
            this.dataGridViewApiSet.RowTemplate.Height = 27;
            this.dataGridViewApiSet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewApiSet.Size = new System.Drawing.Size(979, 373);
            this.dataGridViewApiSet.TabIndex = 5;
            // 
            // comboBoxSaveProcessArchitecture
            // 
            this.comboBoxSaveProcessArchitecture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSaveProcessArchitecture.FormattingEnabled = true;
            this.comboBoxSaveProcessArchitecture.Items.AddRange(new object[] {
            "x86",
            "x64"});
            this.comboBoxSaveProcessArchitecture.Location = new System.Drawing.Point(344, 443);
            this.comboBoxSaveProcessArchitecture.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comboBoxSaveProcessArchitecture.Name = "comboBoxSaveProcessArchitecture";
            this.comboBoxSaveProcessArchitecture.Size = new System.Drawing.Size(215, 31);
            this.comboBoxSaveProcessArchitecture.TabIndex = 4;
            // 
            // OptionsForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(1005, 585);
            this.Controls.Add(this.tableLayoutPanel4);
            this.Font = new System.Drawing.Font("Meiryo UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "OptionsForm";
            this.ShowInTaskbar = false;
            this.Text = "OptionsForm";
            this.tabControlMain.ResumeLayout(false);
            this.tabPageCommon.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tabPageManaged.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProbePaths)).EndInit();
            this.tabPageNative.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPaths)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewApiSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageCommon;
        private System.Windows.Forms.TabPage tabPageManaged;
        private System.Windows.Forms.TabPage tabPageNative;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelApplicationPath;
        private System.Windows.Forms.TextBox textBoxApplicationPath;
        private System.Windows.Forms.Button buttonBrowseAppoicationDirectory;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TextBox textBoxCurrentPath;
        private System.Windows.Forms.Button buttonBroweCurrentPath;
        private System.Windows.Forms.Label labelCurrentPath;
        private System.Windows.Forms.CheckBox checkBoxEnableCurrentPath;
        private System.Windows.Forms.CheckBox checkBoxEnablePaths;
        private System.Windows.Forms.DataGridView dataGridViewPaths;
        private System.Windows.Forms.Label labelProbePath;
        private System.Windows.Forms.CheckBox checkBoxEnableProbePahts;
        private System.Windows.Forms.DataGridView dataGridViewProbePaths;
        private System.Windows.Forms.Label labelSlaveProcessArchitecture;
        private System.Windows.Forms.CheckBox checkBoxEnableApplicationPath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonLoad;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelPathList;
        private System.Windows.Forms.ImageList imageList32;
        private System.Windows.Forms.Label labelApiConstract;
        private System.Windows.Forms.DataGridView dataGridViewApiSet;
        private System.Windows.Forms.ComboBox comboBoxSaveProcessArchitecture;
    }
}