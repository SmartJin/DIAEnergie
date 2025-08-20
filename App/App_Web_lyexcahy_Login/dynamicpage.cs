using System;
using System.Globalization;
using System.Web;
using System.Web.Profile;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using ASP;

public class dynamicpage : Page, IRequiresSessionState
{
	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!(DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Headers["Authorization"]) == ""))
		{
			int result = 0;
			int.TryParse(base.Request.QueryString["PageId"] ?? string.Empty, out result);
		}
	}

	[WebMethod]
	public static string Hex2Float(string source)
	{
		try
		{
			return BitConverter.ToSingle(BitConverter.GetBytes(int.Parse(source, NumberStyles.AllowHexSpecifier)), 0).ToString();
		}
		catch
		{
			return "";
		}
	}

	[WebMethod]
	public static string Float2Hex(string source)
	{
		try
		{
			return BitConverter.ToUInt32(BitConverter.GetBytes(Convert.ToSingle(source)), 0).ToString("X");
		}
		catch
		{
			return "";
		}
	}
}
