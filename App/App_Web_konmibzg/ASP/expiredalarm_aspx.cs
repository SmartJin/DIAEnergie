using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class expiredalarm_aspx : ExpiredAlarm, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public expiredalarm_aspx()
	{
		base.AppRelativeVirtualPath = "~/ExpiredAlarm.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ExpiredAlarm.aspx", "~/ExpiredAlarm.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "Content-Type");
		htmlMeta.Content = "text/html; charset=utf-8";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control4()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlMeta obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/ExpiredAlarm" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/ExpiredAlarm" }));
	}

	[DebuggerNonUserCode]
	private Label __BuildControlTitleLabel()
	{
		Label label = (TitleLabel = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "TitleLabel";
		return label;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlprepage()
	{
		HiddenField hiddenField = (prepage = new HiddenField());
		hiddenField.ID = "prepage";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlmyForm()
	{
		HtmlForm htmlForm = (myForm = new HtmlForm());
		htmlForm.ID = "myForm";
		((IAttributeAccessor)htmlForm).SetAttribute("class", "ui-dialog ");
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n         <div class=\"ui-dialog-titlebar\">\r\n            "));
		Label obj = __BuildControlTitleLabel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        </div>\r\n        <div>\r\n            <div>\r\n                <span id =\"lblExpiredAlarm\">The validity period of the license is less than 3 months, please purchase a new license to extend the validity period.</span>\r\n            </div>\r\n            <br />\r\n            <input id=\"chkNotRemind\" type=\"checkbox\" /><span id =\"lblExpiredReminder\">Next time, please don't remind me.</span></div>\r\n             <input id=\"btnConfirm\" type=\"button\" value=\"confirm\" />\r\n        "));
		HiddenField obj2 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj3 = __BuildControlprepage();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(expiredalarm_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControlmyForm();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n</body>\r\n</html>\r\n"));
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
		return -2145978928;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
