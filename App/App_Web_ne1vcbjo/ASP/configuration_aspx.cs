using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class configuration_aspx : Configuration, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public configuration_aspx()
	{
		base.AppRelativeVirtualPath = "~/Configuration.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[5] { "~/Configuration.aspx", "~/Configuration.aspx.cs", "~/MasterLayout.master", "~/MasterLayout.master.cs", "~/include/CFGJsHeaders.inc" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private void __BuildControlheadContent(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"css/sidemenu_accordion.css\" />\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"css/configuration.css\" />\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"css/icoshape.css\"/>\r\n    <link rel=\"stylesheet\" type=\"text/css\" href=\"css/ui.dynatree.css\"/>\r\n"));
	}

	[DebuggerNonUserCode]
	private void __BuildControlotherNavmenu(Control __ctrl)
	{
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n    <!--[if IE]>\r\n    <script src=\"js/html5.js\"></script>\r\n    <![endif]-->\r\n\r\n    <div id=\"ZoomOff\" class=\"navbtn\" title=\"原比例\"></div>\r\n    <div id=\"ZoomOut\" class=\"navbtn\" title=\"縮小\"></div>\r\n    <h4> 100% </h4>\r\n    <div id=\"ZoomIn\" class=\"navbtn\" title=\"放大\"></div>\r\n"));
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlcsrftoken()
	{
		HtmlInputHidden htmlInputHidden = (csrftoken = new HtmlInputHidden());
		htmlInputHidden.TemplateControl = this;
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "csrftoken";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private HtmlInputHidden __BuildControlpl()
	{
		HtmlInputHidden htmlInputHidden = (pl = new HtmlInputHidden());
		htmlInputHidden.TemplateControl = this;
		((IAttributeAccessor)htmlInputHidden).SetAttribute("type", "hidden");
		htmlInputHidden.ID = "pl";
		return htmlInputHidden;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_page()
	{
		Label label = (ref_page = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_page";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_pagename()
	{
		Label label = (ref_pagename = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_pagename";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_pagecontent()
	{
		Label label = (ref_pagecontent = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_pagecontent";
		return label;
	}

	[DebuggerNonUserCode]
	private Label __BuildControlref_count()
	{
		Label label = (ref_count = new Label());
		label.TemplateControl = this;
		label.ApplyStyleSheetSkin(this);
		label.ID = "ref_count";
		return label;
	}

	[DebuggerNonUserCode]
	private void __BuildControlmainContent(Control __ctrl)
	{
		HtmlInputHidden obj = __BuildControlcsrftoken();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlInputHidden obj2 = __BuildControlpl();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		Label obj3 = __BuildControlref_page();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj3);
		Label obj4 = __BuildControlref_pagename();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj4);
		Label obj5 = __BuildControlref_pagecontent();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj5);
		Label obj6 = __BuildControlref_count();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj6);
		__ctrl.SetRenderMethodDelegate(__RendermainContent);
	}

	private void __RendermainContent(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n    ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n    ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n\r\n    <!--新版sidemenu-->\r\n    <div id=\"sidemenu\">\r\n        <div class=\"sidemenu_navbar\">\r\n            <span id =\"ICO_Configure\"></span>\r\n            <div id=\"sidemenu_hide\"></div>\r\n        </div>\r\n        <div id=\"set-tree-node\">\r\n            <ul class=\"accmenu\" id=\"accmenu\">\r\n                <li class=\"accopen\">\r\n                    <h3 ><span id=\"ICO_Communications\"></span></h3>\r\n                    <div class=\"accmenu-section\">\r\n    \t                <div class=\"accmenu-content\">\r\n                            <ul class=\"accmenu0\" id=\"nested0\">\r\n    \t                        <li class=\"accopen\">\r\n    \t\t                        <h4><span id=\"ICO_Communications1\"></span></h4>\r\n    \t\t                        <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                \t                        <li><div id=\"tmp_LAN_\" class=\"window\" data-shape=\"icon-link\" title=\"TCP/IP\"><h5><span id=\"ICO_LAN\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_Series_\" class=\"window\" data-shape=\"icon-link2\" title=\"RS232/422/485\"><h5><span id=\"ICO_Series\"></span></h5></div></li>\r\n                                        </ul>\r\n    \t\t                        </div>\r\n    \t                        </li>\r\n                            </ul>\r\n                        </div>\r\n                    </div>\r\n                </li>\r\n                <li>\r\n                    <h3 ><span id=\"ICO_Controls\"></span></h3>\r\n                    <div class=\"accmenu-section\">\r\n    \t                <div class=\"accmenu-content\">\r\n                            <ul class=\"accmenu0\" id=\"nested1\">\r\n                                <li class=\"accopen\">\r\n    \t\t\t                    <h4><span id=\"ICO_ProgControls\"></span></h4>\r\n    \t\t\t                    <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                        \t                <li><div id=\"tmp_DVP_\" class=\"window\" data-shape=\"icon-dvp\" title=\"Delta PLC\"><h5><span id=\"ICO_DVP\"></span></h5></div></li>\r\n    \t\t\t\t                    </ul>\r\n                                    </div>\r\n    \t\t                    </li>\r\n                                <li>\r\n    \t\t\t                    <h4><span id=\"ICO_HMIInterface\"></span></h4>\r\n    \t\t\t                    <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                        \t                <li><div id=\"tmp_HMI_\" class=\"window\" data-shape=\"icon-hmi\" title=\"Delta HMI\"><h5><span id=\"ICO_HMI\"></span></h5></div></li>\r\n    \t\t\t\t                    </ul>\r\n                                    </div>\r\n    \t\t                    </li>\r\n                            </ul>\r\n                        </div>\r\n                    </div>\r\n                </li>\r\n                <li>\r\n                    <h3 ><span id=\"ICO_Drivers\"></span></h3>\r\n                    <div class=\"accmenu-section\">\r\n    \t                <div class=\"accmenu-content\">\r\n                            <ul class=\"accmenu0\" id=\"nested2\">\r\n                                <li class=\"accopen\">\r\n    \t                            <h4><span id=\"ICO_Inverter\"></span></h4>\r\n    \t                            <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                                            <li><div id=\"tmp_VFD_\" class=\"window\" data-shape=\"icon-vfd\" title=\"Delta Inverter\"><h5><span id=\"ICO_VFD\"></span></h5></div></li>\r\n                                        </ul>\r\n                                    </div>\r\n                                </li>\r\n                            </ul>\r\n                        </div>\r\n                    </div>\r\n                </li>\r\n                <li>\r\n                    <h3 ><span id=\"ICO_Fac\"></span></h3>\r\n                    <div class=\"accmenu-section\">\r\n    \t                <div class=\"accmenu-content\">\r\n                            <ul class=\"accmenu0\" id=\"nested3\">\r\n                                <li class=\"accopen\">\r\n    \t\t\t                    <h4><span id=\"ICO_Transfer\"></span></h4>\r\n    \t\t\t                    <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                        \t                <li><div id=\"tmp_IFD_\" class=\"window\" data-shape=\"icon-ifd\" title=\"Delta IFD Gateway\"><h5><span id=\"ICO_IFD\"></span></h5></div></li>\r\n    \t\t\t\t                    </ul>\r\n                                    </div>\r\n    \t\t                    </li>\r\n                                <li>\r\n    \t                            <h4><span id=\"ICO_Gauge\"></span></h4>\r\n    \t                            <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                                            <li><div id=\"tmp_Meter_\" class=\"window\" data-shape=\"icon-meter\" title=\"Power Meter\"><h5><span id=\"ICO_Meter\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterWifi_\" class=\"window\" data-shape=\"icon-meter\" title=\"Power Meter(Wifi)\"><h5><span id=\"ICO_MeterWifi\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterSND_\" class=\"window\" data-shape=\"icon-meterSND\" title=\"Power Meter\"><h5><span id=\"ICO_MeterSND\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterARCH_\" class=\"window\" data-shape=\"icon-meterARCH\" title=\"Power Meter\"><h5><span id=\"ICO_MeterARCH\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterACREL_\" class=\"window\" data-shape=\"icon-meterACREL\" title=\"Power Meter\"><h5><span id=\"ICO_MeterACREL\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterPM3000_\" class=\"window\" data-shape=\"icon-meterPM3000\" title=\"Power Meter\"><h5><span id=\"ICO_MeterPM3000\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterSFR_\" class=\"window\" data-shape=\"icon-meterSFR\" title=\"Power Meter\"><h5><span id=\"ICO_MeterSFR\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterACU_\" class=\"window\" data-shape=\"icon-meterACU\" title=\"Power Meter\"><h5><span id=\"ICO_MeterACU\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterSOCOMEC_\" class=\"window\" data-shape=\"icon-meterSOCOMEC\" title=\"Power Meter\"><h5><span id=\"ICO_MeterSOCOMEC\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterYW_\" class=\"window\" data-shape=\"icon-meterYW\" title=\"Power Meter\"><h5><span id=\"ICO_MeterYW\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_MeterAPP_\" class=\"window\" data-shape=\"icon-meterAPP\" title=\"Power Meter\"><h5><span id=\"ICO_MeterAPP\"></span></h5></div></li>\r\n                                        </ul>\r\n                                    </div>\r\n                                </li>\r\n\r\n                            </ul>\r\n                        </div>\r\n                    </div>\r\n                </li>\r\n                <li>\r\n    \t\t        <h3><span id=\"ICO_Common\"></span></h3>\r\n    \t\t        <div class=\"accmenu-section\">\r\n    \t\t\t        <div class=\"accmenu-content\">\r\n                            <ul class=\"accmenu0\" id=\"nested4\">\r\n                                <li class=\"accopen\">\r\n    \t                            <h4><span id=\"ICO_Common1\"></span></h4>\r\n    \t                            <div class=\"accmenu-section\">\r\n                                        <ul class=\"content\">\r\n                                            <li><div id=\"tmp_Visual_\" class=\"window ui-draggable\" data-shape=\"\" title=\"Visual Device Group\"><h5><span id=\"ICO_Visual\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_Modbus_\" class=\"window ui-draggable\" data-shape=\"\" title=\"Modbus Device\"><h5><span id=\"ICO_Modbus\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_OPCC_\" class=\"window ui-draggable\" data-shape=\"\" title=\"OPC DA Client\"><h5><span id=\"ICO_OPCC\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_DB_\" class=\"window ui-draggable\" data-shape=\"\" title=\"Database\"><h5><span id=\"ICO_DB\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_DIALink_\" class=\"window ui-draggable\" data-shape=\"icon-DIALink\" title=\"DIALink\"><h5><span id=\"ICO_DIALink\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_DIACloud_\" class=\"window ui-draggable\" data-shape=\"icon-DIACloud\" title=\"DIACloud\"><h5><span id=\"ICO_DIACloud\"></span></h5></div></li>\r\n                                            <li><div id=\"tmp_OPCUAC_\" class=\"window ui-draggable\" data-shape=\"icon-OPCUAC\" title=\"OPC UA Client\"><h5><span id=\"ICO_OPCUAC\"></span></h5></div></li>\r\n                                        </ul>\r\n                                    </div>\r\n                                </li>\r\n                            </ul>\r\n                        </div>\r\n                    </div>\r\n    \t        </li>\r\n            </ul>\r\n        </div>\r\n    </div><!--END sidemenu-->\r\n\r\n    <div id=\"pad-screen\">\r\n        <div id=\"pad-tag\">\r\n            <ul>\r\n                <li id=\"blankpage\" style=\"display:none\"></li>\r\n            </ul>\r\n\r\n            <div id=\"pad-skin\" class=\"ui-widget-content\">\r\n    \t        <div id=\"pad-content\">\r\n        \t        <div id=\"iframe\" >\r\n                        <!--jquery 插入html 位址-->\r\n                    </div>\r\n                </div>\r\n                <div id=\"pad-skinfooter\"><span id=\"pad-screenset\" title=\"Frane Size\"></span><p id=\"pgsize\"></p></div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    <!--新版sidemenu-->\r\n    <div id=\"hierpage\" style=\"width:180px;top:-27px;position:relative;\">\r\n        <div id=\"pagemenu\">\r\n            <div class=\"sidemenu_navbar\">\r\n                <span id=\"DIAE_eq_hiers\"></span>\r\n                <div id=\"pagemenu_hide\" class=\"pm_show\"></div>\r\n            </div>\r\n        </div>\r\n        <div class=\"pagemenu_content\">\r\n                <div id=\"Htree\"></div>\r\n        </div>\r\n    </div>\r\n     \r\n    \r\n  \r\n\r\n    ");
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		base.Response.WriteFile("DIALOGLIST/ComponentDialog.htm");
		__w.Write("\r\n\r\n\r\n    <form id=\"mapping_form\" name=\"mapping_form\" method=\"post\" action=\"Mapping.aspx\">\r\n        <div id=\"mapping_ref\" style=\"padding:5px;display:none\">\r\n            <input type=\"text\" name=\"ref_L1\" id=\"ref_L1\" value=\"\" />\r\n            <input type=\"text\" name=\"ref_L1N\" id=\"ref_L1N\" value=\"\" />\r\n            <input type=\"text\" name=\"ref_L1P\" id=\"ref_L1P\" value=\"\" />\r\n            <input type=\"text\" name=\"ref_pgid\" id=\"ref_pgid\" value=\"\" />\r\n            <input type=\"text\" name=\"ref_hierid\" id=\"ref_hierid\" value=\"\" />\r\n        </div>\r\n    </form>\r\n    <div id=\"blockSubWindow\" style=\"display:none;cursor: default;\">\r\n        <div class=\"ui-dialog-titlebar ui-widget-header ui-corner-all ui-helper-clearfix\" style=\"height:20px;width:100%\"><button id=\"btnCloseBlockUI\" class=\"ui-button ui-widget ui-state-default ui-corner-all ui-button-icon-only ui-dialog-titlebar-close\" role=\"button\" aria-disabled=\"false\" title=\"close\"><span id=\"blockClose\"></span></button></div>\r\n        <iframe  name=\"subWindow\" id=\"subWindow\" src=\"\" frameborder=\"0\" scrolling=\"no\" ></iframe>\r\n    </div>\r\n    <input type=\"text\" name=\"ref_Temp_id\" id=\"ref_Temp_id\" value=\"\" style=\"display:none\"/>\r\n    \r\n    \r\n\r\n    <div id=\"page_ref\" style=\"padding:5px;display:none\">\r\n        ");
		parameterContainer.Controls[2].RenderControl(__w);
		__w.Write("\r\n        ");
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write("\r\n        ");
		parameterContainer.Controls[4].RenderControl(__w);
		__w.Write("\r\n        ");
		parameterContainer.Controls[5].RenderControl(__w);
		__w.Write("\r\n    </div>\r\n\r\n    ");
		__w.Write("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\t<!-- JS Files -->\r\n\t<script type=\"text/javascript\" src=\"js/json2.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.cookie.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.contextmenu.r2.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/tytabs.jquery.min.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/meter.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.simple-color.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/resize.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.mousewheel.min.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.iviewer.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/ajaxfileupload.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.plugin.min.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.dynatree.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.inq.parameter.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.notification.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.string.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/DIAE.EnCode.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/plcmdlist.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/mdexact.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/vfdexact.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/cnst.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/setdlg.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/selcpmd.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/cldlg.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/dbc.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/ed.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/nem.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/nim.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/ncm.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jpg.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jpb.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jpd.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/ocm.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/oim.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/oqm.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/osm.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/selb.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/rsb.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.jsPlumb.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/cfg_common.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/cfg_page.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/accordion-script.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/ep.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/common_Dialog.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.blockUI.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.inq.common.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/ConfigurationUIValidate.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/lanset.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/priset.js\"></script>\r\n");
		base.Response.Write("<script type='text/javascript' src='js/languages/jquery.validationEngine-" + text + ".js' charset='utf-8'></script>");
		__w.Write("\r\n\r\n    <script type=\"text/javascript\">\r\n        //fullscreen();\r\n        SetLanguage(location.pathname.split(/(\\\\|\\/)/g).pop());\r\n        function popupWindow(url) {\r\n            window.open(url, 'popupWindow', 'toolbar=no,location=no,directories=no,status=no,bar=no,scrollbars=no,resizable=no,copyhistory=no,width=460,height=280,screenX=150,screenY=150,top=150,left=150')\r\n        };\r\n        getSystMenu('nav-system', '');\r\n        var vObj = GetPriv(location.pathname);\r\n        var vPrivObj = $.parseJSON(vObj.responseText);\r\n        //alert(vPrivObj.lev_id);\r\n\r\n        if (vPrivObj.lev_id == 1) {\r\n            rw = \"Y\";\r\n        } else if (vPrivObj.lev_id == 2) {\r\n            rw = \"N\";\r\n        } else {\r\n            location.replace('Mainpage.aspx');\r\n        }\r\n\r\n         $.ajaxSetup({\r\n            cache: false,\r\n            async: false,\r\n            global: true,\r\n            beforeSend: function (xhr,settings) {\r\n                xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                 if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                        xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                    }\r\n            }\r\n        });\r\n        $.ajaxPrefilter(function (options) {\r\n            if (!options.beforeSend) {\r\n                options.beforeSend = function (xhr,settings) {\r\n                    xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                    if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                        xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                    }\r\n                }\r\n            }\r\n        });\r\n        if (typeof _gogo1 != \"undefined\") delete _gogo1;\r\n        _gogo = new Object();\r\n        var intcount = 0;\r\n        var pw = '';\r\n        var ph = '';\r\n        lang = $.cookie('_lang');\r\n        $.cookie(\"ToDBcookie\", \"\", { expires: 1 });\r\n\r\n        NC_save = xmlText.Save;\r\n        NC_cancel = xmlText.Cancel;\r\n        NC_close = xmlText.Close;\r\n        NC_confirm = xmlText.Confirm;\r\n        NC_saveok = xmlText.Save+xmlText.Success+'!';\r\n        NC_savefail = xmlText.Save + xmlText.Fail + '!';\r\n        NC_copyok = xmlText.Copy + xmlText.Success + '!';\r\n        NC_cutok = xmlText.Cut + xmlText.Success + '!';\r\n        NC_pasteok = xmlText.Paste + xmlText.Success + '!';\r\n        NC_delfail = xmlText.DELETE + xmlText.Fail + '!';\r\n        NC_connfail = xmlText.ConnectionFail;\r\n        NC_ipinvalid = xmlText.IPInvalid;\r\n        NC_notcp = xmlText.NoTcp;\r\n        NC_delpage = xmlText.DelPage;\r\n        NC_delconn1 = xmlText.DelConn1;\r\n        NC_delconn2 = xmlText.DelConn2;\r\n        NC_addfaiil = xmlText.AddFails;\r\n        NC_copyfaiil = xmlText.CopyFails;\r\n        NC_NewPage = xmlText.NewPage;\r\n        NC_ConfPage = xmlText.ConfPage;\r\n        NC_closepage = xmlText.ClosePage;\r\n        NC_eqDuplic = xmlText.Save + xmlText.Fail + '(' + xmlText.nameDuplic + ')' + '!';\r\n        NC_tagCopy = xmlText.TagCopy;\r\n        NC_CloudAlreadyUsed = xmlText.CloudAlreadyUsed;\r\n        $('#form_tab').validationEngine({ promptPosition: \"bottomLeft\", scroll: false, binded: false, autoHidePrompt: true });\r\n        var rti = '';\r\n\r\n        var arrCHCom = new Array;\r\n        var arrint = 0;\r\n        $.ajax({\r\n            type: GET_METHOD,\r\n            url: AJAX_TARGET_SET+'/GetConfigurationComponentList',\r\n            contentType: 'application/json; charset=utf-8',\r\n            success: function (res) {\r\n                arrint = 0;\r\n                $.each(res, function (ii, val) {\r\n                    arrCHCom[arrint] = val;\r\n                    arrint++;\r\n                });\r\n            },\r\n           beforeSend: function (xhr, settings) {\r\n                xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                    xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                }\r\n            }\r\n        });\r\n        for (i = 0 ; i <= arrint - 1 ; i++) {\r\n            eval('var ' + arrCHCom[i] + '_cloneNum=0;');\r\n        }\r\n\r\n        var newoffsetX = 430;   //pad-skin margin-left(200px)+(1024-300)/2\r\n        var newoffsetY = 145;  //pad-skin margin-top(85px)+60\r\n        var topoffset = 0;\r\n        var leftoffset = 0;\r\n        var newid = \"\";\r\n        var dbres = 0; //ajax to db 結果\r\n        var CH_count = 0;\r\n        var EQ_count = 0;\r\n        var componentcount = 0;\r\n        CH_Css = new Object();\r\n        CH_Css.Name = new Array;\r\n        CH_Css.Color = new Array;\r\n        EQ_Css = new Object();\r\n        EQ_Css.Name = new Array;\r\n        EQ_Css.Color = new Array;\r\n\r\n        $.ajax({\r\n            type: GET_METHOD,\r\n            url: AJAX_TARGET_CFG,\r\n            data: {\r\n                ttype: 'GetCHName'\r\n            },\r\n            success: function (JData) {\r\n                var myarray = $.parseJSON(JData);\r\n                $.each(myarray, function (ii, val) {\r\n                    var cs1 = val.split('/');\r\n                    CH_Css.Name[ii] = cs1[0];\r\n                    CH_Css.Color[ii] = cs1[1];\r\n                });\r\n            },\r\n            beforeSend: function (xhr, settings) {\r\n                xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                    xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                }\r\n            }\r\n        });\r\n\r\n        $.ajax({\r\n            type: GET_METHOD,\r\n            url: AJAX_TARGET_CFG,\r\n            data: {\r\n                ttype: 'GetEQName'\r\n            },\r\n            success: function (JData) {\r\n                var myarray = $.parseJSON(JData);\r\n                $.each(myarray, function (ii, val) {\r\n                    var cs1 = val.split('/');\r\n                    EQ_Css.Name[ii] = cs1[0];\r\n                    EQ_Css.Color[ii] = cs1[1];\r\n                });\r\n            },\r\n             beforeSend: function (xhr, settings) {\r\n                xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                    xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                }\r\n            }\r\n        });\r\n        var getDisableICON= function () {\r\n            return $.ajax({\r\n                type: \"GET\",\r\n                url: \"js/jss/json/devicedisable.json\",\r\n                dataType: \"json\",\r\n                cache: false,\r\n                beforeSend: function (xhr, settings) {\r\n                    xhr.setRequestHeader('Authorization', 'Bearer ' + $.cookie('token'));\r\n                    if (!diae.inq.csrfSafeMethod(settings.type) && !this.crossDomain) {\r\n                        xhr.setRequestHeader(\"__RequestVerificationToken\", $('#csrftoken').val());\r\n                    }\r\n                }\r\n            });\r\n\r\n        };\r\n\r\n         $('.ui-button-text:contains(Save)').text(NC_save);\r\n         $('.ui-button-text:contains(Cancel)').text(NC_cancel);\r\n    </script>\r\n\r\n    <script type=\"text/javascript\">\r\n        $(function () {\r\n            $('#btnCloseBlockUI').click(function () {\r\n                $.unblockUI();\r\n            });\r\n            $(\"#accmenu li h3\").click(function () {\r\n                $(this).parent('li').toggleClass(\"accopen\");\r\n                return false;\r\n            });\r\n            $(\"#accmenu li h4\").click(function () {\r\n                $(this).parent('li').toggleClass(\"accopen\");\r\n                return false;\r\n            });\r\n            $('#OPCUAC_Server').on('change', function () {\r\n       \r\n                /*console.log(this.value);\r\n                console.log($(this).val());\r\n                console.log($(this).find(\":selected\").val());*/\r\n                $('#OPCUAC_SV').val(this.value);\r\n                //console.log($('#OPCUAC_SV').val());\r\n            });\r\n            $('#mOPCUAC_Server').on('change', function () {\r\n       \r\n                /*console.log(this.value);\r\n                console.log($(this).val());\r\n                console.log($(this).find(\":selected\").val());*/\r\n                $('#mOPCUAC_SV').val(this.value);\r\n                //console.log($('#mOPCUAC_SV').val());\r\n            });\r\n        });\r\n\r\n        var parentAccordion = new TINY.accordion.slider(\"parentAccordion\");\r\n        parentAccordion.init(\"accmenu\", \"h3\", 0, 0);\r\n\r\n        var nestedAccordion0 = new TINY.accordion.slider(\"nestedAccordion0\");\r\n        nestedAccordion0.init(\"nested0\", \"h4\", 0, 0);\r\n\r\n        var nestedAccordion1 = new TINY.accordion.slider(\"nestedAccordion1\");\r\n        nestedAccordion1.init(\"nested1\", \"h4\", 0, 0);\r\n\r\n        var nestedAccordion2 = new TINY.accordion.slider(\"nestedAccordion2\");\r\n        nestedAccordion2.init(\"nested2\", \"h4\", 0, 0);\r\n\r\n        var nestedAccordion3 = new TINY.accordion.slider(\"nestedAccordion3\");\r\n        nestedAccordion3.init(\"nested3\", \"h4\", 0, 0);\r\n\r\n        var nestedAccordion4 = new TINY.accordion.slider(\"nestedAccordion4\");\r\n        nestedAccordion4.init(\"nested4\", \"h4\", 0, 0);\r\n    </script>\r\n\r\n");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(configuration_aspx __ctrl)
	{
		__ctrl.MasterPageFile = "~/MasterLayout.master";
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		AddContentTemplate("headPlaceHolder", new CompiledTemplateBuilder(__BuildControlheadContent));
		AddContentTemplate("otherNavmenuPlaceHolder", new CompiledTemplateBuilder(__BuildControlotherNavmenu));
		AddContentTemplate("contentPlaceHolder", new CompiledTemplateBuilder(__BuildControlmainContent));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n"));
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n"));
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
		return 1700593177;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
