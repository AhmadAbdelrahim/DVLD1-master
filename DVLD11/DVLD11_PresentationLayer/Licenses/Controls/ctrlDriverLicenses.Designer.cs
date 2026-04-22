namespace DVLD11_PresentationLayer.Licenses.Controls
{
    partial class ctrlDriverLicenses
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gbDriverLicenses = new System.Windows.Forms.GroupBox();
            this.tcDriverLicense = new System.Windows.Forms.TabControl();
            this.tpLocalLicenseHistory = new System.Windows.Forms.TabPage();
            this.lblLocalLicenseCount = new System.Windows.Forms.Label();
            this.dgvLocalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.cmsLocalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblLocalLicenseHistory = new System.Windows.Forms.Label();
            this.tpInternationalLicenseHistory = new System.Windows.Forms.TabPage();
            this.dgvInternationalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.lblInternationalLicenseHistory = new System.Windows.Forms.Label();
            this.lblInternationalLicenseCount = new System.Windows.Forms.Label();
            this.cmsInternationalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.InternationalLicenseHistorytoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gbDriverLicenses.SuspendLayout();
            this.tcDriverLicense.SuspendLayout();
            this.tpLocalLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenseHistory)).BeginInit();
            this.cmsLocalLicenseHistory.SuspendLayout();
            this.tpInternationalLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseHistory)).BeginInit();
            this.cmsInternationalLicenseHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbDriverLicenses
            // 
            this.gbDriverLicenses.Controls.Add(this.tcDriverLicense);
            this.gbDriverLicenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDriverLicenses.Location = new System.Drawing.Point(4, 4);
            this.gbDriverLicenses.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbDriverLicenses.Name = "gbDriverLicenses";
            this.gbDriverLicenses.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbDriverLicenses.Size = new System.Drawing.Size(922, 293);
            this.gbDriverLicenses.TabIndex = 0;
            this.gbDriverLicenses.TabStop = false;
            this.gbDriverLicenses.Text = "Driver Licenses";
            // 
            // tcDriverLicense
            // 
            this.tcDriverLicense.Controls.Add(this.tpLocalLicenseHistory);
            this.tcDriverLicense.Controls.Add(this.tpInternationalLicenseHistory);
            this.tcDriverLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcDriverLicense.Location = new System.Drawing.Point(6, 27);
            this.tcDriverLicense.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tcDriverLicense.Name = "tcDriverLicense";
            this.tcDriverLicense.SelectedIndex = 0;
            this.tcDriverLicense.Size = new System.Drawing.Size(910, 266);
            this.tcDriverLicense.TabIndex = 0;
            // 
            // tpLocalLicenseHistory
            // 
            this.tpLocalLicenseHistory.Controls.Add(this.lblLocalLicenseCount);
            this.tpLocalLicenseHistory.Controls.Add(this.dgvLocalLicenseHistory);
            this.tpLocalLicenseHistory.Controls.Add(this.lblLocalLicenseHistory);
            this.tpLocalLicenseHistory.Location = new System.Drawing.Point(4, 29);
            this.tpLocalLicenseHistory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tpLocalLicenseHistory.Name = "tpLocalLicenseHistory";
            this.tpLocalLicenseHistory.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tpLocalLicenseHistory.Size = new System.Drawing.Size(902, 233);
            this.tpLocalLicenseHistory.TabIndex = 0;
            this.tpLocalLicenseHistory.Text = "Local";
            this.tpLocalLicenseHistory.UseVisualStyleBackColor = true;
            // 
            // lblLocalLicenseCount
            // 
            this.lblLocalLicenseCount.AutoSize = true;
            this.lblLocalLicenseCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalLicenseCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblLocalLicenseCount.Location = new System.Drawing.Point(7, 204);
            this.lblLocalLicenseCount.Name = "lblLocalLicenseCount";
            this.lblLocalLicenseCount.Size = new System.Drawing.Size(50, 17);
            this.lblLocalLicenseCount.TabIndex = 8;
            this.lblLocalLicenseCount.Text = "Count";
            // 
            // dgvLocalLicenseHistory
            // 
            this.dgvLocalLicenseHistory.AllowUserToAddRows = false;
            this.dgvLocalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvLocalLicenseHistory.AllowUserToResizeRows = false;
            this.dgvLocalLicenseHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLocalLicenseHistory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvLocalLicenseHistory.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvLocalLicenseHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvLocalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLocalLicenseHistory.ContextMenuStrip = this.cmsLocalLicenseHistory;
            this.dgvLocalLicenseHistory.EnableHeadersVisualStyles = false;
            this.dgvLocalLicenseHistory.GridColor = System.Drawing.Color.Maroon;
            this.dgvLocalLicenseHistory.Location = new System.Drawing.Point(6, 26);
            this.dgvLocalLicenseHistory.Name = "dgvLocalLicenseHistory";
            this.dgvLocalLicenseHistory.ReadOnly = true;
            this.dgvLocalLicenseHistory.RowHeadersVisible = false;
            this.dgvLocalLicenseHistory.RowHeadersWidth = 51;
            this.dgvLocalLicenseHistory.Size = new System.Drawing.Size(890, 175);
            this.dgvLocalLicenseHistory.TabIndex = 7;
            // 
            // cmsLocalLicenseHistory
            // 
            this.cmsLocalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseInfoToolStripMenuItem});
            this.cmsLocalLicenseHistory.Name = "cmsLocalLicenseHistory";
            this.cmsLocalLicenseHistory.Size = new System.Drawing.Size(202, 58);
            // 
            // showLicenseInfoToolStripMenuItem
            // 
            this.showLicenseInfoToolStripMenuItem.Image = global::DVLD11_PresentationLayer.Properties.Resources.ShowLicensesInfo_48;
            this.showLicenseInfoToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
            this.showLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(201, 54);
            this.showLicenseInfoToolStripMenuItem.Text = "Show License Info";
            this.showLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
            // 
            // lblLocalLicenseHistory
            // 
            this.lblLocalLicenseHistory.AutoSize = true;
            this.lblLocalLicenseHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalLicenseHistory.Location = new System.Drawing.Point(3, 3);
            this.lblLocalLicenseHistory.Name = "lblLocalLicenseHistory";
            this.lblLocalLicenseHistory.Size = new System.Drawing.Size(164, 17);
            this.lblLocalLicenseHistory.TabIndex = 6;
            this.lblLocalLicenseHistory.Text = "Local License History";
            // 
            // tpInternationalLicenseHistory
            // 
            this.tpInternationalLicenseHistory.Controls.Add(this.dgvInternationalLicenseHistory);
            this.tpInternationalLicenseHistory.Controls.Add(this.lblInternationalLicenseHistory);
            this.tpInternationalLicenseHistory.Controls.Add(this.lblInternationalLicenseCount);
            this.tpInternationalLicenseHistory.Location = new System.Drawing.Point(4, 29);
            this.tpInternationalLicenseHistory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tpInternationalLicenseHistory.Name = "tpInternationalLicenseHistory";
            this.tpInternationalLicenseHistory.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tpInternationalLicenseHistory.Size = new System.Drawing.Size(902, 233);
            this.tpInternationalLicenseHistory.TabIndex = 1;
            this.tpInternationalLicenseHistory.Text = "International";
            this.tpInternationalLicenseHistory.UseVisualStyleBackColor = true;
            // 
            // dgvInternationalLicenseHistory
            // 
            this.dgvInternationalLicenseHistory.AllowUserToAddRows = false;
            this.dgvInternationalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenseHistory.AllowUserToResizeRows = false;
            this.dgvInternationalLicenseHistory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvInternationalLicenseHistory.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvInternationalLicenseHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvInternationalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvInternationalLicenseHistory.ContextMenuStrip = this.cmsInternationalLicenseHistory;
            this.dgvInternationalLicenseHistory.EnableHeadersVisualStyles = false;
            this.dgvInternationalLicenseHistory.GridColor = System.Drawing.Color.Maroon;
            this.dgvInternationalLicenseHistory.Location = new System.Drawing.Point(6, 26);
            this.dgvInternationalLicenseHistory.Name = "dgvInternationalLicenseHistory";
            this.dgvInternationalLicenseHistory.ReadOnly = true;
            this.dgvInternationalLicenseHistory.RowHeadersVisible = false;
            this.dgvInternationalLicenseHistory.Size = new System.Drawing.Size(890, 175);
            this.dgvInternationalLicenseHistory.TabIndex = 8;
            // 
            // lblInternationalLicenseHistory
            // 
            this.lblInternationalLicenseHistory.AutoSize = true;
            this.lblInternationalLicenseHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInternationalLicenseHistory.Location = new System.Drawing.Point(3, 3);
            this.lblInternationalLicenseHistory.Name = "lblInternationalLicenseHistory";
            this.lblInternationalLicenseHistory.Size = new System.Drawing.Size(216, 17);
            this.lblInternationalLicenseHistory.TabIndex = 7;
            this.lblInternationalLicenseHistory.Text = "International License History";
            // 
            // lblInternationalLicenseCount
            // 
            this.lblInternationalLicenseCount.AutoSize = true;
            this.lblInternationalLicenseCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInternationalLicenseCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblInternationalLicenseCount.Location = new System.Drawing.Point(7, 204);
            this.lblInternationalLicenseCount.Name = "lblInternationalLicenseCount";
            this.lblInternationalLicenseCount.Size = new System.Drawing.Size(50, 17);
            this.lblInternationalLicenseCount.TabIndex = 3;
            this.lblInternationalLicenseCount.Text = "Count";
            // 
            // cmsInternationalLicenseHistory
            // 
            this.cmsInternationalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.InternationalLicenseHistorytoolStripMenuItem});
            this.cmsInternationalLicenseHistory.Name = "cmsInternationalLicenseHistory";
            this.cmsInternationalLicenseHistory.Size = new System.Drawing.Size(202, 58);
            // 
            // InternationalLicenseHistorytoolStripMenuItem
            // 
            this.InternationalLicenseHistorytoolStripMenuItem.Image = global::DVLD11_PresentationLayer.Properties.Resources.ShowLicensesInfo_48;
            this.InternationalLicenseHistorytoolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.InternationalLicenseHistorytoolStripMenuItem.Name = "InternationalLicenseHistorytoolStripMenuItem";
            this.InternationalLicenseHistorytoolStripMenuItem.Size = new System.Drawing.Size(201, 54);
            this.InternationalLicenseHistorytoolStripMenuItem.Text = "Show License Info";
            this.InternationalLicenseHistorytoolStripMenuItem.Click += new System.EventHandler(this.InternationalLicenseHistorytoolStripMenuItem_Click);
            // 
            // ctrlDriverLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbDriverLicenses);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ctrlDriverLicenses";
            this.Size = new System.Drawing.Size(929, 301);
            this.gbDriverLicenses.ResumeLayout(false);
            this.tcDriverLicense.ResumeLayout(false);
            this.tpLocalLicenseHistory.ResumeLayout(false);
            this.tpLocalLicenseHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicenseHistory)).EndInit();
            this.cmsLocalLicenseHistory.ResumeLayout(false);
            this.tpInternationalLicenseHistory.ResumeLayout(false);
            this.tpInternationalLicenseHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseHistory)).EndInit();
            this.cmsInternationalLicenseHistory.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDriverLicenses;
        private System.Windows.Forms.TabControl tcDriverLicense;
        private System.Windows.Forms.TabPage tpLocalLicenseHistory;
        private System.Windows.Forms.Label lblLocalLicenseHistory;
        private System.Windows.Forms.TabPage tpInternationalLicenseHistory;
        private System.Windows.Forms.Label lblInternationalLicenseCount;
        private System.Windows.Forms.Label lblInternationalLicenseHistory;
        private System.Windows.Forms.DataGridView dgvLocalLicenseHistory;
        private System.Windows.Forms.ContextMenuStrip cmsLocalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsInternationalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem InternationalLicenseHistorytoolStripMenuItem;
        private System.Windows.Forms.Label lblLocalLicenseCount;
        private System.Windows.Forms.DataGridView dgvInternationalLicenseHistory;
    }
}
