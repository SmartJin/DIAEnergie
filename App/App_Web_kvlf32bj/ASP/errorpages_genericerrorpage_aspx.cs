using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class errorpages_genericerrorpage_aspx : GenericErrorPage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public errorpages_genericerrorpage_aspx()
	{
		base.AppRelativeVirtualPath = "~/ErrorPages/GenericErrorPage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ErrorPages/GenericErrorPage.aspx", "~/ErrorPages/GenericErrorPage.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private Label __BuildControlexMessage()
	{
		Label label = (exMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "exMessage";
		label.Font.Bold = true;
		label.Font.Size = FontUnit.Large;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlexSqlPart1()
	{
		Label label = (exSqlPart1 = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "exSqlPart1";
		label.Font.Bold = true;
		label.Font.Size = FontUnit.Large;
		label.Text = "Error SQL (State): ";
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlexSqlCode()
	{
		Label label = (exSqlCode = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "exSqlCode";
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlexTrace()
	{
		Label label = (exTrace = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "exTrace";
		label.Visible = false;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlinnerMessage()
	{
		Label label = (innerMessage = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "innerMessage";
		label.Font.Bold = true;
		label.Font.Size = FontUnit.Large;
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlinnerTrace()
	{
		Label label = (innerTrace = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "innerTrace";
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlInnerErrorPanel()
	{
		Panel panel = (InnerErrorPanel = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "InnerErrorPanel";
		panel.Visible = false;
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                <p>Inner Error Message:<br />\r\n                    "));
		Label obj = __BuildControlinnerMessage();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("<br />\r\n                </p>\r\n                <pre>\r\n                    "));
		Label obj2 = __BuildControlinnerTrace();
		((IParserAccessor)panel).AddParsedSubObject((object)obj2);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                </pre>\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControl__control2()
	{
		HtmlForm htmlForm = new HtmlForm();
		Label obj = __BuildControlexMessage();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		Label obj2 = __BuildControlexSqlPart1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		Label obj3 = __BuildControlexSqlCode();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControlexTrace();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		Panel obj5 = __BuildControlInnerErrorPanel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		htmlForm.SetRenderMethodDelegate(__Render__control2);
		return htmlForm;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        <div>\r\n            <h2>Generic Error Page</h2>\r\n            <p>\r\n                Error Message:<br />\r\n                ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("<br />\r\n                ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n                ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("<br />\r\n            </p>\r\n            <pre>\r\n                ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n            </pre>\r\n            ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n            <br />\r\n            Return to the <a href=\"");
		__w.Write(GetMainPage());
		__w.Write("\" target=\"_parent\">Main Page</a><br />\r\n        </div>\r\n        ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(errorpages_genericerrorpage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html>\r\n    <head>\r\n        <title>Generic Error Page</title>\r\n    </head>\r\n    <body>\r\n        "));
		HtmlForm obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </body>\r\n</html>"));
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
		return -128611096;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
