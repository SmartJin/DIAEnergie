using System;
using System.Net;
using System.Net.Http;
using DiaService;

namespace WebApi;

public class UIInputValController : DiaApiBase
{
	private readonly UIInputValService _UIInputValService;

	public UIInputValController()
	{
		_UIInputValService = new UIInputValService();
	}

	public HttpResponseMessage Get(int tid, string kid, string tidst)
	{
		try
		{
			string giverObjs = _UIInputValService.SetTagState(tid, kid, tidst);
			return GetSucceHttpResponseMessage(giverObjs);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}
}
