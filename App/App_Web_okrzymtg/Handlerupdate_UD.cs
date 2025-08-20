using System;
using System.IO;
using System.Linq;
using System.Web;
using DiaConst;
using Lib.Domain.MessageModels;

public class Handlerupdate_UD : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		string value = HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value;
		string obj = context.Request.QueryString["token"] ?? string.Empty;
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string value2 = HttpContext.Current.Request.Cookies.Get("token").Value;
		if (obj != value2)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["csrftoken"] ?? string.Empty;
		if (value != text)
		{
			throw new Exception(DaoConst.csrfError);
		}
		if (DataHandlerCommon.tokenToUser(value2) == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		context.Response.ContentType = "text/plain";
		HttpFileCollection files = context.Request.Files;
		string pKID = context.Request.QueryString["kid"] ?? string.Empty;
		string phier_id = context.Request.QueryString["pghier"] ?? string.Empty;
		string pCM = context.Request.QueryString["PGCM"] ?? string.Empty;
		string pPGNM = context.Request.QueryString["PGNM"] ?? string.Empty;
		if (context.Request.QueryString["EPGCM"] != null)
		{
		}
		if (context.Request.QueryString["EPGNM"] != null)
		{
		}
		string text2 = context.Request.QueryString["PGID"] ?? string.Empty;
		if (text2 == "")
		{
			text2 = "0";
		}
		int result = 0;
		if (!int.TryParse(text2, out result))
		{
			throw new Exception("invalid parameter");
		}
		if (context.Request.Form["uploadtype"] != null)
		{
		}
		string pPGType = context.Request.QueryString["pgtype"] ?? string.Empty;
		string obj2 = context.Request.QueryString["pgh"] ?? string.Empty;
		string text3 = context.Request.QueryString["pgw"] ?? string.Empty;
		string pPGHM = context.Request.QueryString["pgchm"] ?? string.Empty;
		string pPGISFile = context.Request.QueryString["pgisfile"] ?? string.Empty;
		string connStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType(), "4");
		string empty = string.Empty;
		string pError = string.Empty;
		int num = 0;
		int result2 = Convert.ToInt32(obj2);
		int result3 = Convert.ToInt32(text3);
		if (!int.TryParse(obj2, out result2))
		{
			throw new Exception("invalid parameter");
		}
		if (!int.TryParse(text3, out result3))
		{
			throw new Exception("invalid parameter");
		}
		HttpPostedFile httpPostedFile = context.Request.Files["file2"];
		string text4 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF";
		if (files.Count > 0 && httpPostedFile.ContentLength > 0)
		{
			new MessageModel();
			string value3 = Path.GetExtension(files[0].FileName).Replace(".", "");
			if (!text4.Split('|').Contains(value3))
			{
				throw new Exception(" Invalid extension");
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
		}
		byte[] array = new byte[0];
		if (files.Count > 0 && httpPostedFile.ContentLength > 0)
		{
			foreach (string file in context.Request.Files)
			{
				HttpPostedFile httpPostedFile2 = context.Request.Files[file];
				array = new byte[httpPostedFile2.InputStream.Length];
				httpPostedFile2.InputStream.Read(array, 0, array.Length);
			}
			pPGISFile = "N";
		}
		num = PageCommon.updatePage_UD(DaoConst.dbType, result, pPGHM, connStr, pPGNM, pCM, pPGType, array, result3, result2, pKID, pPGISFile, phier_id, out pError);
		empty = "Success";
		ErrorMessageModel val = new ErrorMessageModel();
		val.error = pError;
		val.msg = empty;
		val.PageId = num.ToString();
		context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
		context.Response.End();
	}
}
