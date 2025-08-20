using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class mapping_aspx : Mapping, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public mapping_aspx()
	{
		base.AppRelativeVirtualPath = "~/Mapping.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/Mapping.aspx", "~/Mapping.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs" });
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
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/mapping" })));
		__w.Write("\r\n    ");
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/mapping" })));
		__w.Write("\r\n    <!--[if IE]>\r\n        <script src=\"js/html5.js\"></script>\r\n    <![endif]-->\r\n    <style type='text/css'>\r\n        ul {\r\n            list-style-type: none;\r\n        }\r\n    </style>\r\n");
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlcsrftoken()
	{
		HtmlInputHidden htmlInputHidden = (csrftoken = new HtmlInputHidden());
		htmlInputHidden.TemplateControl = this;
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "csrftoken";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private HtmlInputText __BuildControlLogUser()
	{
		HtmlInputText htmlInputText = (LogUser = new HtmlInputText());
		htmlInputText.TemplateControl = this;
		((IAttributeAccessor)htmlInputText).SetAttribute("type", "text");
		htmlInputText.ID = "LogUser";
		((IAttributeAccessor)htmlInputText).SetAttribute("style", "border:none");
		return htmlInputText;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlpl()
	{
		HtmlInputHidden htmlInputHidden = (pl = new HtmlInputHidden());
		htmlInputHidden.TemplateControl = this;
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "pl";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_L1()
	{
		Label label = (ref_L1 = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_L1";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_L1N()
	{
		Label label = (ref_L1N = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_L1N";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_L1P()
	{
		Label label = (ref_L1P = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_L1P";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_L2N()
	{
		Label label = (ref_L2N = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_L2N";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_PGID()
	{
		Label label = (ref_PGID = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_PGID";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_HIREID()
	{
		Label label = (ref_HIREID = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_HIREID";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_Pg()
	{
		Label label = (ref_Pg = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_Pg";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_FC()
	{
		Label label = (ref_FC = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_FC";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_MD()
	{
		Label label = (ref_MD = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_MD";
		return label;
	}

	[DebuggerNonUserCode]
	private void __BuildControlmainContent(Control __ctrl)
	{
		HtmlInputHidden obj = __BuildControlcsrftoken();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlInputText obj2 = __BuildControlLogUser();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		HtmlInputHidden obj3 = __BuildControlpl();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControlref_L1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		Label obj5 = __BuildControlref_L1N();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		Label obj6 = __BuildControlref_L1P();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		Label obj7 = __BuildControlref_L2N();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj7);
		Label obj8 = __BuildControlref_PGID();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj8);
		Label obj9 = __BuildControlref_HIREID();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj9);
		Label obj10 = __BuildControlref_Pg();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj10);
		Label obj11 = __BuildControlref_FC();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj11);
		Label obj12 = __BuildControlref_MD();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj12);
		__ctrl.SetRenderMethodDelegate(__RendermainContent);
	}

	private void __RendermainContent(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n     ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n    <div id=\"content\" ondrop=\"dropFixedObject(event)\" ondragover=\"allowDrop(event)\">\r\n        ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n        ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("\r\n        <div id=\"mapping_ref\" style=\"padding:5px;display:none\">\r\n            ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[5].RenderControl(__w);
		__w.Write("\r\n\r\n            ");
		parameterContainer.Controls[6].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[7].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[8].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[9].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[10].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[11].RenderControl(__w);
		__w.Write("\r\n        </div>\r\n        <div id=\"sidemenu\">\r\n            <div id=\"content2\" class=\"sidemenu_navbar\">\r\n                <div class=\"sidemenu_navbar\">\r\n                    <span id=\"MappingMenu_Tree\"></span>\r\n                </div>\r\n\r\n            </div>\r\n            <div id='tabs_mp'>\r\n\r\n                <div id=\"browser\">\r\n                </div>\r\n            </div>\r\n\r\n        </div>\r\n    </div>\r\n    <!--End #content-->\r\n    <div id=\"pad-screen\">\r\n        <div id=\"pad-skin\" class=\"ui-widget-content\" ondrop=\"dropFixedObject(event)\" ondragover=\"allowDrop(event)\">\r\n            <div id=\"pad-content\">\r\n                <div id=\"iframe\" style=\"overflow-y:auto\">\r\n                    <!--jquery 插入html 位址-->\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    ");
		if (HttpContext.Current.Request.Cookies["_lang"] != null)
		{
			_ = HttpContext.Current.Request.Cookies["_lang"].Value;
		}
		base.Response.WriteFile("DIALOGLIST/MappingDialog.htm");
		__w.Write("\r\n    <div id=\"processid\" style=\"display:none; cursor: default; background: #ebf2f9;width:100%;height:100%;\">\r\n        <div class=\"form-titlebar\"><span id=\"processid_process\"></span></div>\r\n        <div class=\"form-desc\"><span id=\"processid_warning\"></span></div>\r\n        <div class=\"wrapper\">\r\n            <ul class=\"flow-steps\">\r\n                <li id=\"s1\" class=\"on\"><a href=\"#\"><span id=\"processid_upload\"></span></a></li>\r\n                <li id=\"s2\"><a href=\"#\"><span id=\"processid_check\"></span></a></li>\r\n                <li id=\"s3\"><a href=\"#\"><span id=\"processid_update\"></span></a></li>\r\n            </ul>\r\n        </div>\r\n        <div id=\"fadingBarsG\">\r\n            <div id=\"fadingBarsG_1\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_2\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_3\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_4\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_5\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_6\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_7\" class=\"fadingBarsG\"></div>\r\n            <div id=\"fadingBarsG_8\" class=\"fadingBarsG\"></div>\r\n        </div>\r\n    </div>\r\n    <!-- right-bot floating setting menu -->\r\n    <div class=\"fixed-container form-inline\" id=\"search-input-container\" draggable=\"true\" ondragstart=\"dragFixedObject(event)\">\r\n        <div class=\"search-group-input\">\r\n            <input class=\"hover-input form-control\" id=\"search-input\" />\r\n            <select class=\"form-control\" id=\"search-filter\">\r\n                <option value=\"tagnm\" class=\"langName\">tagnm</option>\r\n                <option value=\"cm\" class=\"langPageText\">cm</option>\r\n                <option value=\"un\" class=\"langUnit\">un</option>\r\n                <option value=\"tp\" class=\"langTagType\">tp</option>\r\n            </select>\r\n            <a class=\"btn btn-warning floating-btn inner-floating-btn\" id=\"floating-search-btn\">\r\n                <i class=\"fa fa-search\"></i>\r\n            </a>\r\n            <a class=\"btn btn-success floating-btn inner-floating-btn UploadD\" id=\"MBatchUpload\">\r\n                <i class=\"fa fa-upload\"></i>\r\n            </a>\r\n            <a class=\"btn btn-info floating-btn inner-floating-btn UploadD\" id=\"MBatchDownload\">\r\n                <i class=\"fa fa-download\"></i>\r\n            </a>\r\n\r\n        </div>\r\n\r\n        <a class=\"btn btn-danger floating-btn\" id=\"floating-more-btn\"><i class=\"fa fa-bars\"></i></a>\r\n    </div>\r\n    <script type=\"text/javascript\">\r\n        getSystMenu('nav-system', '');\r\n        $.ajaxSetup({\r\n            cache: false,\r\n            async: false,\r\n            global: true,\r\n            beforeSend: function (xhr,settings) {\r\n                xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                 if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                        xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                    }\r\n            }\r\n        });\r\n        $.ajaxPrefilter(function (options) {\r\n            if (!options.beforeSend) {\r\n                options.beforeSend = function (xhr,settings) {\r\n                    xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                    if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                        xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                    }\r\n                }\r\n            }\r\n        });\r\n        $(function() {\r\n            $.get(\"device.aspx\", function(data) {\r\n                $(\"#iframe\").html(data);\r\n            });\r\n            if (typeof _gogo != \"undefined\") delete _gogo;\r\n\r\n            $('#mp').addClass('mpselected');\r\n\r\n            $('#mp').click(function() {\r\n                $('#mp').addClass('mpselected');\r\n                $('#gp').removeClass('mpselected');\r\n                $('#tabs_mp').show();\r\n                $('#tabs_gp').hide();\r\n                if (typeof _gogo1 != \"undefined\") clearInterval(_gogo1);\r\n            });\r\n            $(\"#sidemenu\").css('height', '786px');\r\n\r\n            $(\"#loading\").delay(1000).fadeOut(500);\r\n            $('.tb-border tbody tr:even').css(\"background-color\", \"#068\");\r\n            \r\n        });\r\n        \r\n\r\n        var vObj = GetPriv(location.pathname);\r\n        var vPrivObj = $.parseJSON(vObj.responseText);\r\n\r\n        if (vPrivObj.lev_id == 1) {\r\n            rw = \"Y\";\r\n        } else if (vPrivObj.lev_id == 2) {\r\n            rw = \"N\";\r\n        } else {\r\n            location.replace('Mainpage.aspx');\r\n        }\r\n    </script>\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(mapping_aspx __ctrl)
	{
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n"));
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
		return 733121498;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
