using System;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using ASP;

public class previewpage : Page, IRequiresSessionState
{
	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		_ = HttpContext.Current.Request.Headers["Authorization"];
		int result = 0;
		if (!int.TryParse(base.Server.HtmlEncode(base.Request.QueryString["PageId"]) ?? string.Empty, out result))
		{
			base.Response.End();
		}
	}
}
