using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class sysenergyloop_aspx : SysEnergyloop, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public sysenergyloop_aspx()
	{
		base.AppRelativeVirtualPath = "~/SysEnergyloop.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/SysEnergyloop.aspx", "~/SysEnergyloop.aspx.cs" });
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
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/energyloop" }));
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/energyloop" }));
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
	private void __BuildControlTree(sysenergyloop_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    <img src=\"./img/icon16b_square.png\" />&nbsp;\r\n    <span id =\"EL_Title\" style=\"font-size:Large;font-weight:bold;color:#336699;\" class=\"Lang_Ecfg\"></span> <br /><br />\r\n\r\n    <table id=\"EnergyLoop_HTM\" class=\"tb-border\">\r\n        <thead>\r\n            <tr>\r\n                <td colspan=\"9\">\r\n                    <input type=\"button\" id=\"eglp_btC\" value=\"\" class=\"LOAcrt Lang_ce\"/>\r\n                </td>\r\n            </tr>\r\n        </thead>\r\n        <tbody>\r\n            <tr>\r\n                <th data-sort=\"ckx\">\r\n                  <span class=\"Lang_TLp\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_eNm\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_tag\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_un\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_ecm\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_hie\"></span>\r\n                </th>\r\n                <th>\r\n                  <span class=\"Lang_egtp\"></span>\r\n                </th>\r\n                <th data-sort=\"none\">\r\n                  <span class=\"Lang_edt\"></span>\r\n                </th>\r\n                <th data-sort=\"none\">\r\n                  <span class=\"Lang_del\"></span>\r\n                </th>\r\n            </tr>\r\n        </tbody>\r\n    </table>\r\n\r\n    <!--對話視窗設定-->\r\n    <div id=\"EnergyLoop_Dialog\" title=\"編輯\" style=\"display:none\">\r\n        <table >\r\n            <tr style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_TLp\">總迴路</span></td>\r\n                <td>\r\n                    <input type=\"checkbox\" id=\"ckx_IsLp\" />\r\n                </td>\r\n            </tr>\r\n            <tr style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_egtp\">能源階層</span></td>\r\n                <td>\r\n                    <div id=\"eglp_txtR\" class=\"EnergyLoop_Menu_Head\"></div>\r\n                    <!--階層選擇設窗-->\r\n                    <input type=\"hidden\" id=\"HtreeR_VAL\" />\r\n                    <div id=\"HtreeR\" class=\"EnergyLoop_Menu\"></div>\r\n                    <!--階層選擇設窗-->\r\n                </td>\r\n            </tr>\r\n            <tr style=\"vertical-align:top\">\r\n                <td><span class=\"Lang_hie\">區域階層</span></td>\r\n                <td>\r\n                    <div id=\"eglp_txtE\" class=\"EnergyLoop_Menu_Head\"></div>\r\n                    <!--階層選擇設窗-->\r\n                    <input type=\"hidden\" id=\"Htree_VAL\" />\r\n                    <div id=\"Htree\" class=\"EnergyLoop_Menu\"></div>\r\n                    <!--階層選擇設窗-->\r\n                </td>\r\n            </tr>\r\n        </table>\r\n        <table >\r\n            <tr>\r\n                <td><span class=\"Lang_eq\">設備</span></td>\r\n                <td>\r\n                    <select id=\"eglp_sl_EQ\">\r\n                        <option></option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_tag\">點位</span></td>\r\n                <td style=\"display:table-cell\">\r\n                    <select id=\"eglp_sl_TAG\" >\r\n                        <option></option>\r\n                    </select>\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_un\">單位</span></td>\r\n                <td>\r\n                    <input id=\"eglp_sl_UN\" disabled />\r\n                </td>\r\n            </tr>\r\n            <tr>\r\n                <td><span class=\"Lang_ecm\">設備描述</span></td>\r\n                <td>\r\n                    <textarea id=\"eglp_txta_CM\" disabled></textarea>\r\n                </td>\r\n            </tr>\r\n        </table>\r\n    </div>\r\n    "));
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <!--對話視窗設定-->\r\n\r\n    <!--對話視窗文字-->\r\n    <div id=\"eglp_Del_txt\" style=\"display:none\" class=\"Lang_cdel\">是否刪除?</div>\r\n    <div id=\"eglp_Save_txt\" style=\"display:none\" class=\"Lang_sv\">儲存</div>\r\n    <div id=\"eglp_Cancel_txt\" style=\"display:none\" class=\"Lang_cl\">取消</div>\r\n    <div id=\"eglp_Edit_txt\" style=\"display:none\" class=\"Lang_edt\">編輯</div>\r\n    <div id=\"eglp_Choose_txt\" style=\"display:none\" class=\"Lang_cse\">請選擇</div>\r\n    <div id=\"eglp_recse_txt\" style=\"display:none\" class=\"Lang_recse\" >請勿重複選則同樣點位</div>\r\n    <div id=\"eglp_dpcloop_txt\" style=\"display:none\" class=\"Lang_dpcloop\" >一個能源迴路只能設定一個總迴路</div>\r\n    <!--對話視窗文字-->\r\n</body>\r\n</html>\r\n"));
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
		return 990760054;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
