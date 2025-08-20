using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using DiaConst;
using DiaService;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

public class HandlerExport : DataHandlerAuth
{
	public override void ProcessRequest(HttpContext context)
	{
		string pathInfo = context.Request.PathInfo;
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value);
		if (text == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		if (string.Compare(pathInfo, "/InternalTag", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ExportInnerTags(context);
		}
		else if (string.Compare(pathInfo, "/Calendar", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ExportCalendar(context);
		}
		else if (string.Compare(pathInfo, "/BasicQuery", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ExportBasicQueryReport(context);
		}
		else if (string.Compare(pathInfo, "/DIAE_carbon", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ExportCarbon(context);
		}
		else if (string.Compare(pathInfo, "/AFDDRule", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ExportAFDDRule(context, text);
		}
	}

	private static void ExportBasicQueryReport(HttpContext context)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		string pJsonString = context.Request.Form["data"] ?? string.Empty;
		string text = context.Request.QueryString["withChart"] ?? string.Empty;
		string text2 = context.Request.QueryString["withStatistics"] ?? string.Empty;
		string text3 = context.Request.QueryString["withData"] ?? string.Empty;
		if (text != "" && text != "0" && text != "1")
		{
			throw new Exception("parameter is invalid!!");
		}
		if (text2 != "" && text2 != "0" && text2 != "1")
		{
			throw new Exception("parameter is invalid!!");
		}
		if (text3 != "" && text3 != "0" && text3 != "1")
		{
			throw new Exception("parameter is invalid!!");
		}
		ChartDownloadMultiModel val = DataHandlerCommon.ConvertToJsonObject<ChartDownloadMultiModel>(pJsonString);
		string arg = val.fileName + ".xlsx";
		IWorkbook val2 = (IWorkbook)new XSSFWorkbook();
		try
		{
			val2 = ExportHistoryMultiTagsService.GetExportWorkbook(val, text == "1", text2 == "1", text3 == "1");
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				val2.Write((Stream)memoryStream);
				buffer = memoryStream.ToArray();
				memoryStream.Close();
			}
			context.Response.Clear();
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.AddHeader("content-disposition", $"attachment; filename={arg}");
			context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			context.Response.BinaryWrite(buffer);
		}
		catch (SqlException)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Something Wrong with DB.");
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
		}
		finally
		{
			val2.Close();
			context.Response.End();
		}
	}

	private static void ExportCalendar(HttpContext context)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		string text = context.Request.QueryString["type"] ?? string.Empty;
		string text2 = context.Request.QueryString["cid"] ?? string.Empty;
		string text3 = context.Request.QueryString["year"] ?? string.Empty;
		string lang = context.Request.QueryString["lang"] ?? string.Empty;
		int result = 0;
		if (!int.TryParse(text3, out result))
		{
			context.Response.StatusCode = 500;
			context.Response.Write(DaoConst.invalidParameter);
			context.Response.End();
		}
		if (!int.TryParse(text, out result))
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
			context.Response.End();
		}
		if (!int.TryParse(text2, out result))
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
			context.Response.End();
		}
		IWorkbook val = (IWorkbook)new XSSFWorkbook();
		try
		{
			val = ExportCalendarService.GetExportWorkbook(text, text2, text3, lang);
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				val.Write((Stream)memoryStream);
				buffer = memoryStream.ToArray();
				memoryStream.Close();
			}
			context.Response.Clear();
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "DiaeInternalCalendar.xlsx"));
			context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			context.Response.BinaryWrite(buffer);
		}
		catch (SqlException)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Something Wrong with DB.");
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
		}
		finally
		{
			val.Close();
			context.Response.End();
		}
	}

	private static void ExportCarbon(HttpContext context)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		string lang = context.Request.QueryString["lang"] ?? string.Empty;
		DIAE_carbonQbeModel val = new DIAE_carbonQbeModel();
		((GenericQbeModel)val).Lang = lang;
		IWorkbook val2 = (IWorkbook)new XSSFWorkbook();
		try
		{
			val2 = ExportCarbonService.GetExportWorkbook(val);
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				val2.Write((Stream)memoryStream);
				buffer = memoryStream.ToArray();
				memoryStream.Close();
			}
			context.Response.Clear();
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "DiaeCarbon.xlsx"));
			context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			context.Response.BinaryWrite(buffer);
		}
		catch (SqlException)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Something Wrong with DB.");
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
		}
		finally
		{
			val2.Close();
			context.Response.End();
		}
	}

	private static void ExportAFDDRule(HttpContext context, string user)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		string pJsonString = context.Request.Form["AFDDData"] ?? string.Empty;
		string lang = context.Request.QueryString["lang"] ?? string.Empty;
		AFDDRuleMapModel val = DataHandlerCommon.ConvertToJsonObject<AFDDRuleMapModel>(pJsonString);
		IWorkbook val2 = (IWorkbook)new XSSFWorkbook();
		try
		{
			val2 = ExportAFDDRulesService.GetExportWorkbook(val.tags, lang, user);
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				val2.Write((Stream)memoryStream);
				buffer = memoryStream.ToArray();
				memoryStream.Close();
			}
			context.Response.Clear();
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "DiaeAFDDRules.xlsx"));
			context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			context.Response.BinaryWrite(buffer);
		}
		catch (SqlException)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Something Wrong with DB.");
		}
		catch (Exception ex2)
		{
			ex2.Message.ToString();
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
		}
		finally
		{
			val2.Close();
			context.Response.End();
		}
	}

	private static void ExportInnerTags(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		IWorkbook val = (IWorkbook)new XSSFWorkbook();
		try
		{
			val = ExportInternalTagService.GetExportWorkbook();
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				val.Write((Stream)memoryStream);
				buffer = memoryStream.ToArray();
				memoryStream.Close();
			}
			context.Response.Clear();
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "DiaeInternalTags.xlsx"));
			context.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
			context.Response.BinaryWrite(buffer);
		}
		catch (SqlException)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Something Wrong with DB.");
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
			context.Response.Write("Sry, something went wrong.");
		}
		finally
		{
			val.Close();
			context.Response.End();
		}
	}
}
