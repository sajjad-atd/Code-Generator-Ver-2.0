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
	public partial class frmTableName : Form
	{
		public static bool isCreated = false;
		public static string tableName = "";
		public frmTableName()
		{
			InitializeComponent();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				DbAccess.executeQuery("CREATE TABLE " + txtTableName.Text.Trim() + "(" + txtFirstColumn.Text.Trim() + " INT PRIMARY KEY)");
				MessageBox.Show("Table has been created Successfully.");
				Cursor = Cursors.Arrow;
				isCreated = true;
				tableName = txtTableName.Text;
				this.Close();
			}
			catch (Exception ex)
			{

				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Esbablishing table1ToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
