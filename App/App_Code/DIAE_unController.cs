using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DIAE_unController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(50, 2)]
	public HttpResponseMessage GetDIAE_unListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_unQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_unQbeModel>(details);
		new List<DIAE_unMapModel>();
		int pTotal = 0;
		if (val == null)
		{
			throw new Exception("invalid parameter");
		}
		string text = "a.unid,a.unm,a,abbreviation";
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
		IEnumerable<DIAE_unMapModel> collectionby = DIAE_unSQLRepository.GetCollectionby(val, out pTotal);
		IEnumerable<DIAE_unMapModel> source = collectionby.Select((DIAE_unMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_un_Res<DIAE_unMapModel> dIAE_un_Res = new DIAE_un_Res<DIAE_unMapModel>();
		dIAE_un_Res.current = current;
		dIAE_un_Res.rowCount = rowCount;
		dIAE_un_Res.total = collectionby.Count();
		dIAE_un_Res.rows = new List<DIAE_unMapModel>();
		dIAE_un_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_un_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GET([FromUri] DIAE_unQbeModel qbe)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		if (qbe == null)
		{
			return convertFailJson("fail");
		}
		JArray val = new JArray();
		JObject val2 = new JObject();
		((GenericQbeModel)qbe).OrderBy = "a.unm";
		int pTotal = 0;
		IEnumerable<DIAE_unMapModel> collectionby = DIAE_unSQLRepository.GetCollectionby(qbe, out pTotal);
		if (collectionby != null)
		{
			foreach (DIAE_unMapModel item in collectionby)
			{
				val2 = new JObject();
				((JContainer)val2).Add((object)new JProperty("unid", (object)item.unid));
				((JContainer)val2).Add((object)new JProperty("unm", (object)item.unm));
				((JContainer)val2).Add((object)new JProperty("en", (object)((item.en == null) ? "" : item.en)));
				((JContainer)val2).Add((object)new JProperty("cm", (object)((item.cm == null) ? "" : item.cm)));
				((JContainer)val2).Add((object)new JProperty("abbreviation", (object)item.abbreviation));
				((JContainer)val2).Add((object)new JProperty("ts", (object)item.ts));
				((JContainer)val2).Add((object)new JProperty("tp", (object)item.tp));
				val.Add((JToken)(object)val2);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GETOBJECT(string pUnm, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new DIAE_unMapModel();
		if (!(pUnm == "") && !(pLang == ""))
		{
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_unSQLRepository.GetObject(pUnm, pLang));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpGet]
	public HttpResponseMessage GetObjectById(int pUnid, string pLang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new DIAE_unMapModel();
		if (pUnid != 0 && !(pLang == ""))
		{
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_unSQLRepository.GetObjectById(pUnid, pLang));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(50, 1)]
	public HttpResponseMessage Put([FromBody] DIAE_unMultiModel model)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_unSQLRepository.Modify(model));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(50, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_unMultiModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DIAE_unMapModel val2 = DIAE_unSQLRepository.GetObject(model.DIAE_unMap.unm, model.DIAE_unMaps.FirstOrDefault().lang);
		if (val2 == null)
		{
			val = DIAE_unSQLRepository.Create(model);
		}
		else
		{
			val.IsCompleted = false;
			val.MessagesDesc = val2.unm + " is duplicated";
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[ApiBasicAuthenticationFilter(50, 1)]
	public HttpResponseMessage Delete([FromBody] DeleteModel ids)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (ids == null)
		{
			return convertFailJson("fail");
		}
		MessageModel pValue = new MessageModel();
		string[] array = ids.deletes.Split(';');
		for (int i = 0; i <= array.Length - 1; i++)
		{
			pValue = DIAE_unSQLRepository.Delete(array[i]);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}
}
