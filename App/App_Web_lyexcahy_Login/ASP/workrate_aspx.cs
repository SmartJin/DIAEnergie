using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace ASP;

public class workrate_aspx : WorkRate, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public workrate_aspx()
	{
		base.AppRelativeVirtualPath = "~/WorkRate.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/WorkRate.aspx", "~/WorkRate.aspx.cs" });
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
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(workrate_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n<form id=\"form1\" method=\"post\" action=\"WorkRate.aspx\">\r\n    <div class=\"page-header\">\r\n        <img src=\"img/icon16b_square.png\" alt=\"\" class=\"img-title\" />&nbsp;\r\n        <span class=\"page-title langLblTitle\"></span>\r\n    </div>\r\n    <div id=\"query-condition-panel\" class=\"query-panel\">\r\n        <table id=\"table-source\" class=\"table-category\">\r\n            <tr>\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart1\"></span>\r\n                </td>\r\n                <td>\r\n                    <table id=\"table-src\">\r\n                        <tr>\r\n                            <td class=\"table-cell-style1\">\r\n                                <label><span class=\"langLblSrc\"></span></label>\r\n                                <hr class=\"hr-style1\" />\r\n                            </td>\r\n                            <td>\r\n                                <label><span class=\"langLblSed\"></span></label>\r\n                                <hr class=\"hr-style1\" />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <input type=\"button\" class=\"langBtnPopup\" />\r\n                            </td>\r\n                            <td>\r\n                                <label id=\"lbl-selection\"></label>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"table-time\" class=\"table-category\">\r\n            <tr>\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart2\"></span>\r\n                </td>\r\n                <td>\r\n                    <table id=\"table-period\">\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label id=\"lbl-type\"><span class=\"langLblType\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"HR\" />\r\n                                <span class=\"langSpanPastHr\"></span>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"D\" />\r\n                                <span class=\"langSpanPastDay\"></span>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"W\" />\r\n                                <span class=\"langSpanPastWeek\"></span>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"M\" />\r\n                                <span class=\"langSpanPastMonth\"></span>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"Q\" />\r\n                                <span class=\"langSpanPastQtr\"></span>\r\n                                <input type=\"radio\" name=\"quick-mode\" value=\"Y\" />\r\n                                <span class=\"langSpanPastYr\"></span>\r\n                            </td>\r\n                        </tr>\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label id=\"lbl-start\"><span class=\"langLblStart\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <table id=\"table-range\">\r\n                                    <tr>\r\n                                        <td>\r\n                                            <input type=\"radio\" name=\"def-mode\" value=\"\" />\r\n                                        </td>\r\n                                        <td>\r\n                                            <input type=\"text\" id=\"txt-st\" class=\"calendar\" />&nbsp;\r\n                                            <select id=\"select-st-hour\" class=\"ddldate\"></select>\r\n                                            <label id=\"lblSt\"> : </label>\r\n                                            <select id=\"select-st-minute\" class=\"ddldate\"></select>\r\n                                            <label id=\"lblTo\"><span class=\"langLblTo\"></span></label>\r\n                                            <input type=\"text\" id=\"txt-end\" class=\"calendar\" />&nbsp;\r\n                                            <select id=\"select-end-hour\" class=\"ddldate\"></select>\r\n                                            <label id=\"lblEnd\"> : </label>\r\n                                            <select id=\"select-end-minute\" class=\"ddldate\"></select>\r\n                                        </td>\r\n                                    </tr>\r\n                                </table>\r\n                            </td>\r\n                        </tr>\r\n                        <tr class=\"table-row\">\r\n                            <td class=\"table-cell-style1\">\r\n                                <label id=\"lbl-part4\"><span class=\"langLblPart4\"></span></label>\r\n                            </td>\r\n                            <td>\r\n                                <div id=\"div-data-mt\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"Mt\" />\r\n                                    <span class=\"langSpanMt\"></span>\r\n                                </div>\r\n                                <div id=\"div-data-hr\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"Hr\" />\r\n                                    <span class=\"langSpanHr\"></span>\r\n                                </div>\r\n                                <div id=\"div-data-day\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"D\" />\r\n                                    <span class=\"langSpanDay\"></span>\r\n                                </div>\r\n                                <div id=\"div-data-week\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"W\" />\r\n                                    <span class=\"langSpanWeek\"></span>\r\n                                </div>\r\n                                <div id=\"div-data-month\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"M\" />\r\n                                    <span class=\"langSpanMonth\"></span>\r\n                                </div>\r\n                                <div id=\"div-data-qtr\" class=\"horizontal-align\">\r\n                                    <input type=\"radio\" name=\"data-mode\" value=\"Q\" />\r\n                                    <span class=\"langSpanQtr\"></span>\r\n                                </div>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"table-chart-type\" class=\"table-category\">\r\n            <tr class=\"table-row\">\r\n                <td class=\"table-title\">\r\n                    <span class=\"langLblPart3\"></span>\r\n                </td>\r\n                <td>\r\n                   <!-- <input type=\"radio\" name=\"chart-mode\" value=\"LINE\" />\r\n                    <span class=\"langSpanLine\"></span>\r\n                    <input type=\"radio\" name=\"chart-mode\" value=\"COLUMN\" />\r\n                    <span class=\"langSpanHist\"></span>-->\r\n                    <input type=\"radio\" name=\"chart-mode\" value=\"PIE\" checked=\"checked\" style=\"display:none;\" />\r\n                    <span class=\"langSpanPie\" style=\"display:none;\"></span>\r\n                    <!--<input type=\"radio\" name=\"chart-mode\" value=\"STACK\" />\r\n                    <span class=\"langSpanStack\"></span>-->\r\n                    <span class=\"langSpanLineNum\"></span>\r\n                    <select id=\"selLineNum\"><option value=\"1\">1</option><option value=\"2\">2</option></select>\r\n                    <input type=\"checkbox\" id=\"chkAvgRate\" />\r\n                    <span class=\"langSpanAvgWrkRate\"></span>\r\n                    \r\n                </td>\r\n            </tr>\r\n        </table>\r\n         <hr class=\"hr-style2\" />\r\n        <table id=\"table1\" class=\"table-category\">\r\n             <tr class=\"table-row\">\r\n                <td class=\"table-title\">\r\n                   \r\n                </td>\r\n                <td>\r\n                 \r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <hr class=\"hr-style2\" />\r\n        <table id=\"tbl-buttons\" class=\"table-buttons\">\r\n            <tr class=\"table-row\">\r\n                <td>\r\n                    <input type=\"button\" disabled=\"disabled\" class=\"langBtnQry\" />\r\n                    <input type=\"button\" disabled=\"disabled\" class=\"langBtnCht\" />\r\n                    <input type=\"button\" disabled=\"disabled\" class=\"langBtnExl\" />\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div> <!-- End of query-condition-panel -->\r\n    <div id=\"show-chart-outer-region\" class=\"show-chart-outer\">\r\n        <div id=\"show-chart-inner-region\" class=\"show-chart-inner\" align=\"center\"></div>\r\n    </div>\r\n    <div id=\"define-condition-dialog\" class=\"condition-dialog\">\r\n        <div class=\"condition-setting-region\">\r\n            <input type=\"radio\" name=\"condition-mode\" value=\"MAN\" />\r\n            <span class=\"langSpanMan\"></span>\r\n            <input type=\"radio\" name=\"condition-mode\" value=\"FAV\" />\r\n            <span class=\"langSpanFav\"></span>\r\n        </div>\r\n        <br />\r\n        <div class=\"tab-condition-panel\">\r\n            <div class=\"manual-condition-panel\">\r\n                <table id=\"manual-condition\" class=\"table-manual\">\r\n                    <thead>\r\n                        <tr class=\"table-manual-header\">\r\n                            <th><span class=\"langSpanThcM\"></span></th>\r\n                            <th><span class=\"langSpanThcT\"></span></th>\r\n                            <th><span class=\"langSpanThcHier\"></span></th>\r\n                            <th><span class=\"langSpanThcN\"></span></th>\r\n                            <th><span class=\"langSpanThcU\"></span></th>\r\n                            <th><span class=\"langSpanThcE\"></span></th>\r\n                            <th></th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n                        <tr class=\"table-manual-body\">\r\n                            <td></td>\r\n                            <td>\r\n                                <select id=\"condition-select-type\" class=\"auto-width\">\r\n                                    <option value=\"TAG\" class=\"langDeviceTag\"></option>\r\n                                    <option value=\"FB\" class=\"langCalcTag\"></option>\r\n                                    <option value=\"HIER\" class=\"langEgyLoop\"></option>\r\n                                </select>\r\n                            </td>\r\n                            <td>\r\n                                <div id=\"condition-area-input\" class=\"tree-input-head\"></div>\r\n                                <div id=\"condition-area-tree\" class=\"tree-input-body\"></div>\r\n                            </td>\r\n                            <td>\r\n                                <select id=\"condition-select-device\"></select>\r\n                            </td>\r\n                            <td>\r\n                                <select id=\"condition-select-tag\"></select>\r\n                            </td>\r\n                            <td>\r\n                                <div id=\"condition-energy-input\" class=\"tree-input-head\"></div>\r\n                                <div id=\"condition-energy-tree\" class=\"tree-input-body\"></div>\r\n                            </td>\r\n                            <td>\r\n                                <input type=\"button\" id=\"btn-add-condition\" disabled=\"disabled\" value=\"+\" />\r\n                            </td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n                <table id=\"selected-manual-condition\" class=\"table-selection table-hover\">\r\n                    <thead>\r\n                        <tr class=\"table-selection-header\">\r\n                            <th><span class=\"langSpanThcT\"></span></th>\r\n                            <th><span class=\"langSpanThcHier\"></span></th>\r\n                            <th><span class=\"langSpanThcN\"></span></th>\r\n                            <th><span class=\"langSpanThcU\"></span></th>\r\n                            <th></th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody></tbody>\r\n                </table>\r\n                <table id=\"add-favorite-condition\" class=\"table-add-favorite\">\r\n                    <tbody>\r\n                        <tr>\r\n                            <td><input type=\"text\" id=\"favorite-name\" size=\"32\" maxlength=\"32\" /></td>\r\n                            <td><input type=\"button\" class=\"langBtnFav\" /></td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n            </div>\r\n            <div class=\"favorite-condition-panel\">\r\n                <table id=\"favorite-condition\" class=\"table-favorite\">\r\n                    <tr>\r\n                        <td><span class=\"langSpanThcFav\"></span></td>\r\n                        <td>\r\n                            <select id=\"condition-select-favorite\" class=\"select-favorite\"></select>\r\n                        </td>\r\n                        <td>\r\n                            <input type=\"button\" id=\"btn-delete-favorite\" disabled=\"disabled\" value=\"-\" />\r\n                        </td>\r\n                    </tr>\r\n                </table>\r\n                <div class=\"favorite-id-part\">\r\n                    <label>ID: <span class=\"langFavoriteID\"></span></label>\r\n                </div>\r\n                <table id=\"selected-favorite-condition\" class=\"table-selection table-hover\">\r\n                    <thead>\r\n                        <tr class=\"table-selection-header\">\r\n                            <th><span class=\"langSpanThcT\"></span></th>\r\n                            <th><span class=\"langSpanThcHier\"></span></th>\r\n                            <th><span class=\"langSpanThcN\"></span></th>\r\n                            <th><span class=\"langSpanThcU\"></span></th>\r\n                            <th></th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n                    </tbody>\r\n                </table>\r\n            </div>\r\n        </div>\r\n    </div> <!-- End of define-condition-dialog -->\r\n</form>\r\n");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/workrate" }));
		__w.Write("\r\n</body>\r\n</html>\r\n");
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
		return 1680335743;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
