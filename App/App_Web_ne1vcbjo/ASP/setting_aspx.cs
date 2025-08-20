using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;

namespace ASP;

public class setting_aspx : Setting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public setting_aspx()
	{
		base.AppRelativeVirtualPath = "~/Setting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/Setting.aspx", "~/Setting.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs" });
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
		__ctrl.SetRenderMethodDelegate(__RendermainContent);
	}

	private void __RendermainContent(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n\r\n<div id=\"sss\" style=\"display :none;background-color:transparent\" >\r\n    ");
		base.Response.Write(base.Request.QueryString["acc"]);
		__w.Write("\r\n    </div>\r\n<div id=\"eee\" style=\"display :none;background-color:transparent\" >\r\n    ");
		base.Response.Write(base.Request.QueryString["sid"]);
		__w.Write("\r\n</div>\r\n<div class=\"container\">\r\n\r\n<!--方塊開始-->\r\n<div id=\"set-lefmenu\">\r\n<!---->\r\n <ul class=\"acc\" id=\"acc\">\r\n\r\n</ul>\r\n<!---->\r\n</div>\r\n<div id=\"set-iframe\"><iframe src=\"\" border=\"0\" id=\"iframe\"></iframe></div>\r\n<!--方塊結束-->\r\n</div>\r\n    ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(setting_aspx __ctrl)
	{
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n"));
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
		return 1818804453;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
