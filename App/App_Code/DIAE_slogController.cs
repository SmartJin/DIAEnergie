using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DIAE_slogController : DiaApiBase
{
	private string errMsgTemplate = "[DiaSettings - {0}] Invalid Json String";

	[HttpGet]
	public HttpResponseMessage GetDIAE_slogListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_slogQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_slogQbeModel>(details);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		int pTotal = 0;
		string text = "a.sid,a.msg,a.tp,a.ts,tpnm,a.kid";
		List<string> list = ((GenericQbeModel)val).OrderBy.Split(',').ToList();
		bool flag = true;
		foreach (string item in list)
		{
			if (!text.Contains(item))
			{
				flag = false;
			}
		}
		if (!flag)
		{
			throw new Exception("invalid parameter");
		}
		IEnumerable<DIAE_slogMapModel> collectionby = DIAE_slogSQLRepository.GetCollectionby(val, ((GenericQbeModel)val).Lang, out pTotal);
		IEnumerable<DIAE_slogMapModel> source = collectionby.Select((DIAE_slogMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_slog_Res<DIAE_slogMapModel> dIAE_slog_Res = new DIAE_slog_Res<DIAE_slogMapModel>();
		dIAE_slog_Res.current = current;
		dIAE_slog_Res.rowCount = rowCount;
		dIAE_slog_Res.total = collectionby.Count();
		dIAE_slog_Res.rows = new List<DIAE_slogMapModel>();
		dIAE_slog_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_slog_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetCollection(DIAE_slogQbeModel qbe)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		if (qbe == null)
		{
			return convertFailJson("fail");
		}
		((GenericQbeModel)qbe).OrderBy = "msg";
		JArray val = new JArray();
		JObject val2 = new JObject();
		int pTotal = 0;
		IEnumerable<DIAE_slogMapModel> collectionby = DIAE_slogSQLRepository.GetCollectionby(qbe, ((GenericQbeModel)qbe).Lang, out pTotal);
		if (collectionby != null)
		{
			foreach (DIAE_slogMapModel item in collectionby)
			{
				val2 = new JObject();
				((JContainer)val2).Add((object)new JProperty("sid", (object)item.sid));
				((JContainer)val2).Add((object)new JProperty("msg", (object)item.msg));
				((JContainer)val2).Add((object)new JProperty("tpnm", (object)item.tpnm));
				((JContainer)val2).Add((object)new JProperty("tp", (object)item.tp));
				((JContainer)val2).Add((object)new JProperty("ts", (object)item.ts));
				val.Add((JToken)(object)val2);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage Post([FromBody] DIAE_slog model)
	{
		if (model == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_slogSQLRepository.Create(model));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetTpLangCollection([FromUri] string pLang)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (pLang == "")
		{
			pLang = "en-us";
		}
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_tp_langSQLRepository.GetCollectionby(new DIAE_tp_langQbeModel
		{
			lang = pLang,
			OrderBy = "name"
		}, pLang, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(21, 1)]
	public HttpResponseMessage Delete([FromBody] DeleteModel ids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		new MessageModel();
		if (ids == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		int result = 0;
		int num = 0;
		string[] array = ids.deletes.Split(';');
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (int.TryParse(array[i], out result) && !DIAE_slogSQLRepository.Delete(result).IsCompleted)
			{
				num = -999;
			}
		}
		if (num == -999)
		{
			val.IsCompleted = false;
		}
		else
		{
			val.IsCompleted = true;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
