using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class event_alm_aspx : Event_Alm, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public event_alm_aspx()
	{
		base.AppRelativeVirtualPath = "~/Event_Alm.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Event_Alm.aspx", "~/Event_Alm.aspx.cs" });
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
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/Event_Alm" })));
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/Event_Alm" })));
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n          "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n        "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(event_alm_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n        <div class=\"row\">\r\n            <div class=\"col-md-9\">\r\n                <img src=\"img/icon16b_square.png\" class=\"btnShow\"/><span id=\"Program_Title\" ></span>\r\n                <br/>\r\n                <img id=\"btnShow\" alt=\"\" src=\"img/icon16k_mup2.png\" class=\"btnShow\" />\r\n                <div id=\"DIAE_ast_Qbe\" class=\"sexyborder\">\r\n                    <table id =\"QbeTable\" >\r\n                        <tr><td><span id=\"Qbe_Type_Text\"></span></td><td><select id=\"Qbe_Type\"><option value=\"\"></option><option value=\"tag\"></option><option value=\"script\"></option><option value=\"ag\"></option></select></td><td></td><td></td><td></td><td></td></tr>\r\n                        <tr><td><span id=\"Qbe_kid_Text\" style=\"display:none;\"></span><span id=\"Qbe_tp_Text\"></span></td><td><select style=\"display:none\" id=\"Qbe_kid\"></select><select id=\"Qbe_tp\" ><option value=\"\"></option><option value=\"1\"></option><option value=\"2\"></option><option value=\"3\"></option><option value=\"4\"> </option><option value=\"5\"></option><option value=\"6\"></option><option value=\"7\"></option><option value=\"8\"></option><option value=\"9\"></option></select></td><td></td><td></td><td></td><td></td></tr>\r\n                        <tr id=\"tag_div\"><td><span id =\"Qbe_hier_Text\"></span></td><td style=\"width:30%\">\r\n                        <div  id=\"Qbe_hier\" style=\"display:inline-table\">\r\n                            <input type=\"text\" class=\"nodes_title\" size=\"17\" style=\"border:1px solid #aaa\" disabled=\"disabled\" />\r\n                            <input type=\"hidden\" id=\"parent_key\" class=\"nodes_key\" />\r\n                            <div class=\"hier\"><span class=\"triangle\"></span></div>\r\n                        </div>\r\n                        <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;z-index:1000\">\r\n                          <div id=\"Qbe_hierdd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                        </div>\r\n                        </td>\r\n                        <td><span id =\"Qbe_eq_Text\"></span></td><td td style=\"width:20%\"><select id=\"Qbe_eq\"></select></td><td><span id =\"Qbe_tag_Text\"></span></td><td style=\"width:20%\"><select id=\"Qbe_tag\"></select></td></tr>\r\n                        <tr id=\"fb_div\"><td><span id =\"Qbe_hier_fb_Text\"></span></td><td>\r\n                        <div  id=\"Qbe_hier_fb\" style=\"display:inline-table\">\r\n                            <input type=\"text\" class=\"nodes_title\" size=\"17\" style=\"border:1px solid #aaa\" disabled=\"disabled\"/>\r\n                            <input type=\"hidden\" id=\"Hidden1\" class=\"nodes_key\" />\r\n                            <div class=\"hier\"><span class=\"triangle\"></span></div>\r\n                        </div>\r\n                        <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;z-index:1000\">\r\n                          <div id=\"Qbe_hier_fbdd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                        </div>\r\n\r\n                        </td>\r\n                        <td><span id =\"Qbe_tag_fb_Text\"></span></td><td><select id=\"Qbe_fb\"></select></td><td></td></tr>\r\n                        <tr id=\"ag_div\"><td><span id =\"Qbe_ag_Text\"></span></td><td><select id=\"Qbe_ag\"></select></td><td><span id=\"Qbe_eq_ag_Text\"></span></td><td><select id=\"Qbe_eq_ag\"></select></td><td><span id=\"Qbe_tag_ag_Text\"></span></td><td><select id=\"Qbe_tag_ag\"></select></td></tr>\r\n                        <tr><td><span id=\"Qbe_ts_Text\"></span></td><td colspan=\"4\"><input type=\"text\" id=\"Qbe_ts_dates\" value=\"\" /><select id=\"Qbe_ts_hours\"></select>:<select id=\"Qbe_ts_mins\"></select> <input type=\"text\" id=\"Qbe_ts_datee\" value=\"\" /> <select id=\"Qbe_ts_houre\"></select>:<select id=\"Qbe_ts_mine\"></select> </td><td></td></tr>\r\n                        <tr><td><span id=\"Qbe_rcts_Text\"></span></td><td colspan=\"4\"><input type=\"text\" id=\"Qbe_rcts_dates\" value=\"\" /><select id=\"Qbe_rcts_hours\"></select>:<select id=\"Qbe_rcts_mins\"></select> <input type=\"text\" id=\"Qbe_rcts_datee\" value=\"\" /> <select id=\"Qbe_rcts_houre\"></select>:<select id=\"Qbe_rcts_mine\"></select> </td><td></td></tr>\r\n                     </table>\r\n                 </div>\r\n                 <div class=\"container-fluid\">\r\n                    <img id=\"DIAE_ast_Confirm\" alt=\"\" src=\"img/icon16_checked1.png\" class=\"btnQuery\"/>\r\n                    <img id=\"DIAE_ast_Export\" alt=\"\" src=\"img/icon16k_export.png\" class=\"btnQuery\"/>\r\n                    <img id=\"DIAE_ast_Query\" alt=\"\"  src=\"img/query.png\" class=\"btnQuery\" />\r\n                    <br/>\r\n                    <table id=\"DIAE_ast_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\" >\r\n                        <thead>\r\n                            <tr>\r\n                                <th data-column-id=\"ahid\" data-identifier=\"true\" data-type=\"numeric\"   data-align=\"center\" data-width=\"0%\">&nbsp</th>\r\n                                <th data-column-id=\"eqnm\"  data-type=\"cell\"  data-width=\"100px\"><span id=\"grid_eqnm_Text\"> </span></th>\r\n                                <th data-column-id=\"tagnm\"  data-type=\"cell\"  data-width=\"100px\"><span id=\"grid_tagnm_Text\"> </span></th>\r\n                                <th data-column-id=\"tpnm\"  data-formatter=\"commands\"  data-width=\"100px\"><span id=\"grid_tpnm_Text\"> </span></th>\r\n                                <th data-column-id=\"vl\" data-type=\"cell\" data-width=\"100px\"><span id=\"grid_vl_Text\"> </span></th>\r\n                                <th data-column-id=\"comment\" data-css-class=\"cell\" data-filterable=\"true\" data-width=\"100px\"><span id=\"grid_comment_Text\"></span></th>\r\n                                <th data-column-id=\"ack\" data-order=\"asc\" data-align=\"center\" data-header-align=\"center\" data-width=\"10%\"><span id=\"grid_ack_Text\"></span></th>\r\n                                <th data-column-id=\"rtn\" data-css-class=\"cell\"  data-filterable=\"true\" data-width=\"10%\"><span id=\"grid_rtn_Text\"></span></th>\r\n                                <th data-column-id=\"cfm\" data-css-class=\"cell\"  data-filterable=\"true\" data-width=\"10%\"><span id=\"grid_cfm_Text\"></span></th>\r\n                                <th data-column-id=\"cfmusername\" data-css-class=\"cell\" data-filterable=\"true\" data-width=\"10%\"><span id=\"grid_cfmusername_Text\"></span></th>\r\n                             </tr>\r\n                         </thead>\r\n                         <tbody></tbody>\r\n                    </table>\r\n                </div>\r\n            </div>\r\n        </div>\r\n        <input type=\"hidden\" id=\"noData\" value=\"\"/>\r\n        <select id=\"tp_hidden\" style=\"display:none;\" ><option value=\"1\">High High</option><option value=\"2\">High</option><option value=\"3\">Low</option><option value=\"4\">Low Low</option><option value=\"5\">PHigh</option><option value=\"6\">PLow</option><option value=\"7\">Peak</option><option value=\"8\">Off Peak</option><option value=\"9\">Flat</option></select>\r\n        <div id=\"diasetDIAE_ast_ConfirmAll\"  title=\"confirm\" style=\"display:none\">\r\n        <span id=\"ConfirmAllItem_Text\">Do you want to confirm all selected items?</span>\r\n        <span></span>\r\n        </div>\r\n\r\n        "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    </body>\r\n     \r\n</html>\r\n"));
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
