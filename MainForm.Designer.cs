using HalconDotNet;

namespace HalconDeepLearning
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tabControlF = new TabControl();
            tabPageSingle = new TabPage();
            pictureBox1 = new PictureBox();
            labelResult = new Label();
            richTextBox1 = new RichTextBox();
            buttonRun = new Button();
            buttonBrowseImage = new Button();
            tabPageBatch = new TabPage();
            label5 = new Label();
            label4 = new Label();
            richTextBox2 = new RichTextBox();
            buttonRunProcess = new Button();
            buttonBrowseNew = new Button();
            hSmartWindowControlBatch = new HSmartWindowControl();
            tabPageDataset = new TabPage();
            label3 = new Label();
            radioButtonNG = new RadioButton();
            radioButtonOK = new RadioButton();
            labelNumImages = new Label();
            labelFolderPath = new Label();
            label1 = new Label();
            label2 = new Label();
            buttonCheck = new Button();
            flowLayoutPanelWrongClass = new FlowLayoutPanel();
            buttonBrowseFolder = new Button();
            tabPageDevices = new TabPage();
            buttonClearResult = new Button();
            labelCurrentDevice = new Label();
            buttonChange = new Button();
            richTextBoxResult = new RichTextBox();
            buttonBrowse = new Button();
            buttonApply = new Button();
            buttonClear = new Button();
            comboBoxDevices = new ComboBox();
            buttonCreate = new Button();
            dataGridViewDevices = new DataGridView();
            hSmartWindowControl = new HSmartWindowControl();
            statusStrip1 = new StatusStrip();
            toolStripProgressBar1 = new ToolStripProgressBar();
            tabControlF.SuspendLayout();
            tabPageSingle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPageBatch.SuspendLayout();
            tabPageDataset.SuspendLayout();
            tabPageDevices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDevices).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlF
            // 
            tabControlF.Controls.Add(tabPageSingle);
            tabControlF.Controls.Add(tabPageBatch);
            tabControlF.Controls.Add(tabPageDataset);
            tabControlF.Controls.Add(tabPageDevices);
            tabControlF.Dock = DockStyle.Fill;
            tabControlF.Location = new Point(0, 0);
            tabControlF.Name = "tabControlF";
            tabControlF.SelectedIndex = 0;
            tabControlF.Size = new Size(1904, 1041);
            tabControlF.TabIndex = 0;
            // 
            // tabPageSingle
            // 
            tabPageSingle.Controls.Add(pictureBox1);
            tabPageSingle.Controls.Add(labelResult);
            tabPageSingle.Controls.Add(richTextBox1);
            tabPageSingle.Controls.Add(buttonRun);
            tabPageSingle.Controls.Add(buttonBrowseImage);
            tabPageSingle.Location = new Point(4, 24);
            tabPageSingle.Name = "tabPageSingle";
            tabPageSingle.Padding = new Padding(3);
            tabPageSingle.Size = new Size(1896, 1013);
            tabPageSingle.TabIndex = 0;
            tabPageSingle.Text = "OnnxSingleImage";
            tabPageSingle.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.RosyBrown;
            pictureBox1.Location = new Point(582, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1294, 956);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelResult.Location = new Point(363, 185);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 128);
            labelResult.TabIndex = 4;
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(42, 340);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(471, 321);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // buttonRun
            // 
            buttonRun.Location = new Point(90, 229);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(108, 65);
            buttonRun.TabIndex = 1;
            buttonRun.Text = "Run";
            buttonRun.UseVisualStyleBackColor = true;
            buttonRun.Click += buttonRun_Click;
            // 
            // buttonBrowseImage
            // 
            buttonBrowseImage.Location = new Point(90, 112);
            buttonBrowseImage.Name = "buttonBrowseImage";
            buttonBrowseImage.Size = new Size(107, 50);
            buttonBrowseImage.TabIndex = 0;
            buttonBrowseImage.Text = "Browse Image";
            buttonBrowseImage.UseVisualStyleBackColor = true;
            buttonBrowseImage.Click += buttonBrowseImage_Click;
            // 
            // tabPageBatch
            // 
            tabPageBatch.Controls.Add(label5);
            tabPageBatch.Controls.Add(label4);
            tabPageBatch.Controls.Add(richTextBox2);
            tabPageBatch.Controls.Add(buttonRunProcess);
            tabPageBatch.Controls.Add(buttonBrowseNew);
            tabPageBatch.Controls.Add(hSmartWindowControlBatch);
            tabPageBatch.Location = new Point(4, 24);
            tabPageBatch.Name = "tabPageBatch";
            tabPageBatch.Padding = new Padding(3);
            tabPageBatch.Size = new Size(1896, 1013);
            tabPageBatch.TabIndex = 2;
            tabPageBatch.Text = "OnnxBatch";
            tabPageBatch.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Red;
            label5.Location = new Point(270, 98);
            label5.Name = "label5";
            label5.Size = new Size(141, 32);
            label5.TabIndex = 22;
            label5.Text = "Red for NG";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(18, 98);
            label4.Name = "label4";
            label4.Size = new Size(164, 32);
            label4.TabIndex = 21;
            label4.Text = "Green for OK";
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(18, 138);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(394, 848);
            richTextBox2.TabIndex = 20;
            richTextBox2.Text = "";
            // 
            // buttonRunProcess
            // 
            buttonRunProcess.Location = new Point(270, 17);
            buttonRunProcess.Name = "buttonRunProcess";
            buttonRunProcess.Size = new Size(142, 62);
            buttonRunProcess.TabIndex = 19;
            buttonRunProcess.Text = "Run process";
            buttonRunProcess.UseVisualStyleBackColor = true;
            buttonRunProcess.Click += buttonRunProcess_Click;
            // 
            // buttonBrowseNew
            // 
            buttonBrowseNew.Location = new Point(18, 17);
            buttonBrowseNew.Name = "buttonBrowseNew";
            buttonBrowseNew.Size = new Size(142, 62);
            buttonBrowseNew.TabIndex = 18;
            buttonBrowseNew.Text = "Browse one";
            buttonBrowseNew.UseVisualStyleBackColor = true;
            buttonBrowseNew.Click += buttonBrowseNew_Click;
            // 
            // hSmartWindowControlBatch
            // 
            hSmartWindowControlBatch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hSmartWindowControlBatch.AutoValidate = AutoValidate.EnableAllowFocusChange;
            hSmartWindowControlBatch.BackColor = Color.Black;
            hSmartWindowControlBatch.HDoubleClickToFitContent = true;
            hSmartWindowControlBatch.HDrawingObjectsModifier = HSmartWindowControl.DrawingObjectsModifier.None;
            hSmartWindowControlBatch.HImagePart = new Rectangle(-315, -185, 1270, 850);
            hSmartWindowControlBatch.HKeepAspectRatio = true;
            hSmartWindowControlBatch.HMoveContent = true;
            hSmartWindowControlBatch.HZoomContent = HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            hSmartWindowControlBatch.Location = new Point(427, 17);
            hSmartWindowControlBatch.Margin = new Padding(0);
            hSmartWindowControlBatch.Name = "hSmartWindowControlBatch";
            hSmartWindowControlBatch.Size = new Size(1454, 969);
            hSmartWindowControlBatch.TabIndex = 17;
            hSmartWindowControlBatch.WindowSize = new Size(1454, 969);
            hSmartWindowControlBatch.Load += hSmartWindowControl_Load;
            // 
            // tabPageDataset
            // 
            tabPageDataset.Controls.Add(label3);
            tabPageDataset.Controls.Add(radioButtonNG);
            tabPageDataset.Controls.Add(radioButtonOK);
            tabPageDataset.Controls.Add(labelNumImages);
            tabPageDataset.Controls.Add(labelFolderPath);
            tabPageDataset.Controls.Add(label1);
            tabPageDataset.Controls.Add(label2);
            tabPageDataset.Controls.Add(buttonCheck);
            tabPageDataset.Controls.Add(flowLayoutPanelWrongClass);
            tabPageDataset.Controls.Add(buttonBrowseFolder);
            tabPageDataset.Location = new Point(4, 24);
            tabPageDataset.Name = "tabPageDataset";
            tabPageDataset.Padding = new Padding(3);
            tabPageDataset.Size = new Size(1896, 1013);
            tabPageDataset.TabIndex = 3;
            tabPageDataset.Text = "Check Dataset";
            tabPageDataset.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(363, 236);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 9;
            label3.Text = "Label";
            // 
            // radioButtonNG
            // 
            radioButtonNG.AutoSize = true;
            radioButtonNG.Location = new Point(569, 236);
            radioButtonNG.Name = "radioButtonNG";
            radioButtonNG.Size = new Size(42, 19);
            radioButtonNG.TabIndex = 8;
            radioButtonNG.TabStop = true;
            radioButtonNG.Text = "NG";
            radioButtonNG.UseVisualStyleBackColor = true;
            // 
            // radioButtonOK
            // 
            radioButtonOK.AutoSize = true;
            radioButtonOK.Checked = true;
            radioButtonOK.Location = new Point(489, 236);
            radioButtonOK.Name = "radioButtonOK";
            radioButtonOK.Size = new Size(41, 19);
            radioButtonOK.TabIndex = 7;
            radioButtonOK.TabStop = true;
            radioButtonOK.Text = "OK";
            radioButtonOK.UseVisualStyleBackColor = true;
            // 
            // labelNumImages
            // 
            labelNumImages.AutoSize = true;
            labelNumImages.Location = new Point(489, 132);
            labelNumImages.Name = "labelNumImages";
            labelNumImages.Size = new Size(0, 15);
            labelNumImages.TabIndex = 6;
            // 
            // labelFolderPath
            // 
            labelFolderPath.AutoSize = true;
            labelFolderPath.Location = new Point(489, 69);
            labelFolderPath.Name = "labelFolderPath";
            labelFolderPath.Size = new Size(0, 15);
            labelFolderPath.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(363, 132);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 4;
            label1.Text = "Số lượng ảnh";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(363, 69);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 3;
            label2.Text = "FolderPath";
            // 
            // buttonCheck
            // 
            buttonCheck.Location = new Point(80, 206);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(219, 86);
            buttonCheck.TabIndex = 2;
            buttonCheck.Text = "Check";
            buttonCheck.UseVisualStyleBackColor = true;
            buttonCheck.Click += buttonCheck_Click;
            // 
            // flowLayoutPanelWrongClass
            // 
            flowLayoutPanelWrongClass.AutoScroll = true;
            flowLayoutPanelWrongClass.Location = new Point(80, 345);
            flowLayoutPanelWrongClass.Name = "flowLayoutPanelWrongClass";
            flowLayoutPanelWrongClass.Size = new Size(1783, 611);
            flowLayoutPanelWrongClass.TabIndex = 1;
            // 
            // buttonBrowseFolder
            // 
            buttonBrowseFolder.Location = new Point(80, 61);
            buttonBrowseFolder.Name = "buttonBrowseFolder";
            buttonBrowseFolder.Size = new Size(219, 86);
            buttonBrowseFolder.TabIndex = 0;
            buttonBrowseFolder.Text = "Browse folder";
            buttonBrowseFolder.UseVisualStyleBackColor = true;
            buttonBrowseFolder.Click += buttonBrowseFolder_Click;
            // 
            // tabPageDevices
            // 
            tabPageDevices.Controls.Add(buttonClearResult);
            tabPageDevices.Controls.Add(labelCurrentDevice);
            tabPageDevices.Controls.Add(buttonChange);
            tabPageDevices.Controls.Add(richTextBoxResult);
            tabPageDevices.Controls.Add(buttonBrowse);
            tabPageDevices.Controls.Add(buttonApply);
            tabPageDevices.Controls.Add(buttonClear);
            tabPageDevices.Controls.Add(comboBoxDevices);
            tabPageDevices.Controls.Add(buttonCreate);
            tabPageDevices.Controls.Add(dataGridViewDevices);
            tabPageDevices.Controls.Add(hSmartWindowControl);
            tabPageDevices.Location = new Point(4, 24);
            tabPageDevices.Name = "tabPageDevices";
            tabPageDevices.Padding = new Padding(3);
            tabPageDevices.Size = new Size(1896, 1013);
            tabPageDevices.TabIndex = 1;
            tabPageDevices.Text = "DeviceTest";
            tabPageDevices.UseVisualStyleBackColor = true;
            // 
            // buttonClearResult
            // 
            buttonClearResult.Location = new Point(1032, 624);
            buttonClearResult.Name = "buttonClearResult";
            buttonClearResult.Size = new Size(123, 23);
            buttonClearResult.TabIndex = 21;
            buttonClearResult.Text = "Clear results";
            buttonClearResult.UseVisualStyleBackColor = true;
            // 
            // labelCurrentDevice
            // 
            labelCurrentDevice.AutoSize = true;
            labelCurrentDevice.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCurrentDevice.Location = new Point(12, 706);
            labelCurrentDevice.Name = "labelCurrentDevice";
            labelCurrentDevice.Size = new Size(144, 20);
            labelCurrentDevice.TabIndex = 20;
            labelCurrentDevice.Text = "Current device: none";
            // 
            // buttonChange
            // 
            buttonChange.Location = new Point(214, 502);
            buttonChange.Name = "buttonChange";
            buttonChange.Size = new Size(75, 23);
            buttonChange.TabIndex = 19;
            buttonChange.Text = "Change";
            buttonChange.UseVisualStyleBackColor = true;
            // 
            // richTextBoxResult
            // 
            richTextBoxResult.Location = new Point(1283, 28);
            richTextBoxResult.Name = "richTextBoxResult";
            richTextBoxResult.Size = new Size(602, 957);
            richTextBoxResult.TabIndex = 18;
            richTextBoxResult.Text = "";
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(673, 624);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(75, 23);
            buttonBrowse.TabIndex = 17;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = true;
            // 
            // buttonApply
            // 
            buttonApply.Location = new Point(850, 624);
            buttonApply.Name = "buttonApply";
            buttonApply.Size = new Size(75, 23);
            buttonApply.TabIndex = 15;
            buttonApply.Text = "Apply";
            buttonApply.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(326, 502);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(75, 23);
            buttonClear.TabIndex = 14;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            // 
            // comboBoxDevices
            // 
            comboBoxDevices.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDevices.FormattingEnabled = true;
            comboBoxDevices.Location = new Point(84, 452);
            comboBoxDevices.Name = "comboBoxDevices";
            comboBoxDevices.Size = new Size(345, 23);
            comboBoxDevices.TabIndex = 13;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(107, 502);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(75, 23);
            buttonCreate.TabIndex = 12;
            buttonCreate.Text = "Create";
            buttonCreate.UseVisualStyleBackColor = true;
            // 
            // dataGridViewDevices
            // 
            dataGridViewDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDevices.Location = new Point(12, 28);
            dataGridViewDevices.Name = "dataGridViewDevices";
            dataGridViewDevices.RowHeadersVisible = false;
            dataGridViewDevices.Size = new Size(499, 386);
            dataGridViewDevices.TabIndex = 11;
            // 
            // hSmartWindowControl
            // 
            hSmartWindowControl.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hSmartWindowControl.AutoValidate = AutoValidate.EnableAllowFocusChange;
            hSmartWindowControl.BackColor = Color.Black;
            hSmartWindowControl.HDoubleClickToFitContent = true;
            hSmartWindowControl.HDrawingObjectsModifier = HSmartWindowControl.DrawingObjectsModifier.None;
            hSmartWindowControl.HImagePart = new Rectangle(0, 0, 640, 480);
            hSmartWindowControl.HKeepAspectRatio = true;
            hSmartWindowControl.HMoveContent = true;
            hSmartWindowControl.HZoomContent = HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            hSmartWindowControl.Location = new Point(534, 28);
            hSmartWindowControl.Margin = new Padding(0);
            hSmartWindowControl.Name = "hSmartWindowControl";
            hSmartWindowControl.Size = new Size(731, 544);
            hSmartWindowControl.TabIndex = 16;
            hSmartWindowControl.WindowSize = new Size(731, 544);
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripProgressBar1 });
            statusStrip1.Location = new Point(0, 1019);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1904, 22);
            statusStrip1.TabIndex = 11;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            toolStripProgressBar1.Size = new Size(100, 16);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(statusStrip1);
            Controls.Add(tabControlF);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test Deep Learning Devices";
            Load += MainForm_Load;
            tabControlF.ResumeLayout(false);
            tabPageSingle.ResumeLayout(false);
            tabPageSingle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPageBatch.ResumeLayout(false);
            tabPageBatch.PerformLayout();
            tabPageDataset.ResumeLayout(false);
            tabPageDataset.PerformLayout();
            tabPageDevices.ResumeLayout(false);
            tabPageDevices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDevices).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControlF;
        private TabPage tabPageSingle;
        private Button buttonRun;
        private Button buttonBrowseImage;
        private TabPage tabPageDevices;
        private Button buttonClearResult;
        private Label labelCurrentDevice;
        private Button buttonChange;
        private RichTextBox richTextBoxResult;
        private Button buttonBrowse;
        private Button buttonApply;
        private Button buttonClear;
        private ComboBox comboBoxDevices;
        private Button buttonCreate;
        private DataGridView dataGridViewDevices;
        private HSmartWindowControl hSmartWindowControl;
        private RichTextBox richTextBox1;
        private Label labelResult;
        private PictureBox pictureBox1;
        private TabPage tabPageBatch;
        private Button buttonRunProcess;
        private Button buttonBrowseNew;
        private HSmartWindowControl hSmartWindowControlBatch;
        private RichTextBox richTextBox2;
        private TabPage tabPageDataset;
        private Button buttonBrowseFolder;
        private FlowLayoutPanel flowLayoutPanelWrongClass;
        private Button buttonCheck;
        private Label labelNumImages;
        private Label labelFolderPath;
        private Label label1;
        private Label label2;
        private RadioButton radioButtonNG;
        private RadioButton radioButtonOK;
        private Label label3;
        private Label label5;
        private Label label4;
        private StatusStrip statusStrip1;
        private ToolStripProgressBar toolStripProgressBar1;
    }
}
