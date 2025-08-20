using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class logout_aspx : Logout, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public logout_aspx()
	{
		base.AppRelativeVirtualPath = "~/Logout.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Logout.aspx", "~/Logout.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlHead).AddParsedSubObject((object)new LiteralControl("\r\n    <style type=\"text/css\">\r\n        .logoutbtn\r\n{\r\n   z-index:5; \r\n    float:right;position: relative;\r\n    background-color:#FFFFFF;\r\n\tborder:1px solid #EEEEEE;\r\n\tdisplay: inline-block;\r\n\twidth: 32px;\r\n\theight: 32px;\r\n\tpadding: 0px;\r\n\tmargin-left: -1px;\r\n\tcolor:#00adef;\r\n\tfont-size:14px;\r\n\tborder-radius:3px;\r\n\ttop:3px;\r\n    cursor:pointer;\r\n    background-repeat: no-repeat;\r\n\tbackground-position:50% 50%; \r\n\tbackground-image:url('img/icon24b_logout.png');\r\n            left: 0px;\r\n            margin-right: 5px;\r\n            margin-top: 0;\r\n            margin-bottom: 0;\r\n        }\r\n\r\n        .style1\r\n        {\r\n            font-family: helvetica, arial, sans-serif;\r\n            margin: 0;\r\n            padding: 0;\r\n        }\r\n    </style>\r\n"));
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private Button __BuildControlLogoutButton()
	{
		Button button = (LogoutButton = new Button());
		button.ApplyStyleSheetSkin(this);
		button.ID = "LogoutButton";
		button.CommandName = "Logout";
		button.Text = "";
		button.CssClass = "logoutbtn";
		button.Click += base.LogoutButton_Click;
		return button;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		Button obj = __BuildControlLogoutButton();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    <p>\r\n        ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("    \r\n                         </p>\r\n    <div>\r\n    \r\n    </div>\r\n    ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(logout_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>\r\n"));
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
		AddWrappedFileDependencies(__fileDependencies);
		base.Request.ValidateInput();
	}

	[DebuggerNonUserCode]
	public override int GetTypeHashCode()
	{
		return -142834943;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
