using System;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using ASP;

public class component : Page, IRequiresSessionState
{
	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
	}
}
