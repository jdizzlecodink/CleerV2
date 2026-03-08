namespace CleerV2
{
    partial class Form1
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
            openFileDialog1 = new OpenFileDialog();
            fileSystemWatcher1 = new FileSystemWatcher();
            button1 = new Button();
            filePathBox = new TextBox();
            button2 = new Button();
            lstViewFile = new ListView();
            clOrig = new ColumnHeader();
            clDup = new ColumnHeader();
            Delete = new ColumnHeader();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.ShowPreview = true;
            openFileDialog1.ShowReadOnly = true;
            openFileDialog1.Title = "Open File";
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            fileSystemWatcher1.Changed += fileSystemWatcher1_Changed;
            // 
            // button1
            // 
            button1.Location = new Point(12, 93);
            button1.Name = "button1";
            button1.Size = new Size(203, 32);
            button1.TabIndex = 0;
            button1.Text = "Select Folder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // filePathBox
            // 
            filePathBox.Enabled = false;
            filePathBox.Location = new Point(12, 64);
            filePathBox.Name = "filePathBox";
            filePathBox.PlaceholderText = "Select File...";
            filePathBox.Size = new Size(878, 23);
            filePathBox.TabIndex = 1;
            filePathBox.TextChanged += filePathBox_TextChanged;
            // 
            // button2
            // 
            button2.Location = new Point(12, 147);
            button2.Name = "button2";
            button2.Size = new Size(128, 38);
            button2.TabIndex = 3;
            button2.Text = "Scan Folder";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lstViewFile
            // 
            lstViewFile.Columns.AddRange(new ColumnHeader[] { clOrig, clDup, Delete });
            lstViewFile.FullRowSelect = true;
            lstViewFile.GridLines = true;
            lstViewFile.Location = new Point(12, 191);
            lstViewFile.Name = "lstViewFile";
            lstViewFile.Size = new Size(878, 281);
            lstViewFile.TabIndex = 4;
            lstViewFile.UseCompatibleStateImageBehavior = false;
            lstViewFile.View = View.Details;
            lstViewFile.DoubleClick += lstViewFile_DoubleClick;
            // 
            // clOrig
            // 
            clOrig.Text = "Original File";
            clOrig.Width = 400;
            // 
            // clDup
            // 
            clDup.Text = "Duplicate File";
            clDup.Width = 400;
            // 
            // Delete
            // 
            Delete.Text = "Delete";
            Delete.Width = 70;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(310, 47);
            label1.TabIndex = 5;
            label1.Text = "1.) Select the folder uou would like to scan for duplicates\r\n2.) Click \"Scan Folder\r\n3.) Double click on any row to choose which file to delete";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 484);
            Controls.Add(label1);
            Controls.Add(lstViewFile);
            Controls.Add(button2);
            Controls.Add(filePathBox);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Cleer";
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private FileSystemWatcher fileSystemWatcher1;
        private Button button1;
        private TextBox filePathBox;
        private Button button2;
        private ListView lstViewFile;
        private ColumnHeader clOrig;
        private ColumnHeader clDup;
        private ColumnHeader Delete;
        private Label label1;
    }
}
