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

	public partial class frmTableViewer : Form
	{
		public static List<string> objList = new List<string>();
		public frmTableViewer()
		{
			InitializeComponent();
		}

		private void frmTableViewer_Load(object sender, EventArgs e)
		{
			this.Text = "DATA TABLE [" + strTableName + "]";
			objList.Add(this.Text);
			ReLoad();
		}

		private void ReLoad()
		{
			if (General.DS.Tables.Contains(strTableName + "_Data"))
				General.DS.Tables.Remove(strTableName + "_Data");
			DbAccess.selectQuery(General.DS, "SELECT * FROM [" + strTableName + "]", strTableName + "_Data");
			DGV.DataBindings.Clear();
			DGV.DataBindings.Add("DataSource", General.DS, strTableName + "_Data");
		}

		private void frmTableViewer_FormClosed(object sender, FormClosedEventArgs e)
		{
			objList.Remove(this.Text);
		}

		private void adddPrimaryKeyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + this.Text.Replace("DATA TABLE", "").Trim() +
						" ADD CONSTRAINT PK_" + this.Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "") +
						"_" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText +
						" PRIMARY KEY([" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "])";
				DbAccess.executeQuery(strQuery);
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void notNullToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + this.Text.Replace("DATA TABLE", "").Trim() +
					" ALTER COLUMN [" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "] " +
					General.GetSQLServerDataType(DGV.Columns[DGV.SelectedCells[0].ColumnIndex].ValueType) + " NOT NULL";
				DbAccess.executeQuery(strQuery);
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void nullableToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + this.Text.Replace("DATA TABLE", "").Trim() +
					" ALTER COLUMN [" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "] " +
					General.GetSQLServerDataType(DGV.Columns[DGV.SelectedCells[0].ColumnIndex].ValueType) + " NULL";
				DbAccess.executeQuery(strQuery);
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void removePrimaryKeyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (MessageBox.Show("Are You Sure to Remove Primary Key From [" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "] Column?", "Warning . . .", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + this.Text.Replace("DATA TABLE", "").Trim() +
						" DROP CONSTRAINT PK_" + this.Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "") +
						"_" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText;
				DbAccess.executeQuery(strQuery);
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void addColumnToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Point p = Cursor.Position;
			p.X -= 100;
			p.Y -= 50;
			frmAddColumn.strTableName = "[" + strTableName + "]";
			if ((new frmAddColumn(p).ShowDialog()) == DialogResult.Cancel) return;
			ReLoad();
		}
		public static string strTableName = "";
		private void removeColumnToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (MessageBox.Show("Are You Sure to Delete the Column [" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "]?", "Warning . . .", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
				Cursor = Cursors.WaitCursor;
				string strQuery = "ALTER TABLE " + this.Text.Replace("DATA TABLE", "").Trim() +
						" DROP COLUMN [" + DGV.Columns[DGV.SelectedCells[0].ColumnIndex].HeaderText + "]";
				DbAccess.executeQuery(strQuery);
				ReLoad();
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Update Table!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void redefinedQueryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Point p = Cursor.Position;
			p.X -= 100;
			p.Y -= 50;
			if ((new frmRedefineQuery(p).ShowDialog()) == DialogResult.Cancel) return;
			if (General.DS.Tables.Contains(strTableName + "_Data"))
				General.DS.Tables.Remove(strTableName + "_Data");
			DbAccess.selectQuery(General.DS, frmRedefineQuery.strQuery, strTableName + "_Data");
			DGV.DataBindings.Clear();
			DGV.DataBindings.Add("DataSource", General.DS, strTableName + "_Data");
		}
	}
}
