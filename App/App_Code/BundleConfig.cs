using System;
using System.Web.Optimization;

public class BundleConfig
{
	private const string DiaeAmUtil = "~/js/jss/AM/UIAMUtil.js";

	private const string DiaeCommon = "~/js/jss/Common.js";

	private const string DiaeComboBox = "~/js/jss/diae.combobox.js";

	private const string DiaeLangSet = "~/js/jss/lanset.js";

	private const string DiaeNotification = "~/js/jss/diae.notification.js";

	private const string DiaePrivilege = "~/js/jss/priset.js";

	private const string DiaeResource = "~/js/jss/GetResource.js";

	private const string DiaeString = "~/js/jss/diae.string.js";

	private const string DiaeColors = "~/js/jss/diae.colors.js";

	private const string DiaeExpbtn = "~/js/jss/diae.expbtn.js";

	private const string DiaInqCommon = "~/js/jss/diae.inq.common.js";

	private const string DiaInqPara = "~/js/jss/diae.inq.parameter.js";

	private const string DiaEncode = "~/js/jss/DIAE.Encode.js";

	private const string DiaCalendar = "~/js/jss/diae.calendar.js";

	private const string JsJquery = "~/js/jquery-1.9.1.min.js";

	private const string JsJqueryMigrate = "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js";

	private const string JsJqueryUi = "~/js/jquery-ui.js";

	private const string JsJqueryBlockui = "~/js/jquery.blockUI.js";

	private const string JsJqueryCookie = "~/js/jquery.cookie.js";

	private const string JsJqueryContextMenu = "~/js/jquery.contextmenu.r2.js";

	private const string JsJqueryDynatree = "~/js/jquery.dynatree.js";

	private const string JsJqueryNotification = "~/js/jquery_notification_v.1.js";

	private const string JsJqueryValidation = "~/js/jquery.validationEngine.js";

	private const string JsJqueryUrlPlugin = "~/js/url/url.js";

	private const string JsJqueryBootsgrid = "~/js/bootgrid/jquery.bootgrid.js";

	private const string JsJqueryBootstrapComboBox = "~/js/bootstrap-combobox.js";

	private const string JsAjaxfileupload = "~/js/ajaxfileupload.js";

	private const string JsTreegrid = "~/js/jquery.treegrid.min.js";

	private const string JsHighchart419 = "~/js/highcharts_4.1.9/highcharts.js";

	private const string JsHighchart3d419 = "~/js/highcharts_4.1.9/highcharts-3d.js";

	private const string JsHighchartmore419 = "~/js/highcharts_4.1.9/highcharts-more.js";

	private const string JsJson2 = "~/js/json2.js";

	private const string CssJqueryUi = "~/css/white-delta/jquery-ui-1.9.2.custom.css";

	private const string CssDynatree = "~/css/ui.dynatree.css";

	private const string CssBootstrap = "~/css/bootstrap/css/bootstrap.css";

	private const string CssJqueryNotification = "~/css/jquery_notification.css";

	private const string CssJqueryValidation = "~/css/validationEngine.jquery.css";

	private const string CssFontAwesome = "~/css/font-awesome.min.css";

	private const string CssBootsgrid = "~/css/jquery.bootgrid.css";

	private const string CssBootstrapComboBox = "~/css/bootstrap-combobox.css";

	private const string CssDIAEComboBox = "~/css/diae.combobox.css";

	private const string JQVMap = "~/js/jss/jqvmap-master/dist/jquery.vmap.js";

	private const string TWMap = "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.tw.mill.js";

	private const string CNMap = "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.cn.mill.js";

	private const string WorldMap = "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.world.js";

	private const string JQVCSS = "~/js/jss/jqvmap-master/dist/jqvmap.css";

	private const string UIJQVCSS = "~/css/UIJQVmap.css";

