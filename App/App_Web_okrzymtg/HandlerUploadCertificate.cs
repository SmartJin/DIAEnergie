using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using DiaBespokeException;
using DiaConst;
using Lib.Domain.MessageModels;

public class HandlerUploadCertificate : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		HttpFileCollection files = context.Request.Files;
		string text = context.Request.QueryString["csrftoken"];
		if (HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value != text)
		{
			context.Response.Write("csrf token invalid");
			context.Response.End();
			return;
		}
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
		ErrorMessageModel val = new ErrorMessageModel();
		if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
		{
			if (!Enumerable.Contains(value: Path.GetExtension(files[0].FileName).Replace(".", ""), source: "PFX|pfx".Split('|')))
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
		string path = ConfigurationManager.AppSettings["APPath"] + "Cert";
		_ = context.Request.Form["lang"];
		if (files.Count > 0 && !string.IsNullOrEmpty(files[0].FileName))
		{
			try
			{
				string text2 = context.Request.QueryString["sId"];
				int result = 0;
				if (!int.TryParse(text2, out result))
				{
					throw new Exception(DaoConst.invalidParameter);
				}
				string extension = Path.GetExtension(files[0].FileName);
				string text3 = "Cert_" + result + extension;
				string filename = Path.Combine(path, text3);
				files[0].SaveAs(filename);
				DIAE_IoTHubSettingSQLRepository.updateCertFileName(Convert.ToInt32(text2), text3);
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
