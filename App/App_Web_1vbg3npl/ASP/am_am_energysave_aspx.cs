using System;
using System.Diagnostics;
using System.Globalization;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class am_am_energysave_aspx : AM_EnergySave, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public am_am_energysave_aspx()
	{
		base.AppRelativeVirtualPath = "~/AM/AM_EnergySave.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/AM/AM_EnergySave.aspx", "~/AM/AM_EnergySave.aspx.cs" });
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
		dataBoundLiteralControl.SetDataBoundString(0, Convert.ToString(Styles.Render(new string[1] { "~/bundles/css/energysave" }), CultureInfo.CurrentCulture));
		dataBoundLiteralControl.SetDataBoundString(1, Convert.ToString(Scripts.Render(new string[1] { "~/bundles/js/energysave" }), CultureInfo.CurrentCulture));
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
	private HiddenField __BuildControlHidPrivLevel()
	{
		HiddenField hiddenField = (HidPrivLevel = new HiddenField());
		hiddenField.ID = "HidPrivLevel";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n         "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n        "));
		HiddenField obj2 = __BuildControlHidPrivLevel();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <div>\r\n        <table style=\"width:100%\" class =\"NotURL\">\r\n            <tbody>\r\n                <tr>\r\n                    <td colspan=\"2\">\r\n                        <img id=\"imgTitle\" src=\"../img/icon16b_square.png\" style=\"border-width:0px;\">\r\n                        <span id=\"PFAnalysisTitle_LB\"><span id=\"spanptle\" class=\"Lang_ptle page-title page-header\">節能績效分析</span></span>\r\n                    </td>\r\n                </tr>\r\n            </tbody>\r\n        </table>\r\n        <div id=\"PanCont\" class=\"ContentPanel\">\r\n            <table style=\"width:100%;\" class =\"NotURL\">\r\n                <tbody>\r\n                    <tr>\r\n                        <td>\r\n                            <span id=\"PFTitle_LB\"><b><span style=\"font-size:large;\" class=\"Lang_pcfg\"></span></b></span>\r\n                        </td>\r\n                        <td>\r\n                            <table>\r\n                                <tbody>\r\n                                    <tr>\r\n                                        <td>\r\n                                            <span id=\"PFAnalysis_LB\"><span class=\"Lang_palys\">績效分析</span></span>\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <span id=\"PFNM_LB\"><span class=\"Lang_pnm\">績效名稱</span></span>\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <span id=\"PFSdate_LB\"><span class=\"Lang_psdt\">績效驗證起始日期</span></span>\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <span id=\"PFEdate_LB\"><span class=\"Lang_pedt\">績效驗證結束日期</span></span>\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <span id=\"PFESAlarm_LB\"><span class=\"Lang_palm\">低於目標啟用警報</span></span>\r\n                                            <input id=\"PFESAlarm_CK\" type=\"checkbox\" name=\"PFESAlarm_CK\"/>\r\n                                        </td>\r\n                                    </tr>\r\n                                    <tr>\r\n                                        <td><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                        <td style=\"padding-left:10px\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                        <td style=\"padding-left:10px\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                        <td style=\"padding-left:10px\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                        <td style=\"padding-left:10px\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                    </tr>\r\n                                    <tr>\r\n                                        <td>\r\n                                            <select name=\"PFAnalysis_DL\" id=\"PFAnalysis_DL\" style=\"margin-right: 0px\">\r\n                                            <option value=\"add\">New</option>\r\n                                            </select>\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <input name=\"PFNM_TB\" type=\"text\" id=\"PFNM_TB\" style=\"width:100px;\" />\r\n                                        </td>\r\n                                            <td style=\"padding-left:10px\">\r\n                                            <input name=\"PFSdate_TB\" type=\"text\" id=\"PFSdate_TB\" style=\"width:100px;\" />\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <input name=\"PFEdate_TB\" type=\"text\" id=\"PFEdate_TB\" style=\"width:100px;\" />\r\n                                        </td>\r\n                                        <td style=\"padding-left:10px\">\r\n                                            <span id=\"PFESVal_LB\"><span class=\"Lang_palmtgt\">驗證期間，節能目標</span></span>\r\n                                            <input name=\"PFESVal_TB\" type=\"text\" id=\"PFESVal_TB\" style=\"width:100px;\" />\r\n                                            <span id=\"PFESpercent_LB\">(%)</span>\r\n                                        </td>\r\n                                    </tr>\r\n                                </tbody>\r\n                            </table>\r\n                        </td>\r\n                    </tr>\r\n                    <tr><!-- Divide line  -->\r\n                        <td colspan=\"2\">\r\n                            <hr style=\"height:1px;background-color:gray\"/>\r\n                        </td>\r\n                    </tr><!-- Divide line  -->\r\n                    <tr>\r\n                        <td>\r\n                            <span id=\"RegformulaTitle_LB\"><b><span style=\"font-size:large;\" class=\"Lang_preg\">回歸公式</span></b></span>\r\n                        </td>\r\n                        <td>\r\n                            <table>\r\n                                <tr>\r\n                                <td>\r\n                                    <table>\r\n                                        <tbody>\r\n                                            <tr>\r\n                                            <td><span id=\"Regformula_LB\"><span class=\"Lang_preg\">回歸公式</span></span></td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\" /></td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <select name=\"Regformula_DL\" id=\"Regformula_DL\">\r\n                                                        <option value=\"\"></option>\r\n                                                    </select>\r\n                                                </td>\r\n                                            </tr>\r\n                                        </tbody>\r\n                                    </table>\r\n                                </td>\r\n                                <td style=\"padding-left:10px\">\r\n                                    <table>\r\n                                        <tbody>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineSdate_LB\"><span class=\"Lang_pblsdt\">基線起始日期</span></span>\r\n                                                </td>\r\n                                                <td style=\"padding-left:5px\">\r\n                                                   <span id=\"BLineSdate_Val_LB\">--</span>\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineEdate_LB\"><span class=\"Lang_pbledt\">基線結束日期</span></span>\r\n                                                </td>\r\n                                                <td style=\"padding-left:5px\">\r\n                                                    <span id=\"BLineEdate_Val_LB\">--</span>\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineFormula_LB\"><span class=\"Lang_pblf\">基線公式</span></span>\r\n                                                </td>\r\n                                                <td style=\"padding-left:5px\">\r\n                                                    <span id=\"BLineFormula_Val_LB\">--</span>\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineR_LB\">R^2</span>\r\n                                                </td>\r\n                                                <td style=\"padding-left:5px\">\r\n                                                    <span id=\"BLineR_Val_LB\">--</span>\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineR_INDcoef_LB\"><span class=\"Lang_pvrp\">變數對應</span></span>\r\n                                                </td>\r\n                                                <td>            \r\n                                                    <table id=\"INDListview_LV_INDList_Table\" style=\"border:2px;width:100%;\">\r\n                                                        <tr id=\"INDListview_LV_Tr\">\r\n                                                            <th style=\"text-align:left;font-weight:500\">\r\n                                                            <span id=\"INDListview_LV_LVTH1_LB\"><span class=\"Lang_indv\">自變數</span></span> </th>\r\n                                                            <th style=\"text-align:left;font-weight:500\"><span id=\"INDListview_LV_LVTH2_LB\"><span class=\"Lang_coe\">係數</span></span></th>\r\n                                                        </tr>\t\r\n                                                    </table>\r\n                                                </td>\r\n                                            </tr>\r\n                                            <tr>\r\n                                                <td>\r\n                                                    <span id=\"BLineDatetp_LB\"><span class=\"Lang_pbldtp\">資料區間</span></span>\r\n                                                </td>\r\n                                                <td>\r\n                                                    <span id=\"BLineDate_RadioButton\" disabled=\"disabled\">\r\n                                                        <span disabled=\"disabled\">\r\n                                                            <input id=\"BLineDate_RadioButton_D\" type=\"radio\" name=\"BLineDate_RadioButton\" value=\"D\" checked=\"checked\" disabled=\"disabled\" />\r\n                                                            <label for=\"BLineDate_RadioButton_D\"><span class=\"Lang_pday\">日</span></label>\r\n                                                        </span>\r\n                                                        <span disabled=\"disabled\">\r\n                                                            <input id=\"BLineDate_RadioButton_H\" type=\"radio\" name=\"BLineDate_RadioButton\" value=\"H\" disabled=\"disabled\" />\r\n                                                            <label for=\"BLineDate_RadioButton_H\"><span class=\"Lang_phour\">時</span></label>\r\n                                                        </span>\r\n                                                    </span>\r\n                                                </td>\r\n                                            </tr>\r\n                                        </tbody>\r\n                                    </table>\r\n                                </td>\r\n                                </tr>\r\n                            </table>\r\n                        </td>\r\n                    </tr>\r\n                    <tr><!-- Divide line  -->\r\n                        <td colspan=\"2\">\r\n                            <hr style=\"height:1px;background-color:gray\"/>\r\n                        </td>\r\n                    </tr><!-- Divide line  -->\r\n                    <tr>\r\n                        <td></td>\r\n                        <td style=\"vertical-align:top\">\r\n                            <input type=\"button\" name=\"SavePF_BT\" value=\"保存\" id=\"SavePF_BT\" class=\"Lang_psave\"></input>\r\n                            <input type=\"button\" name=\"DrawPF_BT\" value=\"繪圖\" id=\"DrawPF_BT\" class=\"Lang_pdraw\"></input>\r\n                            <input type=\"button\" name=\"DelPF_BT\" value=\"刪除\" id=\"DelPF_BT\" class=\"Lang_pdel\"></input>\r\n                            <input type=\"button\" name=\"DelExcel_BT\" value=\"刪除匯入資料\" id=\"DelExcel_BT\" class=\"Lang_pdelimp\"></input>\r\n                        </td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td colspan=\"2\">\r\n                            <div style=\"float:right\">\r\n                                <input type=\"button\" name=\"ShowESV_BT\" value=\"顯示績效驗證\" id=\"ShowESV_BT\" class=\"Lang_shwpv\"></input>\r\n                            </div>\r\n                        </td>\r\n                    </tr>\r\n                </tbody>\r\n            </table>\r\n            <table style=\"width:100%;\">\r\n                <tr>\r\n                    <td colspan=\"2\">\r\n                        <!-- highchart -->\r\n                        <div id=\"EnerS_HichartDiv\"></div>\r\n                    </td>\r\n                </tr>     \r\n            </table>\r\n            <table style=\"width:100%;\" class =\"NotURL\">                 \r\n                <tr><!-- Divide line  -->\r\n                    <td colspan=\"2\">\r\n                        <hr style=\"height:1px;background-color:gray\"/>\r\n                    </td>\r\n                </tr><!-- Divide line  -->   \r\n                <tr>\r\n                    <td>\r\n                        <span id=\"ExcelexpTitle_BT\"><b><span style=\"font-size:large;\" class=\"Lang_pexlexp\">匯出Excel文件</span></b></span></td>\r\n                    <td>\r\n                        <table>\r\n                            <tr>\r\n                                <td>\r\n                                    <span id=\"ExcelSdate_LB\"><span class=\"Lang_pexsdt\">資料輸入起始日期</span></span>\r\n                                </td>\r\n                                <td style=\"padding-left:10px\">\r\n                                    <span id=\"ExcelEdate_LB\"><span class=\"Lang_pexedt\">資料輸入結束日期</span></span>\r\n                                </td>\r\n                                <td>\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                <td style=\"padding-left:10px\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                <td></td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td>\r\n                                    <input name=\"ExcelSdate_TB\" type=\"text\"  id=\"ExcelSdate_TB\"/>\r\n                                </td>\r\n                                <td style=\"padding-left:10px\">\r\n                                    <input name=\"ExcelEdate_TB\" type=\"text\" id=\"ExcelEdate_TB\" />\r\n                                </td>\r\n                                <td> </td>\r\n                            </tr>\r\n                        </table>\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td colspan=\"2\">\r\n                        <input type=\"button\" name=\"Excelexp_BT\" value=\"匯出\" id=\"Excelexp_BT\" class=\"Lang_pbtnexl\" />     \r\n                    </td>\r\n                </tr>\r\n            </table>\r\n            <table style=\"width:100%;\" class=\"NotURL\">\r\n                <tr>\r\n                    <td colspan=\"2\" style=\"vertical-align:top\">\r\n                        <hr style=\"height:1px;background-color:gray\">\r\n                    </td>\r\n                </tr>\r\n                <tr>\r\n                    <td>\r\n                        <span id=\"ExcelimpTitle_LB\"><b><span style=\"font-size:large;\" class=\"Lang_pexlimp\">匯入</span></b></span>\r\n                    </td>\r\n                    <td>\r\n                        <table>\r\n                            <tbody><tr>\r\n                                <td colspan=\"2\">\r\n                                    <span id=\"Import_RadioBT\"><input id=\"Import_RadioBT_0\" type=\"radio\" name=\"Import_RadioBT\" value=\"file\" checked=\"checked\"/>\r\n                                        <label for=\"Import_RadioBT_0\"><span class=\"Lang_pfile\">檔案匯入</span></label>\r\n                                        <input id=\"Import_RadioBT_1\" type=\"radio\" name=\"Import_RadioBT\" value=\"hand\"/>\r\n                                        <label for=\"Import_RadioBT_1\"><span class=\"Lang_phand\">手動輸入</span></label></span>\r\n                                </td>\r\n                                <td>\r\n                                </td>\r\n                            </tr>\r\n                            <tr>\r\n                                <td colspan=\"2\"><hr style=\"height:1px;border-bottom:1px #f8f8ff; background-color:#f8f8ff;\"/></td>\r\n                                <td></td>\r\n                            </tr>\r\n                            <tr id=\"tr_PF_File\">\r\n                                <td>\r\n                                    <span id=\"Excelimp_LB\"><span class=\"Lang_pimpfile\">匯入Excel文件(.xlsx)</span></span>\r\n                                </td>\r\n                                <td>\r\n                                    <input type=\"file\" name=\"Excelimp_FU\" id=\"Excelimp_FU\"/>\r\n                                </td>\r\n                                <td>\r\n                                    <input type=\"button\" name=\"ExcelOK_BT\" value=\"匯入\" id=\"ExcelOK_BT\" class=\"Lang_pbtnok\"></input>\r\n                                </td>\r\n                            </tr>\r\n                            <tr id=\"tr_PF_Hand\">\r\n                                <td colspan=\"2\">\r\n                                    <table id=\"IMP_dateval_Table\" border=\"0\"></table>\r\n                                </td>\r\n                                <td>\r\n                                    <input type=\"button\" class=\"Lang_pbtnok\" id=\"Excel_BT\"/>                                                            \r\n                                </td>\r\n                            </tr>\r\n                        </tbody></table>\r\n                    </td>\r\n                </tr>\r\n             </table>\r\n                     \r\n        </div>\r\n    </div>\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(am_am_energysave_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <div style=\"display:none\">\r\n        <span id=\"spn_csddl\" class=\"Lang_csddl\">請選擇績效分析</span>\r\n        <span id=\"spn_csnm\" class=\"Lang_csnm\">請輸入績效名稱</span>\r\n        <span id=\"spn_csdt\" class=\"Lang_csdt\">請輸入日期</span>\r\n        <span id=\"spn_dtcomp\" class=\"Lang_dtcomp\">結束日期不可大於起始日期</span>\r\n        <span id=\"spn_csalarm\" class=\"Lang_csalarm\">請輸入警報節能目標(1~99)</span>\r\n        <span id=\"spn_csf\" class=\"Lang_csf\">請選擇回歸公式</span>\r\n        <span id=\"spn_delcfm\" class=\"Lang_delcfm\">是否刪除?</span>\r\n        <span id=\"spn_csfile\" class=\"Lang_csfile\">請選擇檔案</span>\r\n        <span id=\"spn_fformat\" class=\"Lang_fformat\">檔案格式錯誤</span>\r\n        <span id=\"spn_dlnew\" class=\"Lang_dlnew\">新增</span>\r\n        <span id=\"spn_pclse\" class=\"Lang_pclse\">關閉</span>\r\n        <span ID=\"spn_succ\" class=\"Lang_succ\" ></span>\r\n        <span ID=\"spn_fail\" class=\"Lang_fail\" ></span>\r\n        <span ID=\"spn_delsucc\" class=\"Lang_delsuc\" ></span>\r\n        <span ID=\"spn_delfail\" class=\"Lang_delfail\" ></span>\r\n        <span ID=\"spn_savef\" class=\"Lang_savef\" ></span>\r\n        <span ID=\"spn_srdtcomp\" class=\"Lang_dtcomp\" ></span>\r\n        <span id=\"spn_filemsg\" class=\"Lang_filemsg\"></span>\r\n        <span id=\"spn_urlformat\" class=\"Lang_urlformat\"></span>\r\n        <span id=\"spn_urlwrongid\" class=\"Lang_urlwrongid\"></span>\r\n    </div>\r\n    <div id=\"div_pfdlg\" style=\"display:none\">\r\n        <table id=\"tb_pfdlg\" style=\"width:100%\">\r\n            <tr>\r\n                <th><span style=\"font-size:large\" class=\"Lang_pvfdt\"></span></th>\r\n                <th><span style=\"font-size:large\" class=\"Lang_pesv\"></span></th>\r\n                <th><span style=\"font-size:large\" class=\"Lang_ptgt\"></span></th>\r\n            </tr>\r\n        </table>\r\n    </div>\r\n\r\n    <div id=\"TTT\"></div>\r\n</body>\r\n</html>\r\n"));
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
		return 1991173070;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
