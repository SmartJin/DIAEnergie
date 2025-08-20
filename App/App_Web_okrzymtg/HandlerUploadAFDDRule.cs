using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using DiaBespokeException;
using DiaConst;
using DiaService;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class HandlerUploadAFDDRule : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		HttpFileCollection files = context.Request.Files;
		if (context.Request.QueryString["token"] != null)
		{
		}
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value);
		if (text == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		ErrorMessageModel val = new ErrorMessageModel();
		if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
		{
			if (!Enumerable.Contains(value: Path.GetExtension(files[0].FileName).Replace(".", ""), source: "xlsx|xls|XLSX|XLS".Split('|')))
			{
				throw new Exception(" Invalid extension");
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
		}
		val.error = "";
		val.msg = "";
		val.PageId = "";
		string text2 = ConfigurationManager.AppSettings["APPath"];
		_ = context.Request.Form["lang"];
		if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
		{
			try
			{
				string extension = Path.GetExtension(files[0].FileName);
				string path = "AFDDRules_" + DateTime.Now.Millisecond + extension;
				string text3 = Path.Combine(text2 + "UploadFile\\", path);
				files[0].SaveAs(text3);
				IEnumerable<AFDDRuleMapModels> pValue = new ImportAFDDRulesService(text3).Import(text);
				val.PageId = DataHandlerCommon.ConvertToJsonString(pValue);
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
		context.Response.Write(DataHandlerCommon.ConvertToJsonString(DataHandlerCommon.ConvertToJsonString(val)));
		context.Response.End();
	}
}
