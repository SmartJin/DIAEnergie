using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;

namespace ASP;

public class alarm_aspx : Alarm, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public alarm_aspx()
	{
		base.AppRelativeVirtualPath = "~/Alarm.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/Alarm.aspx", "~/Alarm.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs" });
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
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<div class=\"container\">\r\n\r\n<!--區塊開始-->\r\n<div id=\"set-lefmenu\">\r\n  <ul class=\"acc\" id=\"acc\">\r\n  </ul>\r\n</div>\r\n<!--區塊結束-->\r\n <div id=\"set-iframe\"><iframe src=\"\" border=\"0\" id=\"iframe\"></iframe></div>\r\n</div>\r\n"));
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(alarm_aspx __ctrl)
	{
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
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
		return -805829938;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
