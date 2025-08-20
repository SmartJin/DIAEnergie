using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Http.Filters;
using System.Web.Optimization;
using System.Web.Profile;

namespace ASP;

public class global_asax : HttpApplication
{
	private static bool __initialized;

	protected DefaultProfile Profile => (DefaultProfile)base.Context.Profile;

	private void Application_BeginRequest(object sender, EventArgs e)
	{
		string pError = "";
		string text = "zh-tw";
		if (base.Request.Cookies != null && XSSFilter.CookieData())
		{
			base.Response.Write("The cookie data you submitted has malicious characters!！");
			base.Response.End();
		}
		if (base.Request.UrlReferrer != null && XSSFilter.referer())
		{
			base.Response.Write("The referer data you submitted has malicious characters!！");
			base.Response.End();
		}
		if (base.Request.RequestType.ToUpper() == "POST" && XSSFilter.PostData())
		{
			base.Response.Write("The Post data you submitted has malicious characters!！");
			base.Response.End();
		}
		if (base.Request.RequestType.ToUpper() == "PUT" && XSSFilter.PostData())
		{
			base.Response.Write("The Put data you submitted has malicious characters!！");
			base.Response.End();
		}
		if (base.Request.RequestType.ToUpper() == "GET" && XSSFilter.GetData())
		{
			base.Response.Write("The Get data you submitted has malicious characters!");
			base.Response.End();
		}
		if (!string.IsNullOrEmpty(HttpContext.Current.Request["_lang"]))
		{
			text = HttpContext.Current.Request["_lang"];
			HttpCookie httpCookie = new HttpCookie("_lang");
			httpCookie.Value = text;
			httpCookie.Expires = DateTime.Now.AddDays(90.0);
			HttpContext.Current.Response.Cookies.Add(httpCookie);
		}
		else if (HttpContext.Current.Request.Cookies["_lang"] != null)
		{
			text = HttpContext.Current.Request.Cookies["_lang"].Value;
		}
		else
		{
			HttpCookie httpCookie2 = new HttpCookie("_lang");
			httpCookie2.Value = text;
			httpCookie2.Expires = DateTime.Now.AddDays(90.0);
			HttpContext.Current.Response.Cookies.Add(httpCookie2);
		}
		DataHandlerCommon.SetCulture(text, out pError);
		if ((HttpContext.Current.Request.Path.StartsWith("/api") || HttpContext.Current.Request.Path.StartsWith("/DataHandler")) && !HttpContext.Current.Request.Path.StartsWith("/api/Login") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/setLanguage") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostEquip") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUploadCertificate.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUploadCalendar.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUploadCarbon.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUploadAFDDRule.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUploadTag.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerUDFile.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/Handlerupdate_UD.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerExport.ashx/BasicQuery") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerExport.ashx/AFDDRule") && !HttpContext.Current.Request.Path.StartsWith("/api/DataExchange/GetDeviceValuesFromBody") && !HttpContext.Current.Request.Path.StartsWith("/api/DataExchange/GetValuesFromBody") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostValidateScript") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/WebApis/DIAE_scriptHandler.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/WebApis/DIAE_tagHandler.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/Handler_TCV.ashx") && !HttpContext.Current.Request.Path.StartsWith("/api/DataExchange/") && !HttpContext.Current.Request.Path.StartsWith("/api/UIAlarm/") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostValidateScript") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/WebApis/DIAE_scriptHandler.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/WebApis/DIAE_tagHandler.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/Handler_TCV.ashx") && !HttpContext.Current.Request.Path.StartsWith("/api/UIText") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostTag") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostValidateScript") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/DeleteTags") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/Handler_CFG.ashx") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/HandlerPageP_KID.ashx") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/DeleteGroup") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostImageByEquipId") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/PostOPCUACEquip") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/DeleteTags") && !HttpContext.Current.Request.Path.StartsWith("/DataHandler/Handler_CFG.ashx") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaSettings/SaveOPCUA") && !HttpContext.Current.Request.Path.StartsWith("/api/DIAE_pf") && !HttpContext.Current.Request.Path.StartsWith("/api/DiaInquiry") && !HttpContext.Current.Request.Path.StartsWith("/api/DIAE_pf_ex") && !"GET|HEAD|OPTIONS|TRACE".Contains(HttpContext.Current.Request.HttpMethod.ToUpper()))
		{
			string obj = ((HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken") == null) ? "" : HttpContext.Current.Request.Cookies.Get("__AntiXsrfToken").Value);
			string text2 = HttpContext.Current.Request.Headers["__RequestVerificationToken"];
			if (obj != text2)
			{
				HttpContext.Current.Response.StatusCode = 403;
				HttpContext.Current.Response.End();
			}
		}
	}

	private void RegisterWebApiFilters(HttpFilterCollection filters)
	{
		filters.Add((IFilter)(object)new JwtAuthFilter());
	}

	protected void Application_PreSendRequestHeaders()
	{
	}

	private void Application_Start(object sender, EventArgs e)
	{
		if (DiaAppConfMgr.Instance == null)
		{
			throw new Exception("DiaAppConfMgr initialization error");
		}
		if (DiaDbgUtil.Instance == null)
		{
			throw new Exception("DiaDbgUtil initialization error");
		}
		if (DiaExcUtil.Instance == null)
		{
			throw new Exception("DiaExcUtil initialization error");
		}
		WebApiConfig.Register(GlobalConfiguration.Configuration);
		RouteTableRegistry.RegisterRoute();
		BundleConfig.RegisterBundles(BundleTable.Bundles);
	}

	private void Application_End(object sender, EventArgs e)
	{
	}

	private void Application_Error(object sender, EventArgs e)
	{
		Exception lastError = base.Server.GetLastError();
		if (lastError is ThreadAbortException)
		{
			return;
		}
		if (typeof(HttpException) == lastError.GetType())
		{
			if (lastError.Message.Contains("NoCatch") || lastError.Message.Contains("maxUrlLength"))
			{
				return;
			}
			base.Server.Transfer(Path.Combine("~", "ErrorPages/HttpErrorPage.aspx"));
		}
		HttpContext.Current.Response.Write("<h2>Global Page Error</h2>\n");
		HttpContext.Current.Response.Write("<p>" + lastError.Message + "</p>\n");
		string format = "Return to the <a href='{0}' target='_top'>Main Page</a>\n";
		format = string.Format(format, VirtualPathUtility.ToAbsolute("~/MainPage.aspx"));
		HttpContext.Current.Response.Write(format);
		DiaExcUtil.LogException(lastError);
		DiaExcUtil.NotifySystemOps(lastError);
		base.Server.ClearError();
	}

	private void Session_Start(object sender, EventArgs e)
	{
	}

	private void Session_End(object sender, EventArgs e)
	{
	}

	[DebuggerNonUserCode]
	public global_asax()
	{
		if (!__initialized)
		{
			__initialized = true;
		}
	}
}
