using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP;

public class mainpage_aspx : MainPage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public mainpage_aspx()
	{
		base.AppRelativeVirtualPath = "~/MainPage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/MainPage.aspx", "~/MainPage.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs" });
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
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/mainpage" })));
		__w.Write("\r\n    ");
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/mainpage" })));
		__w.Write("\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlotherNavmenu(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <div id=\"nav-language\" class=\"nav-link\"></div>\r\n    <div id=\"nav-question\" class=\"nav-link\"></div>\r\n    <div id=\"nav-alarm\" class=\"nav-link\" title=\"Alarm\">\r\n        <span class=\"count\" style=\"display: block;\"></span>\r\n    </div>\r\n    <div id=\"nav-project\" class=\"nav-link\" title=\"Project\">\r\n        <span style=\"display:block;\" id=\"projectName\"></span>\r\n    </div>\r\n"));
	}

	[DebuggerNonUserCode]
	private Label __BuildControlLangAbout()
	{
		Label label = (LangAbout = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "LangAbout";
		((IAttributeAccessor)label).SetAttribute("class", "lang-about-diaenergie");
		return label;
	}

	[DebuggerNonUserCode]
	private void __BuildControlmainContent(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <div id=\"nav-alarmbox\" class=\"nav-box\">\r\n        <div class=\"triangle-up\"></div>\r\n\r\n        <div id=\"alarm-title\" class=\"box-title lang-alarm-title\"><span>notification</span></div>\r\n        <div id=\"alarm-typ0\" class=\"alarm-tag lang-alarm-typ0\"><span>all</span></div>\r\n        <div id=\"alarm-typ1\" class=\"alarm-tag lang-alarm-typ1\"><span>event</span></div>\r\n        <div id=\"alarm-typ2\" class=\"alarm-tag alarm-tag-last lang-alarm-typ2\"><span>alarm</span></div>\r\n        <ul id=\"alarm-tyu0\" class=\"nav-alarmbox-ul\">\r\n            <li><p class=\"alarm-date\"></p><p></p></li>\r\n        </ul>\r\n        <ul id=\"alarm-tyu1\" class=\"nav-alarmbox-ul\">\r\n            <li><p class=\"alarm-date\"></p><p></p></li>\r\n        </ul>\r\n        <ul id=\"alarm-tyu2\" class=\"nav-alarmbox-ul\">\r\n            <li><p class=\"alarm-date\"></p><p></p></li>\r\n        </ul>\r\n    </div>\r\n\r\n    <!--nav-questionbox--->\r\n    <div id=\"nav-questionbox\" class=\"nav-box\">\r\n        <div class=\"triangle-up\"></div>\r\n        <div id=\"question-title\" class=\"box-title lang-question-title\">\r\n            <span>About</span>\r\n        </div>\r\n        <ul class=\"collapsible\" data-collapsible=\"accordion\">\r\n            <li>\r\n                <div class=\"collapsible-header\"><i class=\"fa fa-book fa-2x\"></i>\r\n                    <span id=\"icsuserguide\" class=\"lang-icsuserguide\">Help</span>\r\n                </div>\r\n                <div class=\"collapsible-body\">\r\n                    <p>\r\n                        <a href=\"\" target=\"_blank\" id=\"DLuserguide\">\r\n                            <span id=\"lang-download\" class=\"lang-download\">lang-download</span>\r\n                        </a>\r\n                    </p>\r\n                </div>\r\n            </li>\r\n            <li>\r\n                <div class=\"collapsible-header\"><i class=\"fa fa-info-circle fa-2x\"></i>\r\n                    "));
		Label obj = __BuildControlLangAbout();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n                </div>\r\n                <div class=\"collapsible-body\">\r\n                    <p><span class=\"lang-version\">version </span>&nbsp<span id=\"version\"></span></p>\r\n                    <p >\r\n                       <span class=\"lang-authoritytype\">License Type</span>&nbsp<span id=\"licenseType\"></span>\r\n                    </p>\r\n                    <p class =\"expiredDateBlock\"  >\r\n                       <span class=\"lang-expireddate\">Expired Date</span>&nbsp<span id=\"expiredDate\"></span>\r\n                    </p>\r\n                    <p>\r\n                        <span class=\"lang-authority\">legal</span>&nbsp\r\n                        <span id=\"device-auth\">\r\n                            <span class=\"lang-device\"></span>\r\n                            <span id=\"device-limit\"></span>\r\n                            <span> / </span>\r\n                            <span class=\"lang-tag\"></span>\r\n                            <span id=\"tag-limit\"></span>\r\n                        </span>\r\n                        <span class=\"lang-unauthorized\" id=\"device-unauth\"></span>\r\n                    </p>\r\n                    <p>\r\n                        <span class=\"lang-usage\">usage</span>&nbsp\r\n                        <span class=\"lang-device\"></span>\r\n                        <span id=\"device-usage\"></span>\r\n                        <span> / </span>\r\n                        <span class=\"lang-tag\"></span>\r\n                        <span id=\"tag-usage\"></span>\r\n                    </p>\r\n                    <p>\r\n                        <span class=\"lang-calculated-tag\">interal tag</span>&nbsp\r\n                        <span class=\"lang-total\"></span>\r\n                        <span id=\"caltag-total\"></span>\r\n                        <span> / </span>\r\n                        <span class=\"lang-save-total\"></span>\r\n                        <span id=\"caltag-save-total\"></span>\r\n                    </p>\r\n                    <p>\r\n                        <span class=\"lang-releasenote\">Release Note </span>&nbsp <a href=\"\" target=\"_blank\" id=\"DLreleasenote\"><span id=\"lang-release\" class=\"lang-download\"></span></a>\r\n                    </p>\r\n                    <p>\r\n                         <span class=\"lang-hardwarerequirement\">System Minimum Requirements </span>&nbsp <a href=\"\" target=\"_blank\" id=\"DLhardwarerequirement\"><span id=\"lang-release1\" class=\"lang-download\"></span></a>\r\n                    </p>\r\n                </div>\r\n            </li>\r\n        </ul>\r\n    </div>\r\n\r\n\r\n    <input type=\"hidden\" id=\"pl\" />\r\n\r\n    <!--nav-languagebox--->\r\n    <div id=\"nav-languagebox\" class=\"nav-box\">\r\n        <div class=\"triangle-up\"></div>\r\n        <div id=\"language-title\" class=\"box-title lang-language-title\">\r\n            <span>lang</span>\r\n        </div>\r\n\r\n        <select id=\"selLan\"></select>\r\n    </div>\r\n\r\n\r\n    <div class=\"container\">\r\n        <div>\r\n            <div class='content'>\r\n                <ul id=\"sortable1\">\r\n                </ul>\r\n            </div>\r\n        </div>\r\n    </div>\r\n"));
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(mainpage_aspx __ctrl)
	{
		__ctrl.EnableViewStateMac = true;
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("otherNavmenuPlaceHolder", new CompiledTemplateBuilder(__BuildControlotherNavmenu));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n"));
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
		return 804543092;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
