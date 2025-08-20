using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class engconversioncoefficient_aspx : EngConversionCoefficient, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public engconversioncoefficient_aspx()
	{
		base.AppRelativeVirtualPath = "~/EngConversionCoefficient.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/EngConversionCoefficient.aspx", "~/EngConversionCoefficient.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control2()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control4()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control5()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/EngConversionCoefficient.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlMeta obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlLink obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/engconv" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/engconv" }));
		base.Response.Write("<script type='text/javascript' src='js/languages/jquery.validationEngine-" + text + ".js' charset='utf-8'></script>");
		parameterContainer.Controls[3].RenderControl(__w);
	}

	[DebuggerNonUserCode]
	private ScriptManager __BuildControlScriptManager1()
	{
		ScriptManager scriptManager = (ScriptManager1 = new ScriptManager());
		scriptManager.EnablePartialRendering = true;
		scriptManager.ID = "ScriptManager1";
		return scriptManager;
	}

	[DebuggerNonUserCode]
	private Image __BuildControlImage2()
	{
		Image image = (Image2 = new Image());
		image.ApplyStyleSheetSkin(this);
		image.ID = "Image2";
		image.ImageUrl = "~/img/icon16b_square.png";
		return image;
	}

	[DebuggerNonUserCode]
	private Panel __BuildControlPanel1()
	{
		Panel panel = (Panel1 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel1";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n\t\t\t    <table id=\"treetable\" class=\"tb-border\">\r\n\t\t\t        <thead>\r\n                        <tr>\r\n                            <td width=\"100px\"><input type=\"button\" value=\"\" id=\"btnCreate\" style=\"float:left;position:relative;left:-5px;\"/></td>\r\n                        </tr>\r\n                        <tr>\r\n                            \r\n                            <th><span id =\"ECC_Label2\"></span></th>\r\n                            \r\n                            <th><span id =\"ECC_Label4\"></span></th>\r\n                            <th><span id =\"ECC_Label5\"></span></th>\r\n                            <th><span id =\"ECC_Label6\"></span></th>\r\n                            <th width='70'><span id =\"ECC_Label7\"></span></th>\r\n                            <th width='50'><span id =\"ECC_Label8\"></span></th>\r\n                            <th width='50'><span id =\"ECC_Label9\"></span></th></tr>\r\n\t\t\t        </thead>\r\n\t\t\t        <tfoot>\r\n\t\t\t\t        <tr>\r\n\t\t\t\t            <td colspan=\"7\"><div id=\"emstfoot\"></div></td>\r\n\t\t\t\t        </tr>\r\n\t\t\t        </tfoot>\r\n\t\t\t        <tbody>\r\n\t\t\t        </tbody>\r\n\t\t\t    </table>\r\n            "));
		return panel;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		ScriptManager obj = __BuildControlScriptManager1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        <input type=\"hidden\" id=\"ddlECCKid\" class=\"nodes_key\">\r\n            "));
		Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("&nbsp;\r\n            <span id =\"ECC_Title\" style=\"font-size:Large;font-weight:bold;color:#336699;\"></span>\r\n            "));
		Panel obj3 = __BuildControlPanel1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(engconversioncoefficient_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n    <div class=\"maincontainer\">\r\n        ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n        ");
		base.Response.WriteFile("DialogList/EngConversionCoefficient.htm");
		__w.Write("\r\n    </div>\r\n</body>\r\n</html>\r\n");
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
		AddWrappedFileDependencies(__fileDependencies);
		ValidateRequestMode = ValidateRequestMode.Disabled;
	}

	[DebuggerNonUserCode]
	public override int GetTypeHashCode()
	{
		return 103217601;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