	public static void RegisterBundles(BundleCollection bundles)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Expected O, but got Unknown
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Expected O, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Expected O, but got Unknown
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Expected O, but got Unknown
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Expected O, but got Unknown
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Expected O, but got Unknown
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Expected O, but got Unknown
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Expected O, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Expected O, but got Unknown
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Expected O, but got Unknown
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f1: Expected O, but got Unknown
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_155d: Unknown result type (might be due to invalid IL or missing references)
		//IL_167c: Expected O, but got Unknown
		//IL_1687: Unknown result type (might be due to invalid IL or missing references)
		//IL_1853: Unknown result type (might be due to invalid IL or missing references)
		//IL_1883: Expected O, but got Unknown
		//IL_188e: Unknown result type (might be due to invalid IL or missing references)
		//IL_195e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b7: Expected O, but got Unknown
		//IL_19c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2a: Expected O, but got Unknown
		//IL_1b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c45: Expected O, but got Unknown
		//IL_1c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c98: Expected O, but got Unknown
		//IL_1ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbb: Expected O, but got Unknown
		//IL_1cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e94: Expected O, but got Unknown
		//IL_1e9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f57: Expected O, but got Unknown
		//IL_1f62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faa: Expected O, but got Unknown
		//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2313: Unknown result type (might be due to invalid IL or missing references)
		//IL_234b: Expected O, but got Unknown
		//IL_2356: Unknown result type (might be due to invalid IL or missing references)
		//IL_2441: Unknown result type (might be due to invalid IL or missing references)
		//IL_2460: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c2: Expected O, but got Unknown
		//IL_24cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2594: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e4: Expected O, but got Unknown
		//IL_25ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2689: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a9: Expected O, but got Unknown
		//IL_26b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_270f: Unknown result type (might be due to invalid IL or missing references)
		//IL_276a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2792: Expected O, but got Unknown
		//IL_279d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2825: Unknown result type (might be due to invalid IL or missing references)
		//IL_284d: Expected O, but got Unknown
		//IL_2858: Unknown result type (might be due to invalid IL or missing references)
		//IL_290d: Unknown result type (might be due to invalid IL or missing references)
		//IL_296f: Expected O, but got Unknown
		//IL_297a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a64: Expected O, but got Unknown
		//IL_2a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b30: Expected O, but got Unknown
		//IL_2b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bfc: Expected O, but got Unknown
		//IL_2c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce1: Expected O, but got Unknown
		//IL_2cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd1: Expected O, but got Unknown
		//IL_2ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f69: Expected O, but got Unknown
		//IL_2f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3001: Expected O, but got Unknown
		//IL_300c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3067: Unknown result type (might be due to invalid IL or missing references)
		//IL_307f: Expected O, but got Unknown
		//IL_308a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3148: Unknown result type (might be due to invalid IL or missing references)
		//IL_3198: Expected O, but got Unknown
		//IL_31a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_31cb: Expected O, but got Unknown
		//IL_31d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3255: Unknown result type (might be due to invalid IL or missing references)
		//IL_3285: Expected O, but got Unknown
		//IL_3290: Unknown result type (might be due to invalid IL or missing references)
		bundles.IgnoreList.Clear();
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jquery")).Include("~/js/jquery-1.9.1.min.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jqueryui")).Include("~/js/jquery-ui.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jquerycookie")).Include("~/js/jquery.cookie.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jquerycontextmenu")).Include("~/js/jquery.contextmenu.r2.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jquerynotification")).Include("~/js/jquery_notification_v.1.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jqueryvalidation")).Include("~/js/jquery.validationEngine.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jqueryblockui")).Include("~/js/jquery.blockUI.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/jquerydynatree")).Include("~/js/jquery.dynatree.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/bootsgrid")).Include("~/js/bootgrid/jquery.bootgrid.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/master")).Include(new string[15]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.validationEngine.js", "~/js/url/url.js", "~/js/jss/diae.i18n.js", "~/js/bootstrap-combobox.js", "~/js/jss/sysMenu.js",
			"~/js/header.js", "~/js/jss/GetResource.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.combobox.js", "~/js/jss/diae.inq.common.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/master")).IncludeWithCssRewriteTransform("~/css/validationEngine.jquery.css", "~/css/jquery_notification.css", "~/css/font-awesome.min.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/header.css", "~/css/navalarmbox.css"));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/master_ui")).IncludeWithCssRewriteTransform("~/css/validationEngine.jquery.css", "~/css/jquery_notification.css", "~/css/font-awesome.min.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/header.css", "~/css/navalarmbox.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/ExpiredAlarm")).Include(new string[12]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js",
			"~/js/jss/lanset.js", "~/js/jss/ExpiredAlarm.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/ExpiredAlarm")).IncludeWithCssRewriteTransform("~/css/ExpiredAlarm.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_line_message_settings")).Include(new string[15]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.notification.js", "~/js/jss/DIAE.Encode.js",
			"~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/DIAE_line_message_settings_aspx.js", "~/js/jss/UIValidate.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_line_message_settings")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/DIAE_line_message_settings.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_un")).Include(new string[17]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.blockUI.js", "~/js/bootgrid/jquery.bootgrid.js", "~/js/json2.js", "~/js/url/url.js", "~/js/jss/diae.notification.js",
			"~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/DIAE_un_aspx.js", "~/js/jss/UIValidate.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_un")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/DIAE_un.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_us")).Include(new string[19]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.blockUI.js", "~/js/json2.js", "~/js/jquery.dynatree.js", "~/js/jquery.treegrid.min.js",
			"~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.inq.common.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/DIAE_us_aspx.js", "~/js/jss/UIValidate.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_us")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/ui.dynatree.css", "~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/DIAE_us.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_privgrp")).Include(new string[18]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.blockUI.js", "~/js/json2.js", "~/js/jquery.dynatree.js", "~/js/jquery.treegrid.min.js",
			"~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.inq.common.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/DIAE_privgrp_aspx.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_privgrp")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/ui.dynatree.css", "~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/DIAE_privgrp.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/Event_Alm")).Include(new string[22]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.blockUI.js", "~/js/json2.js", "~/js/jquery.dynatree.js", "~/js/url/url.js",
			"~/js/jss/diae.notification.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.inq.common.js", "~/js/bootstrap-combobox.js", "~/js/url/url.js", "~/js/jquery.validationEngine.js", "~/js/jss/priset.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.combobox.js", "~/js/jss/GetResource.js",
			"~/js/jss/lanset.js", "~/js/jss/DIAE_ast_aspx.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/Event_Alm")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/ui.dynatree.css", "~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/diae.combobox.css", "~/css/DIAE_ast.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/Event_Sys")).Include(new string[19]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.blockUI.js", "~/js/json2.js", "~/js/url/url.js", "~/js/jss/diae.notification.js",
			"~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/bootstrap-combobox.js", "~/js/url/url.js", "~/js/jquery.validationEngine.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/DIAE_slog_aspx.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/Event_Sys")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/diae.combobox.css", "~/css/DIAE_slog.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/login")).Include(new string[10] { "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/json2.js", "~/js/jquery.plugin.min.js", "~/js/jquery.keypad.js", "~/js/jss/GetResource.js", "~/js/jss/login.js" }));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/login")).IncludeWithCssRewriteTransform("~/css/white-delta/jquery-ui-1.9.2.custom.css", "~/css/cssicon.css", "~/css/jquery.keypad.css", "~/css/login.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/mainpage")).Include(new string[9] { "~/js/materialize.min.js", "~/js/jss/priset.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jquery.slides.js", "~/js/navalarmbox.js", "~/js/jss/UIXMLtext.js", "~/js/jss/MainPage.js" }));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/mainpage")).IncludeWithCssRewriteTransform("~/css/materialize.min.css", "~/css/MainPage.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/scripting")).Include(new string[17]
		{
			"~/js/jquery.contextmenu.r2.js", "~/js/jquery.dynatree.js", "~/js/jquery.blockUI.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/codemirror/codemirror.js", "~/js/codemirror/vbscript.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.string.js", "~/js/jss/Common.js",
			"~/js/jss/diae.inq.common.js", "~/js/ajaxfileupload.js", "~/js/bootstrap/collapse.js", "~/js/bootstrap/transition.js", "~/js/moment/moment-with-locales.js", "~/js/bootstrap-datetimepicker.min.js", "~/js/jss/Scripting.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/scripting")).IncludeWithCssRewriteTransform("~/css/sidemenu_accordion.css", "~/css/ui.dynatree.css", "~/css/codemirror.css", "~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/bootstrap-datetimepicker.min.css", "~/css/Scripting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/framecon")).Include("~/js/jss/authmaintain.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/framecon")).IncludeWithCssRewriteTransform("~/css/setting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/uidesign")).Include(new string[140]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/vue.js", "~/js/jss/diae.i18n.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/priset.js", "~/js/jss/lanset.js", "~/js/url/url.js", "~/js/json2.js", "~/js/jquery.contextmenu.r2.js", "~/js/highcharts_4.1.9/highcharts.js",
			"~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/modules/modules_4.1.9/solid-gauge.js", "~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/jss/amcharts/amcharts.js", "~/js/jss/amcharts/pie.js", "~/js/jss/amcharts/serial.js",
			"~/js/jss/amcharts/themes/light.js", "~/js/tytabs.jquery.min.js", "~/js/jquery.colorpicker.js", "~/js/jquery.mousewheel.min.js", "~/js/jquery.iviewer.js", "~/js/jquery.browser.min.js", "~/js/jss/UIGeticsID.js", "~/js/jss/UIXMLtext.js", "~/js/ajaxfileupload.js", "~/js/jss/DIAE.Encode.js",
			"~/js/jss/Toolbarjs.js", "~/js/jss/preview.js", "~/js/stdlib.js", "~/js/snap.svg.js", "~/js/d3.v3.min.js", "~/js/decimal.js", "~/js/jss/diae.string.js", "~/js/jss/Common.js", "~/js/jss/diae.expbtn.js", "~/js/jss/diae.inq.common.js",
			"~/js/jss/Common_Dialog.js", "~/js/jss/ExeCTEvent.js", "~/js/jss/UIValidate.js", "~/js/jss/UIText.js", "~/js/jss/UITextBox.js", "~/js/jss/UIAlarm.js", "~/js/jss/UIEvent.js", "~/js/jss/UITable.js", "~/js/jss/UIselect.js", "~/js/jss/UIPic.js",
			"~/js/jss/UIFlash.js", "~/js/jss/UIonoff.js", "~/js/jss/UIInputval.js", "~/js/jss/UInotification.js", "~/js/jss/UIMeter.js", "~/js/jss/UITClock.js", "~/js/jss/UIClock.js", "~/js/jss/UIGauge.js", "~/js/jss/UIMAP.js", "~/js/jss/UIBarAvgPC.js",
			"~/js/jss/UICO2.js", "~/js/jss/UIComparables.js", "~/js/jss/UIAccordion.js", "~/js/jss/UIUsrMan.js", "~/js/jss/UISingleButton.js", "~/js/jss/UISrcButton.js", "~/js/jss/UIlayer.js", "~/js/jss/UIMiscMultiBline.js", "~/js/jss/UIMultiSeriesCurChart.js", "~/js/jss/UIMultiItemTime.js",
			"~/js/jss/UICompSbyDMY.js", "~/js/jss/UICompMbyDMY.js", "~/js/jss/UIUtilRate.js", "~/js/jss/UIAchieveGoal.js", "~/js/jss/UIWeather3.js", "~/js/jss/UIColorOnOff.js", "~/js/jss/UITextRank.js", "~/js/jss/UIProgressBar.js", "~/js/jss/UIAFDD.js", "~/js/jss/UISquare.js",
			"~/js/jss/UIInternalInput.js", "~/js/jss/UIHierTree.js", "~/js/jss/UIChartCommon.js", "~/js/jquery.dynatree.js", "~/js/accordion-script.js", "~/js/jss/menubarjs.js", "~/js/jss/resize.js", "~/js/jss/UIcopy.js", "~/js/jss/UIdelete.js", "~/js/jss/UIalign.js",
			"~/js/jss/sysMenu.js", "~/js/jss/UIChartCommon_Dialog.js", "~/js/jss/UICO2_Dialog.js", "~/js/jss/UIMeter_Dialog.js", "~/js/jss/UIInputval_Dialog.js", "~/js/jss/UIAccordion_Dialog.js", "~/js/jss/UIBarAvgPC_Dialog.js", "~/js/jss/UIBarCompare_Dialog.js", "~/js/jss/UIGauge_Dialog.js", "~/js/jss/UIHtml_Dialog.js",
			"~/js/jss/UISingleButton_Dialog.js", "~/js/jss/UISrcButton_Dialog.js", "~/js/jss/UIText_Dialog.js", "~/js/jss/UITextBox_Dialog.js", "~/js/jss/UIAlarm_Dialog.js", "~/js/jss/UIEvent_Dialog.js", "~/js/jss/UIComparables_Dialog.js", "~/js/jss/UIPic_Dialog.js", "~/js/jss/UIFlash_Dialog.js", "~/js/jss/UIVideo_Dialog.js",
			"~/js/jss/UIMiscMultiBline_Dialog.js", "~/js/jss/UIMultiSeriesCurChart_Dialog.js", "~/js/jss/UIMultiItemTime_Dialog.js", "~/js/jss/UICompSbyDMY_Dialog.js", "~/js/jss/UICompMbyDMY_Dialog.js", "~/js/jss/UIColorOnOff_Dialog.js", "~/js/jss/UIUtilRate_Dialog.js", "~/js/jss/UIAchieveGoal_Dialog.js", "~/js/jss/UITClock_Dialog.js", "~/js/jss/UIClock_Dialog.js",
			"~/js/jss/UITextRank_Dialog.js", "~/js/jss/UIPrivgrpCtrl.js", "~/js/jss/UIUsrMan_Dialog.js", "~/js/jss/UIWeather3_Dialog.js", "~/js/jss/UITable_Dialog.js", "~/js/jss/UIMAP_Dialog.js", "~/js/jss/UIOnOff_Dialog.js", "~/js/jss/UIProgressBar_Dialog.js", "~/js/jss/UIAFDD_Dialog.js", "~/js/jss/UISquare_Dialog.js",
			"~/js/jss/UIInternalInput_Dialog.js", "~/js/jss/UICoordinateSizeCtrl.js", "~/js/jquery.blockUI.js", "~/js/jss/jqvmap-master/dist/jquery.vmap.js", "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.tw.mill.js", "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.cn.mill.js", "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.world.js", "~/js/jss/UIDefinitions.js", "~/js/jss/UIDesign.js", "~/js/jss/UIDesignExtend.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/uidesign")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/configuration.css", "~/css/sidemenu_accordion.css", "~/css/sidemenu_accordion_ui.css", "~/css/UIDesign.css", "~/css/jquery.colorpicker.css", "~/css/icoshape.css", "~/css/InputVal.css", "~/css/groupbutton.css", "~/css/button.css", "~/css/clock.css", "~/css/table.css", "~/css/weather.css", "~/css/OnOff.css", "~/css/UIMeter.css", "~/css/tpet-layout.css", "~/css/tpet-layout1.css", "~/css/UIMAP.css", "~/css/CO2.css", "~/css/weather2.css", "~/css/UIComparables.css", "~/css/UIAccordion.css", "~/css/UIresize.css", "~/js/jss/jqvmap-master/dist/jqvmap.css", "~/css/UIJQVmap.css", "~/css/UIdialog.css", "~/css/UIAlarm.css", "~/css/UIPic.css", "~/css/ui.dynatree.css", "~/css/UIText.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/preview")).Include(new string[94]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jss/diae.i18n.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js",
			"~/js/url/url.js", "~/js/json2.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/modules/modules_4.1.9/solid-gauge.js", "~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js",
			"~/js/jss/amcharts/amcharts.js", "~/js/jss/amcharts/pie.js", "~/js/jss/amcharts/serial.js", "~/js/jss/amcharts/themes/light.js", "~/js/tytabs.jquery.min.js", "~/js/jquery.colorpicker.js", "~/js/jquery.mousewheel.min.js", "~/js/jquery.iviewer.js", "~/js/jquery.browser.min.js", "~/js/jss/UIGeticsID.js",
			"~/js/jss/UIXMLtext.js", "~/js/ajaxfileupload.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/Toolbarjs.js", "~/js/jss/preview.js", "~/js/stdlib.js", "~/js/snap.svg.js", "~/js/d3.v3.min.js", "~/js/decimal.js", "~/js/jss/diae.inq.common.js",
			"~/js/jss/diae.string.js", "~/js/jss/Common.js", "~/js/jss/diae.expbtn.js", "~/js/jss/Common_Dialog.js", "~/js/jss/ExeCTEvent.js", "~/js/jss/UIValidate.js", "~/js/jss/UIText.js", "~/js/jss/UITextBox.js", "~/js/jss/UIAlarm.js", "~/js/jss/UIEvent.js",
			"~/js/jss/UITable.js", "~/js/jss/UIselect.js", "~/js/jss/UIPic.js", "~/js/jss/UIFlash.js", "~/js/jss/UIonoff.js", "~/js/jss/UIInputval.js", "~/js/jss/UInotification.js", "~/js/jss/UIMeter.js", "~/js/jss/UITClock.js", "~/js/jss/UIClock.js",
			"~/js/jss/UIGauge.js", "~/js/jss/UIMAP.js", "~/js/jss/UIBarAvgPC.js", "~/js/jss/UICO2.js", "~/js/jss/UIComparables.js", "~/js/jss/UIAccordion.js", "~/js/jss/UIUsrMan.js", "~/js/jss/UISingleButton.js", "~/js/jss/UISrcButton.js", "~/js/jss/UIlayer.js",
			"~/js/jss/UIMiscMultiBline.js", "~/js/jss/UIMultiSeriesCurChart.js", "~/js/jss/UIMultiItemTime.js", "~/js/jss/UICompSbyDMY.js", "~/js/jss/UICompMbyDMY.js", "~/js/jss/UIUtilRate.js", "~/js/jss/UIAchieveGoal.js", "~/js/jss/UIWeather3.js", "~/js/jss/UIColorOnOff.js", "~/js/jss/UITextRank.js",
			"~/js/jss/UIProgressBar.js", "~/js/jss/UIAFDD.js", "~/js/jss/UISquare.js", "~/js/jss/UIHierTree.js", "~/js/jss/UIChartCommon.js", "~/js/jquery.dynatree.js", "~/js/jss/sysMenu.js", "~/js/jquery.blockUI.js", "~/js/jss/jqvmap-master/dist/jquery.vmap.js", "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.tw.mill.js",
			"~/js/jss/jqvmap-master/dist/maps/jquery.vmap.cn.mill.js", "~/js/jss/jqvmap-master/dist/maps/jquery.vmap.world.js", "~/js/jss/UIDefinitions.js", "~/js/jss/ExePage.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/preview")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/configuration.css", "~/css/sidemenu_accordion.css", "~/css/sidemenu_accordion_ui.css", "~/css/ExePage.css", "~/css/jquery.colorpicker.css", "~/css/icoshape.css", "~/css/InputVal.css", "~/css/groupbutton.css", "~/css/button.css", "~/css/clock.css", "~/css/table.css", "~/css/weather.css", "~/css/OnOff.css", "~/css/UIMeter.css", "~/css/tpet-layout.css", "~/css/tpet-layout1.css", "~/css/UIMAP.css", "~/css/CO2.css", "~/css/weather2.css", "~/css/UIComparables.css", "~/css/UIAccordion.css", "~/css/UIresize.css", "~/js/jss/jqvmap-master/dist/jqvmap.css", "~/css/UIJQVmap.css", "~/css/UIdialog.css", "~/css/UIAlarm.css", "~/css/UIPic.css", "~/css/ui.dynatree.css", "~/css/UIText.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/configuration")).Include(new string[49]
		{
			"~/js/json2.js", "~/js/jquery.contextmenu.r2.js", "~/js/tytabs.jquery.min.js", "~/js/jquery.simple-color.js", "~/js/jquery_notification_v.1.js", "~/js/jss/resize.js", "~/js/jquery.mousewheel.min.js", "~/js/jquery.iviewer.js", "~/js/ajaxfileupload.js", "~/js/jquery.plugin.min.js",
			"~/js/jquery.dynatree.js", "~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.notification.js", "~/js/chlist.js", "~/js/lanlist.js", "~/js/plcmdlist.js", "~/js/mdexact.js",
			"~/js/vfdexact.js", "~/js/cnst.js", "~/js/setdlg.js", "~/js/cldlg.js", "~/js/dbc.js", "~/js/ed.js", "~/js/nem.js", "~/js/nim.js", "~/js/ncm.js", "~/js/jpg.js",
			"~/js/jpb.js", "~/js/jpd.js", "~/js/ocm.js", "~/js/oim.js", "~/js/oqm.js", "~/js/osm.js", "~/js/selb.js", "~/js/selcpmd.js", "~/js/rsb.js", "~/js/jquery.jsPlumb.js",
			"~/js/cfg_common.js", "~/js/cfg_page.js", "~/js/accordion-script.js", "~/js/ep.js", "~/js/common_Dialog.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/lanset.js", "~/js/jss/priset.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/configuration")).IncludeWithCssRewriteTransform("~/css/sidemenu_accordion.css", "~/css/configuration.css", "~/css/icoshape.css", "~/css/ui.dynatree.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/mapping")).Include(new string[21]
		{
			"~/js/json2.js", "~/js/jquery.contextmenu.r2.js", "~/js/tytabs.jquery.min.js", "~/js/jquery.simple-color.js", "~/js/jss/resize.js", "~/js/jquery.iviewer.js", "~/js/jquery.treeview.js", "~/js/jquery.treeview.edit.js", "~/js/jquery.paginate.js", "~/js/jquery.blockUI.js",
			"~/js/jquery.dynatree.js", "~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/UIXMLtext.js", "~/js/common_Dialog.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/UIValidate.js", "~/js/jquery.cookie.js", "~/js/jss/priset.js",
			"~/js/jss/lanset.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/mapping")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/headerMP.css", "~/css/sidemenu_accordion.css", "~/css/Mapping.css", "~/css/icoshape.css", "~/css/jquery.treeview.css", "~/css/jPaginate.css", "~/css/sysupdate.css", "~/css/ui.dynatree.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/alarmgroup")).Include(new string[23]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/jquery-ui.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.blockUI.js", "~/js/bootstrap-combobox.js",
			"~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.combobox.js", "~/js/jquery.dynatree.js", "~/js/jss/diae.string.js", "~/js/jss/Common.js", "~/js/jss/UIGeticsID.js", "~/js/jss/priset.js",
			"~/js/jss/diae.notification.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/AlarmGroup.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/alarmgroup")).IncludeWithCssRewriteTransform("~/css/jquery_notification.css", "~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/system.css", "~/css/setting.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/ReportNew.css", "~/css/sidemenu_accordion.css", "~/css/ui.dynatree.css", "~/css/font-awesome.min.css", "~/css/AlarmGroup.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/query")).Include(new string[21]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery.dynatree.js", "~/js/url/url.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/highcharts-extension.js",
			"~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.combobox.js", "~/js/jss/AM/UIAMBasic.js", "~/js/jss/AM/UIAMUtil.js", "~/js/jss/AM/UIAMDmdMgmt.js",
			"~/js/jss/AM/UIAMEBillAnalysis.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/query")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/ui.dynatree.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/AM/UIAdvModPages.css"));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/query_v2")).IncludeWithCssRewriteTransform("~/css/jquery_notification.css", "~/css/ui.dynatree.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/font-awesome.min.css", "~/css/bootstrap/css/bootstrap.css", "~/css/Inquiry.css"));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/ebill_analysis")).IncludeWithCssRewriteTransform("~/css/Inquiry.ebill.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/workrate")).Include(new string[20]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery.dynatree.js", "~/js/url/url.js", "~/js/highcharts.js", "~/js/highcharts-extension.js", "~/js/highcharts-more.js", "~/js/modules/exporting.js",
			"~/js/modules/export-csv.js", "~/js/modules/highcharts-export-clientside.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.combobox.js", "~/js/jss/AM/UIAMBasic.js", "~/js/jss/AM/UIAMUtil.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/AM/UIAMDmdMgmt.js", "~/js/jss/AM/UIAMEBillAnalysis.js"
		}));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/regreport")).Include(new string[20]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/url/url.js", "~/js/jquery_notification_v.1.js", "~/js/jss/diae.notification.js", "~/js/jss/AM/UIAMReg.js", "~/js/jquery.tablepager.js", "~/js/jss/AM/UIAMLOA.js", "~/js/jquery.dynatree.js",
			"~/js/highcharts.js", "~/js/highcharts-more.js", "~/js/jquery.cookie.js", "~/js/jss/AM/UIAMALL.js", "~/js/jss/AM/UIAMBasic.js", "~/js/bootstrap-combobox.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.combobox.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/regreport")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/AM/UIAdvModPages.css", "~/css/ui.dynatree.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/energysave")).Include(new string[13]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jss/AM/UIAMPF.js", "~/js/highcharts.js", "~/js/highcharts-more.js", "~/js/jss/AM/UIAMALL.js",
			"~/js/jss/AM/UIAMBasic.js", "~/js/ajaxfileupload.js", "~/js/jss/diae.inq.common.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/energysave")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/AM/UIAMHeader.css", "~/css/AM/UIAdvModPages.css"));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/ebill")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/ui.dynatree.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/AM/UIAdvModPages.css", "~/css/AM/UIAMEBillAnalysis.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/inquiry_common")).Include(new string[28]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.dynatree.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/highcharts-extension.js",
			"~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/jquery.validationEngine.js", "~/js/jquery.dynatree.js", "~/js/jss/priset.js", "~/js/jss/diae.string.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.combobox.js",
			"~/js/jss/diae.notification.js", "~/js/jss/diae.calendar.js", "~/js/url/url.js", "~/js/moment/moment-with-locales.js", "~/js/jss/diae.colors.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/diae.inq.common.js"
		}));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/elec_bill_ana")).Include("~/js/jss/ElecBillAnalysis.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/history_multi_tag_carbon")).Include(new string[29]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.dynatree.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/highcharts-extension.js",
			"~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/jquery.validationEngine.js", "~/js/jquery.dynatree.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js", "~/js/jss/diae.string.js", "~/js/bootstrap-combobox.js",
			"~/js/jss/diae.combobox.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.calendar.js", "~/js/url/url.js", "~/js/moment/moment-with-locales.js", "~/js/jss/diae.colors.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/HistoryMultiTagWithCarbon.js"
		}));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/history_multi_tag")).Include(new string[29]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.dynatree.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js", "~/js/highcharts_4.1.9/highcharts-more.js", "~/js/highcharts-extension.js",
			"~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/jquery.validationEngine.js", "~/js/jquery.dynatree.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js", "~/js/jss/diae.string.js", "~/js/bootstrap-combobox.js",
			"~/js/jss/diae.combobox.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.calendar.js", "~/js/url/url.js", "~/js/moment/moment-with-locales.js", "~/js/jss/diae.colors.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/HistoryMultiTag.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/demand_analysis")).IncludeWithCssRewriteTransform("~/css/white-delta/jquery-ui-1.9.2.custom.css", "~/css/ui.dynatree.css", "~/css/bootstrap/css/bootstrap.css", "~/css/bootstrap-combobox.css", "~/css/Inquiry.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/demand_analysis")).Include(new string[24]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery.dynatree.js", "~/js/jss/diae.string.js", "~/js/jss/priset.js", "~/js/bootstrap-combobox.js", "~/js/highcharts_4.1.9/highcharts.js", "~/js/highcharts_4.1.9/highcharts-3d.js",
			"~/js/highcharts_4.1.9/highcharts-more.js", "~/js/highcharts-extension.js", "~/js/modules/modules_4.1.9/exporting.js", "~/js/modules/modules_4.1.9/canvas-tools.js", "~/js/modules/modules_4.1.9/highcharts-export-clientside.js", "~/js/modules/export-csv.js", "~/js/url/url.js", "~/js/moment/moment-with-locales.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.calendar.js",
			"~/js/jss/diae.inq.parameter.js", "~/js/jss/diae.inq.common.js", "~/js/component/hierTree.js", "~/js/jss/DemandAnalysis.js"
		}));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/querycon")).Include("~/js/jss/priset.js", Array.Empty<IItemTransform>()));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_carbon")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/jquery_notification.css", "~/css/page.css", "~/css/system.css", "~/css/setting.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/validationEngine.jquery.css", "~/css/DIAE_carbon.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_carbon")).Include(new string[20]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/jquery.blockUI.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.string.js",
			"~/js/jss/priset.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.combobox.js", "~/js/ajaxfileupload.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/DIAE_carbon.js", "~/js/jss/UIValidate.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/DIAE_carbonArea")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/jquery_notification.css", "~/css/page.css", "~/css/system.css", "~/css/setting.css", "~/css/validationEngine.jquery.css", "~/css/DIAE_carbonArea.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/DIAE_carbonArea")).Include(new string[15]
		{
			"~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery-1.9.1.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.string.js", "~/js/jss/priset.js",
			"~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/DIAE_carbonArea.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/syssetting")).IncludeWithCssRewriteTransform("~/css/setting.css", "~/css/system.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/syssetting")).Include(new string[8] { "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/diae.inq.common.js" }));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/pcmanage")).Include(new string[8] { "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/priset.js" }));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/pcmanage")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/jquery_notification.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/pcstate")).Include(new string[13]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/highcharts.js", "~/js/highcharts-more.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/pcstate.js", "~/js/jss/UIXMLtext.js",
			"~/js/jss/GetResource.js", "~/js/jss/AM/UIAMUtil.js", "~/js/url/url.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/pcstate")).IncludeWithCssRewriteTransform("~/css/setting.css", "~/css/system.css", "~/css/cssicon.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/hierarchy")).Include(new string[18]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/bootgrid/jquery.bootgrid.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.dynatree.js", "~/js/jquery.validationEngine.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js",
			"~/js/jss/GetResource.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.notification.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/Hierarchy.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/lanset.js", "~/js/jss/priset.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/hierarchy")).IncludeWithCssRewriteTransform("~/css/bootstrap/css/bootstrap.css", "~/css/jquery.bootgrid.css", "~/css/system.css", "~/css/setting.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/sidemenu_accordion.css", "~/css/ReportNew.css", "~/css/ui.dynatree.css", "~/css/validationEngine.jquery.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/energytype")).Include(new string[15]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.dynatree.js", "~/js/jquery.validationEngine.js", "~/js/jss/DIAE.Encode.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js",
			"~/js/jss/GetResource.js", "~/js/jss/lanset.js", "~/js/jss/EnergyType.js", "~/js/jquery.dynatree.js", "~/js/jss/priset.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/energytype")).IncludeWithCssRewriteTransform("~/css/system.css", "~/css/setting.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/ReportNew.css", "~/css/sidemenu_accordion.css", "~/css/ui.dynatree.css", "~/css/validationEngine.jquery.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/energyloop")).Include(new string[14]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jss/SysEnergyloop.js", "~/js/jss/AM/UIAMLOA.js", "~/js/jquery.tablepager.js", "~/js/jquery.dynatree.js", "~/js/jss/DIAE.Encode.js", "~/js/url/url.js",
			"~/js/jss/diae.inq.common.js", "~/js/jss/GetResource.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.combobox.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/energyloop")).IncludeWithCssRewriteTransform("~/css/ui.dynatree.css", "~/css/SysEnergyloop.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/factoryset")).Include(new string[14]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jss/diae.notification.js", "~/js/jquery.blockUI.js", "~/js/jss/priset.js", "~/js/jquery.dynatree.js", "~/js/url/url.js",
			"~/js/jss/diae.inq.common.js", "~/js/jss/GetResource.js", "~/js/jss/FtyInfoSetting.js", "~/js/jss/diae.string.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/factoryset")).IncludeWithCssRewriteTransform("~/css/jquery_notification.css", "~/css/ui.dynatree.css", "~/css/setting.css", "~/css/system.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/factoryhier")).Include(new string[15]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.validationEngine.js", "~/js/jquery.dynatree.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js",
			"~/js/jss/GetResource.js", "~/js/common_Dialog.js", "~/js/jss/priset.js", "~/js/jss/FactoryHierarchy.js", "~/js/jss/diae.string.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/factoryhier")).IncludeWithCssRewriteTransform("~/css/setting.css", "~/css/jquery.treegrid.css", "~/css/validationEngine.jquery.css", "~/css/ui.dynatree.css", "~/css/hierarchy.css", "~/css/FactoryHierarchy.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/calendar")).Include(new string[18]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.cookie.js", "~/js/jquery.blockUI.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js",
			"~/js/jss/GetResource.js", "~/js/jss/diae.string.js", "~/js/jss/AM/UIAMUtil.js", "~/js/jss/diae.notification.js", "~/js/ajaxfileupload.js", "~/js/url/url.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/Calendar.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/calendar")).IncludeWithCssRewriteTransform("~/css/jquery_notification.css", "~/css/validationEngine.jquery.css", "~/css/calendar.css", "~/css/setting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/paraset")).Include(new string[11]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/diae.string.js", "~/js/jss/AM/UIAMUtil.js",
			"~/js/url/url.js"
		}));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/engconv")).Include(new string[19]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/jquery-ui.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.validationEngine.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/GetResource.js",
			"~/js/jss/lanset.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.notification.js", "~/js/jss/EngConversionCoefficient.js", "~/js/jquery.dynatree.js", "~/js/jss/diae.string.js", "~/js/jss/Common.js", "~/js/jss/UIGeticsID.js", "~/js/jss/priset.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/engconv")).IncludeWithCssRewriteTransform("~/css/jquery_notification.css", "~/css/system.css", "~/css/setting.css", "~/css/hierarchy.css", "~/css/jquery.treegrid.css", "~/css/ReportNew.css", "~/css/sidemenu_accordion.css", "~/css/ui.dynatree.css", "~/css/validationEngine.jquery.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/ipsetting")).Include(new string[10] { "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/priset.js", "~/js/jss/GetResource.js", "~/js/jss/diae.string.js", "~/js/jss/AM/UIAMUtil.js", "~/js/url/url.js" }));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/ipsetting")).IncludeWithCssRewriteTransform("~/css/setting.css", "~/css/system.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/initialset")).Include(new string[8] { "~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/GetResource.js", "~/js/jss/diae.string.js", "~/js/jss/AM/UIAMUtil.js" }));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/initialset")).IncludeWithCssRewriteTransform("~/css/InitialSetting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/dmdcontrol")).Include(new string[19]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/jquery.treegrid.min.js", "~/js/jquery.validationEngine.js", "~/js/url/url.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DIAE.Encode.js",
			"~/js/common_Dialog.js", "~/js/jss/priset.js", "~/js/jss/diae.string.js", "~/js/jss/Common.js", "~/js/bootstrap-combobox.js", "~/js/jss/diae.combobox.js", "~/js/jss/diae.notification.js", "~/js/jss/diae.inq.common.js", "~/js/jss/DemandControl.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/dmdcontrol")).IncludeWithCssRewriteTransform("~/css/jquery.treegrid.css", "~/css/validationEngine.jquery.css", "~/css/jquery_notification.css", "~/css/ui.dynatree.css", "~/css/hierarchy.css", "~/css/bootstrap-combobox.css", "~/css/diae.combobox.css", "~/css/DemandControl.css"));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/ShiftSetting")).IncludeWithCssRewriteTransform("~/css/page.css", "~/css/system.css", "~/css/setting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/ShiftSetting")).Include(new string[12]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-migrate/1.1.1/jquery-migrate.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.string.js", "~/js/jss/priset.js", "~/js/jss/diae.calendar.js",
			"~/js/jss/diae.inq.parameter.js", "~/js/jss/shiftSetting.js"
		}));
		bundles.Add(((Bundle)new StyleBundle("~/bundles/css/IoTHubSetting")).IncludeWithCssRewriteTransform("~/css/page.css", "~/css/system.css", "~/css/setting.css", "~/css/IoTHubSetting.css"));
		bundles.Add(((Bundle)new ScriptBundle("~/bundles/js/IoTHubSetting")).Include(new string[13]
		{
			"~/js/jquery-1.9.1.min.js", "~/js/jquery-ui.js", "~/js/jquery.cookie.js", "~/js/jquery_notification_v.1.js", "~/js/url/url.js", "~/js/jss/DIAE.Encode.js", "~/js/jss/diae.inq.common.js", "~/js/jss/diae.string.js", "~/js/jss/priset.js", "~/js/jss/diae.notification.js",
			"~/js/ajaxfileupload.js", "~/js/jss/diae.inq.parameter.js", "~/js/jss/IoTHubSetting.js"
		}));
	}
}
