using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class masterlayout_master : MasterLayout
{
	private ITemplate __Template_headPlaceHolder;

	private ITemplate __Template_otherNavmenuPlaceHolder;

	private ITemplate __Template_contentPlaceHolder;

	private static bool __initialized;

	[TemplateContainer(typeof(MasterPage))]
	[TemplateInstance(TemplateInstance.Single)]
	public virtual ITemplate Template_headPlaceHolder
	{
		get
		{
			return __Template_headPlaceHolder;
		}
		set
		{
			__Template_headPlaceHolder = value;
		}
	}

	[TemplateContainer(typeof(MasterPage))]
	[TemplateInstance(TemplateInstance.Single)]
	public virtual ITemplate Template_otherNavmenuPlaceHolder
	{
		get
		{
			return __Template_otherNavmenuPlaceHolder;
		}
		set
		{
			__Template_otherNavmenuPlaceHolder = value;
		}
	}

	[TemplateContainer(typeof(MasterPage))]
	[TemplateInstance(TemplateInstance.Single)]
	public virtual ITemplate Template_contentPlaceHolder
	{
		get
		{
			return __Template_contentPlaceHolder;
		}
		set
		{
			__Template_contentPlaceHolder = value;
		}
	}

	[DebuggerNonUserCode]
	public masterlayout_master()
	{
		base.AppRelativeVirtualPath = "~/MasterLayout.master";
		if (!__initialized)
		{
			__initialized = true;
		}
		base.ContentPlaceHolders.Add("headplaceholder");
		base.ContentPlaceHolders.Add("othernavmenuplaceholder");
		base.ContentPlaceHolders.Add("contentplaceholder");
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControltitle()
	{
		HtmlTitle htmlTitle = (title = new HtmlTitle());
		htmlTitle.ID = "title";
		((IParserAccessor)htmlTitle).AddParsedSubObject((object)new LiteralControl("DIAEnergie"));
		return htmlTitle;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control4()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "Content-Type");
		htmlMeta.Content = "text/html; charset=utf-8";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control5()
	{
		return new HtmlMeta
		{
			Name = "referrer",
			Content = "no-referrer"
		};
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "icon");
		htmlLink.Href = "favicon.ico";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control7()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "./css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private ContentPlaceHolder __BuildControlheadPlaceHolder()
	{
		ContentPlaceHolder contentPlaceHolder = (headPlaceHolder = new ContentPlaceHolder());
		contentPlaceHolder.ID = "headPlaceHolder";
		if (base.ContentTemplates != null)
		{
			__Template_headPlaceHolder = (ITemplate)base.ContentTemplates["headPlaceHolder"];
		}
		if (__Template_headPlaceHolder != null)
		{
			InstantiateInContentPlaceHolder(contentPlaceHolder, __Template_headPlaceHolder);
		}
		else
		{
			((IParserAccessor)contentPlaceHolder).AddParsedSubObject((object)new LiteralControl("\r\n    "));
		}
		return contentPlaceHolder;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControltitle();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlMeta obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlMeta obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlMeta obj4 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		HtmlLink obj5 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj5);
		HtmlLink obj6 = __BuildControl__control7();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj6);
		ContentPlaceHolder obj7 = __BuildControlheadPlaceHolder();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj7);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		parameterContainer.Controls[3].RenderControl(__w);
		parameterContainer.Controls[4].RenderControl(__w);
		parameterContainer.Controls[5].RenderControl(__w);
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/master" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/master" })));
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		base.Response.Write("<script type='text/javascript' src='js/languages/jquery.validationEngine-" + text + ".js' charset='utf-8'></script>");
		__w.Write("\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            \r\n            $('#nav-logo').find('a').text($.cookie('WebTitle'));\r\n            getSystMenuAsync('nav-system','');\r\n        });\r\n    </script>\r\n\r\n    ");
		parameterContainer.Controls[6].RenderControl(__w);
	}

	[DebuggerNonUserCode]
	private ContentPlaceHolder __BuildControlotherNavmenuPlaceHolder()
	{
		ContentPlaceHolder contentPlaceHolder = (otherNavmenuPlaceHolder = new ContentPlaceHolder());
		contentPlaceHolder.ID = "otherNavmenuPlaceHolder";
		if (base.ContentTemplates != null)
		{
			__Template_otherNavmenuPlaceHolder = (ITemplate)base.ContentTemplates["otherNavmenuPlaceHolder"];
		}
		if (__Template_otherNavmenuPlaceHolder != null)
		{
			InstantiateInContentPlaceHolder(contentPlaceHolder, __Template_otherNavmenuPlaceHolder);
		}
		else
		{
			((IParserAccessor)contentPlaceHolder).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		}
		return contentPlaceHolder;
	}

	[DebuggerNonUserCode]
	private ContentPlaceHolder __BuildControlcontentPlaceHolder()
	{
		ContentPlaceHolder contentPlaceHolder = (base.contentPlaceHolder = new ContentPlaceHolder());
		contentPlaceHolder.ID = "contentPlaceHolder";
		if (base.ContentTemplates != null)
		{
			__Template_contentPlaceHolder = (ITemplate)base.ContentTemplates["contentPlaceHolder"];
		}
		if (__Template_contentPlaceHolder != null)
		{
			InstantiateInContentPlaceHolder(contentPlaceHolder, __Template_contentPlaceHolder);
		}
		else
		{
			((IParserAccessor)contentPlaceHolder).AddParsedSubObject((object)new LiteralControl("\r\n\r\n    "));
		}
		return contentPlaceHolder;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(masterlayout_master __ctrl)
	{
		__ctrl.ClientIDMode = ClientIDMode.Static;
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    \r\n    <div id=\"navigation\">\r\n        <div id=\"nav-logo\"><a href=\"MainPage.aspx\"><span id=\"WebTitle\"></span></a></div>\r\n        <div id=\"nav-setmenu\" class=\"navbtn div-hide\" title=\"Menu Hide/Show\"></div>\r\n        <div id=\"Menushow\"  class=\"navbtn\"  title=\"Toolbox\"></div>\r\n\r\n        <!--右側 NAV按鈕-->\r\n        <div id=\"nav-user\" class=\"nav-link\"></div>\r\n        <a href=\"MainPage.aspx\" class=\"nav-link\" id=\"nav-home\"></a>\r\n        <div id=\"nav-syst\" class=\"nav-link\"></div>\r\n\r\n        "));
		ContentPlaceHolder obj2 = __BuildControlotherNavmenuPlaceHolder();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n        <div class=\"center-msg-container\">\r\n            <div id=\"auth-error-msg\">\r\n                <i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\"></i>&nbsp;\r\n                <span id=\"lang-auth-error\" class=\"auth-error-msg-span\"></span>&nbsp;\r\n                <i class=\"fa fa-exclamation-triangle\" aria-hidden=\"true\"></i>\r\n            </div>\r\n        </div>\r\n    </div>\r\n\r\n    <div id=\"nav-userbox\" class=\"nav-box\">\r\n        <div class=\"triangle-up\"></div>\r\n        <div id=\"user-title\" class=\"box-title lang-user-title\"></div>\r\n        <div class=\"dropdown-menu-link\">\r\n            <span class=\"user-id\"></span>\r\n            <div id=\"user-title0\" class=\"lang-user-title0\" ></div>\r\n        </div>\r\n        <div class=\"dropdown-menu-link\">\r\n            <span class=\"user-password\"></span>\r\n            <a href=\"javascript:popupWindow('ModifyPassword.aspx')\"  id=\"user-title1\" class=\"lang-user-title1\"></a>\r\n        </div>\r\n        <div class=\"dropdown-menu-link\">\r\n            <span class=\"user-logout\"></span>\r\n            <a href=\"Logout.aspx\"  id=\"user-title2\" class=\"lang-user-title2\"></a>\r\n        </div>\r\n    </div>\r\n\r\n\r\n    <div id=\"nav-mainmenu\" class=\"nav-box\" >\r\n        <div class=\"triangle-up\"></div>\r\n        <div id=\"user-menu\" class=\"box-title langMenuList\"></div>\r\n        <select id=\"nav-system\"></select>\r\n    </div>\r\n\r\n    <br/>\r\n    \r\n    "));
		ContentPlaceHolder obj3 = __BuildControlcontentPlaceHolder();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n   \r\n</body>\r\n</html>\r\n"));
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
	}
}
