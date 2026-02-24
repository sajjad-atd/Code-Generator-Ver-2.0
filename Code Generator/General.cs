using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Code_Generator
{
	public class Generate
	{
		public Generate()
		{
		}

		#region Web Desktop
		public static void Module_Desktop(ArrayList alFiedls, string strTableName, string strProjectName, string strPath)
		{
			if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
			Item objItem = (Item)alFiedls[0];

			#region CS File

			StreamWriter objStreamWriter = File.CreateText(strPath + "\\frm" + strTableName + ".ascx.cs");
			string strStream = "using System;" + Environment.NewLine + "using System.Collections.Generic;" + Environment.NewLine + "using System.Linq;" + Environment.NewLine + "using System.Web;" +
			Environment.NewLine + "using System.Web.UI;" + Environment.NewLine + "using System.Web.UI.WebControls;" + Environment.NewLine + "using Ext.Net;" + Environment.NewLine + "using DataAccessLayer;" +
			Environment.NewLine + "using System.Data;" + Environment.NewLine + "using BusinessLayer;" + Environment.NewLine + "namespace " + strProjectName + Environment.NewLine + "{" +
			Environment.NewLine + "[DirectMethodProxyID(IDMode = DirectMethodProxyIDMode.Alias, Alias = \"UC\")]" + Environment.NewLine + "public partial class frm" + strTableName +
			" : System.Web.UI.UserControl" + Environment.NewLine + "{" + Environment.NewLine + "#region Events" + Environment.NewLine + Environment.NewLine +
			"protected void Page_Load(object sender, EventArgs e)" + Environment.NewLine + "{" + Environment.NewLine + "try" + Environment.NewLine + "{" + Environment.NewLine + "if (IsPostBack) return;" +
			Environment.NewLine + "DesktopModuleProxy1.Module.Launcher.Hidden = DesktopModuleProxy1.Module.Shortcut.Hidden = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" +
			"\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" + " : View'\").Length == 0);" + Environment.NewLine + "if (DesktopModuleProxy1.Module.Launcher.Hidden) return;" + Environment.NewLine
			+ "DesktopModuleProxy1.Module.Shortcut.Hidden = (BusGeneral.ds.Tables[\"DesktopItems_\" + Request.QueryString[\"SessionID\"]].Select(\"ModuleName = '\" + DesktopModuleProxy1.Module.Shortcut.Name + \"'\").Length == 0);" +
			Environment.NewLine + "Load" + strTableName + "();" +
			Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" +
			Environment.NewLine + "}" + Environment.NewLine + Environment.NewLine + "#endregion" + Environment.NewLine + Environment.NewLine + "#region Direct Methods" + Environment.NewLine +
			Environment.NewLine + "protected void btnDelete" + strTableName + "_Click(object sender, DirectEventArgs e)" + Environment.NewLine + "{" + Environment.NewLine + "try" + Environment.NewLine +
			"{" + Environment.NewLine + "X.Msg.Confirm(\"Delete\", \"Are you sure?\", new JFunction(\"App.direct.UC.Delete" + strTableName + "(result);\", \"result\")).Show();" + Environment.NewLine + "}" +
			Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" + Environment.NewLine + "}" +
			Environment.NewLine + "[DirectMethod]" + Environment.NewLine + "public void Delete" + strTableName + "(string strButton)" + Environment.NewLine + "{" + Environment.NewLine + "try" +
			Environment.NewLine + "{" + Environment.NewLine + "if (strButton == \"no\") return;" + Environment.NewLine + "Bus" + strTableName + ".Delete" + strTableName + "(" + GetPrefix(objItem) +
			objItem.m_Display + "_" + strTableName + ".Text, Request.QueryString[\"SessionID\"]);" + Environment.NewLine + "Load" + strTableName + "();" + Environment.NewLine + "X.Msg.Notify(\"Confirmation Message\", \"" + strTableName +
			" Deleted Successfully.\").Show();" + Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" +
			Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine + Environment.NewLine + "#endregion" + Environment.NewLine + Environment.NewLine + "#region Direct Events" +
			Environment.NewLine + Environment.NewLine + "protected void GP" + strTableName + "_Select(object sender, DirectEventArgs e)" + Environment.NewLine + "{" + Environment.NewLine + "try" +
			Environment.NewLine + "{" + Environment.NewLine + "txt" + objItem.m_Display + "_" + strTableName + ".Text = e.ExtraParams[\"" + objItem.m_Display + "\"];" + Environment.NewLine +
			"DataRow[] dr = BusGeneral.ds.Tables[\"" + strTableName + "\"].Select(\"" + objItem.m_Display + " = '\" + e.ExtraParams[\"" + objItem.m_Display + "\"].Trim() + \"'\");" + Environment.NewLine +
			"if (dr.Length > 0)" + Environment.NewLine + "{" + Environment.NewLine;
			foreach (Item itm in alFiedls) strStream += GetPrefix(itm) + itm.m_Display + "_" + strTableName + (GetPrefix(itm).Equals("cmb") ? (".SetValue(((dr[0][\"" + itm.m_Display +
				"\"].ToString().Equals(\"\") || dr[0][\"" + itm.m_Display + "\"].ToString().Equals(\"False\")) ? \"InActive\" : \"Active\"));") : (".Text = dr[0][\"" + itm.m_Display + "\"].ToString();")) +
				Environment.NewLine;
			strStream += "}" + Environment.NewLine + "BusGeneral.isNew" + strTableName + " = btnNew" + strTableName + ".Disabled = btnDelete" + strTableName + ".Disabled = btnSave" + strTableName +
			".Disabled = false;" + Environment.NewLine + "btnDelete" + strTableName + ".Disabled = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" + "\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" +
			" : Delete'\").Length == 0);" + Environment.NewLine + "btnNew" + strTableName + ".Disabled = btnSave" + strTableName +
			".Disabled = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" + "\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" + " : Save'\").Length == 0);" + Environment.NewLine + "btnSave" + strTableName +
			".Text = \"Update\";" + Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" +
			Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine + "protected void btnNew" + strTableName + "_Click(object sender, DirectEventArgs e)" + Environment.NewLine +
			"{" + Environment.NewLine + "try" + Environment.NewLine + "{" + Environment.NewLine;
			foreach (Item itm in alFiedls) strStream += GetPrefix(itm) + itm.m_Display + "_" + strTableName + ".Text = ";
			strStream += "\"\";" + Environment.NewLine + "BusGeneral.isNew" + strTableName + " = btnDelete" + strTableName + ".Disabled = btnNew" + strTableName + ".Disabled = true;" + Environment.NewLine +
			"btnSave" + strTableName + ".Disabled = false;" + Environment.NewLine + "btnSave" + strTableName + ".Text = \"Save\";" + Environment.NewLine + GetPrefix(objItem) + objItem.m_Display + "_" +
			strTableName + ".Focus();" + Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" +
			Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine + "protected void btnSave" + strTableName + "_Click(object sender, DirectEventArgs e)" + Environment.NewLine + "{" +
			Environment.NewLine + "try" + Environment.NewLine + "{" + Environment.NewLine + Environment.NewLine + "Bus" + strTableName + ".Save" + strTableName + "(";
			foreach (Item itm in alFiedls) strStream += (GetPrefix(itm).Equals("cmb") ? ("(" + GetPrefix(itm) + itm.m_Display + "_" + strTableName + ".Text.Trim().Equals(\"Active\") ? \"1\" : \"0\"), ") :
				(GetPrefix(itm) + itm.m_Display + "_" + strTableName + ".Text, "));
			strStream += "Request.QueryString[\"SessionID\"]);" + Environment.NewLine + "X.Msg.Notify(\"Confirmation Message\", \"" + strTableName + " \" + (BusGeneral.isNew" + strTableName +
			" ? \"Added\" : \"Updated\") + \" Successfully.\").Show();" + Environment.NewLine + "Load" + strTableName + "();" + Environment.NewLine + "BusGeneral.isNew" + strTableName + " = btnNew" +
			strTableName + ".Disabled = btnDelete" + strTableName + ".Disabled = btnSave" + strTableName + ".Disabled = false;" + Environment.NewLine + "btnSave" + strTableName + ".Text = \"Update\";" +
			Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" +
			Environment.NewLine + "}" + Environment.NewLine + Environment.NewLine + "#endregion" + Environment.NewLine + Environment.NewLine + "#region Custom Methods" + Environment.NewLine +
			Environment.NewLine + "protected void Load" + strTableName + "()" + Environment.NewLine + "{" + Environment.NewLine + "try" + Environment.NewLine + "{" + Environment.NewLine + "Bus" +
			strTableName + ".Load" + strTableName + "();" + Environment.NewLine + "BusGeneral.setDataSource(GP" + strTableName + ".GetStore(), BusGeneral.ds.Tables[\"" + strTableName + "\"]);" +
			Environment.NewLine + "if (!IsPostBack)" + Environment.NewLine + "{" + Environment.NewLine +
			"DesktopModuleProxy1.Module.Launcher.Hidden = DesktopModuleProxy1.Module.Shortcut.Hidden = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" +
			"\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" + " : View'\").Length == 0);" + Environment.NewLine + "if (DesktopModuleProxy1.Module.Launcher.Hidden) return;" +
			Environment.NewLine + "DesktopModuleProxy1.Module.Shortcut.Hidden = (BusGeneral.ds.Tables[\"DesktopItems_\" + Request.QueryString[\"SessionID\"]].Select(\"ModuleName = '\" + DesktopModuleProxy1.Module.Shortcut.Name + \"'\").Length == 0);" +
			Environment.NewLine + "}" + Environment.NewLine + "btnDelete" + strTableName + ".Disabled = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" +
			"\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" + " : Delete'\").Length == 0);" + Environment.NewLine + "btnNew" + strTableName + ".Disabled = btnSave" + strTableName +
			".Disabled = (BusGeneral.ds.Tables[\"CurrentUserRights_\" + Request.QueryString[\"SessionID\"]].Select(\"RoleName = '" + "\" + DesktopModuleProxy1.Module.Shortcut.Name + \"" + " : Save'\").Length == 0);" + Environment.NewLine + "}" +
			Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" + Environment.NewLine + "}" +
			Environment.NewLine + Environment.NewLine + "#endregion" + Environment.NewLine + "}" + Environment.NewLine + "}";
			objStreamWriter.Write(strStream);
			objStreamWriter.Close();

			#endregion

			#region ASCX File

			objStreamWriter = File.CreateText(strPath + "\\frm" + strTableName + ".ascx");
			strStream = "<%@ Control Language=\"C#\" AutoEventWireup=\"true\" CodeBehind=\"frm" + strTableName + ".ascx.cs\" Inherits=\"" + strProjectName + ".frm" + strTableName + "\" %>" +
			Environment.NewLine + "<%@ Register Assembly=\"Ext.Net\" Namespace=\"Ext.Net\" TagPrefix=\"ext\" %>" + Environment.NewLine +
			"<ext:DesktopModuleProxy ID=\"DesktopModuleProxy1\" runat=\"server\" PreventAdding=\"false\">" + Environment.NewLine + "<Module ModuleID=\"m" + strTableName + "\">" + Environment.NewLine +
			"<Shortcut Name=\"" + strTableName + "\" IconCls=\"View-Detail\" SortIndex=\"1\" />" + Environment.NewLine + "<Launcher Text=\"" + strTableName + "\" Icon=\"ApplicationViewDetail\" />" +
			Environment.NewLine + "<Window>" + Environment.NewLine + "<ext:Window ID=\"win" + strTableName +
			"\" runat=\"server\" Icon=\"ApplicationViewDetail\" Width=\"650\" Height=\"600\" Layout=\"Fit\" Title=\"" + strTableName + "\" Resizable=\"false\" Maximizable=\"False\">" + Environment.NewLine +
			"<Items>" + Environment.NewLine + "<ext:FormPanel runat=\"server\">" + Environment.NewLine + "<Items>" + Environment.NewLine +
			"<ext:GridPanel ID=\"GP" + strTableName + "\" runat=\"server\" Border=\"false\" Width=\"635\" Height=\"290\" EnableColumnMove=\"true\" AutoScroll=\"True\">" + Environment.NewLine +
			"<Store>" + Environment.NewLine + "<ext:Store ID=\"S" + strTableName + "\" runat=\"server\" AutoDataBind=\"true\">" + Environment.NewLine + "<Model>" + Environment.NewLine + "<ext:Model ID=\"M" +
			strTableName + "\" runat=\"server\" IDProperty=\"" + objItem.m_Display + "\" />" + Environment.NewLine + "</Model>" + Environment.NewLine + "</ext:Store>" + Environment.NewLine + "</Store>" +
			Environment.NewLine + "<ColumnModel runat=\"server\">" + Environment.NewLine + "<Columns>" + Environment.NewLine + "<ext:RowNumbererColumn runat=\"server\" Width=\"30\" />" + Environment.NewLine;
			foreach (Item itm in alFiedls) strStream += "<ext:Column ID=\"" + itm.m_Display + "_" + strTableName + "\" runat=\"server\" Text=\"" + itm.m_Display + "\" Sortable=\"true\" DataIndex=\"" +
				itm.m_Display + "\" Width=\"50\" />" + Environment.NewLine;
			strStream += "</Columns>" + Environment.NewLine + "</ColumnModel>" + Environment.NewLine + Environment.NewLine + "<SelectionModel>" + Environment.NewLine +
			"<ext:RowSelectionModel runat=\"server\" Mode=\"Single\">" + Environment.NewLine + "<DirectEvents>" + Environment.NewLine + "<Select OnEvent=\"GP" + strTableName + "_Select\">" +
			Environment.NewLine + "<EventMask ShowMask=\"true\" Msg=\"Wait ...\" /><ExtraParams>" + Environment.NewLine + "<ext:Parameter Name=\"" + objItem.m_Display +
			"\" Value=\"record.getId()\" Mode=\"Raw\" />" + Environment.NewLine + "</ExtraParams>" + Environment.NewLine + "</Select>" + Environment.NewLine + "</DirectEvents>" + Environment.NewLine +
			"</ext:RowSelectionModel>" + Environment.NewLine + "</SelectionModel>" + Environment.NewLine + "<Plugins><ext:FilterHeader runat=\"server\" /></Plugins></ext:GridPanel>" + Environment.NewLine +
			"<ext:FormPanel runat=\"server\" Region=\"East\" Split=\"true\" Title=\"Detail\" Icon=\"Table\" DefaultAnchor=\"100%\" AutoScroll=\"True\" Height=\"400\" BodyPadding=\"5\">" +
			Environment.NewLine + "<Items>" + Environment.NewLine + "<ext:FieldContainer runat=\"server\" Layout=\"HBoxLayout\">" + Environment.NewLine + "<Items>" + Environment.NewLine;
			strStream += "<ext:FieldContainer ID=\"fcDataFields_" + strTableName + "\" runat=\"server\" AnchorHorizontal=\"100%\" Layout=\"VBoxLayout\">" + Environment.NewLine + "<Defaults>" +
			Environment.NewLine + "<ext:Parameter Name=\"LabelWidth\" Value=\"100\" />" + Environment.NewLine + "<ext:Parameter Name=\"Width\" Value=\"300\" />" + Environment.NewLine +
			"</Defaults>" + Environment.NewLine + "<Items>" + Environment.NewLine;
			int fieldCounter = 0;
			foreach (Item itm in alFiedls)
			{
				fieldCounter++;
				if (GetPrefix(itm).Equals("dt"))
					strStream += "<ext:DateField ID=\"dt" + itm.m_Display + "_" + strTableName + "\" runat=\"server\" Vtype=\"daterange\" FieldLabel=\"" + itm.m_Display + "\" Width=\"300\" />" + Environment.NewLine;
				else if (GetPrefix(itm).Equals("cmb"))
					strStream += "<ext:ComboBox ID=\"cmb" + itm.m_Display + "_" + strTableName + "\" runat=\"server\" Editable=\"false\" FieldLabel=\"" + itm.m_Display + "\" Width=\"300\"><Items><ext:ListItem Text=\"Active\" Value=\"Active\" /><ext:ListItem Text=\"InActive\" Value=\"InActive\" /></Items><SelectedItems><ext:ListItem Value=\"Active\" /></SelectedItems></ext:ComboBox>" + Environment.NewLine;
				else
					strStream += "<ext:TextField ID=\"" + GetPrefix(itm) + itm.m_Display + "_" + strTableName + "\" runat=\"server\" FieldLabel=\"" + itm.m_Display + "\" />" + Environment.NewLine;
				if (fieldCounter == 9)
				{
					strStream += "</Items>" + Environment.NewLine + "</ext:FieldContainer>" + Environment.NewLine +
					"<ext:FieldContainer runat=\"server\" AnchorHorizontal=\"100%\" Layout=\"VBoxLayout\" PaddingSpec=\"0 0 0 8\">" + Environment.NewLine +
					"<Defaults>" + Environment.NewLine + "<ext:Parameter Name=\"LabelWidth\" Value=\"100\" />" + Environment.NewLine + "<ext:Parameter Name=\"Width\" Value=\"300\" />" + Environment.NewLine +
					"</Defaults>" + Environment.NewLine + "<Items>" + Environment.NewLine;
					fieldCounter = 0;
				}
			}
			strStream += "<ext:FieldContainer ID=\"fcButtons_" + strTableName + "\" Layout=\"HBoxLayout\" runat=\"server\" MarginSpec=\"0 0 0 98\">" + Environment.NewLine +
			"<Items>" + Environment.NewLine + "<ext:Button ID=\"btnNew" + strTableName + "\" Text=\"New\" runat=\"server\" Icon=\"Add\" MarginSpec=\"5\">" + Environment.NewLine +
			"<DirectEvents>" + Environment.NewLine + "<Click OnEvent=\"btnNew" + strTableName + "_Click\">" + Environment.NewLine + "<EventMask ShowMask=\"true\" Msg=\"Wait ...\" MinDelay=\"500\" />" +
			Environment.NewLine + "</Click>" + Environment.NewLine + "</DirectEvents>" + Environment.NewLine + "</ext:Button>" + Environment.NewLine +
			"<ext:Button ID=\"btnSave" + strTableName + "\" Text=\"Update\" runat=\"server\" Icon=\"Accept\" MarginSpec=\"5\">" + Environment.NewLine +
			"<DirectEvents>" + Environment.NewLine + "<Click OnEvent=\"btnSave" + strTableName + "_Click\">" + Environment.NewLine + "<EventMask ShowMask=\"true\" Msg=\"Wait ...\" MinDelay=\"500\" />" +
			Environment.NewLine + "</Click>" + Environment.NewLine + "</DirectEvents>" + Environment.NewLine + "</ext:Button>" + Environment.NewLine +
			"<ext:Button ID=\"btnDelete" + strTableName + "\" Text=\"Delete\" runat=\"server\" Icon=\"Delete\" MarginSpec=\"5\">" + Environment.NewLine +
			"<DirectEvents>" + Environment.NewLine + "<Click OnEvent=\"btnDelete" + strTableName + "_Click\">" + Environment.NewLine + "<EventMask ShowMask=\"true\" Msg=\"Wait ...\" />" + Environment.NewLine +
			"</Click>" + Environment.NewLine + "</DirectEvents>" + Environment.NewLine + "</ext:Button>" + Environment.NewLine + "</Items>" + Environment.NewLine + "</ext:FieldContainer>" +
			Environment.NewLine + "</Items>" + Environment.NewLine + "</ext:FieldContainer>" + Environment.NewLine + "</Items>" + Environment.NewLine + "</ext:FieldContainer>" + Environment.NewLine +
			"</Items>" + Environment.NewLine + "</ext:FormPanel>" + Environment.NewLine + "</Items>" + Environment.NewLine + "</ext:FormPanel>" + Environment.NewLine + "</Items>" + Environment.NewLine +
			"</ext:Window>" + Environment.NewLine + "</Window>" + Environment.NewLine + "</Module>" + Environment.NewLine + "</ext:DesktopModuleProxy>";
			objStreamWriter.Write(strStream);
			objStreamWriter.Close();

			#endregion

			#region BUS File

			objStreamWriter = File.CreateText(strPath + "\\Bus" + strTableName + ".cs");
			strStream = "using System;" + Environment.NewLine + "using System.Collections.Generic;" + Environment.NewLine + "using System.Linq;" + Environment.NewLine + "using System.Web;" +
			Environment.NewLine + "using DataAccessLayer;" + Environment.NewLine + "namespace BusinessLayer" + Environment.NewLine + "{" + Environment.NewLine + Environment.NewLine +
			"public class Bus" + strTableName + Environment.NewLine + "{" + Environment.NewLine + "public static void Delete" + strTableName + "(string str" + objItem.m_Display + ", string strSessionID)" + "{" + Environment.NewLine + "try" + "{" +
			Environment.NewLine + "DbAccess.executeQuery(\"UPDATE " + strTableName + " SET Deleted = 1, Modified_Date = GETDATE(), Modify_By = '\" + BusGeneral.ds.Tables[\"CurrentUser_\" + strSessionID].Rows[0][\"EmpNo\"] + \"' WHERE " + objItem.m_Display + " = '\" + str" + objItem.m_Display + " + \"'\");" + Environment.NewLine +
			"}" + Environment.NewLine + "catch (Exception ex)" + "{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine +
			"public static void Load" + strTableName + "()" + Environment.NewLine + "{" + Environment.NewLine + "try" + "{" + Environment.NewLine +
			"if (BusGeneral.ds.Tables.Contains(\"" + strTableName + "\")) BusGeneral.ds.Tables.Remove(\"" + strTableName + "\");" + Environment.NewLine +
			"string strSQL = \"SELECT * FROM [" + strTableName + "] WITH(NOLOCK) WHERE ISNULL(Deleted, 0) = 0 ORDER BY Created_Date DESC\";" + Environment.NewLine +
			"DbAccess.selectQuery(BusGeneral.ds, strSQL, \"" + strTableName + "\");" + Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine + "{" + Environment.NewLine +
			"BusGeneral.AddException(ex);" + Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine +
			"public static void Save" + strTableName + "(";
			foreach (Item itm in alFiedls) strStream += "string str" + itm.m_Display + ", ";
			strStream += "string strSessionID)" + Environment.NewLine + "{" + Environment.NewLine + "try" + Environment.NewLine + "{" + Environment.NewLine + "string strSQL = \"INSERT INTO [" + strTableName + "](";
			foreach (Item itm in alFiedls)
			{
				if (itm.m_Display.Equals(objItem.m_Display)) continue;
				strStream += "[" + itm.m_Display + "], ";
			}
			strStream = strStream.Substring(0, strStream.Length - 2) + ", Created_By, Created_Date) VALUES(";
			foreach (Item itm in alFiedls)
			{
				if (itm.m_Display.Equals(objItem.m_Display)) continue;
				if (itm.m_sValue.Equals("DECIMAL")) strStream += " \" + (str" + itm.m_Display + ".Trim().Equals(\"\") ? \"0\" : str" + itm.m_Display + ") + \", ";
				else strStream += "N'\" + str" + itm.m_Display + ".Trim() + \"', ";
			}
			strStream += " N'\" + BusGeneral.ds.Tables[\"CurrentUser_\" + strSessionID].Rows[0][\"EmpNo\"] + \"' , GETDATE())\";" + Environment.NewLine +
			"if (!BusGeneral.isNew" + strTableName + ")" + Environment.NewLine + "{" + Environment.NewLine + "strSQL = \"UPDATE " + strTableName + " SET ";
			foreach (Item itm in alFiedls)
			{
				if (itm.m_Display.Equals(objItem.m_Display)) continue;
				if (itm.m_sValue.Equals("DECIMAL")) strStream += itm.m_Display + " = \" + (str" + itm.m_Display + ".Trim().Equals(\"\") ? \"0\" : str" + itm.m_Display + ") + \", ";
				else strStream += itm.m_Display + " = N'\" + str" + itm.m_Display + ".Trim() + \"', ";

			}
			strStream += " Modify_By = N'\" + BusGeneral.ds.Tables[\"CurrentUser_\" + strSessionID].Rows[0][\"EmpNo\"] + \"' , Modified_Date = GETDATE() WHERE " + objItem.m_Display + " = N'\" + str" + objItem.m_Display + ".Trim() + \"'\";" + Environment.NewLine +
			"}" + Environment.NewLine + "DbAccess.executeQuery(strSQL.Replace(\"1/1/0001 12:00:00 AM\", \"\"));" + Environment.NewLine + "}" + Environment.NewLine + "catch (Exception ex)" + Environment.NewLine +
			"{" + Environment.NewLine + "BusGeneral.AddException(ex);" + Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine + Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine;
			objStreamWriter.Write(strStream);
			objStreamWriter.Close();

			#endregion

			#region DESIGNER.CS File

			objStreamWriter = File.CreateText(strPath + "\\frm" + strTableName + ".ascx.designer.cs");
			objStreamWriter.Write("namespace " + strProjectName + "{public partial class frm" + strTableName + "{}}");
			objStreamWriter.Close();

			#endregion
		}
		#endregion

		#region Windows
		public static void Snippets(string strPath, string strObjName, string strObjIDColumn, string strObjNameColumn)
		{
			if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
			StreamWriter objStreamWriter = File.CreateText(strPath + "\\" + strObjName + "_ComboBox.Snippet");
			string strStream = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>" +
			"<CodeSnippets  xmlns=\"http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet\">" +
			"<CodeSnippet Format=\"1.0.0\">" +
			"<Header>" +
			"<Title>CMB_" + strObjName + "</Title>" +
			"<Shortcut>CMB_" + strObjName + "</Shortcut>" +
			"<Description>Code snippet for " + strObjName + " ComboBox Load</Description>" +
			"<Author>SAJJAD</Author>" +
			"</Header>" +
			"<Snippet>" +
			"<Declarations>" +
			"<Literal>" +
			"<ID>Name</ID>" +
			"<Default>" + strObjNameColumn + "</Default>" +
			"<ToolTip>ComboBox Display Field</ToolTip>" +
			"</Literal>" +
			"<Literal>" +
			"<ID>ID</ID>" +
			"<Default>" + strObjIDColumn + "</Default>" +
			"<ToolTip>ComboBox Value Field</ToolTip>" +
			"</Literal>" +
			"<Literal>" +
			"<ID>cls</ID>" +
			"<Default>" + strObjName + "</Default>" +
			"<ToolTip>ComboBox Name</ToolTip>" +
			"</Literal>" +
			"</Declarations>" +
			"<Code Language=\"csharp\">" +
			"<![CDATA[" + Environment.NewLine +
			"#region $cls$ to loaded ComboBox" + Environment.NewLine +
			"cmb$cls$.DataSource = new " + strObjName + "().GetAll();" + Environment.NewLine +
			"cmb$cls$.DisplayMember = " + strObjName + "Fields.$Name$.ToString();" + Environment.NewLine +
			"cmb$cls$.ValueMember = " + strObjName + "Fields.$ID$.ToString();" + Environment.NewLine +
			"#endregion" +
			"]]>" +
			"</Code>" +
			"</Snippet>" +
			"</CodeSnippet>" +
			"</CodeSnippets>";
			objStreamWriter.Write(strStream);
			objStreamWriter.Close();
			objStreamWriter = File.CreateText(strPath + "\\" + strObjName + "_DataGrid.Snippet");
			strStream = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>" +
			"<CodeSnippets  xmlns=\"http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet\">" +
			"<CodeSnippet Format=\"1.0.0\">" +
			"<Header>" +
			"<Title>DG_" + strObjName + "</Title>" +
			"<Shortcut>DG_" + strObjName + "</Shortcut>" +
			"<Description>Code snippet for " + strObjName + " DataGridView Load</Description>" +
			"<Author>SAJJAD</Author>" +
			"</Header>" +
			"<Snippet>" +
			"<Declarations>" +
			"<Literal>" +
			"<ID>DG</ID>" +
			"<Default>DG</Default>" +
			"<ToolTip>DataGridView Name</ToolTip>" +
			"</Literal>" +
			"</Declarations>" +
			"<Code Language=\"csharp\">" +
			"<![CDATA[" + Environment.NewLine +
			"#region $DG$ to loaded DataGrid" + Environment.NewLine +
			"$DG$.DataSource = new " + strObjName + "().GetAll();" + Environment.NewLine +
			"#endregion" +
			"]]>" +
			"</Code>" +
			"</Snippet>" +
			"</CodeSnippet>" +
			"</CodeSnippets>";
			objStreamWriter.Write(strStream);
			objStreamWriter.Close();
		}
		public static void Form(ArrayList alFiedls, string strTableName, string strProjectName, string strPath)
		{
			string str = "";
			try
			{
				str = "using System;\r\nusing System.Collections.Generic;\r\nusing System.ComponentModel;\r\nusing System.Data;\r\nusing System.Drawing;\r\nusing System.Text;\r\nusing System.Windows.Forms;\r\n";
				str += "namespace " + strProjectName + "\r\n{\r\npublic partial class frm" + strTableName + " : Form";
				str += "\r\n{\r\npublic frm" + strTableName + "()\r\n{\r\nInitializeComponent();\r\n";
				str += "}\r\npublic static bool IsOpen = false;\r\n";
				str += "bool IsNew = false, IsEdit = false, IsSearch = false;\r\n";
				str += "private void frm" + strTableName + "_Load(object sender, EventArgs e)\r\n";
				str += "{\r\nIsOpen = true;\r\n#region Load Data From Table " + strTableName;
				str += "\r\n" + strTableName + " obj = new " + strTableName + "();\r\n";
				int x = alFiedls.Count;
				Item objItem = (Item)alFiedls[0];
				if (CheckNumber(objItem))
					str += "txt" + objItem.m_Display + ".Text = (obj.GetMax(" + strTableName + "Fields." + objItem.m_Display + ") + 1).ToString();\r\n";
				for (int y = 1; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (CheckText(objItem))
						str += "txt" + objItem.m_Display + ".Text = obj." + objItem.m_Display + ".Trim();\r\n";
					else if (CheckNumber(objItem) || CheckDecimal(objItem))
						str += "txt" + objItem.m_Display + ".Text = obj." + objItem.m_Display + ".ToString();\r\n";
					else if (objItem.m_sValue.Equals("DATETIME"))
						str += "dt" + objItem.m_Display + ".Value = obj." + objItem.m_Display + ";\r\n";
					else if (objItem.m_sValue.Equals("BIT"))
						str += "chk" + objItem.m_Display + ".Checked = obj." + objItem.m_Display + ";\r\n";
				}
				str += "DG.DataSource = obj.GetAll();\r\nif (DG.RowCount > 0 && !IsNew)\r\nDG_CellClick(null, new DataGridViewCellEventArgs(0, 0));\r\n";
				str += "#endregion\r\n}\r\nprivate void frm" + strTableName + "_FormClosed(object sender, FormClosedEventArgs e)\r\n";
				str += "{\r\nIsOpen = false;\r\n}\r\nprivate void DG_CellClick(object sender, DataGridViewCellEventArgs e)\r\n";
				str += "{\r\nif (e.ColumnIndex == -1 || e.RowIndex == -1)\r\nreturn;\r\n#region Load Data\r\n";
				for (int y = 0; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (CheckText(objItem))
						str += "txt" + objItem.m_Display + ".Text = DG[" + strTableName + "Fields." +
							objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString().Trim();\r\n";
					else if (CheckNumber(objItem) || CheckDecimal(objItem))
						str += "txt" + objItem.m_Display + ".Text = DG[" + strTableName + "Fields." +
							objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString();\r\n";
					else if (objItem.m_sValue.Equals("DATETIME"))
						str += "if (DG[" + strTableName + "Fields." + objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString().Trim() != \"\")\r\ndt" +
							objItem.m_Display + ".Value = DateTime.Parse(DG[" + strTableName + "Fields." +
							objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString());\r\n";
					else if (objItem.m_sValue.Equals("BIT"))
						str += "if (DG[" + strTableName + "Fields." + objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString().Trim() != \"\")\r\nchk" +
							objItem.m_Display + ".Checked = bool.Parse(DG[" + strTableName + "Fields." +
							objItem.m_Display + ".ToString(), e.RowIndex].Value.ToString());\r\n";

				}
				str += "#endregion\r\n#region Disable Edit\r\n";
				for (int y = 0; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
					else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
					else if (objItem.m_sValue.Equals("BIT")) str += "chk";
					str += objItem.m_Display + ".Enabled = false;\r\n";
				}
				str += "IsEdit = false;\r\nIsNew = false;\r\nIsSearch = false;\r\n#endregion\r\n}\r\nprivate void btnNew_Click(object sender, EventArgs e)\r\n{\r\n#region New Record\r\n";
				for (int y = 1; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
					else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
					else if (objItem.m_sValue.Equals("BIT")) str += "chk";
					str += objItem.m_Display + ".Enabled = true;\r\n";
				}
				objItem = (Item)alFiedls[1];
				if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
				else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
				else if (objItem.m_sValue.Equals("BIT")) str += "chk";
				str += objItem.m_Display + ".Focus();\r\n";
				str += "IsNew = true;\r\nfrm" + strTableName + "_Load(null, null);\r\n#endregion\r\n}\r\nprivate void btnEdit_Click(object sender, EventArgs e)\r\n{\r\n#region Enable Edit\r\n";
				for (int y = 1; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
					else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
					else if (objItem.m_sValue.Equals("BIT")) str += "chk";
					str += objItem.m_Display + ".Enabled = true;\r\n";
				}
				objItem = (Item)alFiedls[1];
				if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
				else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
				else if (objItem.m_sValue.Equals("BIT")) str += "chk";
				str += objItem.m_Display + ".Focus();\r\n";
				str += "IsEdit = true;\r\n#endregion\r\n}\r\nprivate void btnSave_Click(object sender, EventArgs e)\r\n{\r\n#region Save New Record For Table " + strTableName + "\r\n" + strTableName + " obj = new " + strTableName + "();\r\n";
				for (int y = 0; y < x; y++)
				{
					objItem = (Item)alFiedls[y];
					if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
					else if (objItem.m_sValue.Equals("BIT")) str += "chk";
					str += objItem.m_Display + ".Enabled = true;\r\n";
					if (CheckText(objItem))
						str += "obj." + objItem.m_Display + " = txt" + objItem.m_Display + ".Text.Trim();\r\n";
					else if (CheckNumber(objItem))
						str += "if (!DBA.IsNumber(txt" + objItem.m_Display + ".Text.Trim()))\r\n{\r\nMessageBox.Show(\"" +
							objItem.m_Display + " Field Must Be Numeric!\");\r\ntxt" +
							objItem.m_Display + ".Text = \"0\";\r\ntxt" +
							objItem.m_Display + ".Focus();\r\nreturn;\r\n}\r\nobj." +
							objItem.m_Display + " = int.Parse(txt" +
							objItem.m_Display + ".Text.Trim());\r\n";
					else if (objItem.m_sValue.Equals("DATETIME"))
						str += "obj." + objItem.m_Display + " = dt" + objItem.m_Display + ".Value;\r\n";
					else if (objItem.m_sValue.Equals("BIT"))
						str += "obj." + objItem.m_Display + " = chk" + objItem.m_Display + ".Checked;\r\n";
					else if (CheckDecimal(objItem))
						str += "obj." + objItem.m_Display + " = float.Parse(txt" + objItem.m_Display + ".Text.Trim());\r\n";
				}
				str += "if (IsNew){obj.New" + strTableName + "();\r\nMessageBox.Show(\"New Record Successfully Inserted.\");\r\nIsNew = false;\r\n}\r\nelse if (IsEdit){obj.SetAll();\r\nMessageBox.Show(\"Record Successfully Updated.\");\r\nIsEdit = false;\r\n";
				str += "}\r\nfrm" + strTableName + "_Load(null, null);\r\nDG.Focus();\r\n#endregion\r\n}\r\nprivate void btnDelete_Click(object sender, EventArgs e)\r\n{\r\n";
				str += "#region Delete\r\nif (DG.RowCount <= 0) return;\r\n" + strTableName + " obj = new " + strTableName + "(int.Parse(txt" +
					objItem.m_Display + ".Text.Trim()));\r\nobj.DeleteWhere(" + strTableName + "Fields." +
					objItem.m_Display + ", CND.EQUAL);\r\nfrm" + strTableName + "_Load(null, null);\r\nDG.Focus();\r\n#endregion\r\n}\r\n";
				str += "private void btnSearch_Click(object sender, EventArgs e)\r\n{\r\ntry\r\n{\r\n#region Search\r\nif (!IsSearch)\r\n{\r\n";
				for (int y = 0; y < x; y++)
					if (CheckText(objItem))
						str += "txt" + objItem.m_Display + ".Enabled = true;\r\ntxt" + objItem.m_Display + ".Text = \"\";\r\n";
				if (CheckNumber(objItem) || CheckText(objItem) || CheckDecimal(objItem)) str += "txt";
				else if (objItem.m_sValue.Equals("DATETIME")) str += "dt";
				else if (objItem.m_sValue.Equals("BIT")) str += "chk";
				str += objItem.m_Display + ".Focus();\r\n";
				str += "IsSearch = true;\r\nreturn;}\r\nIsSearch = false;\r\n" + strTableName + " obj = new " + strTableName + "();\r\n";
				for (int y = 0; y < x; y++)
					if (CheckText(objItem))
						str += "txt" + objItem.m_Display + ".Enabled = false;\r\nobj." + objItem.m_Display + " = txt" + objItem.m_Display + ".Text.Trim();\r\nDG.Focus();\r\n";
				str += "DG.DataSource = obj.GetWhereLike(";
				bool coma = false;
				for (int y = 0; y < x; y++)
				{
					if (CheckText(objItem))
					{
						if (coma)
							str += ", " + strTableName + "Fields." + objItem.m_Display;
						else
							str += strTableName + "Fields." + objItem.m_Display;
						coma = true;
					}
				}
				str += ");\r\n#endregion\r\n}\r\ncatch (Exception ex)\r\n{\r\nMessageBox.Show(\"Error Occure During " + strTableName + " Searching!\\nSystem Exception : \" + ex.Message);\r\n}\r\n}\r\n";
				str += "\r\nprivate void DG_KeyUp(object sender, KeyEventArgs e)\r\n{\r\nif (DG.RowCount > 1)\r\nif (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)\r\nDG_CellClick(sender, new DataGridViewCellEventArgs(DG.CurrentCell.ColumnIndex, DG.CurrentRow.Index));\r\n}";
				str += "private void exitToolStripMenuItem_Click(object sender, EventArgs e)\r\n{\r\nthis.Close();\r\n}";
				try
				{
					for (int y = 0; y < x; y++)
					{

						if (y < x - 1)
						{
							str += "\r\nprivate void txt" + objItem.m_Display + "_KeyUp(object sender, KeyEventArgs e)\r\n{\r\nif (e.KeyCode == Keys.Enter && txt" + objItem.m_Display;
							if (objItem.m_sValue.Equals("DATETIME"))
								str += ".Text.Trim().Length > 0)\r\ndt" + objItem.m_Display + ".Focus();\r\nif (e.KeyCode == Keys.Escape)\r\ntxt" + objItem.m_Display + ".Text = \"\";\r\n}";
							else
								str += ".Text.Trim().Length > 0)\r\ntxt" + objItem.m_Display + ".Focus();\r\nif (e.KeyCode == Keys.Escape)\r\ntxt" + objItem.m_Display + ".Text = \"\";\r\n}";
						}
						else
							str += "\r\nprivate void txt" + objItem.m_Display + "_KeyUp(object sender, KeyEventArgs e)\r\n{\r\nif (e.KeyCode == Keys.Enter && txt" + objItem.m_Display + ".Text.Trim().Length > 0)\r\n{\r\nbtnSave_Click(null, null);\r\nbtnNew_Click(null, null);\r\n}\r\nif (e.KeyCode == Keys.Escape)\r\ntxt" + objItem.m_Display + ".Text = \"\";\r\n}";

					}
				}
				catch (Exception e1)
				{
					throw e1;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			str += "\r\n}\r\n}";
			if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
			StreamWriter objStreamWriter = new StreamWriter(strPath + "\\" + strTableName + ".cs");
			objStreamWriter.Write(str);
			objStreamWriter.Close();
		}
		public static void FormDesigner(ArrayList alFiedls, string strTableName, string strProjectName, string strPath)
		{
			try
			{
				string strFieldType = "";
				string str = "namespace " + strProjectName + "\r\n{\r\npublic partial class frm" + strTableName + "\r\n{\r\n/// <summary>/// Required designer variable.\r\n/// </summary>\r\nprivate System.ComponentModel.IContainer components = null;\r\n/// <summary>/// Clean up any resources being used.\r\n/// </summary>\r\n/// <param name=\"disposing\">true if managed resources should be disposed; otherwise, false.</param>\r\nprotected override void Dispose(bool disposing)\r\n{\r\nif (disposing && (components != null))\r\n{\r\ncomponents.Dispose();\r\n}\r\nbase.Dispose(disposing);\r\n}\r\n#region Windows Form Designer generated code\r\n/// <summary>\r\n/// Required method for Designer support - do not modify/// the contents of this method with the code editor.\r\n/// </summary>\r\nprivate void InitializeComponent()\r\n{\r\nthis.DG = new System.Windows.Forms.DataGridView();\r\n";
				int x = alFiedls.Count;
				for (int y = 0; y < x; y++)
				{
					Item objItem = (Item)alFiedls[y];
					if (CheckText(objItem) || CheckNumber(objItem) || CheckDecimal(objItem))
						str += "this.txt" + objItem.m_Display + " = new System.Windows.Forms.TextBox();\r\n";
					else if (objItem.m_sValue.Equals("DATETIME"))
						str += "this.dt" + objItem.m_Display + " = new System.Windows.Forms.DateTimePicker();\r\n";
					else if (objItem.m_sValue.Equals("BIT"))
						str += "this.chk" + objItem.m_Display + " = new System.Windows.Forms.CheckBox();\r\n";
					str += "this.lab" + objItem.m_Display + " = new System.Windows.Forms.Label();\r\n";
				}
				str += "this.groupBox1 = new System.Windows.Forms.GroupBox();\r\n";
				str += "this.menuStrip1 = new System.Windows.Forms.MenuStrip();\r\n";
				#region menuStrip
				str += "this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				str += "this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				str += "this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				str += "this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				str += "this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				str += "this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();\r\n";
				#endregion
				str += "((System.ComponentModel.ISupportInitialize)\r\n(this.DG)).BeginInit();\r\nthis.groupBox1.SuspendLayout();\r\nthis.menuStrip1.SuspendLayout();\r\nthis.SuspendLayout();\r\n//\r\n // DG\r\n//\r\n this.DG.AllowUserToAddRows = false;\r\nthis.DG.AllowUserToDeleteRows = false;\r\nthis.DG.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;\r\nthis.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;\r\nthis.DG.Dock = System.Windows.Forms.DockStyle.Fill;\r\n";
				//Data Grid Location
				str += "this.DG.Location = new System.Drawing.Point(3, 16);\r\nthis.DG.MultiSelect = false;\r\nthis.DG.Name = \"DG\";\r\nthis.DG.ReadOnly = true;\r\nthis.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;\r\n";
				//Data Grid Size
				str += "this.DG.Size = new System.Drawing.Size(447, 500);\r\n";
				//Data Grid Tab Index
				str += "this.DG.TabIndex = 1;\r\nthis.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);\r\n";
				str += "this.DG.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DG_KeyUp);\r\n";
				/* Control Location */
				int locationX = 92, locationY = 36;
				for (int y = 0; y < x; y++)
				{
					Item objItem = (Item)alFiedls[y];
					if (CheckText(objItem) || CheckNumber(objItem) || CheckDecimal(objItem)) strFieldType = "this.txt";
					else if (objItem.m_sValue.Equals("DATETIME")) strFieldType = "this.dt";
					else if (objItem.m_sValue.Equals("BIT")) strFieldType = "this.chk";
					str += strFieldType + objItem.m_Display + ".Location = new System.Drawing.Point(51, " + (locationY * (y + 1)).ToString() + " + " + locationX + ");\r\n";
					str += strFieldType + objItem.m_Display + ".Name = \"txt" + objItem.m_Display + "\";\r\n";
					str += strFieldType + objItem.m_Display + ".Size = new System.Drawing.Size(111, 20);\r\n";
					str += strFieldType + objItem.m_Display + ".TabIndex = " + y.ToString() + "0;\r\n";
					//str += "this.txt" + objItem.m_Display + ".Text = \"" + objItem.m_Display + "(" + alFiedls.Items[y].SubItems[2].Text + ")\";\r\n";
					str += strFieldType + objItem.m_Display + ".KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt" + objItem.m_Display + "_KeyUp);\r\n";
					str += "//\r\n// lab" + objItem.m_Display + "\r\n//\r\n";
					str += "this.lab" + objItem.m_Display + ".AutoSize = true;\r\n";
					str += "this.lab" + objItem.m_Display + ".Location = new System.Drawing.Point(7, " + (locationY * (y + 1)).ToString() + " + " + locationX + ");\r\n";
					str += "this.lab" + objItem.m_Display + ".Name = \"" + objItem.m_Display + "\";\r\n";
					str += "this.lab" + objItem.m_Display + ".Size = new System.Drawing.Size(46, 13);\r\n";
					str += "this.lab" + objItem.m_Display + ".TabIndex = " + (x + y).ToString() + "0;\r\n";
					str += "this.lab" + objItem.m_Display + ".Text = \"" + objItem.m_Display + "\";\r\n";
				}

				str += "//\r\n // groupBox1\r\n//\r\n";
				str += " this.groupBox1.Controls.Add(this.DG);\r\n";
				str += "this.groupBox1.Location = new System.Drawing.Point(327, 27);\r\n";
				str += "this.groupBox1.Name = \"groupBox1\";\r\n";
				str += "this.groupBox1.Size = new System.Drawing.Size(453, 519);\r\n";
				str += "this.groupBox1.TabIndex = 74;\r\n";
				str += "this.groupBox1.TabStop = false;\r\n";

				#region MenuStrip
				str += "// \r\n";
				str += "// menuStrip1\r\n";
				str += "// \r\n";
				str += "this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {\r\n";
				str += "this.newToolStripMenuItem,\r\n";
				str += "this.editToolStripMenuItem,\r\n";
				str += "this.saveToolStripMenuItem,\r\n";
				str += "this.findToolStripMenuItem,\r\n";
				str += "this.deleteToolStripMenuItem,\r\n";
				str += "this.exitToolStripMenuItem});\r\n";
				str += "this.menuStrip1.Location = new System.Drawing.Point(0, 0);\r\n";
				str += "this.menuStrip1.Name = \"menuStrip1\";\r\n";
				str += "this.menuStrip1.Size = new System.Drawing.Size(658, 24);\r\n";
				str += "this.menuStrip1.TabIndex = 91;\r\n";
				str += "this.menuStrip1.Text = \"menuStrip1\";\r\n";
				str += "// \r\n";
				str += "// newToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.newToolStripMenuItem.Name = \"newToolStripMenuItem\";\r\n";
				str += "this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));\r\n";
				str += "this.newToolStripMenuItem.Size = new System.Drawing.Size(40, 20);\r\n";
				str += "this.newToolStripMenuItem.Text = \"&New\";\r\n";
				str += "this.newToolStripMenuItem.Click += new System.EventHandler(this.btnNew_Click);\r\n";
				str += "// \r\n";
				str += "// editToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.editToolStripMenuItem.Name = \"editToolStripMenuItem\";\r\n";
				str += "this.editToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));\r\n";
				str += "this.editToolStripMenuItem.Size = new System.Drawing.Size(37, 20);\r\n";
				str += "this.editToolStripMenuItem.Text = \"&Edit\";\r\n";
				str += "this.editToolStripMenuItem.Click += new System.EventHandler(this.btnEdit_Click);\r\n";
				str += "// \r\n";
				str += "// saveToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.saveToolStripMenuItem.Name = \"saveToolStripMenuItem\";\r\n";
				str += "this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));\r\n";
				str += "this.saveToolStripMenuItem.Size = new System.Drawing.Size(43, 20);\r\n";
				str += "this.saveToolStripMenuItem.Text = \"&Save\";\r\n";
				str += "this.saveToolStripMenuItem.Click += new System.EventHandler(this.btnSave_Click);\r\n";
				str += "// \r\n";
				str += "// findToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.findToolStripMenuItem.Name = \"findToolStripMenuItem\";\r\n";
				str += "this.findToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));\r\n";
				str += "this.findToolStripMenuItem.Size = new System.Drawing.Size(39, 20);\r\n";
				str += "this.findToolStripMenuItem.Text = \"&Find\";\r\n";
				str += "this.findToolStripMenuItem.Click += new System.EventHandler(this.btnSearch_Click);\r\n";
				str += "// \r\n";
				str += "// deleteToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.deleteToolStripMenuItem.Name = \"deleteToolStripMenuItem\";\r\n";
				str += "this.deleteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));\r\n";
				str += "this.deleteToolStripMenuItem.Size = new System.Drawing.Size(50, 20);\r\n";
				str += "this.deleteToolStripMenuItem.Text = \"&Delete\";\r\n";
				str += "this.deleteToolStripMenuItem.Click += new System.EventHandler(this.btnDelete_Click);\r\n";
				str += "// \r\n";
				str += "// exitToolStripMenuItem\r\n";
				str += "// \r\n";
				str += "this.exitToolStripMenuItem.Name = \"exitToolStripMenuItem\";\r\n";
				str += "this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));\r\n";
				str += "this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);\r\n";
				str += "this.exitToolStripMenuItem.Text = \"E&xit\";\r\n";
				str += "this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);\r\n";
				str += "//\r\n";
				#endregion

				str += "//\r\n// frm" + strTableName + "\r\n//\r\n";
				str += "this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);\r\n";
				str += "this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;\r\n";
				str += "this.ClientSize = new System.Drawing.Size(792, 566);\r\n";
				str += "this.Controls.Add(this.groupBox1);\r\n";
				str += "this.Controls.Add(this.menuStrip1);\r\n";

				for (int y = 0; y < x; y++)
				{
					Item objItem = (Item)alFiedls[y];
					str += "this.Controls.Add(this.";
					if (CheckText(objItem) || CheckNumber(objItem) || CheckDecimal(objItem)) strFieldType = "txt";
					else if (objItem.m_sValue.Equals("DATETIME")) strFieldType = "dt";
					else if (objItem.m_sValue.Equals("BIT")) strFieldType = "chk";
					str += objItem.m_Display + ");\r\n";
					str += "this.Controls.Add(this.lab" + objItem.m_Display + ");\r\n";
				}
				str += "this.Name = \"frm" + strTableName + "\";\r\n";
				str += "this.Text = \"" + strTableName + " . . .\";\r\n";
				str += "this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm" + strTableName + "_FormClosed);\r\n";
				str += "this.Load += new System.EventHandler(this.frm" + strTableName + "_Load);\r\n";
				str += "((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();\r\n";
				str += "this.groupBox1.ResumeLayout(false);\r\n";
				str += "this.menuStrip1.ResumeLayout(false);\r\n";
				str += "this.menuStrip1.PerformLayout();\r\n";
				str += "this.ResumeLayout(false);\r\n";
				str += "this.PerformLayout();\r\n";
				str += "this.WindowState = System.Windows.Forms.FormWindowState.Maximized;\r\n";
				str += "}\r\n#endregion\r\nprivate System.Windows.Forms.DataGridView DG;\r\n";
				for (int y = 0; y < x; y++)
				{
					Item objItem = (Item)alFiedls[y];
					str += "private System.Windows.Forms.";
					if (CheckText(objItem) || CheckNumber(objItem) || CheckDecimal(objItem)) strFieldType = "TextBox txt";
					else if (objItem.m_sValue.Equals("DATETIME")) strFieldType = "DateTimePicker dt";
					else if (objItem.m_sValue.Equals("BIT")) strFieldType = "CheckBox chk";
					str += objItem.m_Display + ";\r\n";
					str += "private System.Windows.Forms.Label lab" + objItem.m_Display + ";\r\n";
				}
				str += "private System.Windows.Forms.GroupBox groupBox1;\r\n";
				#region menuStrip
				str += "private System.Windows.Forms.MenuStrip menuStrip1;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;\r\n";
				str += "private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;\r\n";
				str += "}\r\n}";
				#endregion
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\" + strTableName + ".designer.cs");
				objStreamWriter.Write(str);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		#endregion

		#region Android
		public static void JavaClass(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\" + strTableName + ".java");
				string strCode = "package com.satech.satechportal;" + Environment.NewLine;
				strCode += "import android.app.AlertDialog;" + Environment.NewLine + "import android.content.DialogInterface;" + Environment.NewLine +
					"import android.support.v7.app.ActionBarActivity;" + Environment.NewLine + "import android.os.Bundle;" + Environment.NewLine +
					"import android.view.Menu;" + Environment.NewLine + "import android.view.MenuItem;" + Environment.NewLine +
					"import android.widget.ListView;" + Environment.NewLine + "import android.widget.Toast;" + Environment.NewLine +
					"import java.util.ArrayList;" + Environment.NewLine + "import java.util.HashMap;" + Environment.NewLine +
					"import java.util.List;" + Environment.NewLine + "public class " + strTableName + " extends ActionBarActivity {" + Environment.NewLine +
					"List<LV" + strTableName + "Item> lv" + strTableName + "Items = new ArrayList<LV" + strTableName + "Item>();" + Environment.NewLine +
					"InternetAsyncTask internetAsyncTask = new InternetAsyncTask();" + Environment.NewLine + "@Override" + Environment.NewLine +
					"protected void onCreate(Bundle savedInstanceState) {" + Environment.NewLine + "super.onCreate(savedInstanceState);" + Environment.NewLine +
					"setContentView(R.layout.activity_" + strTableName.ToLower() + ");" + Environment.NewLine + "load" + strTableName + "();" + Environment.NewLine + "}" + Environment.NewLine +
					"@Override" + Environment.NewLine + "public boolean onCreateOptionsMenu(Menu menu) {" + Environment.NewLine +
					"getMenuInflater().inflate(R.menu." + strTableName.ToLower() + ", menu);" + Environment.NewLine + "return true;" + Environment.NewLine +
					"}" + Environment.NewLine + "@Override" + Environment.NewLine + "public boolean onOptionsItemSelected(MenuItem item) {" + Environment.NewLine +
					"switch (item.getItemId()) {" + Environment.NewLine + "case R.id.action_settings:" + Environment.NewLine + "load" + strTableName + "();" +
					Environment.NewLine + "return true;" + Environment.NewLine + "}" + Environment.NewLine + "return super.onOptionsItemSelected(item);" +
					Environment.NewLine + "}" + Environment.NewLine + "private void load" + strTableName + "() {" + Environment.NewLine + "try {" + Environment.NewLine +
					"if (MainActivity.isOffline){" + Environment.NewLine + "loadOffline();" + Environment.NewLine + "}" + Environment.NewLine + "else{" + Environment.NewLine +
					"new AlertDialog.Builder(" + strTableName + ".this)" + Environment.NewLine + ".setIcon(R.drawable.loading)" + Environment.NewLine + ".setTitle(\"Downloading ...\")" +
					Environment.NewLine + ".setMessage(\"Download from Server?\")" + Environment.NewLine + ".setPositiveButton(\"No\", new DialogInterface.OnClickListener() {" +
					Environment.NewLine + "@Override" + Environment.NewLine + "public void onClick(DialogInterface dialogInterface, int i) {" + Environment.NewLine +
					"loadOffline();" + Environment.NewLine + "}" + Environment.NewLine + "})" + Environment.NewLine +
					".setNegativeButton(\"Yes\", new DialogInterface.OnClickListener() {" + Environment.NewLine + "@Override" + Environment.NewLine +
					"public void onClick(DialogInterface dialogInterface, int i) {" + Environment.NewLine + "loadOnline();" + Environment.NewLine +
					"}" + Environment.NewLine + "}).create().show();" + Environment.NewLine + "}" + Environment.NewLine + "} catch (Exception ex) {" + Environment.NewLine +
					"Toast.makeText(" + strTableName + ".this, \"Error in load" + strTableName + ": \" + ex.getMessage(), Toast.LENGTH_LONG).show();" + Environment.NewLine + "}" + Environment.NewLine +
					"}" + Environment.NewLine + "private void loadOffline() {" + Environment.NewLine + "ArrayList<HashMap<String, String>> all" + strTableName +
					" = MainActivity.dbTools.getAll" + strTableName + "();" + Environment.NewLine + "for (int i = 0; i < all" + strTableName + ".size(); i++) {" +
					Environment.NewLine + "lv" + strTableName + "Items.add(new LV" + strTableName + "Item(" + Environment.NewLine;
				for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "all" + strTableName + ".get(i).get(\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + "\")," + Environment.NewLine;
				strCode = strCode.Substring(0, strCode.Length - 3);
				strCode += "));" + Environment.NewLine + "}" + Environment.NewLine +
					"LV" + strTableName + "Adapter lv" + strTableName + "Adapter = new LV" + strTableName + "Adapter(" + strTableName + ".this, R.layout.lv_" + strTableName.ToLower() +
					"_item, lv" + strTableName + "Items);" + Environment.NewLine + "((ListView) findViewById(R.id.lst" + strTableName +
					")).setAdapter(lv" + strTableName + "Adapter);" + Environment.NewLine + "}" + Environment.NewLine + "private void loadOnline() {" + Environment.NewLine +
					"internetAsyncTask.execute(getString(R.string." + DbAccess.DbConn.Database + ") + \"AndroidAll" + strTableName + "\");" + Environment.NewLine +
					"internetAsyncTask.isDone();" + Environment.NewLine + "int totalColumns = " + (((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count - 1) + ", i = 0;" + Environment.NewLine +
					"MainActivity.dbTools.executeQuery(\"DELETE FROM " + strTableName + "\");" + Environment.NewLine + "while (i < (internetAsyncTask.strQueryResult.size() / (totalColumns + 1))) {" + Environment.NewLine +
					"lv" + strTableName + "Items.add(new LV" + strTableName + "Item(internetAsyncTask.strQueryResult.get(i + (i * totalColumns))," + Environment.NewLine;
				for (int i = 1; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "internetAsyncTask.strQueryResult.get(i + (i * totalColumns) + " + i.ToString() + ")," + Environment.NewLine;
				strCode = strCode.Substring(0, strCode.Length - 3);
				strCode += "));" + Environment.NewLine + "add" + strTableName + "(i, totalColumns);" + Environment.NewLine + "i++;" + Environment.NewLine + "}" + Environment.NewLine +
					"LV" + strTableName + "Adapter lv" + strTableName + "Adapter = new LV" + strTableName + "Adapter(" + strTableName + ".this, R.layout.lv_" + strTableName.ToLower() +
					"_item, lv" + strTableName + "Items);" + Environment.NewLine + "((ListView) findViewById(R.id.lst" + strTableName + ")).setAdapter(lv" + strTableName +
					"Adapter);" + Environment.NewLine + "}" + Environment.NewLine + "private void add" + strTableName + "(int i, int totalColumns)  {" + Environment.NewLine +
					"HashMap<String, String> hashMap = new HashMap<String, String>();" + Environment.NewLine;
				strCode += "hashMap.put(\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[0].HeaderText + "\",internetAsyncTask.strQueryResult.get(i + (i * totalColumns)));" + Environment.NewLine;
				for (int i = 1; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "hashMap.put(\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText +
						"\", internetAsyncTask.strQueryResult.get(i + (i * totalColumns) + " + i.ToString() + "));" + Environment.NewLine;
				strCode += "MainActivity.dbTools.insert" + strTableName + "(hashMap);" + Environment.NewLine + "}" + Environment.NewLine + "}" + Environment.NewLine;
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		public static void ListViewItemClass(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\LV" + strTableName + "Item.java");
				string strCode = "package com.satech.satechportal;" + Environment.NewLine +
				"import java.io.Serializable;" + Environment.NewLine +
				"public class LV" + strTableName + "Item implements Serializable {" + Environment.NewLine + "public String strMessage = \"\", ";
				for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "str" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + ", ";
				strCode = strCode.Substring(0, strCode.Length - 2) + ";" + Environment.NewLine + "public LV" + strTableName + "Item(";
				for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "String str" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + ", ";
				strCode = strCode.Substring(0, strCode.Length - 2);
				strCode += ") {" + Environment.NewLine + "this.strMessage = str" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[0].HeaderText +
					" + \" : \" + str" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[1].HeaderText + ";" + Environment.NewLine;
				for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "this.str" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + " = str" +
						((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + ";" + Environment.NewLine;
				strCode += "}" + Environment.NewLine + "}";
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		public static void ListViewAdapterClass(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\LV" + strTableName + "Adapter.java");
				string strCode = "package com.satech.satechportal;" + Environment.NewLine +
					"import android.app.Activity;" + Environment.NewLine +
					"import android.app.AlertDialog;" + Environment.NewLine +
					"import android.content.Context;" + Environment.NewLine +
					"import android.content.DialogInterface;" + Environment.NewLine +
					"import android.graphics.Color;" + Environment.NewLine +
					"import android.view.LayoutInflater;" + Environment.NewLine +
					"import android.view.View;" + Environment.NewLine +
					"import android.view.ViewGroup;" + Environment.NewLine +
					"import android.widget.ArrayAdapter;" + Environment.NewLine +
					"import android.widget.TextView;" + Environment.NewLine +
					"import java.util.List;" + Environment.NewLine +
					"public class LV" + strTableName + "Adapter extends ArrayAdapter<LV" + strTableName + "Item> {" + Environment.NewLine +
					"private List<LV" + strTableName + "Item> items;" + Environment.NewLine +
					"private int layoutResourceId;" + Environment.NewLine +
					"private Context context;" + Environment.NewLine +
					"public LV" + strTableName + "Adapter(Context context, int layoutResourceId, List<LV" + strTableName + "Item> items) {" + Environment.NewLine +
					"super(context, layoutResourceId, items);" + Environment.NewLine +
					"this.layoutResourceId = layoutResourceId;" + Environment.NewLine +
					"this.context = context;" + Environment.NewLine +
					"this.items = items;" + Environment.NewLine +
					"}" + Environment.NewLine +
					"@Override" + Environment.NewLine +
					"public View getView(final int position, View convertView, ViewGroup parent) {" + Environment.NewLine +
					"LayoutInflater inflater = ((Activity) context).getLayoutInflater();" + Environment.NewLine +
					"convertView = inflater.inflate(layoutResourceId, parent, false);" + Environment.NewLine +
					"final LV" + strTableName + "Item lvItem = items.get(position);" + Environment.NewLine +
					"TextView lvText = (TextView) convertView.findViewById(R.id.lv" + strTableName + "Text);" + Environment.NewLine +
					"lvText.setTextColor(Color.WHITE);" + Environment.NewLine +
					"lvText.setTextSize(17);" + Environment.NewLine +
					"lvText.setOnClickListener(new View.OnClickListener() {" + Environment.NewLine +
					"@Override" + Environment.NewLine +
					"public void onClick(View view) {" + Environment.NewLine +
					"TextView textView = (TextView) view;" + Environment.NewLine +
					"new AlertDialog.Builder(context)" + Environment.NewLine +
					".setTitle(((LV" + strTableName + "Item) textView.getTag()).strMessage.toString())" + Environment.NewLine + ".setMessage(";
				for (int i = 0; i < ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns.Count; i++)
					strCode += "\"" + ((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + " : \" + ((LV" + strTableName + "Item) textView.getTag()).str" +
						((frmTableViewer)General.mdiObject.ActiveMdiChild).DGV.Columns[i].HeaderText + ".toString() + \"\\n\" +" + Environment.NewLine;
				strCode = strCode.Substring(0, strCode.Length - 11) + ")" + Environment.NewLine +
				".setPositiveButton(\"Close\", new DialogInterface.OnClickListener() {" + Environment.NewLine +
				"@Override" + Environment.NewLine +
				"public void onClick(DialogInterface dialogInterface, int i) {" + Environment.NewLine +
				"}" + Environment.NewLine +
				"}).create().show();" + Environment.NewLine +
				"}" + Environment.NewLine +
				"});" + Environment.NewLine +
				"lvText.setText(lvItem.strMessage);" + Environment.NewLine +
				"lvText.setTag(lvItem);" + Environment.NewLine +
				"return convertView;" + Environment.NewLine +
				"}" + Environment.NewLine +
				"}";
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		public static void MenuXML(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\" + strTableName.ToLower() + ".xml");
				string strCode = "<menu xmlns:android=\"http://schemas.android.com/apk/res/android\"" + Environment.NewLine +
					"xmlns:app=\"http://schemas.android.com/apk/res-auto\"" + Environment.NewLine +
					"xmlns:tools=\"http://schemas.android.com/tools\"" + Environment.NewLine +
					"tools:context=\"." + strTableName + "\" >" + Environment.NewLine +
					"<item android:id=\"@+id/action_settings\"" + Environment.NewLine +
					"android:title=\"Download from Server\"" + Environment.NewLine +
					"android:orderInCategory=\"100\"" + Environment.NewLine +
					"app:showAsAction=\"never\" />" + Environment.NewLine +
					"</menu>";
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		public static void LayoutXML(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\activity_" + strTableName.ToLower() + ".xml");
				string strCode = "<FrameLayout xmlns:android=\"http://schemas.android.com/apk/res/android\"" + Environment.NewLine +
					"xmlns:tools=\"http://schemas.android.com/tools\"" + Environment.NewLine +
					"android:id=\"@+id/container\"" + Environment.NewLine +
					"android:layout_width=\"match_parent\"" + Environment.NewLine +
					"android:layout_height=\"match_parent\"" + Environment.NewLine +
					"tools:context=\"." + strTableName + "\"" + Environment.NewLine +
					"tools:ignore=\"MergeRootFrame\"" + Environment.NewLine +
					"android:background=\"@drawable/wp1\">" + Environment.NewLine +
					"<ListView" + Environment.NewLine +
					"android:layout_width=\"fill_parent\"" + Environment.NewLine +
					"android:layout_height=\"fill_parent\"" + Environment.NewLine +
					"android:id=\"@+id/lst" + strTableName + "\"" + Environment.NewLine +
					"android:layout_marginTop=\"70dp\"" + Environment.NewLine +
					"android:layout_marginBottom=\"60dp\"" + Environment.NewLine +
					"android:layout_marginLeft=\"10dp\"" + Environment.NewLine +
					"android:layout_marginRight=\"10dp\"" + Environment.NewLine +
					"/>" + Environment.NewLine +
					"</FrameLayout>";
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		public static void ListViewItemXML(string strPath)
		{
			try
			{
				if (!Directory.Exists(strPath)) Directory.CreateDirectory(strPath);
				string strTableName = ((frmTableViewer)General.mdiObject.ActiveMdiChild).Text.Replace("DATA TABLE", "").Trim().Replace("[", "").Replace("]", "");
				StreamWriter objStreamWriter = new StreamWriter(strPath + "\\lv_" + strTableName.ToLower() + "_item.xml");
				string strCode = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine +
					"<LinearLayout xmlns:android=\"http://schemas.android.com/apk/res/android\"" + Environment.NewLine +
					"android:layout_width=\"fill_parent\"" + Environment.NewLine +
					"android:layout_height=\"fill_parent\"" + Environment.NewLine +
					"android:orientation=\"horizontal\">" + Environment.NewLine +
					"<TextView" + Environment.NewLine +
					"android:layout_marginTop=\"7dp\"" + Environment.NewLine +
					"android:layout_marginBottom=\"7dp\"" + Environment.NewLine +
					"android:id=\"@+id/lv" + strTableName + "Text\"" + Environment.NewLine +
					"android:layout_width=\"0sp\"" + Environment.NewLine +
					"android:layout_height=\"fill_parent\"" + Environment.NewLine +
					"android:layout_weight=\"2\"" + Environment.NewLine +
					"android:gravity=\"center_vertical\"" + Environment.NewLine +
					"android:hint=\"Hints\"" + Environment.NewLine +
					"android:textAppearance=\"?android:attr/textAppearanceSmall\"" + Environment.NewLine +
					"android:onClick=\"lvText_Click\" />" + Environment.NewLine +
					"</LinearLayout>";
				objStreamWriter.Write(strCode);
				objStreamWriter.Close();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + "\n" + "Error Occur During javaClassToolStripMenuItem_Click() Execution!\nSystem Exception: " + ex.Message);
			}
		}
		#endregion

		#region Database Releted
		private static bool CheckNumber(Item objItem)
		{
			return objItem.m_sValue.Equals("MONEY")
								|| objItem.m_sValue.Equals("INT")
								|| objItem.m_sValue.Equals("BIGINT")
								|| objItem.m_sValue.Equals("NUMERIC")
								;
		}
		private static bool CheckDecimal(Item objItem)
		{
			return objItem.m_sValue.Equals("DECIMAL")
								|| objItem.m_sValue.Equals("FLOAT")
								;
		}
		private static bool CheckText(Item objItem)
		{
			return objItem.m_sValue.Equals("VARCHAR")
									|| objItem.m_sValue.Equals("BINARY")
									|| objItem.m_sValue.Equals("IMAGE")
									|| objItem.m_sValue.Equals("TEXT")
									|| objItem.m_sValue.Equals("NVARCHAR")
									|| objItem.m_sValue.Equals("UNIQUEIDENTIFIER")
									|| objItem.m_sValue.Equals("NTEXT")
									|| objItem.m_sValue.Equals("CHAR")
									|| objItem.m_sValue.Equals("NCHAR")
									;
		}
		public static string GetPrefix(Item objItem)
		{
			return (objItem.m_sValue.Equals("DATETIME")) ? "dt" : (objItem.m_sValue.Equals("BIT") ? "cmb" : "txt");
		}
		#endregion
	}

	#region Other Classes

	public class General
	{
		/// <summary>
		/// Parent Mdi
		/// </summary>
		public static mainMdi mdiObject;
		public static DataSet DS;
		public static string strUserName = "Sajjad";
		public General()
		{

		}
		public static string GetSQLServerDataType(Type type)
		{
			switch (type.ToString())
			{
				case "System.Int32": return "INT";
				case "System.DateTime": return "DATETIME";
				case "System.String": return "TEXT";
				case "System.Int64": return "BIGINT";
				case "System.Decimal": return "DECIMAL(18,2)";
				case "System.Boolean": return "BIT";
				case "System.Guid": return "UNIQUEIDENTIFIER";
				case "4": return "NUMERIC(18,0)";
				case "6": return "FLOAT";
				case "8": return "NTEXT";
				case "13": return "VARCHAR";
				case "9": return "NVARCHAR";
				case "10": return "CHAR";
				case "11": return "NCHAR";
			}
			return "";
		}
	}

	public class DbAccess
	{
		public static SqlConnection DbConn = new SqlConnection();
		private static SqlDataAdapter DbAdapter = new SqlDataAdapter();
		private static SqlCommand DbCommand = new SqlCommand();
		public static SqlTransaction DbTran;
		private static string strConnString;

		public static void setConnString(string strConn)
		{
			try
			{
				strConnString = strConn;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static string getConnString()
		{
			try
			{
				return strConnString;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static int createConn()
		{
			try
			{
				if (DbConn.State == ConnectionState.Open)
				{
					return Convert.ToInt32(DbConn.State);
				}
				else
				{
					DbConn.ConnectionString = strConnString;
					DbConn.Open();
					//Added by Mustehsan on 8 march 2008
					//Gives rights to Domain User
					//Committed By Ashraf 08-Mar-2008
					//DataAccessLayer.DbAccess.executeQuery("declare @pasword varchar(20) select @pasword = domain_user_schema.get_password('x') EXEC sp_setapprole 'Domain_User_App_Role', @pasword, 'none'");
					//End of Change by Mustehsan
					return Convert.ToInt32(DbConn.State);
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void closeConnection()
		{
			try
			{
				if (DbConn.State != 0)
					DbConn.Close();
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		public static void beginTrans()
		{
			try
			{
				if (DbTran == null)
				{
					if (DbConn.State == 0)
					{
						createConn();
						DbTran = DbConn.BeginTransaction();
						DbAdapter.SelectCommand.Transaction = DbTran;
					}
					else
					{
						DbTran = DbConn.BeginTransaction();
						DbAdapter.SelectCommand.Transaction = DbTran;
					}
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		public static void commitTrans()
		{
			try
			{
				if (DbTran != null)
				{
					DbTran.Commit();
					DbTran = null;
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static void rollbackTrans()
		{
			try
			{
				if (DbTran != null)
				{
					DbTran.Rollback();
					DbTran = null;
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Fills the Dataset dset and its Table tblname via stored procedure provided as spName arguement.Takes Parameters as param
		/// </summary>
		/// <param name="dSet"></param>
		/// <param name="spName"></param>
		/// <param name="param"></param>
		/// <param name="tblName"></param>
		public static void selectStoredProcedure(DataSet dSet, string spName, Hashtable param, string tblName)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}

				//// dbcommmnad's parameters should be clear as if used in any pervious function
				DbCommand.Parameters.Clear();
				////
				DbCommand.Connection = DbConn;
				DbCommand.CommandText = spName;
				DbCommand.CommandType = CommandType.StoredProcedure;
				foreach (string para in param.Keys)
				{
					DbCommand.Parameters.AddWithValue(para, param[para]);
				}

				DbAdapter.SelectCommand = (DbCommand);
				DbAdapter.Fill(dSet, tblName);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Fills the Dataset dset and its Table tblname via stored procedure provided as spName arguement.
		/// </summary>
		/// <param name="dSet"></param>
		/// <param name="spName"></param>
		/// <param name="tblName"></param>

		public static void selectStoredProcedure(DataSet dSet, string spName, string tblName)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				DbCommand.Parameters.Clear();
				DbCommand.Connection = DbConn;
				DbCommand.CommandText = spName;
				DbCommand.CommandType = CommandType.StoredProcedure;
				DbAdapter.SelectCommand = (DbCommand);
				DbAdapter.Fill(dSet, tblName);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Fills the Dataset dset and its Table tblName with the query arguement provided
		/// </summary>
		/// <param name="dSet"></param>
		/// <param name="query"></param>
		/// <param name="tblName"></param>
		public static void selectQuery(DataSet dSet, string query, string tblName)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				/*Added by Ramzan Sikandar 10-25-2007*/
				DbCommand.Parameters.Clear();

				DbCommand.Connection = DbConn;
				DbCommand.CommandText = query;
				DbCommand.CommandType = CommandType.Text;
				DbCommand.CommandTimeout = 0;
				DbAdapter = new SqlDataAdapter(DbCommand);

				DbAdapter.Fill(dSet, tblName);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Runs DML's provided as the query arguement.
		/// </summary>
		/// <param name="query"></param>
		/// <returns></returns>
		public static int executeQuery(string query)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				/*Added by Ramzan Sikandar 10-25-2007*/
				DbCommand.Parameters.Clear();
				DbCommand.Connection = DbConn;
				DbCommand.CommandText = query;
				DbCommand.CommandType = CommandType.Text;
				return DbCommand.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Runs the DML stored procedure provided as spName with the paramters provided as param 
		/// </summary>
		/// <param name="spName"></param>
		/// <param name="param"></param>
		/// <returns></returns>
		public static int executeStoredProcedure(string spName, Hashtable param)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				DbCommand.Parameters.Clear();
				DbCommand.Connection = DbConn;
				DbCommand.CommandText = spName;
				DbCommand.CommandType = CommandType.StoredProcedure;
				foreach (string para in param.Keys)
				{
					DbCommand.Parameters.AddWithValue(para, param[para]);
				}
				DbCommand.ExecuteNonQuery();
				return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		/// <summary>
		/// Updates the Database With the changes provided in the Dataset dSet
		/// </summary>
		/// <param name="dSet"></param>
		/// <param name="tblName"></param>
		/// <returns></returns>
		public static int executeDataSet(DataSet dSet, string tblName, string strSelectSql)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				DbAdapter.SelectCommand.CommandText = strSelectSql;
				DbAdapter.SelectCommand.CommandType = CommandType.Text;
				SqlCommandBuilder DbCommandBuilder = new SqlCommandBuilder(DbAdapter);

				SqlCommand cmdInsert = DbCommandBuilder.GetInsertCommand();
				SqlCommand cmdDelete = DbCommandBuilder.GetDeleteCommand();
				SqlCommand cmdUpdate = DbCommandBuilder.GetUpdateCommand();

				DbCommandBuilder.ConflictOption = ConflictOption.OverwriteChanges;
				return DbAdapter.Update(dSet, tblName);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Created by   : Saqib Hanif
		// Created Date : 30-Aug-2006
		// Function to get a single column value without using dataset
		// Function returns the value as a string
		public static string GetColumnValue(string Query)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				/*Added by Ramzan Sikandar 10-25-2007*/
				DbCommand.Parameters.Clear();

				DbCommand.Connection = DbConn;
				DbCommand.CommandType = CommandType.Text;
				DbCommand.CommandText = Query;
				object objResult = DbCommand.ExecuteScalar();
				if (objResult == null)
				{
					return "";
				}
				if (objResult == System.DBNull.Value)
				{
					return "";
				}
				else
				{
					return Convert.ToString(objResult);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static SqlDataReader eligibility_Reader(string Query)
		{
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				/*Added by Ramzan Sikandar 10-25-2007*/
				DbCommand.Parameters.Clear();
				DbCommand.Connection = DbConn;
				DbCommand.CommandType = CommandType.Text;
				DbCommand.CommandText = Query;

				return DbCommand.ExecuteReader();

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static SqlDataReader selectEligibilityProcedure(SqlCommand DbCommand, string spName)
		{
			SqlDataReader dtReader;
			try
			{
				if (DbConn.State == 0)
				{
					createConn();
				}
				/*Added by Ramzan Sikandar 10-25-2007*/

				DbCommand.Connection = DbConn;
				DbCommand.CommandText = spName;
				DbCommand.CommandType = CommandType.StoredProcedure;
				dtReader = DbCommand.ExecuteReader();
				return dtReader;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		//Added by Adeel Shahid on 22 January, 2009 for the changes of 3.2
		public static void FillLocalTable(DataTable tblName, string query)
		{
			SqlDataAdapter DbAdapter = new SqlDataAdapter();
			SqlCommand DbCommand = new SqlCommand();
			try
			{
				lock (DbConn)
				{
					if (DbConn.State == 0)
					{
						createConn();
					}
					DbCommand.Connection = DbConn;
					DbCommand.CommandText = query;
					DbCommand.CommandType = CommandType.Text;
					DbAdapter.SelectCommand = DbCommand;
					DbAdapter.Fill(tblName);

					DbAdapter.Dispose();
					DbCommand.Dispose();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		//End change by Adeel Shahid on 22 January, 2009 for the changes of 3.2

	}

	public class Item
	{
		public int m_nValue;
		public long m_lValue;
		public string m_sValue;
		public string m_Display;
		public double m_dValue;
		public Item(int Value, string Display)
		{
			m_nValue = Value;
			m_Display = Display;
		}

		public Item(long Value, string Display)
		{
			m_lValue = Value;
			m_Display = Display;
		}

		public Item(string Value, string Display)
		{
			m_sValue = Value;
			m_Display = Display;
		}
		public Item(double Value, int Count, string Max)
		{
			m_dValue = Value;
			m_nValue = Count;
			m_sValue = Max;
		}
		public string Display
		{
			get { return m_Display; }
		}

		public int nValue
		{
			get { return m_nValue; }
		}
		public long lValue
		{
			get { return m_lValue; }
		}
		public string sValue
		{
			get { return m_sValue; }
		}
		public double dValue
		{
			get { return m_dValue; }
		}
	}

	#endregion
}