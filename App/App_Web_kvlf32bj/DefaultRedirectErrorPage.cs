using System;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using ASP;

public class DefaultRedirectErrorPage : Page, IRequiresSessionState
{
	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		HttpException ex = new HttpException("defaultRedirect");
		DiaExcUtil.LogException(ex, "Caught in DefaultRedirectErrorPage");
		DiaExcUtil.NotifySystemOps(ex);
	}

	protected string GetMainPage()
	{
		return VirtualPathUtility.ToAbsolute("~/MainPage.aspx");
	}
}
