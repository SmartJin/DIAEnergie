using System;
using System.Net;
using System.Net.Http;
using DiaService;
using Newtonsoft.Json.Linq;

namespace WebApi;

public class UIMultiItemTimeController : DiaApiBase
{
	private readonly UIMultiItemTimeService _UIMultiItemTimeService;

	public UIMultiItemTimeController()
	{
		_UIMultiItemTimeService = new UIMultiItemTimeService();
	}

	public HttpResponseMessage Get(string hid, string kid)
	{
		try
		{
			JArray chart = _UIMultiItemTimeService.GetChart(hid, kid);
			return GetSucceHttpResponseMessage<JArray>(chart);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}
}
