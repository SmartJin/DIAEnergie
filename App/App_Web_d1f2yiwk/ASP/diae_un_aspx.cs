using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class diae_un_aspx : DIAE_un, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public diae_un_aspx()
	{
		base.AppRelativeVirtualPath = "~/DIAE_un.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DIAE_un.aspx", "~/DIAE_un.aspx.cs" });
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
	private HtmlLink __BuildControl__control5()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlMeta obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlLink obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/DIAE_un" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/DIAE_un" })));
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlcsrfForm1()
	{
		HtmlForm htmlForm = (csrfForm1 = new HtmlForm());
		htmlForm.ID = "csrfForm1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n      "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(diae_un_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"row\">\r\n        <div class=\"col-md-12\">\r\n            <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" ></span>\r\n            <br/>\r\n            <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\"/>\r\n            <div id=\"DIAE_un_Qbe\" class=\"sexyborder\">\r\n            <table id =\"QbeTable\" >\r\n                <tr><td><span id=\"Qbe_tp_Text\"></span></td><td><select id=\"Qbe_tp\"><option value=\"\"></option><option value=\"0\"></option><option value=\"1\"></option></select></td><td></td><td></td><td></td><td></td></tr>\r\n                <tr><td><span id=\"Qbe_unm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_unm\" value=\"\" /></td><td><span id=\"Qbe_en_Text\"></span></td><td><select id=\"Qbe_en\"><option value=\"\"></option><option value=\"0\"></option><option value=\"1\"></option><option value=\"2\"></option><option value=\"3\"></option><option value=\"4\"></option><option value=\"5\"></option><option value=\"6\"></option><option value=\"7\"></option><option value=\"a\"></option></select></td><td><span id=\"Qbe_cm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_cm\" value=\"\" /></td></tr>\r\n            </table>\r\n            </div>\r\n            <div class=\"container-fluid\">\r\n                <img id=\"DIAE_un_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                <img id=\"DIAE_un_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                <img id=\"DIAE_un_Add\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n                <table id=\"DIAE_un_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\">\r\n                <thead>\r\n                    <tr>\r\n                        <th data-column-id=\"unid\" data-identifier=\"true\" data-type=\"numeric\" data-width=\"0%\"><span> </span></th>\r\n                        <th data-column-id=\"unm\" data-formatter=\"cell\" data-type=\"string\" data-width=\"40%\"><span id=\"grid_unm_Text\"> </span></th>\r\n                        <th data-column-id=\"enm\" data-formatter=\"commands\" data-width=\"15%\"><span id=\"grid_enm_Text\"></span></th>\r\n                        <th data-column-id=\"cm\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"30%\"><span id=\"grid_cm_Text\"></span></th>\r\n                        <th data-column-id=\"tpnm\" data-formatter=\"commands\" data-width=\"15%\"><span id=\"grid_tpnm_Text\"></span></th>\r\n                        <th data-column-id=\"abbreviation\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"30%\"><span id=\"grid_abbreviation_Text\"></span></th>\r\n                        <th data-column-id=\"ts\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"20%\"><span id=\"grid_ts_Text\"></span></th>\r\n                        <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"10%\"></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody></tbody>\r\n                </table>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div id=\"diasetDIAE_un\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_DIAE_un\"  method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"hidden\" name=\"DIAE_un_unid\" id=\"DIAE_un_unid\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_un_unm_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"> <input id=\"DIAE_un_unm\" data-validation-engine=\"validate[required,funcCall[Chk_Field[DIAE_un_unm]],custom[onlyLetterNumber1]] text-input\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_un_en_Text\">Name</span></div>\r\n                    <div class=\"dialogui_td2\">\r\n                        <select id=\"DIAE_un_en\" data-validation-engine=\"validate[required]\">\r\n                            <option value=\"\"></option>\r\n                            <option value=\"0\"></option>\r\n                            <option value=\"1\"></option>\r\n                            <option value=\"2\"></option>\r\n                            <option value=\"3\"></option>\r\n                            <option value=\"4\"></option>\r\n                            <option value=\"5\"></option>\r\n                            <option value=\"6\"></option>\r\n                            <option value=\"7\"></option>\r\n                            <option value=\"a\"></option>\r\n                        </select>\r\n                    </div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_un_abbreviation_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_un_abbreviation\" id=\"DIAE_un_abbreviation\" data-validation-engine=\"validate[custom[onlyLetterNumber2]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_un_cm_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_un_cm\" id=\"DIAE_un_cm\"  data-validation-engine=\"validate[custom[onlyLetterNumber1]]text-input\"  /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_un_ts_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_un_ts\" id=\"DIAE_un_ts\" readonly=\"readonly\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n        <input type=\"hidden\" id=\"hidTp1\" value=\"\" />\r\n        <input type=\"hidden\" id=\"hidTp0\" value=\"\" />\r\n        <input type=\"hidden\" id=\"hidDIAE_un_Type\" value=\"Init\" />\r\n        <input type=\"hidden\" id=\"UnitNameDuplicated\" value=\"\"/>\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetDIAE_un_DeleteItem\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteItem_Text\">Do you want to delete the selected item?</span>\r\n        <span></span>\r\n    </div>\r\n    <div id=\"diasetDIAE_un_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteAllItem_Text\">Do you want to delete all selected items?</span>\r\n         <span></span>\r\n    </div>\r\n    "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n    \r\n</html>\r\n"));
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
		return -1956515894;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
