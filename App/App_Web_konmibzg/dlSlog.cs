using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using ASP;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using OfficeOpenXml;
using OfficeOpenXml.Style;

public class dlSlog : Page, IRequiresSessionState
{
	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		string text = HttpContext.Current.Request.QueryString["pType"] ?? string.Empty;
		string pJsonString = HttpContext.Current.Request.QueryString["pObject"];
		string pLang = HttpContext.Current.Request.QueryString["pLang"] ?? string.Empty;
		DataTable dataTable = new DataTable();
		int pTotal = 0;
		if (text == "Event_Sys")
		{
			DIAE_slogQbeModel obj = DataHandlerCommon.ConvertToJsonObject<DIAE_slogQbeModel>(pJsonString);
			((GenericQbeModel)obj).OrderBy = "msg";
			IEnumerable<DIAE_slogMapModel> collectionby = DIAE_slogSQLRepository.GetCollectionby(obj, pLang, out pTotal);
			if (collectionby.Count() > 0)
			{
				dataTable = DataHandlerCommon.LinqQueryToDataTable(collectionby);
			}
		}
		else if (text == "Event_Alm")
		{
			string text2 = "";
			DIAE_astQbeModel obj2 = DataHandlerCommon.ConvertToJsonObject<DIAE_astQbeModel>(pJsonString);
			((GenericQbeModel)obj2).OrderBy = "eqnm";
			IEnumerable<DIAE_astMapModel> collectionby2 = DIAE_astSQLRepository.GetCollectionby(obj2, pLang, out pTotal);
			IList<DIAE_astMapModel> list = new List<DIAE_astMapModel>();
			if (collectionby2 != null)
			{
				foreach (DIAE_astMapModel item in collectionby2)
				{
					text2 = DataHandlerCommon._GetXMLNode(text + ".htm.xml", "Lev" + item.tp, pLang);
					item.tpnm = text2;
					list.Add(item);
				}
				dataTable = DataHandlerCommon.LinqQueryToDataTable(list);
			}
		}
		if (dataTable.Rows.Count > 0)
		{
			ExportExcel("Information" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx", dataTable, pLang, text);
		}
		else
		{
			base.Response.End();
		}
	}

	private void ExportExcel(string pFile, DataTable pCollection, string pLang, string pProg)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		ExcelPackage val = new ExcelPackage();
		ExcelWorksheet val2 = val.Workbook.Worksheets.Add("Content");
		if (pCollection.Columns.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < pCollection.Columns.Count; i++)
		{
			ExcelRange obj = val2.Cells[1, i + 1];
			ExcelFill fill = ((ExcelRangeBase)obj).Style.Fill;
			fill.PatternType = (ExcelFillStyle)1;
			fill.BackgroundColor.SetColor(Color.LightBlue);
			_ = ((ExcelRangeBase)obj).Style.HorizontalAlignment;
			((ExcelRangeBase)val2.Cells[1, i + 1]).AutoFitColumns();
			val2.Column(i + 1).Style.Locked = true;
			string pNode = "grid_" + pCollection.Columns[i].ColumnName + "_Text";
			string text = DataHandlerCommon._GetXMLNode(pProg + ".htm.xml", pNode, pLang);
			if (text == "")
			{
				val2.Column(i + 1).Hidden = true;
			}
			((ExcelRangeBase)val2.Cells[1, i + 1]).Value = text;
		}
		val2.View.FreezePanes(2, 1);
		for (int j = 0; j <= pCollection.Rows.Count - 1; j++)
		{
			for (int k = 0; k < pCollection.Columns.Count; k++)
			{
				((ExcelRangeBase)val2.Cells[j + 2, k + 1]).Value = pCollection.Rows[j][k].ToString();
			}
		}
		base.Response.Clear();
		base.Response.AddHeader("content-disposition", "attachment; filename=" + pFile);
		base.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		base.Response.BinaryWrite(val.GetAsByteArray());
		base.Response.End();
	}
}
