namespace Activity5_Payslip
{
    partial class Activity5_PrintFrm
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
            displayListbox = new ListBox();
            SuspendLayout();
            // 
            // displayListbox
            // 
            displayListbox.FormattingEnabled = true;
            displayListbox.Location = new Point(12, 12);
            displayListbox.Name = "displayListbox";
            displayListbox.Size = new Size(441, 709);
            displayListbox.TabIndex = 0;
            displayListbox.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // Activity5_PrintFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 747);
            Controls.Add(displayListbox);
            Name = "Activity5_PrintFrm";
            Text = "Activity5_PrintFrm";
            ResumeLayout(false);
        }

        #endregion

        private ListBox displayListbox;
    }
}