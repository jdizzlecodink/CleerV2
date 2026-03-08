namespace CleerV2
{
    partial class DeleteForm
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
            origFilebutton = new Button();
            dupFileButton = new Button();
            origFile = new Label();
            duplicateFileLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // origFilebutton
            // 
            origFilebutton.Location = new Point(12, 89);
            origFilebutton.Name = "origFilebutton";
            origFilebutton.Size = new Size(125, 23);
            origFilebutton.TabIndex = 0;
            origFilebutton.Text = "Delete File 1";
            origFilebutton.UseVisualStyleBackColor = true;
            origFilebutton.Click += origFilebutton_Click;
            // 
            // dupFileButton
            // 
            dupFileButton.Location = new Point(12, 234);
            dupFileButton.Name = "dupFileButton";
            dupFileButton.Size = new Size(125, 23);
            dupFileButton.TabIndex = 1;
            dupFileButton.Text = "Delete File 2";
            dupFileButton.UseVisualStyleBackColor = true;
            dupFileButton.Click += dupFileButton_Click;
            // 
            // origFile
            // 
            origFile.AutoSize = true;
            origFile.Location = new Point(12, 71);
            origFile.Name = "origFile";
            origFile.Size = new Size(0, 15);
            origFile.TabIndex = 2;
            // 
            // duplicateFileLabel
            // 
            duplicateFileLabel.AutoSize = true;
            duplicateFileLabel.Location = new Point(12, 216);
            duplicateFileLabel.Name = "duplicateFileLabel";
            duplicateFileLabel.Size = new Size(0, 15);
            duplicateFileLabel.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 201);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 4;
            label1.Text = "File 2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 52);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 5;
            label2.Text = "File 1";
            label2.Click += label2_Click;
            // 
            // DeleteForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 293);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(duplicateFileLabel);
            Controls.Add(origFile);
            Controls.Add(dupFileButton);
            Controls.Add(origFilebutton);
            Name = "DeleteForm";
            Text = "Delete A File";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button origFilebutton;
        private Button dupFileButton;
        private Label origFile;
        private Label duplicateFileLabel;
        private Label label1;
        private Label label2;
    }
}