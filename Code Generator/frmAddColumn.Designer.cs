namespace Code_Generator
{
	partial class frmAddColumn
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
			this.txtColumnName = new System.Windows.Forms.TextBox();
			this.txtColumnSize = new System.Windows.Forms.MaskedTextBox();
			this.cmbDataType = new System.Windows.Forms.ComboBox();
			this.btnOK = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// txtColumnName
			// 
			this.txtColumnName.Location = new System.Drawing.Point(7, 13);
			this.txtColumnName.Name = "txtColumnName";
			this.txtColumnName.Size = new System.Drawing.Size(122, 20);
			this.txtColumnName.TabIndex = 0;
			this.txtColumnName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtColumnName_KeyUp);
			// 
			// txtColumnSize
			// 
			this.txtColumnSize.Location = new System.Drawing.Point(137, 13);
			this.txtColumnSize.Mask = "0000";
			this.txtColumnSize.Name = "txtColumnSize";
			this.txtColumnSize.Size = new System.Drawing.Size(46, 20);
			this.txtColumnSize.TabIndex = 1;
			this.txtColumnSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// cmbDataType
			// 
			this.cmbDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDataType.FormattingEnabled = true;
			this.cmbDataType.Location = new System.Drawing.Point(192, 12);
			this.cmbDataType.Name = "cmbDataType";
			this.cmbDataType.Size = new System.Drawing.Size(127, 21);
			this.cmbDataType.TabIndex = 2;
			// 
			// btnOK
			// 
			this.btnOK.Location = new System.Drawing.Point(89, 38);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(75, 23);
			this.btnOK.TabIndex = 3;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(170, 38);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 3;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// frmAddColumn
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(325, 69);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.cmbDataType);
			this.Controls.Add(this.txtColumnSize);
			this.Controls.Add(this.txtColumnName);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frmAddColumn";
			this.Opacity = 0.8D;
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Add Column . . .";
			this.Load += new System.EventHandler(this.frmAddColumn_Load);
			this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtColumnName_KeyUp);
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion

		private System.Windows.Forms.TextBox txtColumnName;
		private System.Windows.Forms.MaskedTextBox txtColumnSize;
		private System.Windows.Forms.ComboBox cmbDataType;
		private System.Windows.Forms.Button btnOK;
		private System.Windows.Forms.Button btnCancel;
	}
}