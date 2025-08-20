using System.Diagnostics;
using System.Web;
using System.Web.UI;

namespace ASP;

public class previewpage_aspx : previewpage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public previewpage_aspx()
	{
		base.AppRelativeVirtualPath = "~/previewpage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/previewpage.aspx", "~/previewpage.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(previewpage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n    <div id=\"ttt\" style=\"display :none\">\r\n    ");
		base.Response.Write(base.Server.HtmlEncode(base.Request.QueryString["PageId"].ToString()));
		__w.Write("\r\n    </div>  \r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"css/tpet-layout.css\"  />\r\n    <style type=\"text/css\">\r\n        .resizer {border: none; }\r\n        .resizer :hover {border: none; }\r\n    </style>");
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
		return 909526700;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
