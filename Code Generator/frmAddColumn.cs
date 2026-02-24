using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Code_Generator
{
	public partial class frmAddColumn : Form
	{
		public frmAddColumn(Point pLocation)
		{
			InitializeComponent();
			this.Location = pLocation;
			cmbDataType.Items.Add("INT");
			cmbDataType.Items.Add("BIGINT");
			cmbDataType.Items.Add("REAL");
			cmbDataType.Items.Add("BIT");
			cmbDataType.Items.Add("NUMERIC(18,0)");
			cmbDataType.Items.Add("DECIMAL(18,2)");
			cmbDataType.Items.Add("FLOAT");
			cmbDataType.Items.Add("TEXT");
			cmbDataType.Items.Add("NTEXT");
			cmbDataType.Items.Add("VARCHAR");
			cmbDataType.Items.Add("NVARCHAR");
			cmbDataType.Items.Add("CHAR");
			cmbDataType.Items.Add("NCHAR");
			cmbDataType.Items.Add("DATETIME");
			cmbDataType.Items.Add("UNIQUEIDENTIFIER");
			cmbDataType.Items.Add("IMAGE");
			cmbDataType.SelectedIndex = 0;
		}
		public static string strTableName = "";
		private void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + strTableName +
					" ADD [" + txtColumnName.Text.Trim() + "] " + cmbDataType.Text + (
					cmbDataType.Text.Equals("VARCHAR")
					|| cmbDataType.Text.Equals("CHAR")
					|| cmbDataType.Text.Equals("NCHAR")
					? "(" + (txtColumnSize.Text.Trim().Equals("") ? "MAX" : txtColumnSize.Text.Trim()) + ")" : "");
				DbAccess.executeQuery(strQuery);
				Cursor = Cursors.Arrow;
				this.Close();
				this.DialogResult = DialogResult.OK;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}
		void txtColumnName_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape) btnCancel_Click(null, null);
			if (e.KeyCode == Keys.Enter) btnOK_Click(null, null);
		}

		private void frmAddColumn_Load(object sender, EventArgs e)
		{

		}

	}
}
