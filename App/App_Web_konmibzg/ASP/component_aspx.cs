using System.Diagnostics;
using System.Web;
using System.Web.UI;

namespace ASP;

public class component_aspx : component, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public component_aspx()
	{
		base.AppRelativeVirtualPath = "~/component.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/component.aspx", "~/component.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(component_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<script type=\"text/javascript\">\r\n    jsPlumb.unbind();   //先unbind, 避免reset時會刪除現有連線\r\n    jsPlumb.reset();\r\n    component();    //cfg_common.js\r\n</script>\r\n"));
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
		return 1236230536;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
