using System;
using System.Collections.Specialized;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.ViewModels.WebApi;

namespace WebApi;

public class SrcSwitchButtonController : DiaApiBase
{
	private readonly SrcSwitchButtonService _srcSwitchButtonService;

	public SrcSwitchButtonController()
	{
		_srcSwitchButtonService = new SrcSwitchButtonService();
	}

	public HttpResponseMessage Get(string id)
	{
		try
		{
			NameValueCollection nameValueCollection = UriExtensions.ParseQueryString(((ApiController)this).Request.RequestUri);
			string text = nameValueCollection["q"];
			if (nameValueCollection.HasKeys() && !string.IsNullOrEmpty(text) && text.ToLower() == "slave")
			{
				return GetSucceHttpResponseMessage(_srcSwitchButtonService.GetUiComponentsCtrlBySrcButton(id));
			}
			return GetSucceHttpResponseMessage<SrcSwitchButtonViewModel>(_srcSwitchButtonService.GetDetail(id));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex.Message);
		}
	}

	public HttpResponseMessage Post([FromBody] SrcSwitchButtonViewModel srcBtn)
	{
		try
		{
			_srcSwitchButtonService.CreateSrcSwitchButton(srcBtn);
			return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex.Message);
		}
	}

	public HttpResponseMessage Put(string id, [FromBody] SrcSwitchButtonViewModel srcBtn)
	{
		try
		{
			NameValueCollection nameValueCollection = UriExtensions.ParseQueryString(((ApiController)this).Request.RequestUri);
			string text = nameValueCollection["action"];
			if (nameValueCollection.HasKeys() && !string.IsNullOrEmpty(text) && text.ToLower() == "active")
			{
				_srcSwitchButtonService.UpdateSrcSwitchActiveState(id);
			}
			else
			{
				srcBtn.componentId = id;
				_srcSwitchButtonService.UpdateSrcSwitchButton(srcBtn);
			}
			return HttpRequestMessageExtensions.CreateResponse(((ApiController)this).Request, HttpStatusCode.OK);
		}
		catch (ArgumentNullException)
		{
			return GetFailHttpResponseMessage(HttpStatusCode.BadRequest, "Missing Params.");
		}
		catch (Exception ex2)
		{
			DiaExcUtil.LogException(ex2);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, ex2.Message);
		}
	}
}
