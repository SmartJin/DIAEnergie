using System;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.MessageModels;

namespace WebApi;

public class UIInternalInputController : DiaApiBase
{
	private string errMsgTemplate = "[DiaUIInternalInput - {0}] Invalid Json String";

	private readonly UIInternlInputService _UIInternlInputService;

	public UIInternalInputController()
	{
		_UIInternlInputService = new UIInternlInputService();
	}

	public HttpResponseMessage Post([FromBody] ChartInternalSaveModel model)
	{
		try
		{
			if (model == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "SetInternalInput"));
			}
			MessageModel obj = _UIInternlInputService.UIInternlInput_SaveName(model);
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}
}
