using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class diae_carbonarea_aspx : DIAE_carbonArea, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public diae_carbonarea_aspx()
	{
		base.AppRelativeVirtualPath = "~/DIAE_carbonArea.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DIAE_carbonArea.aspx", "~/DIAE_carbonArea.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("charset", "utf-8");
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control4()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control5()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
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
		HtmlMeta obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/DIAE_carbonArea" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/DIAE_carbonArea" }));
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
	private void __BuildControlTree(diae_carbonarea_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n     <div class=\"row\">\r\n        <div class=\"col-md-9\">\r\n            <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" ></span>\r\n            <br/>\r\n            <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\"/>\r\n            <div id=\"DIAE_carbonArea_Qbe\" class=\"sexyborder\">\r\n            <table id =\"QbeTable\" >\r\n                <tr><td><span id=\"Qbe_Name_Text\"></span></td><td><input type=\"text\" id=\"Qbe_Name\" value=\"\" maxlength=\"64\" /></td><td></td><td></td></tr>\r\n                \r\n            </table>\r\n            </div>\r\n            <div class=\"container-fluid\">\r\n                <img id=\"DIAE_carbonArea_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                <img id=\"DIAE_carbonArea_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                <img id=\"DIAE_carbonArea_Add\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n                <table id=\"DIAE_carbonArea_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\">\r\n                <thead>\r\n                    <tr>\r\n                        <th data-column-id=\"Id\" data-identifier=\"true\" data-type=\"numeric\" data-width=\"0%\"></th>\r\n                        <th data-column-id=\"Name\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"60%\"><span id=\"grid_Name_Text\"></span></th>\r\n                        <th data-column-id=\"ts\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"20%\"><span id=\"grid_ts_Text\"></span></th>\r\n                        <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"15%\"></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody></tbody>\r\n                </table>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbonArea\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" >\r\n        <form id=\"form_DIAE_carbonArea\"  method=\"post\">\r\n            <div class=\"dialogui_table\">\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"hidden\" name=\"DIAE_carbonArea_Id\" id=\"DIAE_carbonArea_Id\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonArea_Name_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input id=\"DIAE_carbonArea_Name\" data-validation-engine=\"validate[required,custom[onlyLetterNumber2]] text-input\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n                <div class=\"dialogui_tr\">\r\n                    <div class=\"dialogui_td1\"><span id=\"DIAE_carbonArea_ts_Text\"></span></div>\r\n                    <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_carbonArea_ts\" id=\"DIAE_carbonArea_ts\" readonly=\"readonly\" /></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td1\"></div>\r\n                    <div class=\"dialogui_td2\"></div>\r\n                </div>\r\n            </div>\r\n        <input type=\"hidden\" id=\"hidDIAE_carbonArea_Type\" value=\"Init\" />\r\n        <input type=\"hidden\" id=\"NameDuplicated\" value=\"\"/>\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbonArea_DeleteItem\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteItem_Text\">Do you want to delete the selected item?</span>\r\n        <span></span>\r\n    </div>\r\n    <div id=\"diasetDIAE_carbonArea_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteAllItem_Text\">Do you want to delete all selected items?</span>\r\n         <span></span>\r\n    </div>\r\n     "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n     \r\n</body>\r\n</html>"));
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
		return -1519711809;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
