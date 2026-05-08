namespace FMS
{
    partial class WaterLevel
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
            this.pbWL = new System.Windows.Forms.ProgressBar();
            this.lblWLA = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pbWL
            // 
            this.pbWL.Location = new System.Drawing.Point(32, 27);
            this.pbWL.Name = "pbWL";
            this.pbWL.Size = new System.Drawing.Size(687, 84);
            this.pbWL.TabIndex = 0;
            this.pbWL.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // lblWLA
            // 
            this.lblWLA.AutoSize = true;
            this.lblWLA.Location = new System.Drawing.Point(311, 123);
            this.lblWLA.Name = "lblWLA";
            this.lblWLA.Size = new System.Drawing.Size(130, 20);
            this.lblWLA.TabIndex = 1;
            this.lblWLA.Text = "Water Level Alert";
            // 
            // WaterLevel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 450);
            this.Controls.Add(this.lblWLA);
            this.Controls.Add(this.pbWL);
            this.Name = "WaterLevel";
            this.Text = "WaterLevel";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WaterLevel_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbWL;
        private System.Windows.Forms.Label lblWLA;
    }
}