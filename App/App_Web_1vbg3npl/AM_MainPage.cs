using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using ASP;

public class AM_MainPage : Page, IRequiresSessionState
{
	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	private void Page_Load(object sender, EventArgs e)
	{
		Page.Header.DataBind();
		if (!base.IsPostBack)
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["_lang"];
			if (httpCookie == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<script type=text/javascript>");
				stringBuilder.AppendFormat("window.parent.location.href='{0}'</script>", VirtualPathUtility.ToAbsolute("~/Login.aspx"));
				base.Response.Write(stringBuilder.ToString());
			}
		}
	}

	private void Page_Error(object sender, EventArgs e)
	{
		base.Server.Transfer(Path.Combine("~", "ErrorPages/GenericErrorPage.aspx"), preserveForm: true);
	}
}
