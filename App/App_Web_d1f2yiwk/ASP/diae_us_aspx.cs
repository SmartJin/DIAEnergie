using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class diae_us_aspx : DIAE_us, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public diae_us_aspx()
	{
		base.AppRelativeVirtualPath = "~/DIAE_us.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DIAE_us.aspx", "~/DIAE_us.aspx.cs" });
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
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/DIAE_us" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/DIAE_us" })));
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
	private void __BuildControlTree(diae_us_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <div class=\"row\">\r\n            <div class=\"col-md-12\">\r\n                <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" >Users</span>\r\n                <br/>\r\n                <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\" />\r\n                <div id=\"DIAE_us_Qbe\" class=\"sexyborder\">\r\n                <table id =\"QbeTable\" >\r\n                    <tr><td><span id=\"Qbe_unm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_unm\" value=\"\" /></td><td><span id=\"Qbe_cnm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_cnm\" value=\"\" /></td><td><span id=\"Qbe_dept_Text\"></span></td><td><input type=\"text\" id=\"Qbe_dept\" value=\"\" /></td></tr>\r\n                    <tr><td><span id=\"Qbe_em_Text\"></span></td><td><input type=\"text\" id=\"Qbe_em\" value=\"\" /></td><td><span id=\"Qbe_mp_Text\"></span></td><td><input type=\"text\" id=\"Qbe_mp\" value=\"\" /></td><td><span id=\"Qbe_cm_Text\"></span></td><td><input type=\"text\" id=\"Qbe_cm\" value=\"\" /></td></tr>\r\n                    <tr><td><span id=\"Qbe_grp_Text\"></span></td><td><select multiple id=\"Qbe_grp_From\" style=\"width:62%\"></select> </td><td><input type=\"button\" id=\"btnTo\" value=\">\"  class=\"btn btn-xs btn-default\" /><br/><input type=\"button\" id=\"btnRtn\" value=\"<\" class=\"btn btn-xs btn-default\" /></td><td><select multiple id=\"Qbe_grp_To\"  style=\"width:62%\"></select></td><td></td></tr>\r\n                    <tr><td><span id=\"Qbe_hm_pg_Text\"></span></td><td><select id=\"Qbe_hm_pg\"></select></td><td><span id=\"Qbe_log_pg_Text\"></span></td><td><select id=\"Qbe_log_pg\"></select></td></tr>\r\n                </table>\r\n                </div>\r\n                <div class=\"container-fluid\">\r\n                    <img id=\"DIAE_us_DeleteAll\" alt=\"\" src=\"img/icon16k_trashcan1.png\" class=\"btnDelete\" />\r\n                    <img id=\"DIAE_us_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                    <img id=\"DIAE_us_Add\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n                    <br/>\r\n                    <table id=\"DIAE_us_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\" >\r\n                        <thead>\r\n                            <tr>\r\n                                <th data-column-id=\"uid\" data-identifier=\"true\" data-type=\"numeric\"   data-align=\"center\" data-width=\"0%\">&nbsp</th>\r\n                                <th data-column-id=\"unm\"  data-type=\"cell\"  data-width=\"10%\"><span id=\"grid_unm_Text\"></span></th>\r\n                                <th data-column-id=\"cnm\" data-order=\"asc\" data-align=\"center\" data-header-align=\"center\" data-width=\"10%\"><span id=\"grid_cnm_Text\"></span></th>\r\n                                <th data-column-id=\"dept\" data-css-class=\"cell\"  data-filterable=\"true\" data-width=\"15%\"><span id=\"grid_dept_Text\"></span></th>\r\n                                <th data-column-id=\"em\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"15%\"><span id=\"grid_em_Text\"></span></th>\r\n                                <th data-column-id=\"mp\" data-type=\"cell\"  data-width=\"10%\"><span id=\"grid_mp_Text\"></span></th>\r\n                                <th data-column-id=\"log_name\" data-type=\"cell\"  data-width=\"10%\"><span id=\"grid_log_name_Text\"></span></th>\r\n                                <th data-column-id=\"hm_name\" data-type=\"cell\"  data-width=\"10%\"><span id=\"grid_hm_name_Text\"></span></th>\r\n                                <th data-column-id=\"grp\" data-formatter=\"link\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_grp_Text\"></span></th>\r\n                                <th data-column-id=\"grpid\" data-visible=\"false\"></th>\r\n                                <th data-column-id=\"cm\" data-formatter=\"cell\" data-sortable=\"false\" data-width=\"10%\"><span id=\"grid_cm_Text\"></span></th>\r\n                                <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"10%\"></th>\r\n                            </tr>\r\n                         </thead>\r\n                         <tbody></tbody>\r\n                      </table>\r\n                </div>\r\n            </div>\r\n        </div> \r\n    <div id=\"diasetDIAE_us\"  data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\">\r\n    <form id=\"form_DIAE_us\"  method=\"post\">\r\n        <div class=\"dialogui_table\">\r\n        <div class=\"dialogui_tr\"> \r\n            <div class=\"dialogui_td1\"></div> <div class=\"dialogui_td2\"> <input type=\"hidden\" name=\"DIAE_us_uid\" id=\"DIAE_us_uid\"     /></div>\r\n        </div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_unm_Text\"></span></div><div class=\"dialogui_td2\"> <input type=\"text\" name=\"DIAE_us_unm\" id=\"DIAE_us_unm\"   data-validation-engine=\"validate[required,custom[onlyLetterNumber1]] text-input\"    /></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_pw_Text\"></span></div><div class=\"dialogui_td2\"> <input type=\"password\" name=\"DIAE_us_pw\" id=\"DIAE_us_pw\"    data-validation-engine=\"validate[required,custom[onlypwd]] text-input\" /></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_pw1_Text\"> </span></div><div class=\"dialogui_td2\"> <input type=\"password\" name=\"DIAE_us_pw1\" id=\"DIAE_us_pw1\"    data-validation-engine=\"validate[required,equals[DIAE_us_pw],custom[onlypwd]] text-input\"   /></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_cnm_Text\"></span></div><div class=\"dialogui_td2\"> <input type=\"text\" name=\"DIAE_us_cnm\" id=\"DIAE_us_cnm\"  data-validation-engine=\"validate[required,custom[onlyLetterNumber1]] text-input\"  /></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id =\"DIAE_us_dept_Text\"></span></div><div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_us_dept\" id=\"DIAE_us_dept\"  data-validation-engine=\"validate[required,custom[onlyLetterNumber1]] text-input\"  /></div></div>  \r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id =\"DIAE_us_em_Text\"></span></div><div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_us_em\" id=\"DIAE_us_em\"  data-validation-engine=\"validate[required,custom[email]] text-input\"   /></div></div>  \r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_mp_Text\"></span></div><div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_us_mp\" id=\"DIAE_us_mp\"  data-validation-engine=\"validate[required,custom[phone]] text-input\"  /></div></div>  \r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_cm_Text\"></span></div><div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_us_cm\" id=\"DIAE_us_cm\" data-validation-engine=\"validate[custom[onlyLetterNumber1]]text-input\"  /></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_grp_Text\"> </span></div><div class=\"dialogui_td2\"><select style=\"width:150px\" multiple id=\"DIAE_us_grpFrom\" name =\"DIAE_us_grpFrom\"></select></div><div class=\"dialogui_btntd\"><center><input type=\"button\" id=\"btngrpTo\" value=\">\"  class=\"btn btn-xs btn-default\" /><br/><input type=\"button\" id=\"btngrpRtn\" value=\"<\" class=\"btn btn-xs btn-default\" /></center></div><div class=\"dialogui_td6\"><select  style=\"width:100%\" multiple id=\"DIAE_us_grpTo\" name =\"DIAE_us_grpTo\"  data-validation-engine=\"validate[funcCall[validateGrp[DIAE_us_grpTo]]] text-input\" ></select></div></div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_log_pg_Text\"> </span></div><div class=\"dialogui_td1\"><select id=\"DIAE_us_log_pg\" data-validation-engine=\"validate[required]\" ></select></div></div>\r\n        <!--<div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_hm_pg_Text\">Preview Page</span></div><div class=\"dialogui_td1\"><select id=\"DIAE_us_hm_pg\" data-validation-engine=\"validate[required]\" ></select></div></div>-->\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_play_Text\">Auto Play</span></div><div class=\"dialogui_td1\"><input type=\"checkbox\" id =\"DIAE_us_play\"/></div></div>\r\n        <div class=\"dialogui_tr\" id=\"PreviewPageDiv\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_hm_pg_Text\">Preview Page</span></div><div class=\"dialogui_td1\"><select id=\"DIAE_us_hm_pg\"  ></select></div></div>\r\n        <div class=\"dialogui_tr\" id=\"Div1\"><div class=\"dialogui_td1\"></div><div class=\"dialogui_td5\"></div></div>\r\n        <div class=\"dialogui_tr\" id=\"AutoPlayDiv\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_pgplay_Text\">Detail</span></div><div class=\"dialogui_td5\">\r\n            <select id=\"DIAE_pgplay_pgid\"  ></select> <select id=\"DIAE_pgplay_itv\"><option value=\"8\">8</option><option value=\"9\">9</option><option value=\"10\">10</option><option value=\"11\">11</option><option value=\"12\">12</option><option value=\"13\">13</option><option value=\"14\">14</option><option value=\"15\">15</option><option value=\"16\">16</option><option value=\"17\">17</option><option value=\"18\">18</option><option value=\"19\">19</option><option value=\"20\">20</option><option value=\"30\">30</option><option value=\"60\">60</option><option value=\"120\">120</option><option value=\"180\">180</option><option value=\"240\">240</option><option value=\"300\">300</option></select> <img id=\"btnPlayAdd\" alt=\"\"  src=\"img/Add1.png\" class=\"btnAdd\" />\r\n            <table id=\"DIAE_pgplay_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\" >\r\n                <thead>\r\n                    <tr>\r\n                        <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"10%\"></th>\r\n                        <th data-column-id=\"updown\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"20%\"></th>\r\n                        <th data-column-id=\"upgid\" data-identifier=\"true\" data-type=\"numeric\"   data-width=\"0%\"></th>\r\n                        <th data-column-id=\"uid\"  data-type=\"numeric\"   data-width=\"0%\"></th>\r\n                        <th data-column-id=\"pgid\" data-type=\"numeric\"  data-width=\"0%\"></th>\r\n                        <th data-column-id=\"pgnm\"  data-css-class=\"cell\" data-align=\"left\" data-header-align=\"center\" data-width=\"57%\"><span id=\"DIAE_pgplay_grid_pgnm\"></span></th>\r\n                        <th data-column-id=\"itv\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"13%\"><span id=\"DIAE_pgplay_grid_itv\"></span></th>\r\n                        <th data-column-id=\"kid\" data-css-class=\"cell\" data-width=\"0%\"></th>\r\n                    </tr>\r\n                </thead>\r\n                <tbody></tbody>\r\n            </table>\r\n        </div>\r\n        </div>\r\n        <div class=\"dialogui_tr\"><div class=\"dialogui_td1\"><span id=\"DIAE_us_ts_Text\">Updated Date</span></div><div class=\"dialogui_td2\"><input type=\"text\" name=\"DIAE_us_ts\" id=\"DIAE_us_ts\" readonly=\"readonly\" /></div></div>\r\n        </div>\r\n        <input type=\"hidden\" id=\"hidDIAE_us_Type\" value=\"Init\" />\r\n    </form>\r\n</div>\r\n<div id=\"diasetDIAE_us_DeleteItem\"  title=\"delete\" style=\"display:none\">\r\n<span id=\"DeleteItem_Text\">Do you want to delete the selected item?</span>\r\n<span></span>\r\n</div>\r\n<div id=\"diasetDIAE_us_DeleteAll\"  title=\"delete\" style=\"display:none\">\r\n<span id=\"DeleteAllItem_Text\">Do you want to delete all selected items?</span>\r\n<span></span>\r\n</div>\r\n    <div id=\"PrivGrpDetail\"  class=\"ui-panel\" style=\"display:none;\">\r\n<div class=\"ui-panel-title\"><input type=\"button\" id=\"btnClose\" class=\"ui-panel-hide\" value=\"X\" /><span id=\"PrivDetail_Title\"></span></div>\r\n<div id=\"PrivDetail\" class=\"ui-panel-content\"  >\r\n<div class=\"dialogui_table\">\r\n    <div class=\"dialogui_tr\"> \r\n        <div class=\"dialogui_td1\"> <select id=\"DIAE_us_grp\" size=\"3\" style=\"width:100%\"> </select></div>\r\n        <div class=\"dialogui_td2\"></div>\r\n    </div>\r\n    <div class=\"dialogui_tr\"> \r\n    <div class=\"dialogui_td1\"></div>\r\n    <div class=\"dialogui_td3\" style =\"overflow:auto;\" > \r\n        <table id=\"gridpriv\" class=\"tb-border\">\r\n            <thead>\r\n                <tr>\r\n                    <th style=\"width:40%\"></th>\r\n                    <th style=\"width:60%\"><span id=\"PrivSetGv_name_Text\"> </span></th>\r\n                    <th style=\"width:0%;display:none;\" ></th>          \r\n                </tr>\r\n            </thead>\r\n            <tbody></tbody>\r\n        </table>\r\n     </div>\r\n </div>\r\n</div>\r\n</div>\r\n</div>\r\n     "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n     \r\n     \r\n</html>\r\n"));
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
