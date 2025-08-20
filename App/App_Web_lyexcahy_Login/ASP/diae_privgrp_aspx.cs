using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class diae_privgrp_aspx : DIAE_privgrp, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public diae_privgrp_aspx()
	{
		base.AppRelativeVirtualPath = "~/DIAE_privgrp.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DIAE_privgrp.aspx", "~/DIAE_privgrp.aspx.cs" });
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
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/DIAE_privgrp" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/DIAE_privgrp" })));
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
	private void __BuildControlTree(diae_privgrp_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"row\">\r\n        <div class=\"col-md-12\">\r\n            <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" >Users</span>\r\n            <br/>\r\n            <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\"/>\r\n            <div id=\"DIAE_privgrp_Qbe\" class=\"sexyborder\">\r\n                <table id =\"QbeTable\" >\r\n                    <tr><td><span id=\"Qbe_name_Text\"></span></td><td><input type=\"text\" id=\"Qbe_name\" value=\"\"  /></td><td></td><td></td><td></td><td></td></tr>\r\n                    <tr><td style=\"display:none\"><span id=\"Qbe_kid_Text\"></span></td><td style=\"display:none\"><select id=\"Qbe_kid\" ></select></td><td><span id=\"Qbe_cm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_cm\" value=\"\" /></td><td><span id=\"Qbe_hier_Text\"></span></td><td>\r\n                    <div  id=\"Qbe_hier\" style=\"display:inline-table\">\r\n                        <input type=\"text\" class=\"nodes_title\" size=\"17\" style=\"border:1px solid #aaa\"  disabled=\"disabled\"/>\r\n                        <input type=\"hidden\" class=\"nodes_key\" />\r\n                        <div class=\"hier\"><span class=\"triangle\"></span></div>\r\n                    </div>\r\n                    <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto; z-index:999;\">\r\n                    <div id=\"Qbe_hierdd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                    </div></td><td></td><td></td></tr>\r\n                </table>\r\n            </div>\r\n            <div class=\"container-fluid\">\r\n                <img id=\"DIAE_privgrp_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                <img id=\"DIAE_privgrp_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                <img id=\"DIAE_privgrp_Add\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n                <table id=\"DIAE_privgrp_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th data-column-id=\"grp_id\" data-identifier=\"true\" data-type=\"numeric\" data-visible=\"true\"  data-align=\"center\" data-width=\"0%\">&nbsp</th>\r\n                            <th data-column-id=\"kid\"  data-type=\"cell\" data-visible=\"false\"  data-width=\"0%\"><span id=\"grid_kid_Text\"> </span></th>\r\n                            <th data-column-id=\"name\"  data-type=\"cell\"  data-width=\"20%\"><span id=\"grid_name_Text\"> </span></th>\r\n                            <th data-column-id=\"hiers\" data-formatter=\"commands\" data-align=\"center\" data-header-align=\"center\" data-width=\"48%\"><span id=\"grid_hiers_Text\"></span></th>\r\n                            <th data-column-id=\"grp\" data-formatter=\"link\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_grp_Text\"></span></th>\r\n                            <th data-column-id=\"menu\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_menu_Text\"></span></th>\r\n                            <th data-column-id=\"cm\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_cm_Text\"></span></th>\r\n                            <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"10%\"></th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody></tbody>\r\n                </table>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <div id=\"diasetDIAE_privgrp\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\">\r\n        <form id=\"form_DIAE_privgrp\"  method=\"post\">\r\n         <div class=\"dialogui_table\">\r\n         <div class=\"dialogui_tr\"> \r\n             <div class=\"dialogui_td1\"></div> \r\n             <div class=\"dialogui_td2\"> <input type=\"hidden\" name=\"DIAE_privgrp_grp_id\" id=\"DIAE_privgrp_grp_id\" /></div>\r\n         </div>\r\n         <div class=\"dialogui_tr\">\r\n             <div class=\"dialogui_td1\" style=\"display:none\"><span id=\"DIAE_privgrp_kid_Text\">Device</span></div>\r\n             <div class=\"dialogui_td2\" style=\"display:none\"> <select name=\"DIAE_privgrp_kid\" id=\"DIAE_privgrp_kid\"  data-validation-engine=\"validate[required] text-input\"  ></select></div>\r\n             <div class=\"dialogui_td1\"><span id=\"DIAE_privgrp_name_Text\">Name</span></div>\r\n             <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_privgrp_name\" id=\"DIAE_privgrp_name\" data-validation-engine=\"validate[required,custom[onlyLetterNumber1]]text-input\"   /></div>\r\n         </div>\r\n         <div class=\"dialogui_tr\">\r\n             <div class=\"dialogui_td1\"><span id=\"DIAE_privgrp_hier_Text\">Hierarchy</span></div>\r\n             <div class=\"dialogui_td3\">\r\n                 <div id=\"DIAE_privgrp_hier\" style=\"display:inline-table\">\r\n                 <input type=\"text\" class=\"nodes_title\" size=\"37\" style=\"border:1px solid #aaa\" readonly=\"readonly\"  data-validation-engine=\"validate[required] text-input\" />\r\n                 <input type=\"hidden\" class=\"nodes_key\" />\r\n                 <div class =\"hier\"><span class=\"triangle\"></span></div>\r\n                 </div>\r\n                 <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;z-index:999;\">\r\n                 <div id=\"DIAE_privgrp_hierdd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                 </div>\r\n                 <div id=\"divDIAE_privgrp_menu\" >\r\n                     <input type=\"checkbox\" id=\"DIAE_privgrp_menu\" /><span id=\"DIAE_privgrp_menu_Text\"></span>\r\n                 </div>\r\n             </div>\r\n          \r\n         </div>  \r\n         <div class=\"dialogui_tr\">\r\n             <div class=\"dialogui_td1\"> <span id=\"DIAE_privgrp_pri_Text\">Privilege</span></div>\r\n             <div class=\"dialogui_td3\"> \r\n                 <table id=\"PrivSetGv\" class=\"tb-border\">\r\n                 <thead>\r\n                 <tr>\r\n                 <th style=\"width:34%\"></th>\r\n                 <th style=\"width:66%\"><span id=\"PrivSetGv_name_Text\"> </span></th>\r\n                 <th style=\"width:0%;display:none;\" ></th>\r\n                 </tr>\r\n                 </thead>\r\n                 <tbody></tbody>\r\n                 </table>\r\n            </div>\r\n         </div>            \r\n         <div class=\"dialogui_tr\">\r\n             <div class=\"dialogui_td1\"><span id=\"DIAE_privgrp_cm_Text\">Comment</span></div>\r\n             <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_privgrp_cm\" id=\"DIAE_privgrp_cm\"  data-validation-engine=\"validate[custom[onlyLetterNumber1]]text-input\" /></div>\r\n         </div>\r\n         <div class=\"dialogui_tr\">\r\n            <div class=\"dialogui_td1\"><span id=\"DIAE_privgrp_ts_Text\">Updated Date</span></div>\r\n            <div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_privgrp_ts\" id=\"DIAE_privgrp_ts\" readonly=\"readonly\" /></div>\r\n         </div>\r\n         </div>\r\n         <input type=\"hidden\" id=\"hidDIAE_privgrp_Type\" value=\"Init\" />\r\n        </form>\r\n    </div>\r\n    <div id=\"diasetDIAE_privgrp_DeleteItem\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteItemText\">Do you want to delete the selected item?</span>\r\n        <span></span>\r\n    </div>\r\n    <div id=\"diasetDIAE_privgrp_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n        <span id=\"DeleteAllItemText\">Do you want to delete all selected items?</span>\r\n         <span></span>\r\n    </div>\r\n    <div style=\"display:none;\">\r\n    <div id=\"Hiers_hidden\" style=\"display:inline-table\">\r\n    <input type=\"text\" class=\"nodes_title\" size=\"17\" style=\"height:20px;border:1px solid #aaa\" />\r\n    <input type=\"hidden\" class=\"nodes_key\" />\r\n    <div style=\"height:20px;width:20px;border:1px solid #aaa;float:right\"><span class=\"triangle\"></span></div>\r\n</div>\r\n<div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;\">\r\n<div id=\"Hiers_hiddendd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n</div>\r\n</div>\r\n<div id=\"PrivGrpDetail\"  class=\"ui-panel\" style=\"display:none;\">\r\n    <div class=\"ui-panel-title\"><input type=\"button\" id=\"btnClose\" class=\"ui-panel-hide\" value=\"X\" /><span id=\"PrivDetail_Title\"></span></div>\r\n    <div id=\"PrivDetail\" class=\"ui-panel-content\" >\r\n    <div class=\"dialogui_table\">\r\n        <div class=\"dialogui_tr\"> \r\n            <div class=\"dialogui_td1\"><select id=\"DIAE_privgrp_grp\" size=\"1\" style=\"width:100%\"></select></div> \r\n            <div class=\"dialogui_td2\"></div>\r\n        </div>\r\n        <div class=\"dialogui_tr\"> \r\n            <div class=\"dialogui_td1\"></div>\r\n            <div class=\"dialogui_td3\" > \r\n                <table id=\"gridpriv\" class=\"tb-border\">\r\n                    <thead>\r\n                    <tr>\r\n                        <th style=\"width:40%\"></th>\r\n                        <th style=\"width:60%\"><span id=\"PrivDetail_name_Text\"> 名稱</span></th>\r\n                    </tr>\r\n                    </thead>\r\n                    <tbody></tbody>\r\n                </table>\r\n         </div>\r\n     </div>\r\n    </div>\r\n    </div>\r\n</div>\r\n   "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n</body>\r\n   \r\n\r\n</html>\r\n"));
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
		return -1956515894;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
