using System;
using System.Text.RegularExpressions;
using System.Web;
using DiaConst;
using Lib.Domain.MessageModels;

public class AjaxCFGShowImageHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		string dBType = DataHandlerCommon.GetDBType();
		string connString = DaoConst.ConnString;
		string kidValue = DaoConst.KidValue;
		string token = context.Request.Headers["Authorization"] ?? string.Empty;
		string text = context.Request.QueryString["HHID"] ?? string.Empty;
		new MessageModel();
		if (DataHandlerCommon.tokenToUser(token) == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		if (text != string.Empty && !new Regex("^.*(?=.{1,30})(?=.*\\d)|(?=.*[a-zA-Z]).*$").IsMatch(text))
		{
			throw new Exception("invalid parameter HHID");
		}
		byte[] array = new byte[0];
		string pError = "";
		string pSql = "Select img from DIAE_eq where eid=@pgid";
		array = PageCommon.getPageimg("CFG", connString, dBType, pSql, text, kidValue, out pError);
		context.Response.Write(Convert.ToBase64String(array));
	}
}
