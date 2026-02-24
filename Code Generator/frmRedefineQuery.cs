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
	public partial class frmRedefineQuery : Form
	{
		public frmRedefineQuery(Point pLocation)
		{
			InitializeComponent();
			this.Location = pLocation;
		}
		public static string strQuery = "";
		private void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				strQuery = txtQuery.Text.Trim();
				this.DialogResult = DialogResult.OK;
				this.Close();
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
	}
}
