using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Collections;
using System.Xml;
using System.IO;

namespace Code_Generator
{
	public partial class mainMdi : Form
	{

		public mainMdi()
		{
			InitializeComponent();
		}

		#region Events

		private void OpenFile(object sender, EventArgs e)
		{
			//OpenFileDialog objOpenFileDialog = new OpenFileDialog();
			//objOpenFileDialog.Filter = "SQL Server 2005 Database File (*.mdf)|*.mdf";
			//if (objOpenFileDialog.ShowDialog() != DialogResult.OK) return;
			////strConnectionString = "Data Source=.\\SQLEXPRESS;AttachDbFilename=\"" +
			////    objOpenFileDialog.FileName +
			////    "\";Integrated Security=True;Connect Timeout=30;User Instance=True";
			//if (objOpenFileDialog.FileName.Contains(".mdf")) strConnectionString = @"Server=.\SQLExpress;AttachDbFilename=" + objOpenFileDialog.FileName + ";Trusted_Connection=Yes;";
			//Connect();
		}

		private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				string FileName = saveFileDialog.FileName;
			}
		}

		private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void CutToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
		{
			toolStrip.Visible = toolBarToolStripMenuItem.Checked;
		}

		private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
		{
			statusStrip.Visible = statusBarToolStripMenuItem.Checked;
		}

		private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			LayoutMdi(MdiLayout.Cascade);
		}

		private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
		{
			LayoutMdi(MdiLayout.TileVertical);
		}

		private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
		{
			LayoutMdi(MdiLayout.TileHorizontal);
		}

		private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			LayoutMdi(MdiLayout.ArrangeIcons);
		}

		private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
		{
			foreach (Form childForm in MdiChildren)
			{
				childForm.Close();
			}
		}

		private void btnSnippets_Click(object sender, EventArgs e)
		{
			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
					if (objFolderBrowserDialog.ShowDialog() != DialogResult.OK) return;
					string strPath = objFolderBrowserDialog.SelectedPath + "\\" + DbAccess.DbConn.Database + " Snippets";
					string strObjName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
					string strObjIDColumn = ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[0].HeaderText;
					string strObjNameColumn = ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[1].HeaderText;
					Generate.Snippets(strPath, strObjName, strObjIDColumn, strObjNameColumn);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During btnSnippets_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnForm_Click(object sender, EventArgs e)
		{
			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
					if (objFolderBrowserDialog.ShowDialog() != DialogResult.OK) return;
					string strPath = objFolderBrowserDialog.SelectedPath + "\\Forms";
					string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
					string strObjIDColumn = ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[0].HeaderText;
					string strObjNameColumn = ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[1].HeaderText;
					ArrayList alFields = new ArrayList();
					for (int i = 0; i < General.DS.Tables[strTableName + "1"].Rows.Count; i++)
						alFields.Add(new Item(General.DS.Tables[strTableName + "1"].Rows[i][1].ToString().ToUpper(), General.DS.Tables[strTableName + "1"].Rows[i][0].ToString()));
					Generate.Form(alFields, strTableName, DbAccess.DbConn.DataSource, strPath);
					Generate.FormDesigner(alFields, strTableName, DbAccess.DbConn.DataSource, strPath);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During btnForm_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		#endregion

		#region Variables

		bool isLoaded = false;

		string strQuery, strConnectionString;

		ToolStripMenuItem table1ToolStripMenuItem;

		#endregion

		#region User Define

		private void mainMdi_Load(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				General.DS = new DataSet();
				ArrayList arrListPriInsStatus = new ArrayList();
				XmlReader xmlrdr;
				XmlReaderSettings readerSetting = new XmlReaderSettings();
				if (!File.Exists(Application.StartupPath.ToString() + "\\Configuration.xml")) General.mdiObject.Close();
				xmlrdr = XmlReader.Create(Application.StartupPath.ToString() + "\\Configuration.xml", readerSetting);
				while (xmlrdr.Read())
				{
					xmlrdr.MoveToElement();
					if (xmlrdr.NodeType == XmlNodeType.Element && xmlrdr.Name == "connection")
					{
						if (xmlrdr.HasAttributes)
						{
							xmlrdr.MoveToFirstAttribute();
							while (xmlrdr.MoveToNextAttribute())
							{
								arrListPriInsStatus.Add(new Item(xmlrdr.GetAttribute(0), xmlrdr.GetAttribute(1)));
							}
						}
					}
				}
				cmbConnections.ComboBox.DataSource = arrListPriInsStatus;
				cmbConnections.ComboBox.DisplayMember = "sValue";
				cmbConnections.ComboBox.ValueMember = "Display";
				cmbConnections.ComboBox.SelectedIndex = 0;
				isLoaded = true;
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During mainMdi_Load() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void Connect()
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				DbAccess.setConnString(strConnectionString);
				DbAccess.DbConn = null;
				DbAccess.DbConn = new SqlConnection();
				DbAccess.createConn();
				statusLb.Text = "     Server:  " + DbAccess.DbConn.DataSource + "     |     " +
					"Work Station:  " + DbAccess.DbConn.WorkstationId + "     |     " +
					"Database:  " + DbAccess.DbConn.Database + "     |     " +
					"Database Version:  " + DbAccess.DbConn.ServerVersion + "     |     " +
					"User:  " + General.strUserName;
				DbAccess.closeConnection();
				CloseAllToolStripMenuItem_Click(null, null);
				while (databaseTableListToolStripMenuItem.DropDownItems.Count != 0) databaseTableListToolStripMenuItem.DropDownItems.RemoveAt(0);
				if (General.DS.Tables.Contains("Database_Table_List")) General.DS.Tables.Remove("Database_Table_List");
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Connect() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		void table1ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (frmTableViewer.objList.Contains("DATA TABLE [" + sender.ToString() + "]")) return;
				Cursor = Cursors.WaitCursor;
				frmTableViewer objfrmTableViewer = new frmTableViewer();
				objfrmTableViewer.MdiParent = General.mdiObject;
				frmTableViewer.strTableName = sender.ToString();
				objfrmTableViewer.Show();
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Esbablishing table1ToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnConnect_ButtonClick(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				strConnectionString = cmbConnections.ComboBox.SelectedValue.ToString();
				strQuery = "SELECT name AS TableName FROM dbo.sysobjects WHERE (xtype = 'u') AND (NOT (name IN (N'dtproperties')))";
				Connect();
				DbAccess.selectQuery(General.DS, strQuery, "Database_Table_List");
				databaseTableListToolStripMenuItem.DropDownItems.Clear();
				for (int i = 0; i < General.DS.Tables["Database_Table_List"].Rows.Count; i++)
				{
					#region Add Table into Menu
					table1ToolStripMenuItem = new ToolStripMenuItem();
					table1ToolStripMenuItem.Name = General.DS.Tables["Database_Table_List"].Rows[i][0].ToString();
					table1ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
					table1ToolStripMenuItem.Text = General.DS.Tables["Database_Table_List"].Rows[i][0].ToString();
					table1ToolStripMenuItem.Click += new EventHandler(table1ToolStripMenuItem_Click);
					databaseTableListToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
					table1ToolStripMenuItem});
					#endregion

					//strQuery = "SELECT dbo.syscolumns.name, dbo.syscolumns.type, dbo.syscolumns.prec FROM dbo.syscolumns INNER JOIN dbo.sysobjects ON dbo.syscolumns.id = dbo.sysobjects.id WHERE (dbo.sysobjects.xtype = 'u') AND (dbo.sysobjects.name = N'" + General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "') ORDER BY dbo.sysobjects.id, dbo.syscolumns.colid";
					strQuery = "SP_HELP [" + General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "]";
					DbAccess.selectQuery(General.DS, strQuery, General.DS.Tables["Database_Table_List"].Rows[i][0].ToString());
					if (General.DS.Tables.Contains(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString()))
						General.DS.Tables.Remove(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString());
					if (General.DS.Tables.Contains(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "2"))
						General.DS.Tables.Remove(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "2");
					if (General.DS.Tables.Contains(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "3"))
						General.DS.Tables.Remove(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "3");
					if (General.DS.Tables.Contains(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "4"))
						General.DS.Tables.Remove(General.DS.Tables["Database_Table_List"].Rows[i][0].ToString() + "4");
				}
				toolStripButton1.Text = "Connected";
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Esbablishing btnConnect_ButtonClick() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void saveToolStripButton_Click(object sender, EventArgs e)
		{

			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					DbAccess.beginTrans();
					DbAccess.executeDataSet(General.DS, ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "") + "_Data", "SELECT * FROM " + ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", ""));
					DbAccess.commitTrans();
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				DbAccess.rollbackTrans();
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During saveToolStripButton_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion

		private void toolStripButton19_Click(object sender, EventArgs e)
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				frmQueryAnalyzer objfrmQueryAnalyzer = new frmQueryAnalyzer();
				objfrmQueryAnalyzer.MdiParent = General.mdiObject;
				frmTableViewer.strTableName = sender.ToString();
				objfrmQueryAnalyzer.Show();
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During Esbablishing table1ToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (MessageBox.Show("Are Realy want to Delete Selected Table", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No) return;
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					DbAccess.beginTrans();
					DbAccess.executeQuery("DROP TABLE " + ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", ""));
					DbAccess.commitTrans();
					btnConnect_ButtonClick(null, null);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				DbAccess.rollbackTrans();
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During saveToolStripButton_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void tableToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmTableName.isCreated = false;
			frmTableName.tableName = "";
			new frmTableName().ShowDialog();
			Cursor = Cursors.WaitCursor;
			if (frmTableName.isCreated)
			{
				btnConnect_ButtonClick(null, null);
				table1ToolStripMenuItem_Click(frmTableName.tableName, null);
			}
			Cursor = Cursors.Arrow;
		}

		private void databaseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				SaveFileDialog objSaveFileDialog = new SaveFileDialog();
				if (objSaveFileDialog.ShowDialog() == DialogResult.Cancel) return;
				File.Copy(Application.StartupPath + "\\Empty.mdf", objSaveFileDialog.FileName + ".mdf");
			}
			catch (Exception ex)
			{
				DbAccess.rollbackTrans();
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During newDatabaseToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/********* Date: 5th Feb 2014 *********/
		private void module_Desktop_Click(object sender, EventArgs e)
		{
			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
					if (objFolderBrowserDialog.ShowDialog() != DialogResult.OK) return;
					string strPath = objFolderBrowserDialog.SelectedPath + "\\" + DbAccess.DbConn.Database;
					string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
					ArrayList alFields = new ArrayList();
					for (int i = 0; i < General.DS.Tables[strTableName + "1"].Rows.Count; i++)
					{
						if (General.DS.Tables[strTableName + "1"].Rows[i][0].ToString().ToUpper().Equals("DELETED")
							|| General.DS.Tables[strTableName + "1"].Rows[i][0].ToString().ToUpper().Equals("CREATED_BY")
							|| General.DS.Tables[strTableName + "1"].Rows[i][0].ToString().ToUpper().Equals("CREATED_DATE")
							|| General.DS.Tables[strTableName + "1"].Rows[i][0].ToString().ToUpper().Equals("MODIFY_BY")
							|| General.DS.Tables[strTableName + "1"].Rows[i][0].ToString().ToUpper().Equals("MODIFIED_DATE")) continue;
						alFields.Add(new Item(General.DS.Tables[strTableName + "1"].Rows[i][1].ToString().ToUpper(), General.DS.Tables[strTableName + "1"].Rows[i][0].ToString()));
					}
					Generate.Module_Desktop(alFields, strTableName, DbAccess.DbConn.Database, strPath);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During btnForm_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#region Android
		private void mainScreenCodeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (((frmTableViewer)General.mdiObject.ActiveMdiChild) == null) return;
			string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
			Clipboard.SetText("/* " + strTableName + " Dated: " + DateTime.Now.ToShortDateString() + Environment.NewLine + " [Auto Generated - Sajjad Sardar Bahadar] */" + Environment.NewLine +
				"if(!MainActivity.dbTools.getModuleViewRights(\"" + strTableName + "\")){" + Environment.NewLine +
				"((ImageButton) findViewById(R.id.btn" + strTableName + ")).setEnabled(false);" + Environment.NewLine +
				"((ImageButton) findViewById(R.id.btn" + strTableName + ")).setImageAlpha(70);" + Environment.NewLine +
				"((TextView) findViewById(R.id.lbl" + strTableName + ")).setTextColor(Color.GRAY);" + Environment.NewLine + "}" + Environment.NewLine +
				"((ImageButton) findViewById(R.id.btn" + strTableName + ")).setOnClickListener(new View.OnClickListener() {" + Environment.NewLine +
				"@Override" + Environment.NewLine + "public void onClick(View view) {" + Environment.NewLine +
				"startActivity(new Intent(MainLayoutClass_________.this, " + strTableName + ".class));" + Environment.NewLine + "}" + Environment.NewLine + "});");
		}
		private void mainScreenXMLToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (((frmTableViewer)General.mdiObject.ActiveMdiChild) == null) return;
			string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
			Clipboard.SetText("<ImageButton" + Environment.NewLine +
				"android:layout_width=\"wrap_content\"" + Environment.NewLine +
				"android:layout_height=\"wrap_content\"" + Environment.NewLine +
				"android:id=\"@+id/btn" + strTableName + "\"" + Environment.NewLine +
				"android:src=\"@drawable/" + strTableName + "\"" + Environment.NewLine +
				"android:layout_above=\"@+id/lbl______________\"" + Environment.NewLine +
				"android:layout_toRightOf=\"@+id/btn______________\"/>" + Environment.NewLine + Environment.NewLine +
			"<TextView" + Environment.NewLine +
				"android:layout_marginLeft=\"12dp\"" + Environment.NewLine +
				"android:layout_width=\"wrap_content\"" + Environment.NewLine +
				"android:layout_height=\"wrap_content\"" + Environment.NewLine +
				"android:textAppearance=\"?android:attr/textAppearanceSmall\"" + Environment.NewLine +
				"android:text=\"" + strTableName + "\"" + Environment.NewLine +
				"android:id=\"@+id/lbl" + strTableName + "\"" + Environment.NewLine +
				"android:textColor=\"#FFFFFF\"" + Environment.NewLine +
				"android:layout_below=\"@+id/btn" + strTableName + "\"" + Environment.NewLine +
				"android:layout_toEndOf=\"@+id/lbl______________\"/>");
		}
		private void javaClassToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
					if (objFolderBrowserDialog.ShowDialog() != DialogResult.OK) return;
					string strPath = objFolderBrowserDialog.SelectedPath + "\\" + DbAccess.DbConn.Database + " Android";
					Generate.JavaClass(strPath);
					Generate.ListViewItemClass(strPath);
					Generate.ListViewAdapterClass(strPath);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

		}
		private void xMLFilesToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (((frmTableViewer)General.mdiObject.ActiveMdiChild) != null)
				{
					Cursor = Cursors.WaitCursor;
					FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
					if (objFolderBrowserDialog.ShowDialog() != DialogResult.OK) return;
					string strPath = objFolderBrowserDialog.SelectedPath + "\\" + DbAccess.DbConn.Database + " Android";
					Generate.MenuXML(strPath);
					Generate.LayoutXML(strPath);
					Generate.ListViewItemXML(strPath);
					Cursor = Cursors.Arrow;
				}
			}
			catch (Exception ex)
			{
				Cursor = Cursors.Arrow;
				MessageBox.Show("Error Occur During xMLFilesToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void dBToolClassToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (((frmTableViewer)General.mdiObject.ActiveMdiChild) == null) return;
			string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
			string strCode = "/* " + strTableName + " Dated: " + DateTime.Now.ToShortDateString() + Environment.NewLine + " [Auto Generated - Sajjad Sardar Bahadar] */" + Environment.NewLine +
				"public ArrayList<HashMap<String, String>> getAll" + strTableName + "() {" + Environment.NewLine +
				"ArrayList<HashMap<String, String>> arrayList;" + Environment.NewLine +
				"arrayList = new ArrayList<HashMap<String, String>>();" + Environment.NewLine +
				"String strQuery = \"SELECT  * FROM " + strTableName + "\";" + Environment.NewLine +
				"SQLiteDatabase sqLiteDatabase = this.getWritableDatabase();" + Environment.NewLine +
				"Cursor cursor = sqLiteDatabase.rawQuery(strQuery, null);" + Environment.NewLine +
				"if (cursor.moveToFirst()) {" + Environment.NewLine +
				"do {" + Environment.NewLine +
				"HashMap<String, String> hashMap = new HashMap<String, String>();" + Environment.NewLine;
			for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
				strCode += "hashMap.put(\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + "\", cursor.getString(" + (i + 1).ToString() + "));" + Environment.NewLine;
			strCode += "arrayList.add(hashMap);" + Environment.NewLine +
			"} while (cursor.moveToNext());" + Environment.NewLine +
			"}" + Environment.NewLine +
			"return arrayList;" + Environment.NewLine + "}" + Environment.NewLine;

			strCode += "public void insert" + strTableName + "(HashMap<String, String> hashMapQueryValue) {" + Environment.NewLine +
				"SQLiteDatabase sqLiteDatabase = this.getWritableDatabase();" + Environment.NewLine +
				"ContentValues contentValues = new ContentValues();" + Environment.NewLine;
			for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
				strCode += "contentValues.put(\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + "\", hashMapQueryValue.get(\"" +
					((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + "\"));" + Environment.NewLine;
			strCode += "sqLiteDatabase.insert(\"" + strTableName + "\", null, contentValues);" + Environment.NewLine +
				"sqLiteDatabase.close();" + Environment.NewLine + "}";
			Clipboard.SetText(strCode);
		}
		#endregion

		private void dBToolsClassCreateTableQueryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
			string strCode = "/* " + strTableName + " Dated: " + DateTime.Now.ToShortDateString() + Environment.NewLine + " [Auto Generated - Sajjad Sardar Bahadar] */" + Environment.NewLine +
			"strQuery = \"CREATE TABLE " + strTableName + "(" + strTableName + "ID INTEGER PRIMARY KEY AUTOINCREMENT,\" + " + Environment.NewLine;
			for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
				strCode += "\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + " TEXT, \" +" + Environment.NewLine;
			strCode = strCode.Substring(0, strCode.Length - 7) + ")\";" + Environment.NewLine + "sqLiteDatabase.execSQL(strQuery);" + Environment.NewLine +
				"/* " + strTableName + " Dated: " + DateTime.Now.ToShortDateString() + Environment.NewLine + " [Auto Generated - Sajjad Sardar Bahadar] */" + Environment.NewLine +
				"sqLiteDatabase.execSQL(\"DROP TABLE IF EXISTS " + strTableName + "\");";
			Clipboard.SetText(strCode);
		}

		private void androidManifestXMLToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
			Clipboard.SetText("<activity" + Environment.NewLine +
				"android:name=\"com.satech.satechportal." + strTableName + "\"" + Environment.NewLine +
				"android:icon=\"@drawable/" + strTableName + "\"" + Environment.NewLine +
				"android:label=\"" + strTableName + "\" >" + Environment.NewLine +
				"</activity>");
		}
	}
}