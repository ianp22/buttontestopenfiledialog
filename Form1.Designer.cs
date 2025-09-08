namespace buttontestopenfiledialog
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.textBoxHeartRate = new System.Windows.Forms.TextBox();
            this.showstats = new System.Windows.Forms.Button();
            this.panelAverages = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(27, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(376, 81);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(27, 113);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(589, 150);
            this.dataGridView2.TabIndex = 1;
            // 
            // textBoxHeartRate
            // 
            this.textBoxHeartRate.Location = new System.Drawing.Point(71, 343);
            this.textBoxHeartRate.Name = "textBoxHeartRate";
            this.textBoxHeartRate.Size = new System.Drawing.Size(293, 22);
            this.textBoxHeartRate.TabIndex = 2;
            // 
            // showstats
            // 
            this.showstats.Location = new System.Drawing.Point(506, 23);
            this.showstats.Name = "showstats";
            this.showstats.Size = new System.Drawing.Size(226, 47);
            this.showstats.TabIndex = 3;
            this.showstats.Text = "showstats";
            this.showstats.UseVisualStyleBackColor = true;
            this.showstats.Click += new System.EventHandler(this.showstats_Click);
            // 
            // panelAverages
            // 
            this.panelAverages.AutoScroll = true;
            this.panelAverages.AutoSize = true;
            this.panelAverages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelAverages.Location = new System.Drawing.Point(496, 286);
            this.panelAverages.Name = "panelAverages";
            this.panelAverages.Size = new System.Drawing.Size(217, 112);
            this.panelAverages.TabIndex = 4;
            this.panelAverages.WrapContents = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelAverages);
            this.Controls.Add(this.showstats);
            this.Controls.Add(this.textBoxHeartRate);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox textBoxHeartRate;
        private System.Windows.Forms.Button showstats;
        private System.Windows.Forms.FlowLayoutPanel panelAverages;
    }
}

