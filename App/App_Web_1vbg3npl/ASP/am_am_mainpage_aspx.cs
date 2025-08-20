using System;
using System.Diagnostics;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace ASP;

public class am_am_mainpage_aspx : AM_MainPage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_mainpage_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_MainPage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_MainPage.aspx", "~/AM/AM_MainPage.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private DataBoundLiteralControl __BuildControl__control4()
	{
		DataBoundLiteralControl dataBoundLiteralControl = new DataBoundLiteralControl(10, 9);
		dataBoundLiteralControl.SetStaticString(0, "\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"");
		dataBoundLiteralControl.SetStaticString(1, "\" />\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"");
		dataBoundLiteralControl.SetStaticString(2, "\" />\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"");
		dataBoundLiteralControl.SetStaticString(3, "\" />\r\n    <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(4, "\"></script>\r\n    <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(5, "\"></script>\r\n     <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(6, "\"></script>\r\n    <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(7, "\"></script>\r\n    <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(8, "\"></script>\r\n    <script type=\"text/javascript\" src=\"");
		dataBoundLiteralControl.SetStaticString(9, "\"></script>\r\n");
		dataBoundLiteralControl.DataBinding += __DataBind__control4;
		return dataBoundLiteralControl;
	}

	public void __DataBind__control4(object sender, EventArgs e)
	{
		DataBoundLiteralControl obj = (DataBoundLiteralControl)sender;
		_ = (Page)obj.BindingContainer;
		obj.SetDataBoundString(0, Convert.ToString(ResolveUrl("~/css/AM/UIAdvMod.css"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(1, Convert.ToString(ResolveUrl("~/css/AM/UIAMHeader.css"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(2, Convert.ToString(ResolveUrl("~/css/header.css"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(3, Convert.ToString(ResolveUrl("~/js/jquery-1.8.3.min.js"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(4, Convert.ToString(ResolveUrl("~/js/jquery-ui.js"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(5, Convert.ToString(ResolveUrl("~/js/jquery.cookie.js"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(6, Convert.ToString(ResolveUrl("~/js/jss/sysMenu.js"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(7, Convert.ToString(ResolveUrl("~/js/jss/AM/UIAMHeader.js"), CultureInfo.CurrentCulture));
		obj.SetDataBoundString(8, Convert.ToString(ResolveUrl("~/js/jss/AM/UIAMBasic.js"), CultureInfo.CurrentCulture));
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		DataBoundLiteralControl obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_mainpage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n</body>\r\n</html>\r\n\r\n"));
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
		return -1057189741;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
