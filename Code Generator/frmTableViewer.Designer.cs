namespace Code_Generator
{
	partial class frmTableViewer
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTableViewer));
			this.DGV = new System.Windows.Forms.DataGridView();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.adddPrimaryKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.removePrimaryKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.notNullToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.nullableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.addColumnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.removeColumnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.redefinedQueryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			((System.ComponentModel.ISupportInitialize)(this.DGV)).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// DGV
			// 
			this.DGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DGV.ContextMenuStrip = this.contextMenuStrip1;
			this.DGV.Dock = System.Windows.Forms.DockStyle.Fill;
			this.DGV.Location = new System.Drawing.Point(0, 0);
			this.DGV.Name = "DGV";
			this.DGV.Size = new System.Drawing.Size(672, 450);
			this.DGV.TabIndex = 0;
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adddPrimaryKeyToolStripMenuItem,
            this.removePrimaryKeyToolStripMenuItem,
            this.notNullToolStripMenuItem,
            this.nullableToolStripMenuItem,
            this.addColumnToolStripMenuItem,
            this.removeColumnToolStripMenuItem,
            this.toolStripSeparator1,
            this.redefinedQueryToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(184, 186);
			// 
			// adddPrimaryKeyToolStripMenuItem
			// 
			this.adddPrimaryKeyToolStripMenuItem.Name = "adddPrimaryKeyToolStripMenuItem";
			this.adddPrimaryKeyToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.adddPrimaryKeyToolStripMenuItem.Text = "Add Primary Key";
			this.adddPrimaryKeyToolStripMenuItem.Click += new System.EventHandler(this.adddPrimaryKeyToolStripMenuItem_Click);
			// 
			// removePrimaryKeyToolStripMenuItem
			// 
			this.removePrimaryKeyToolStripMenuItem.Name = "removePrimaryKeyToolStripMenuItem";
			this.removePrimaryKeyToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.removePrimaryKeyToolStripMenuItem.Text = "Remove Primary Key";
			this.removePrimaryKeyToolStripMenuItem.Click += new System.EventHandler(this.removePrimaryKeyToolStripMenuItem_Click);
			// 
			// notNullToolStripMenuItem
			// 
			this.notNullToolStripMenuItem.Name = "notNullToolStripMenuItem";
			this.notNullToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.notNullToolStripMenuItem.Text = "Not Null";
			this.notNullToolStripMenuItem.Click += new System.EventHandler(this.notNullToolStripMenuItem_Click);
			// 
			// nullableToolStripMenuItem
			// 
			this.nullableToolStripMenuItem.Name = "nullableToolStripMenuItem";
			this.nullableToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.nullableToolStripMenuItem.Text = "Nullable";
			this.nullableToolStripMenuItem.Click += new System.EventHandler(this.nullableToolStripMenuItem_Click);
			// 
			// addColumnToolStripMenuItem
			// 
			this.addColumnToolStripMenuItem.Name = "addColumnToolStripMenuItem";
			this.addColumnToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.addColumnToolStripMenuItem.Text = "Add Column";
			this.addColumnToolStripMenuItem.Click += new System.EventHandler(this.addColumnToolStripMenuItem_Click);
			// 
			// removeColumnToolStripMenuItem
			// 
			this.removeColumnToolStripMenuItem.Name = "removeColumnToolStripMenuItem";
			this.removeColumnToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.removeColumnToolStripMenuItem.Text = "Remove Column";
			this.removeColumnToolStripMenuItem.Click += new System.EventHandler(this.removeColumnToolStripMenuItem_Click);
			// 
			// redefinedQueryToolStripMenuItem
			// 
			this.redefinedQueryToolStripMenuItem.Name = "redefinedQueryToolStripMenuItem";
			this.redefinedQueryToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.redefinedQueryToolStripMenuItem.Text = "Redefine Query";
			this.redefinedQueryToolStripMenuItem.Click += new System.EventHandler(this.redefinedQueryToolStripMenuItem_Click);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(180, 6);
			// 
			// frmTableViewer
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(672, 450);
			this.Controls.Add(this.DGV);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "frmTableViewer";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Table Viewer";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTableViewer_FormClosed);
			this.Load += new System.EventHandler(this.frmTableViewer_Load);
			((System.ComponentModel.ISupportInitialize)(this.DGV)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		public System.Windows.Forms.DataGridView DGV;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem adddPrimaryKeyToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem removePrimaryKeyToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem notNullToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem nullableToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem addColumnToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem removeColumnToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
		private System.Windows.Forms.ToolStripMenuItem redefinedQueryToolStripMenuItem;

	}
}

