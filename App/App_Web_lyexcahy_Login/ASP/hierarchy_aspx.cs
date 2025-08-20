using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class hierarchy_aspx : Hierarchy, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public hierarchy_aspx()
	{
		base.AppRelativeVirtualPath = "~/Hierarchy.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/Hierarchy.aspx", "~/Hierarchy.aspx.cs" });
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
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/hierarchy" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/hierarchy" }));
		base.Response.Write("<script type='text/javascript' src='js/languages/jquery.validationEngine-" + text + ".js' charset='utf-8'></script>");
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlpl()
	{
		HtmlInputHidden htmlInputHidden = (pl = new HtmlInputHidden());
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "pl";
		return htmlInputHidden;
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
	private Panel __BuildControlPanel6()
	{
		Panel panel = (Panel6 = new Panel());
		panel.ApplyStyleSheetSkin(this);
		panel.ID = "Panel6";
		panel.CssClass = "ContentPanel";
		((IParserAccessor)panel).AddParsedSubObject((object)new LiteralControl("\r\n                <table id=\"treetable\" class=\"tb-border\">\r\n                    <thead>\r\n                    </thead>\r\n                    <tfoot>\r\n                        <tr>\r\n                            <td colspan=\"8\"><div id=\"emstfoot\"></div></td>\r\n                        </tr>\r\n                    </tfoot>\r\n                    <tbody>\r\n                    </tbody>\r\n                </table>\r\n            "));
		return panel;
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
		HtmlInputHidden obj = __BuildControlpl();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		Image obj2 = __BuildControlImage2();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		Panel obj3 = __BuildControlPanel6();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj3);
		HiddenField obj4 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj4);
		htmlForm.SetRenderMethodDelegate(__Renderform1);
		return htmlForm;
	}

	private void __Renderform1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n            ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n            <input type=\"hidden\" id =\"treeroot\"/>\r\n            <input type=\"hidden\" id=\"fuck_id\"/>\r\n            ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("&nbsp;\r\n            <span id =\"HS_Title\" style=\"font-size:Large;font-weight:bold;color:#336699;\"></span>\r\n            ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("\r\n            ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n             ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n        ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(hierarchy_aspx __ctrl)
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
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n\r\n    <div class=\"maincontainer\">\r\n        ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n        <div id=\"HS_dialog\" data-options=\"iconCls:'icon-save'\" style=\"padding:5px;display:none\" align=\"left\">\r\n    <form id=\"form_HS\" class=\"formular\">\r\n    \r\n        ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n        <table border=\"0\">\r\n            <tr><td height=\"25\"><span id=\"HS_name_lable\">階層名稱</span></td>\r\n            <td><input type=\"text\" name=\"HS_name\" id=\"HS_name\" class=\"validate[required,custom[onlyLetterNumber]] text-input\" maxlength=\"20\" size=\"20\"></td></tr>\r\n            <tr><td height=\"25\"><span id=\"HS_desc_lable\">階層類型描述</span></td>\r\n            <td><input type=\"text\" name=\"HS_desc\" id=\"HS_desc\" size=\"20\" class=\"validate[custom[onlyLetterNumber]] text-input\"></td></tr>\r\n            <tr id=\"h_parent\">\r\n                <td height=\"25\"><span id=\"HS_parent_lable\">父階層</span></td>\r\n                <td>\r\n                    <div name=\"HS_parent\" id=\"HS_parent\" style=\"display:inline-table\">\r\n                        <input type=\"text\" class=\"validate[required] nodes_title\" size=\"17\" style=\"border:1px solid #aaa\" readonly>\r\n                        <input type=\"hidden\" id=\"parent_key\" class=\"nodes_key\">\r\n                        <div style=\"height:20px;width:20px;border:1px solid #aaa;float:right\"><span class=\"triangle\"></span></div>\r\n                    </div>\r\n                    <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;z-index:1000\">\r\n                        <div id=\"dd\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                    </div>\r\n                </td>\r\n            </tr>\r\n<!--            <tr><td height=\"25\"><span id=\"HS_data_lable\">階層資料項目</span></td><td><select name=\"HS_data\" id=\"HS_data\" class=\"validate[required]\">\r\n                        <option value=\"0\" selected=\"selected\">---</option></select></td></tr>-->\r\n            <tr><td height=\"25\"><span id=\"HS_cont_lable\">契約容量</span></td>\r\n            <td><input type=\"text\" name=\"HS_cont\" id=\"HS_cont\" size=\"10\" class='validate[custom[integer],min[1]]' />kW</td></tr>\r\n            <tr><td height=\"25\"><span id=\"HS_demand_label\">啟用需量控制</span></td>\r\n            <td><input type=\"checkbox\" name=\"HS_demand\" id=\"HS_demand\" /></td></tr>\r\n            <tr><td height=\"25\"><span id=\"HS_caled_label\">行事曆</span></td>\r\n            <td><select id=\"selHS_calendar\" class=\"validate[required]\"></select></td></tr>\r\n            <tr>\r\n                <td height=\"25\"><span id=\"HS_carbonArea_lable\">折算系數-地區</span></td>\r\n                <td><select id=\"selArea\"></select></td>\r\n            </tr>\r\n            <tr>\r\n                <td height=\"25\"><span id=\"HS_carbon_lable\">折算系數-係數</span></td>\r\n                <td><select id=\"selCarbon\"></select><input type=\"button\" value=\"+\" id=\"btnAddCarbon\"/></td>\r\n            </tr>\r\n            <tr>\r\n                <td colspan=\"2\">\r\n                   <table id=\"DIAE_carbon_grid\" class=\"table table-condensed table-hover table-striped\" data-toggle=\"bootgrid\" >\r\n                        <thead>\r\n                            <tr>\r\n                                <th data-column-id=\"carbonId\"  data-identifier=\"true\" data-type=\"numeric\"  data-width=\"10%\"><span id=\"grid_carbonId_Text\"></span></th>\r\n                                <th data-column-id=\"areaId\"  data-type=\"cell\"  data-width=\"10%\"><span id=\"grid_areaId_Text\"></span></th>\r\n                                <th data-column-id=\"areaName\"  data-type=\"cell\"  data-width=\"35%\"><span id=\"grid_areaName_Text\"></span></th>\r\n                                <th data-column-id=\"carbonName\"  data-type=\"cell\"  data-width=\"35%\"><span id=\"grid_carbonName_Text\"></span></th>\r\n                                <th data-column-id=\"commands\" data-formatter=\"commands\" data-sortable=\"false\" data-width=\"10%\"></th>\r\n                            </tr>\r\n                         </thead>\r\n                         <tbody></tbody>\r\n                   </table>\r\n                </td>\r\n            </tr>\r\n            <tr style=\"display:none\">\r\n                <td height=\"25\"><span id=\"HS_para_lable\">能源折算系數</span></td>\r\n                <td>\r\n<!--                    <select name=\"HS_para\" id=\"HS_para\" class=\"validate[required]\">\r\n                        <option value=\"0\" selected=\"selected\">---</option></select>-->\r\n                    <div name=\"HS_para\" id=\"HS_para\" style=\"display:inline-table\">\r\n                        <input type=\"text\" class=\"nodes_title\" size=\"17\" style=\"border:1px solid #aaa\" readonly>\r\n                        <input type=\"hidden\" id=\"para_key\" class=\"nodes_key\">\r\n                        <div style=\"height:20px;width:20px;border:1px solid #aaa;float:right\"><span class=\"triangle\"></span></div>\r\n                    </div>\r\n                    <div style=\"min-width:160px;max-height: 150px;position: absolute;overflow-x: visible; overflow-y:auto;z-index:1000\">\r\n                        <div id=\"pp\" style=\"display: none;\" class=\"ui-widget-content ui-corner-all\"></div>\r\n                    </div>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </form>\r\n</div>\r\n\r\n<div id=\"HS_Del\" title=\"\" style=\"display:none\">\r\n    <table border=\"0\">\r\n    <tr><td><span id =\"HS_Del_Desc_Label\">是否確認刪除此項目?</span></td></tr>\r\n    <tr><td id=\"ddd\"></td></tr>\t</table>\r\n</div>\r\n\r\n<div id=\"HS_EccDialog\" title=\"\" style=\"display:none\">\r\n\t<div class=\"dev-tabcont\"> <!--第三層-->\r\n        <div id=\"hier-tab-ecc\" class=\"tab_content\">\r\n\t\t\t<table id=\"tb-ecc\" class=\"tb-border\">\r\n\t\t\t    <thead>\r\n                    <tr>\r\n                        <th><span id=\"HS_Ecc_Name\">名稱</span></th>\r\n                        <th><span id=\"HS_Ecc_Unit\">地區</span></th>\r\n                        <th><span id=\"HS_Ecc\">參考</span></th>\r\n                    </tr>\r\n\t\t\t    </thead>\r\n\t\t\t    <tbody>\r\n\t\t\t    </tbody>\r\n\t\t\t</table>\r\n        </div>\r\n\t</div>\r\n</div>\r\n\r\n    </div>\r\n</body>\r\n    <script type=\"text/javascript\" src=\"js/jss/GetResource.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/lanset.js\"></script>\r\n</html>\r\n");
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
		return -36776557;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
