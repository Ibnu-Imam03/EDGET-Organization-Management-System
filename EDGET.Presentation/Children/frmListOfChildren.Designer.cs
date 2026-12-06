namespace EDGET.Presentation.Children
{
    partial class frmListOfChildren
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
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showChildrenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewChildToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateChildToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteChildToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvChildren = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.lblTitle);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(887, 98);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(105)))), ((int)(((byte)(170)))));
            this.kryptonPanel1.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(27, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(146, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Children";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showChildrenToolStripMenuItem,
            this.addNewChildToolStripMenuItem,
            this.updateChildToolStripMenuItem,
            this.deleteChildToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 114);
            // 
            // showChildrenToolStripMenuItem
            // 
            this.showChildrenToolStripMenuItem.Name = "showChildrenToolStripMenuItem";
            this.showChildrenToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.showChildrenToolStripMenuItem.Text = "Show Child";
            this.showChildrenToolStripMenuItem.Click += new System.EventHandler(this.showChildrenToolStripMenuItem_Click);
            // 
            // addNewChildToolStripMenuItem
            // 
            this.addNewChildToolStripMenuItem.Name = "addNewChildToolStripMenuItem";
            this.addNewChildToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addNewChildToolStripMenuItem.Text = "Add New Child";
            this.addNewChildToolStripMenuItem.Click += new System.EventHandler(this.addNewChildToolStripMenuItem_Click);
            // 
            // updateChildToolStripMenuItem
            // 
            this.updateChildToolStripMenuItem.Name = "updateChildToolStripMenuItem";
            this.updateChildToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.updateChildToolStripMenuItem.Text = "Update Child";
            this.updateChildToolStripMenuItem.Click += new System.EventHandler(this.updateChildToolStripMenuItem_Click);
            // 
            // deleteChildToolStripMenuItem
            // 
            this.deleteChildToolStripMenuItem.Name = "deleteChildToolStripMenuItem";
            this.deleteChildToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deleteChildToolStripMenuItem.Text = "Delete Child";
            this.deleteChildToolStripMenuItem.Click += new System.EventHandler(this.deleteChildToolStripMenuItem_Click);
            // 
            // dgvChildren
            // 
            this.dgvChildren.AllowUserToAddRows = false;
            this.dgvChildren.AllowUserToDeleteRows = false;
            this.dgvChildren.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChildren.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChildren.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvChildren.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChildren.Location = new System.Drawing.Point(0, 98);
            this.dgvChildren.Name = "dgvChildren";
            this.dgvChildren.ReadOnly = true;
            this.dgvChildren.Size = new System.Drawing.Size(887, 380);
            this.dgvChildren.TabIndex = 5;
            this.dgvChildren.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChildren_CellContentClick_1);
            // 
            // frmListOfChildren
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(887, 478);
            this.Controls.Add(this.dgvChildren);
            this.Controls.Add(this.kryptonPanel1);
            this.Name = "frmListOfChildren";
            this.Text = "frmListOfChildren";
            this.Load += new System.EventHandler(this.frmListOfChildren_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showChildrenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewChildToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateChildToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteChildToolStripMenuItem;
        private Krypton.Toolkit.KryptonDataGridView dgvChildren;
    }
}