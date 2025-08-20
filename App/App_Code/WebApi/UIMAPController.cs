using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

namespace WebApi;

public class UIMAPController : DiaApiBase
{
	private string errMsgTemplate = "[DiaUIMAP - {0}] Invalid Json String";

	private readonly UITextBoxService _UITextBoxService;

	[HttpPost]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_udmapmapMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DIAE_udmapmapMapModel val2 = DIAE_udmapmapSQLRepository.GetObject(model.mid);
		if (val2 == null)
		{
			val = DIAE_udmapmapSQLRepository.Create(model);
		}
		else
		{
			val.IsCompleted = false;
			val.MessagesDesc = val2.mid;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Put([FromBody] DIAE_udmapmapMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (DIAE_udmapmapSQLRepository.GetObject(model.mid) != null)
		{
			val = DIAE_udmapmapSQLRepository.Modify(model);
		}
		else
		{
			val.IsCompleted = false;
			val.MessagesDesc = "";
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Delete([FromBody] DeleteModel model)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_udmapmapSQLRepository.Delete(model.deletes));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GETOBJECT([FromUri] string mid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		DIAE_udmapmapMapModel val = new DIAE_udmapmapMapModel();
		val = DIAE_udmapmapSQLRepository.GetObject(mid);
		if (val == null)
		{
			DIAE_udQbeModel val2 = new DIAE_udQbeModel();
			int pTotal = 0;
			val2.maphtml = "," + mid;
			IEnumerable<DIAE_udMapModel> collectionby = DIAE_udSQLRepository.GetCollectionby(val2, out pTotal);
			if (pTotal != 0)
			{
				val = new DIAE_udmapmapMapModel();
				DIAE_udMapModel val3 = collectionby.Select((DIAE_udMapModel a) => a).FirstOrDefault();
				val.hid = val3.hid;
				val.kid = val3.kid;
				val.mid = mid;
				string[] array = val3.hl.Split(';');
				string[] array2 = val3.maphtml.Split(',');
				if (array.Length > 1)
				{
					for (int num = 1; num <= array.Length - 1; num++)
					{
						if (array2[num].Split('|')[0] == mid)
						{
							ChartMapPropertyModel val4 = DataHandlerCommon.ConvertToJsonObject<ChartMapPropertyModel>(array[num]);
							string[] array3 = array2[num].Split('|');
							double result = 0.0;
							double result2 = 0.0;
							double.TryParse(array3[2], out result);
							double.TryParse(array3[1], out result2);
							val4.x = (int)result;
							val4.y = (int)result2;
							val4.name = array3[3];
							val4.mid = array3[0];
							val.prop = DataHandlerCommon.ConvertToJsonString(val4);
							break;
						}
					}
				}
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
