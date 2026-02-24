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

	public partial class frmQueryAnalyzer : Form
	{
		public frmQueryAnalyzer()
		{
			InitializeComponent();
		}

		private void frmQueryAnalyzer_Load(object sender, EventArgs e)
		{

		}

		private void btnExecute_Click(object sender, EventArgs e)
		{
			try
			{
				if (General.DS.Tables.Contains("GeneralResult")) General.DS.Tables.Remove("GeneralResult");
				DbAccess.selectQuery(General.DS, txtQuery.Text.Replace(Environment.NewLine, " ").Trim(), "GeneralResult");
				DGV.DataSource = null;
				DGV.DataSource = General.DS.Tables["GeneralResult"];
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During btnExecute_Click!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtQuery_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F5)
				btnExecute_Click(null, null);
		}


	}
}
