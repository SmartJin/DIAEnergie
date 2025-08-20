using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;

public class DownloadWL : Page, IRequiresSessionState
{
	private string ConnectionStringConfig = ConfigurationManager.ConnectionStrings["Constr1"].ConnectionString;

	protected GridView GridView1;

	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		string strSQL = "select wlid,cty,cd,enm,tcnm,scnm from wl order by wlid  ";
		DataTable dataSource = ADODB_POSTGRE.OpenDataTable(ConnectionStringConfig, strSQL);
		GridView1.DataSource = dataSource;
		GridView1.DataBind();
		ExportToExcel("WL_IN.xls", GridView1);
	}

	protected void ExportToExcel(string fileName, GridView gv)
	{
		base.Response.Clear();
		base.Response.Charset = "GB2312";
		base.Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
		base.Response.ContentType = "application/ms-excel";
		using TextWriter textWriter = new StringWriter();
		using HtmlTextWriter writer = new HtmlTextWriter(textWriter);
		Table table = new Table();
		table.GridLines = gv.GridLines;
		if (gv.HeaderRow != null)
		{
			PrepareControlForExport(gv.HeaderRow);
			table.Rows.Add(gv.HeaderRow);
		}
		foreach (GridViewRow row in gv.Rows)
		{
			PrepareControlForExport(row);
			table.Rows.Add(row);
		}
		if (gv.FooterRow != null)
		{
			PrepareControlForExport(gv.FooterRow);
			table.Rows.Add(gv.FooterRow);
		}
		table.RenderControl(writer);
		base.Response.Write(textWriter.ToString());
		base.Response.End();
	}

	private void PrepareControlForExport(Control control)
	{
		for (int i = 0; i < control.Controls.Count; i++)
		{
			Control control2 = control.Controls[i];
			if (control2 is LinkButton)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as LinkButton).Text));
			}
			else if (control2 is ImageButton)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as ImageButton).AlternateText));
			}
			else if (control2 is HyperLink)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as HyperLink).Text));
			}
			else if (control2 is DropDownList)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as DropDownList).SelectedItem.Text));
			}
			else if (control2 is CheckBox)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as CheckBox).Checked ? "True" : "False"));
			}
			else if (control2 is Button)
			{
				control.Controls.Remove(control2);
				control.Controls.AddAt(i, new LiteralControl((control2 as Button).Text));
			}
			if (control2.HasControls())
			{
				PrepareControlForExport(control2);
			}
		}
	}

	protected void ExportToCSV(string fileName, GridView gv)
	{
		base.Response.Clear();
		base.Response.Buffer = true;
		base.Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
		base.Response.Charset = "";
		base.Response.ContentType = "application/text";
		gv.AllowPaging = false;
		gv.DataBind();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < GridView1.Columns.Count; i++)
		{
			stringBuilder.Append(gv.Columns[i].HeaderText + ",");
		}
		stringBuilder.Append("\r\n");
		for (int j = 0; j < gv.Rows.Count; j++)
		{
			for (int k = 0; k < gv.Columns.Count; k++)
			{
				stringBuilder.Append(gv.Rows[j].Cells[k].Text + ",");
			}
			stringBuilder.Append("\r\n");
		}
		base.Response.Output.Write(stringBuilder.ToString());
		base.Response.Flush();
		base.Response.End();
	}
}
