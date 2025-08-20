using System;
using System.Web;
using DiaConst;

public class AjaxShowImageHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		if (DataHandlerCommon.tokenToUser(context.Request.Headers["Authorization"] ?? string.Empty) == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string s = context.Request.QueryString["ppid"] ?? string.Empty;
		string pKid = context.Request.QueryString["kid"] ?? string.Empty;
		int result = 0;
		if (int.TryParse(s, out result))
		{
			string dBType = DataHandlerCommon.GetDBType();
			string connStr = DataHandlerCommon.GetConnStr(dBType);
			string pError = "";
			byte[] pageimg = PageCommon.getPageimg("UD", connStr, dBType, "SELECT img FROM DIAE_pg WHERE pgid =@pgid AND kid=@kid", result.ToString(), pKid, out pError);
			context.Response.Write(Convert.ToBase64String(pageimg));
		}
	}

	private static byte[] GetBytes(string str)
	{
		byte[] array = new byte[str.Length * 2];
		Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}
}
