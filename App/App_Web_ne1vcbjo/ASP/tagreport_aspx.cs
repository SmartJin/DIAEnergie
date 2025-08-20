using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;

namespace ASP;

public class tagreport_aspx : TagReport, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public tagreport_aspx()
	{
		base.AppRelativeVirtualPath = "~/TagReport.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/TagReport.aspx", "~/TagReport.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private void __BuildControlheadContent(Control __ctrl)
	{
		__ctrl.SetRenderMethodDelegate(__RenderheadContent);
	}

	private void __RenderheadContent(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n    ");
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/framecon" })));
		__w.Write("\r\n    ");
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/framecon" })));
		__w.Write("\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlmainContent(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <div class=\"container\">\r\n        <!--區塊開始-->\r\n        <div id=\"set-lefmenu\">\r\n            <ul class=\"acc\" id=\"acc\"></ul>\r\n        </div>\r\n        <!--區塊結束-->\r\n        <div id=\"set-iframe\">\r\n            <iframe id=\"iframe\"></iframe>\r\n        </div>\r\n    </div>\r\n"));
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(tagreport_aspx __ctrl)
	{
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n"));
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
		return -1510630783;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
