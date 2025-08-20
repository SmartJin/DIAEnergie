using System;
using System.Diagnostics;
using System.Globalization;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class am_am_regreport_aspx : AM_RegReport, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_regreport_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_RegReport.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_RegReport.aspx", "~/AM/AM_RegReport.aspx.cs" });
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
		htmlLink.Href = "../css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private DataBoundLiteralControl __BuildControl__control5()
	{
		DataBoundLiteralControl dataBoundLiteralControl = new DataBoundLiteralControl(2, 2);
		dataBoundLiteralControl.DataBinding += __DataBind__control5;
		return dataBoundLiteralControl;
	}

	public void __DataBind__control5(object sender, EventArgs e)
	{
		DataBoundLiteralControl dataBoundLiteralControl = (DataBoundLiteralControl)sender;
		_ = (Page)dataBoundLiteralControl.BindingContainer;
		dataBoundLiteralControl.SetDataBoundString(0, Convert.ToString(Styles.Render(new string[1] { "~/bundles/css/regreport" }), CultureInfo.CurrentCulture));
		dataBoundLiteralControl.SetDataBoundString(1, Convert.ToString(Scripts.Render(new string[1] { "~/bundles/js/regreport" }), CultureInfo.CurrentCulture));
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlLink obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		DataBoundLiteralControl obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlcsrfForm()
	{
		HtmlForm htmlForm = (csrfForm = new HtmlForm());
		htmlForm.ID = "csrfForm";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n         "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n     "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_regreport_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <img src=\"../img/icon16b_square.png\" />&nbsp;\r\n    <span id =\"spn_reg\" class=\"Lang_rgrt page-title page-header\">迴歸分析報表</span>\r\n    <div id=\"PanCont\" class=\"ContentPanel\" style=\"width:70%\">\r\n        <table id=\"Reg_HTM\" style=\"width:100%; border-collapse: separate; border-spacing: 10px;\">\r\n        <thead>\r\n            <tr>\r\n                <td colspan=\"6\">\r\n                    <input type=\"button\" id=\"btn_reg\" value=\"建立回歸分析\" class=\"Lang_rgcrt LOAcrt\"/>\r\n                    <br /><hr style=\"height:1px;background-color:gray\" />\r\n                </td>\r\n            </tr>\r\n        </thead>\r\n        <tbody>\r\n        <tr>\r\n            <th>\r\n                <span class=\"Lang_rgnm\">迴歸名稱</span>\r\n            </th>\r\n            <th>\r\n                <span class=\"Lang_dep\">因變數</span>\r\n            </th>\r\n            <th>\r\n                <span  class=\"Lang_indep\">自變數</span>\r\n            </th>\r\n            <th>\r\n                <span class=\"Lang_fma\">公式資訊</span>\r\n            </th>\r\n            <th data-sort=\"none\">\r\n                <span class=\"Lang_data\">數據套用</span>\r\n            </th>\r\n            <th data-sort=\"none\">\r\n                <span class=\"Lang_cfg\">設定</span>\r\n            </th>\r\n        </tr>\r\n        </tbody>\r\n    </table>\r\n    </div>\r\n\r\n    <!--對話視窗設定-->\r\n    <div id=\"div_RegDlg\" title=\"編輯\" style=\"display:none\">\r\n        <table>\r\n            <tr>\r\n                <td><span class=\"Lang_rgnm\">回歸名稱</span></td>\r\n                <td><input type=\"text\" id=\"txt_regNm\" /></td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_rgf\">回歸公式</span></td>\r\n                <td>\r\n                    <select id=\"sel_regf\">\r\n                        <option value=\"LINEAR\" class=\"Lang_rglne\">線性</option>\r\n                        <option value=\"COP\" class=\"Lang_cop\">冰水主機</option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr id=\"tr_regVar\">\r\n                <td><span class=\"Lang_rgvar\">自變數數量</span></td>\r\n                <td>\r\n                    <select id=\"sel_regVar\">\r\n                        <option value=\"1\">1</option>\r\n                        <option value=\"2\">2</option>\r\n                        <option value=\"3\">3</option>\r\n                        <option value=\"4\">4</option>\r\n                        <option value=\"5\">5</option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td colspan=\"2\">\r\n                    <hr />\r\n                   <b><span id=\"spn_fla\" style=\"background-color:#c2bfbf;font-style:italic;\">Y=b+a0X1</span></b>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <table id=\"tb_deprow\" style=\"width:95%; border: 3px solid!important; \" >\r\n            <tr style=\"vertical-align:top\">\r\n                <th><span style=\"font-size:14px\" class=\"Lang_dep\">因變數</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_tag\">點位</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_hier\">區域階層</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_tgsrc\">來源</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_cfg\">設定</span></th>\r\n            </tr>\r\n        </table>\r\n        <span id=\"spn_COP_txt\" class=\"Lang_Coptxt\">*備註:請設定Pchiller,系統將自動計算COP</span>\r\n        <table id=\"tb_indeprw\" style=\"width:95%; border: 3px solid!important; \" >\r\n            <tr style=\"vertical-align:top\">\r\n                <th><span style=\"font-size:14px\" class=\"Lang_indep\">自變數</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_tag\">點位</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_hier\">區域階層</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_tgsrc\">來源</span></th>\r\n                <th><span style=\"font-size:14px\" class=\"Lang_cfg\">設定</span></th>\r\n            </tr>\r\n        </table>\r\n        <input type=\"button\" id=\"btn_trycf\" class=\"Lang_tryes\" value=\"試算相關度\" />\r\n    </div>\r\n    <div id=\"div_DepDlg\" title=\"編輯\" style=\"display:none\">\r\n        <table  >\r\n           <tr style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_tgsrc\">點位來源 : </span></td>\r\n                <td>\r\n                    <select id=\"sel_tgtp\">\r\n                        <option value=\"Tag\" class=\"Lang_gentg\">一般點位</option>\r\n                        <option value=\"SCRIPT\" class=\"Lang_scptg\">運算點位</option>\r\n                        <option value=\"LOOP\" class=\"Lang_lptg\">能源迴路</option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_hier\">區域階層 : </span></td>\r\n                <td>\r\n                    <input type=\"text\" id=\"txt_HT\" readonly>\r\n                    <input type=\"hidden\" id=\"hid_HT\" />\r\n                    <!--階層選擇設窗-->\r\n                    <div id=\"div_HT\"></div>\r\n                    <!--階層選擇設窗-->\r\n                </td>\r\n            </tr>\r\n            <tr id=\"tbtr_lp\" style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_egtp\" >能源種類 : </span></td>\r\n                <td>\r\n                    <input type=\"text\" id=\"txt_HTEg\" readonly>\r\n                    <input type=\"hidden\" id=\"hid_HTEg\" />\r\n                    <!--階層選擇設窗-->\r\n                    <div id=\"div_HTEg\"></div>\r\n                    <!--階層選擇設窗-->\r\n                </td>\r\n            </tr>\r\n            <tr id=\"tbtr_eqp\" style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_eqchs\">設備選擇 : </span></td>\r\n                <td>\r\n                    <select id=\"sel_eqp\"></select>\r\n                </td>\r\n            </tr>\r\n            <tr id=\"tbtr_tag\" style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_tgchs\">點位選擇 : </span></td>\r\n                <td>\r\n                    <select id=\"sel_tag\"></select>\r\n                    <input type=\"hidden\" id=\"hid_condition\" />\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td colspan=\"2\">\r\n                    <input type=\"button\" id=\"btn_adtag\" style=\"float:left\" value=\"+\" />\r\n                    <table id=\"tb_tgtmp\" style=\" width:80%;  border: 1px solid!important; \">\r\n                        <tr style=\"background-color:#339966\">\r\n                            <th><span style=\"color:white\" class=\"Lang_tag\">點位</span></th>\r\n                            <th><span style=\"color:white\" class=\"Lang_hier\">區域階層</span></th>\r\n                            <th><span style=\"color:white\" class=\"Lang_tgsrc\">來源</span></th>\r\n                            <th></th>\r\n                        </tr>\r\n                    </table>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div>\r\n    <div id=\"div_AplyDlg\" title=\"編輯\" style=\"display:none\">\r\n        <table>\r\n            <tr>\r\n                <td><span class=\"Lang_dtp\">日期類型</span></td>\r\n                <td>\r\n                    <input type=\"radio\" name=\"rad_Datetp\" value=\"D\" checked /><span class=\"Lang_day\">日</span>\r\n                    <input type=\"radio\" name=\"rad_Datetp\" value=\"H\" /><span class=\"Lang_hour\">時</span>\r\n                </td>\r\n                <td rowspan=\"5\">\r\n                    <span class=\"Lang_blfma\">基線公式</span><span id=\"spn_fma\">-</span><br />\r\n                    <span class=\"Lang_idcoef\">基線自變數係數</span><span id=\"spn_bcoef\">-</span><br />\r\n                    <span class=\"Lang_blcnt\">基線常數</span><span id=\"spn_vcnt\">-</span><br />\r\n                    <span>R :<span id=\"spn_bRs\">-</span> F: <span id=\"spn_bF\">-</span> </span>\r\n                    <input type =\"hidden\" id =\"hid_digcoef\" />\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td></td>\r\n                <td>\r\n                    <select id=\"sel_ctregf\" disabled=\"disabled\" style=\"display:none\">\r\n                        <option value=\"LINEAR\" class=\"Lang_rglne\">線性</option>\r\n                        <option value=\"COP\" class=\"Lang_cop\">冰水主機</option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_dts\">起始日期</span></td>\r\n                <td><input type=\"text\" id=\"txt_Sdate\" readonly /></td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_dte\">結束日期</span></td>\r\n                <td><input type=\"text\" id=\"txt_Edate\" readonly /></td>\r\n            </tr>\r\n\r\n            <tr>\r\n                <td><input type=\"button\" id=\"btn_Calf\" value=\"計算公式\" class=\"Lang_calf\" /></td>\r\n                <td><input type=\"button\" id=\"btn_Drawct\" value=\"圖表呈現\" class=\"Lang_cht\" /></td>\r\n            </tr>\r\n            <tr>\r\n                <td colspan=\"3\">\r\n                    <div id =\"div_regct\" style=\"background-color:white\"></div>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div>\r\n    <!--對話視窗設定-->\r\n\r\n\r\n     <!--對話視窗 & program 文字-->\r\n    <div id=\"Reg_Del_txt\" style=\"display:none\" class=\"Lang_del\">是否刪除?</div>\r\n    <div id=\"Reg_Dele_txt\" style=\"display:none\" class=\"Lang_dele\">刪除</div>\r\n    <div id=\"Reg_Save_txt\" style=\"display:none\" class=\"Lang_sv\">儲存</div>\r\n    <div id=\"Reg_Cancel_txt\" style=\"display:none\" class=\"Lang_cl\">取消</div>\r\n    <div id=\"Reg_Edit_txt\" style=\"display:none\" class=\"Lang_edt\">編輯</div>\r\n    <div id=\"Reg_Choose_txt\" style=\"display:none\" class=\"Lang_cse\">請選擇</div>\r\n    <div id=\"Reg_f_txt\" style=\"display:none\" class=\"Lang_blfma\">基線公式 : </div>\r\n    <div id=\"Reg_fdate_txt\" style=\"display:none\" class=\"Lang_blfdt\">基線日期 : </div>\r\n    <div id=\"Reg_var_txt\" style=\"display:none\" class=\"Lang_idcoef\">自變數係數 : </div>\r\n    <div id=\"Reg_cnt_txt\" style=\"display:none\" class=\"Lang_blcnt\">常數 : </div>\r\n    <div id=\"Reg_nm_txt\" style=\"display:none\" class=\"Lang_csenm\">請輸入名稱 </div>\r\n    <div id=\"Reg_dep_txt\" style=\"display:none\" class=\"Lang_csdep\">請選擇因變數</div>\r\n    <div id=\"Reg_ind_txt\" style=\"display:none\" class=\"Lang_csind\">請選擇自變數</div>\r\n    <div id=\"Reg_bl_txt\" style=\"display:none\" class=\"Lang_bld\">基線資料</div>\r\n    <div id=\"Reg_raw_txt\" style=\"display:none\" class=\"Lang_rawd\">原始資料</div>\r\n    <div id=\"Reg_cse_date\" style=\"display:none\" class=\"Lang_csedt\">請輸入日期</div>\r\n    <div id=\"Reg_date_wng\" style=\"display:none\" class=\"Lang_dtwng\">起始日期不可大於結束日期</div>\r\n    <div id=\"Reg_H_lmt\" style=\"display:none\" class=\"Lang_dtover\">小時區間超過90日</div>\r\n     <!--對話視窗 & program 文字-->\r\n     "));
		HtmlForm obj2 = __BuildControlcsrfForm();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>\r\n<style type=\"text/css\">\r\n\r\n    #Reg_HTM th>span{\r\n        font-size:16px!important;\r\n    }\r\n  #tb_deprow , #tb_indeprw  {\r\n    margin: 1em auto;\r\n    border-collapse: collapse;\r\n  }\r\n  #tb_deprow th, #tb_deprow td ,#tb_indeprw th, #tb_indeprw td {\r\n    padding: 4px 8px;\r\n  }\r\n  #tb_deprow th, #tb_indeprw th {\r\n    background: #00adef;\r\n    text-transform: lowercase;\r\n    text-align: left;\r\n    font-size: 15px;\r\n    color: #fff;\r\n  }\r\n  #tb_deprow tr,#tb_indeprw tr {\r\n    border-right: 1px solid #95b3d7;\r\n     border-bottom: 1px solid #95b3d7;\r\n     background: #fff;\r\n  }\r\n  /*diae combobox*/\r\n    .input-group-addon, .input-group-btn, .input-group .form-control {\r\n        display: table-cell;\r\n    }\r\n</style>"));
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
		return 990760054;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
