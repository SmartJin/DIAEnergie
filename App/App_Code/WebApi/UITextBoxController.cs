using System;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.MessageModels;

namespace WebApi;

public class UITextBoxController : DiaApiBase
{
	private string errMsgTemplate = "[DiaUITextBox - {0}] Invalid Json String";

	private readonly UITextBoxService _UITextBoxService;

	public UITextBoxController()
	{
		_UITextBoxService = new UITextBoxService();
	}

	public HttpResponseMessage Post([FromBody] ChartSaveModel model)
	{
		try
		{
			if (model == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "SetTextBox"));
			}
			MessageModel obj = _UITextBoxService.UITextBox_SaveName(model);
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}
}
