using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class pcstate_aspx : PCState, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public pcstate_aspx()
	{
		base.AppRelativeVirtualPath = "~/PCState.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/PCState.aspx", "~/PCState.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control2()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control3()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlTitle obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlLink obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/pcstate" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/pcstate" }));
	}

	[DebuggerNonUserCode]
	private System.Web.UI.WebControls.Image __BuildControlImage2()
	{
		System.Web.UI.WebControls.Image image = (Image2 = new System.Web.UI.WebControls.Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "Image2";
		image.ImageUrl = "~/img/icon16b_square.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblTitle()
	{
		Label label = (lblTitle = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblTitle";
		label.Font.Bold = true;
		label.Font.Names = new string[1] { "微軟正黑體" };
		label.Font.Size = FontUnit.Large;
		label.ForeColor = Color.FromArgb(51, 102, 153);
		label.CssClass = "langLblTitle";
		return label;
	}

	[DebuggerNonUserCode]
	private ScriptManager __BuildControlScriptManager1()
	{
		ScriptManager scriptManager = (ScriptManager1 = new ScriptManager());
		scriptManager.ID = "ScriptManager1";
		return scriptManager;
	}

	[DebuggerNonUserCode]
	private Label __BuildControllblStatus()
	{
		Label label = (lblStatus = new Label());
		label.ApplyStyleSheetSkin(this);
		label.ID = "lblStatus";
		label.CssClass = "TabItemActive langLblStatus";
		label.Font.Names = new string[1] { "微軟正黑體" };
		return label;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "TabContainer";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    "));
		Label obj = __BuildControllblStatus();
		((IParserAccessor)panel).AddParsedSubObject((object)obj);
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		return panel;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel5()
	{
		Panel panel = (Panel5 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel5";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                    <div id=\"displayCPU\"></div>\r\n                    <div id=\"displayMem\"></div>\r\n                    <br/>\r\n                    <select id=\"selectHD\"></select>\r\n                    <br/>\r\n                    <div id=\"displayHD\"></div>\r\n                    <div id=\"displayCPUTem\"></div>\r\n              "));
		return panel;
	}

	[DebuggerNonUserCode]
	private View __BuildControlView1()
	{
		View view = (View1 = new View());
		view.ID = "View1";
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj = __BuildControlPanel1();
		((IParserAccessor)view).AddParsedSubObject((object)obj);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n                "));
		Panel obj2 = __BuildControlPanel5();
		((IParserAccessor)view).AddParsedSubObject((object)obj2);
		((IParserAccessor)view).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		return view;
	}

	[DebuggerNonUserCode]
	private MultiView __BuildControlMultiView1()
	{
		MultiView multiView = (MultiView1 = new MultiView());
		multiView.ID = "MultiView1";
		multiView.ActiveViewIndex = 0;
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n            "));
		View obj = __BuildControlView1();
		((IParserAccessor)multiView).AddParsedSubObject((object)obj);
		((IParserAccessor)multiView).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return multiView;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		System.Web.UI.WebControls.Image obj = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n    "));
		Label obj2 = __BuildControllblTitle();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		ScriptManager obj3 = __BuildControlScriptManager1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <div>\r\n        "));
		MultiView obj4 = __BuildControlMultiView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n         "));
		HiddenField obj5 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj5);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(pcstate_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n<div class=\"maincontainer\">\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</div>\r\n</body>\r\n</html>\r\n"));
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
		return 937472203;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
