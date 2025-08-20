using System.Web.Http;
using System.Web.Routing;

public class RouteTableRegistry
{
	public static void RegisterRoute()
	{
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaPgplay_ActionById", "api/DiaPgplay/{action}/{id}", (object)new
		{
			controller = "DiaPgplay",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaInquiry_ActionByParams", "api/DiaInquiry/{action}/{para1}/{para2}", (object)new
		{
			controller = "DiaInquiry",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_un", "api/DIAE_un/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_un",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_ast", "api/DIAE_ast/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_ast",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_dmdmap", "api/DIAE_dmdmap/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_dmdmap",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_pf", "api/DIAE_pf/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_pf",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_pf_ex", "api/DIAE_pf_ex/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_pf_ex",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaInquiry_ActionById", "api/DiaInquiry/{action}/{id}", (object)new
		{
			controller = "DiaInquiry",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaSettingsApi", "api/DiaSettings/{action}/{id}", (object)new
		{
			controller = "DiaSettings",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUIGroup_ActionById", "api/UIGroup/{action}/{id}", (object)new
		{
			controller = "UIGroup",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaMediaApi", "api/Media/{action}/{id}", (object)new
		{
			controller = "DiaMedia",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DataExchange_ActionById", "api/DataExchange/{action}/{id}", (object)new
		{
			controller = "DataExchange",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUIText", "api/UIText/{action}/{id}", (object)new
		{
			controller = "UIText",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUIAlarm", "api/UIAlarm/{action}/{para1}/{para2}", (object)new
		{
			controller = "UIAlarm",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUIMAP", "api/UIMAP/{action}/{para1}/{para2}", (object)new
		{
			controller = "UIMAP",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaUICtrlPrivGrp", "api/UICtrlPrivGrp/{action}/{para1}/{para2}", (object)new
		{
			controller = "UICtrlPrivGrp",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_ud", "api/DIAE_ud/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_ud",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaDIAE_pmt", "api/DIAE_pmt/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_pmt",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiDIAE_privgrp", "api/DIAE_privgrp/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_privgrp",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiDIAE_us", "api/DIAE_us/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_us",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiDIAE_wl", "api/DIAE_wl/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_wl",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiScripting", "api/Scripting/{action}/{para1}/{para2}", (object)new
		{
			controller = "Scripting",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiFtyInfo", "api/FtyInfo/{action}/{para1}/{para2}", (object)new
		{
			controller = "FtyInfo",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiDIAE_line_message_settings", "api/DIAE_line_message_settings/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_line_message_settings",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiDIAE_slog", "api/DIAE_slog/{action}/{para1}/{para2}", (object)new
		{
			controller = "DIAE_slog",
			para1 = RouteParameter.Optional,
			para2 = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiHistoryMultiTags", "api/HistoryMultiTags/{action}/{id}", (object)new
		{
			controller = "HistoryMultiTags",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUITextBox", "api/UITextBox/{action}/{id}", (object)new
		{
			controller = "UITextBox",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaUIInputVal", "api/UIInputVal/{action}/{id}", (object)new
		{
			controller = "UIInputVal",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaUIGauge", "api/UIGauge/{action}/{id}", (object)new
		{
			controller = "UIGauge",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaUIMultiSeriesCurChart", "api/UIMultiSeriesCurChart/{action}/{id}", (object)new
		{
			controller = "UIMultiSeriesCurChart",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaUIMultiItemTime", "api/UIMultiItemTime/{action}/{id}", (object)new
		{
			controller = "UIMultiItemTime",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DiaMapping", "api/Mapping/{action}/{id}", (object)new
		{
			controller = "Mapping",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "Login", "api/Login/{action}/{id}", (object)new
		{
			controller = "Login",
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DefaultApi", "api/{controller}/{id}", (object)new
		{
			id = RouteParameter.Optional
		});
		RouteCollectionExtensions.MapHttpRoute(RouteTable.Routes, "DaiUIInternalInput", "api/UIInternalInput/{action}/{id}", (object)new
		{
			controller = "UIInternalInput",
			id = RouteParameter.Optional
		});
	}
}
