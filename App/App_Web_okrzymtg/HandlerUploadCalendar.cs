using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using DiaBespokeException;
using DiaConst;
using DiaService;
using Lib.Domain.MessageModels;

public class HandlerUploadCalendar : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		string text = context.Request.QueryString["csrftoken"];
		if (HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value != text)
		{
			context.Response.Write("csrf token invalid");
			context.Response.End();
			return;
		}
		string obj = context.Request.QueryString["token"] ?? string.Empty;
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string value = HttpContext.Current.Request.Cookies.Get("token").Value;
		if (obj != value)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		if (DataHandlerCommon.tokenToUser(value) == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string strA = context.Request.Form["ttype"] ?? string.Empty;
		HttpFileCollection files = context.Request.Files;
		if (string.Compare(strA, "calendar", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return;
		}
		ErrorMessageModel val = new ErrorMessageModel();
		val.error = "";
		val.msg = "";
		val.PageId = "";
		string text2 = ConfigurationManager.AppSettings["APPath"];
		string lang = context.Request.Form["lang"] ?? "en-us";
		string text3 = "xlsx|xls|XLSX|XLS";
		string value2 = Path.GetExtension(files[0].FileName).Replace(".", "");
		if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
		{
			if (!text3.Split('|').Contains(value2))
			{
				throw new Exception(" Invalid extension");
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			try
			{
				string user = context.Request.Form["id"];
				string extension = Path.GetExtension(files[0].FileName);
				string path = "InnerCalendarImport" + extension;
				string text4 = Path.Combine(text2 + "UploadFile\\", path);
				files[0].SaveAs(text4);
				((IImportService)new ImportCalendarService(text4)).Import(user, lang);
			}
			catch (NullReferenceException ex)
			{
				context.Response.StatusCode = 400;
				val.error = ex.Message;
			}
			catch (CaleImportException ex2)
			{
				context.Response.StatusCode = 400;
				val.error = ex2.ClientMessage;
			}
			catch (Exception ex3)
			{
				context.Response.StatusCode = 500;
				val.error = ex3.Message;
			}
		}
		_DecorateContext(context, DataHandlerCommon.ConvertToJsonString(val));
	}

	private void _DecorateContext(HttpContext context, string responseWrite)
	{
		context.Response.Write(responseWrite);
		context.Response.End();
	}
}
