using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;

namespace WebApi;

public class UICtrlPrivGrpController : DiaApiBase
{
	private string errMsgTemplate = "[DiaUICtrlPrivGrp - {0}] Invalid Json String";

	private readonly UITextBoxService _UITextBoxService;

	public HttpResponseMessage Post([FromBody] DIAE_udctrlprivmapMultiModel model)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		IList<DIAE_udctrlprivmapMapModel> list = new List<DIAE_udctrlprivmapMapModel>();
		new MessageModel();
		try
		{
			if (model == null)
			{
				return convertFailJson("fail");
			}
			if (model.DIAE_udctrlprivmaps != null)
			{
				foreach (DIAE_udctrlprivmapMapModel dIAE_udctrlprivmap in model.DIAE_udctrlprivmaps)
				{
					list.Add(dIAE_udctrlprivmap);
				}
			}
			MessageModel obj = DIAE_udctrlprivmapSQLRepository.MultiCreate(list);
			string text = DataHandlerCommon.ConvertToJsonString(obj);
			return obj.IsCompleted ? convertSuccessJson(text) : convertFailJson(text);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}
}
