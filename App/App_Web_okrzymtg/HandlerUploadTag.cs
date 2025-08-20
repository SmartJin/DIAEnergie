using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using DiaBespokeException;
using DiaConst;
using DiaService;
using Lib.Domain.MessageModels;

public class HandlerUploadTag : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		new MessageModel();
		string obj = context.Request.QueryString["token"] ?? string.Empty;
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
		string text = "xlsx|xls|XLSX|XLS";
		string value2 = Path.GetExtension(files[0].FileName).Replace(".", "");
		if (string.Compare(strA, "innertag", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ErrorMessageModel val = new ErrorMessageModel();
			val.error = "";
			val.msg = "";
			val.PageId = "";
			string text2 = ConfigurationManager.AppSettings["APPath"];
			if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
			{
				if (!text.Split('|').Contains(value2))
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
					string path = "InnerTagImport" + extension;
					string text3 = Path.Combine(text2 + "UploadFile\\", path);
					files[0].SaveAs(text3);
					((IImportService)new ImportInternalTagService(text3)).Import(user, "");
				}
				catch (NullReferenceException ex)
				{
					context.Response.StatusCode = 400;
					val.error = ex.Message;
				}
				catch (TagImportException ex2)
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
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
			context.Response.End();
			return;
		}
		context.Request.QueryString["csrftoken"].Split(':');
		string empty = string.Empty;
		string pError = string.Empty;
		context.Response.ContentType = "text/plain";
		string text4 = "";
		if (files.Count <= 0)
		{
			return;
		}
		string filename = ConfigurationManager.AppSettings["APPath"] + "UploadFile\\Data_IN.xlsx";
		foreach (string file in context.Request.Files)
		{
			_ = context.Request.Files[file];
			try
			{
				files[0].SaveAs(filename);
				text4 = "update DIAE_sts set tin ='1'";
				ADODBInterface.ExcuteSQL(DaoConst.ConnString, text4, out pError);
			}
			catch (Exception ex4)
			{
				pError = ex4.Message.ToString();
				Common.writeLog("HandlerUploadTag.ashx", pError);
			}
			empty = "成功" + files[0].ContentLength;
			ErrorMessageModel val2 = new ErrorMessageModel();
			val2.error = pError;
			val2.msg = empty;
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val2));
			context.Response.End();
		}
	}

	private void _DecorateContext(HttpContext context, string responseWrite)
	{
		context.Response.ContentType = "text/plain";
		context.Response.Charset = "utf-8";
		context.Response.Write(responseWrite);
		context.Response.End();
	}
}
