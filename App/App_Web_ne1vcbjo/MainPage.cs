using System;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using ASP;

public class MainPage : Page, IRequiresSessionState
{
	protected Label LangAbout;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (Session["OEEDemo"] != null)
		{
			LangAbout.CssClass = "lang-about-diaoee";
		}
		string text = "";
		string text2 = (string)Session["Lang"];
		string value = (string)Session["LoginUser"];
		text = (string.IsNullOrEmpty(text2) ? "0" : text2) switch
		{
			"2" => "用户登入逾时，请重新登入系统！", 
			"1" => "用戶登入逾時，請重新登入系統!", 
			"0" => "Connection timeout! Please, login again!", 
			_ => "Connection timeout! Please, login again!", 
		};
		if (string.IsNullOrEmpty(value))
		{
			showMsg(text);
			base.Response.Redirect("Login.aspx");
		}
	}

	protected void showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}
}
