using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class elecbillanalysis_aspx : ElecBillAnalysis, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public elecbillanalysis_aspx()
	{
		base.AppRelativeVirtualPath = "~/ElecBillAnalysis.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/ElecBillAnalysis.aspx", "~/ElecBillAnalysis.aspx.cs" });
			__initialized = true;
		}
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
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlLink obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/query_v2" }));
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/ebill_analysis" }));
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(elecbillanalysis_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HiddenField obj2 = __BuildControlcsrftoken();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n<form id=\"form1\" method=\"post\" action=\"ElecBillAnalysis.aspx\">\r\n    <div class=\"page-header\">\r\n        <img src=\"img/icon16b_square.png\" alt=\"\" class=\"img-title\" />&nbsp;\r\n        <span class=\"page-title langLblTitle\"></span>\r\n    </div>\r\n    <div id=\"query-condition-panel\" class=\"query-panel\">\r\n        <table id=\"table-source\" class=\"table-category\">\r\n            <tr class=\"table-row\">\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart1\"></span>\r\n                </td>\r\n                <td>\r\n                    <table>\r\n                        <tr class=\"table-row\">\r\n                            <td>\r\n                            <input type=\"radio\" name=\"condition-mode\" value=\"MAN\" />\r\n                                <span class=\"langSpanMan\"></span>\r\n                                <input type=\"radio\" name=\"condition-mode\" value=\"FAV\" />\r\n                                <span class=\"langSpanFav\"></span>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                    <div class=\"manual-condition-panel\">\r\n                        <table class=\"table-hier\">\r\n                            <tr>\r\n                                <td>\r\n                                    <label><span class=\"langGrvHier\"></span></label>\r\n                                    <hr class=\"hr-style1\" />\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td>\r\n                                    <div id=\"condition-area-input\" class=\"tree-input-head\"></div>\r\n                                    <div id=\"condition-area-tree\" class=\"tree-input-body\"></div>\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                        <table class=\"table-condition\">\r\n                            <tr>\r\n                                <td class=\"table-cell-style2\">\r\n                                    <label><span class=\"langLblDevice\"></span></label>\r\n                                    <hr class=\"hr-style1\" />\r\n                                </td>\r\n                                <td class=\"table-cell-style4\">\r\n                                    <label><span class=\"langLblKwh\"></span></label>\r\n                                    <hr class=\"hr-style1\" />\r\n                                </td>\r\n                                <td class=\"table-cell-style3\">\r\n                                    <label><span class=\"langLblPf\"></span></label>\r\n                                    <hr class=\"hr-style1\" />\r\n                                </td>\r\n                            </tr>\r\n                            <tr class=\"table-row\">\r\n                                <td>\r\n                                    <select id=\"condition-select-device\" class=\"auto-width\">\r\n                                    </select>\r\n                                </td>\r\n                                <td>\r\n                                    <select id=\"condition-select-kwh\" class=\"auto-width\">\r\n                                    </select>\r\n                                </td>\r\n                                <td>\r\n                                    <select id=\"condition-select-pf\" class=\"auto-width\">\r\n                                    </select>\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                        <table class=\"table-condition\">\r\n                            <tr class=\"table-row\">\r\n                                <td>\r\n                                    <input type=\"text\" id=\"favorite-name\" size=\"32\" maxlength=\"32\" />\r\n                                </td>\r\n                                <td>\r\n                                    <button type=\"button\" class=\"langBtnFav\" />\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    </div>\r\n                    <div class=\"favorite-condition-panel no-display\">\r\n                        <table class=\"table-favorite\">\r\n    \t\t\t\t\t    <tr>\r\n    \t\t\t\t\t\t    <td>\r\n    \t\t\t\t\t\t\t    <span class=\"langSpanThcFav\"></span>\r\n    \t\t\t\t\t\t\t</td>\r\n    \t\t\t\t\t\t\t<td>\r\n    \t\t\t\t\t\t\t    <select id=\"condition-select-favorite\" class=\"select-favorite\"></select>\r\n    \t\t\t\t\t\t\t</td>\r\n    \t\t\t\t\t\t\t<td>\r\n                                    <input type=\"button\" id=\"btn-delete-favorite\" disabled=\"disabled\" value=\"-\" />\r\n                                </td>\r\n    \t\t\t\t\t\t</tr>\r\n                        </table>\r\n                        <table>\r\n    \t\t\t\t\t\t<tr>\r\n    \t\t\t\t\t\t    <td>\r\n                                    <div class=\"favorite-id-part\">\r\n                                        <label>ID: <span class=\"langFavoriteID\"></span></label>\r\n                                    </div>\r\n                                    <table id=\"selected-favorite-condition\" class=\"table-selection table-hover\">\r\n                                        <thead>\r\n                                            <tr class=\"table-selection-header\">\r\n                                                <th><span class=\"langSpanThcHier\"></span></th>\r\n                                                <th><span class=\"langSpanThcN\"></span></th>\r\n                                                <th><span class=\"langLblKwh\"></span></th>\r\n                                                <th><span class=\"langLblPf\"></span></th>\r\n                                            </tr>\r\n                                        </thead>\r\n                                        <tbody>\r\n                                        </tbody>\r\n                                    </table>\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    </div>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"table-bill-type\" class=\"table-category\">\r\n            <tr class=\"table-row\">\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart3\"></span>\r\n                </td>\r\n                <td>\r\n                    <table>\r\n                        <tr>\r\n                            <td>\r\n                                <label><span class=\"langLblEbType\"></span></label>\r\n                                <hr class=\"hr-style1\" />\r\n                            </td>\r\n                            <td>\r\n                                <label><span class=\"langLblVolType\"></span></label>\r\n                                <hr class=\"hr-style1\" />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <select id=\"condition-select-eb-type\" class=\"auto-width\">\r\n                                    <option value=\"3\" class=\"langOptEbType1\"></option>\r\n                                    <option value=\"2\" class=\"langOptEbType2\"></option>\r\n                                    <option value=\"1\" class=\"langOptEbType3\"></option>\r\n                                </select>\r\n                            </td>\r\n                            <td>\r\n                                <select id=\"condition-select-vol-type\" class=\"auto-width\">\r\n                                    <option value=\"1\" class=\"langOptVolType1\"></option>\r\n                                    <option value=\"2\" class=\"langOptVolType2\"></option>\r\n                                </select>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"table-time-type\" class=\"table-category\">\r\n            <tr class=\"table-row\">\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart2\"></span>\r\n                </td>\r\n                <td>\r\n                    <table class=\"table-time\">\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label><span class=\"langLblPart4\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <input type=\"radio\" name=\"data-mode\" value=\"H\" />\r\n                                <span class=\"langSpanHr\"></span>\r\n                                <input type=\"radio\" name=\"data-mode\" value=\"BD\" />\r\n                                <span class=\"langSpanDay\"></span>\r\n                                <input type=\"radio\" name=\"data-mode\" value=\"M\" />\r\n                                <span class=\"langSpanMonth\"></span>\r\n                            </td>\r\n                        </tr>\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label><span class=\"langLblSt\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <input type=\"text\" id=\"txt-st\" class=\"calendar\" />&nbsp;\r\n                                <select id=\"select-st-hour\" class=\"ddldate\"></select>\r\n                                <label id=\"lblSt\"> : </label>\r\n                                <select id=\"select-st-minute\" class=\"ddldate\"></select>\r\n                            </td>\r\n                        </tr>\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label><span class=\"langLblEnd\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <input type=\"text\" id=\"txt-end\" class=\"calendar\" />&nbsp;\r\n                                <select id=\"select-end-hour\" class=\"ddldate\"></select>\r\n                                <label id=\"lblEnd\"> : </label>\r\n                                <select id=\"select-end-minute\" class=\"ddldate\"></select>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"tbl-buttons\" class=\"table-buttons\">\r\n            <tr class=\"table-row\">\r\n                <td>\r\n                    <button type=\"button\" disabled=\"disabled\" class=\"langBtnQry\" />\r\n                    <button type=\"button\" disabled=\"disabled\" class=\"langBtnCht\" />\r\n                    <button type=\"button\" disabled=\"disabled\" class=\"langBtnExl\" />\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div> <!-- End of query-condition-panel -->\r\n    <div id=\"show-chart-outer-region\" class=\"show-chart-outer\">\r\n        <div id=\"show-chart-inner-region\" class=\"show-chart-inner\" align=\"center\"></div>\r\n    </div>\r\n     ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n</form>\r\n");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/inquiry_common" }));
		__w.Write("\r\n");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/elec_bill_ana" }));
		__w.Write("\r\n</body>\r\n</html>\r\n\r\n");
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
		return 172436373;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
