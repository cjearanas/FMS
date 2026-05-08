namespace FMS
{
    partial class Dashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnWL = new System.Windows.Forms.Button();
            this.btnGC = new System.Windows.Forms.Button();
            this.btnM = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(247, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(235, 52);
            this.label1.TabIndex = 3;
            this.label1.Text = "Dashboard";
            // 
            // btnWL
            // 
            this.btnWL.Image = global::FMS.Properties.Resources.wave_icon_trendy_flat_style_isolated_white_background_water_symbol_your_web_site_design_logo_app_ui_vector_ill_128839337_removebg_preview_1_;
            this.btnWL.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnWL.Location = new System.Drawing.Point(256, 277);
            this.btnWL.Name = "btnWL";
            this.btnWL.Size = new System.Drawing.Size(247, 185);
            this.btnWL.TabIndex = 2;
            this.btnWL.Text = "Water Level";
            this.btnWL.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnWL.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnWL.UseVisualStyleBackColor = true;
            this.btnWL.Click += new System.EventHandler(this.btnWL_Click);
            // 
            // btnGC
            // 
            this.btnGC.Image = global::FMS.Properties.Resources.gate_icon_free_vector;
            this.btnGC.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGC.Location = new System.Drawing.Point(440, 73);
            this.btnGC.Name = "btnGC";
            this.btnGC.Size = new System.Drawing.Size(247, 185);
            this.btnGC.TabIndex = 1;
            this.btnGC.Text = "Gate Control";
            this.btnGC.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGC.UseVisualStyleBackColor = true;
            this.btnGC.Click += new System.EventHandler(this.btnGC_Click);
            // 
            // btnM
            // 
            this.btnM.Image = global::FMS.Properties.Resources.image_removebg_preview__8_;
            this.btnM.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnM.Location = new System.Drawing.Point(59, 73);
            this.btnM.Name = "btnM";
            this.btnM.Size = new System.Drawing.Size(247, 185);
            this.btnM.TabIndex = 0;
            this.btnM.Text = "Message";
            this.btnM.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnM.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnM.UseVisualStyleBackColor = true;
            this.btnM.Click += new System.EventHandler(this.btnM_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 474);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnWL);
            this.Controls.Add(this.btnGC);
            this.Controls.Add(this.btnM);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Dashboard_FormClosing);
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnM;
        private System.Windows.Forms.Button btnGC;
        private System.Windows.Forms.Button btnWL;
        private System.Windows.Forms.Label label1;
    }
}