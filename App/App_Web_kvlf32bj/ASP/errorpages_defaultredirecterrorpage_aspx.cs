using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace ASP;

public class errorpages_defaultredirecterrorpage_aspx : DefaultRedirectErrorPage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public errorpages_defaultredirecterrorpage_aspx()
	{
		base.AppRelativeVirtualPath = "~/ErrorPages/DefaultRedirectErrorPage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ErrorPages/DefaultRedirectErrorPage.aspx", "~/ErrorPages/DefaultRedirectErrorPage.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		HtmlTitle htmlTitle = new HtmlTitle();
		((IParserAccessor)htmlTitle).AddParsedSubObject((object)new LiteralControl("Default Redirect Error Page"));
		return htmlTitle;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControl__control4()
	{
		HtmlForm htmlForm = new HtmlForm();
		htmlForm.SetRenderMethodDelegate(__Render__control4);
		return htmlForm;
	}

	private void __Render__control4(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        <div>\r\n            <h2>Default Redirect Error Page</h2>\r\n                Standard error message suitable for all unhandled errors. \r\n                The original exception object is not available.<br />\r\n            <br />\r\n            Return to the <a href=\"");
		__w.Write(GetMainPage());
		__w.Write("\" target=\"_parent\">Main Page</a><br />\r\n        </div>\r\n    ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(errorpages_defaultredirecterrorpage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html>\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControl__control4();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>"));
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
		return 958232325;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
