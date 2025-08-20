using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DIAE_astController : DiaApiBase
{
	private string errMsgTemplate = "[DiaDIAE_ast - {0}] Invalid Json String";

	[HttpGet]
	[ApiBasicAuthenticationFilter(20, 2)]
	public HttpResponseMessage GetDIAE_astListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		DIAE_astQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_astQbeModel>(details);
		if (val == null)
		{
			return convertFailJson("fail");
		}
		string text = "a.tid,a.rtn,a.ack,a.vl,a.tp,a.cfm,b.tagnm,eqnm,cfm_user";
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
		int pTotal = 0;
		IEnumerable<DIAE_astMapModel> collectionby = DIAE_astSQLRepository.GetCollectionby(val, ((GenericQbeModel)val).Lang, out pTotal);
		IEnumerable<DIAE_astMapModel> source = collectionby.Select((DIAE_astMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_ast_Res<DIAE_astMapModel> dIAE_ast_Res = new DIAE_ast_Res<DIAE_astMapModel>();
		dIAE_ast_Res.current = current;
		dIAE_ast_Res.rowCount = rowCount;
		dIAE_ast_Res.total = collectionby.Count();
		dIAE_ast_Res.rows = new List<DIAE_astMapModel>();
		dIAE_ast_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_ast_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(20, 1)]
	public HttpResponseMessage Confirm([FromBody] DeleteModel delete)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (delete == null)
		{
			return convertFailJson("fail");
		}
		if (delete.deletes == null)
		{
			return convertFailJson("fail");
		}
		string pUnm = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		MessageModel pValue = new MessageModel();
		int result = 0;
		string[] array = delete.deletes.Split(';');
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (int.TryParse(array[i], out result))
			{
				pValue = DIAE_astSQLRepository.Confirm(result, pUnm, DaoConst.KidValue);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAlarmTimer()
	{
		string pError = "";
		string webConfigSetting = DataHandlerCommon.GetWebConfigSetting("AlarmTimer", out pError);
		return convertSuccessJson(webConfigSetting);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(20, 2)]
	public HttpResponseMessage Get([FromUri] DIAE_astQbeModel qbe)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		((GenericQbeModel)qbe).OrderBy = "eqnm";
		int pTotal = 0;
		JArray val = new JArray();
		JObject val2 = new JObject();
		IEnumerable<DIAE_astMapModel> collectionby = DIAE_astSQLRepository.GetCollectionby(qbe, ((GenericQbeModel)qbe).Lang, out pTotal);
		if (collectionby != null)
		{
			foreach (DIAE_astMapModel item in collectionby)
			{
				val2 = new JObject();
				((JContainer)val2).Add((object)new JProperty("ahid", (object)item.ahid));
				((JContainer)val2).Add((object)new JProperty("eqnm", (object)item.eqnm));
				((JContainer)val2).Add((object)new JProperty("tagnm", (object)item.tagnm));
				((JContainer)val2).Add((object)new JProperty("tpnm", (object)""));
				((JContainer)val2).Add((object)new JProperty("kid", (object)item.kid));
				((JContainer)val2).Add((object)new JProperty("tp", (object)item.tp));
				((JContainer)val2).Add((object)new JProperty("vl", (object)item.vl));
				((JContainer)val2).Add((object)new JProperty("rtn", (object)((item.rtn == "9999-12-31 23:59:59") ? "" : item.rtn)));
				((JContainer)val2).Add((object)new JProperty("ack", (object)((item.ack == "9999-12-31 23:59:59") ? "" : item.ack)));
				((JContainer)val2).Add((object)new JProperty("cfm", (object)((item.cfm == "9999-12-31 23:59:59") ? "" : item.cfm)));
				((JContainer)val2).Add((object)new JProperty("cfmusername", (object)item.cfmusername));
				((JContainer)val2).Add((object)new JProperty("comment", (object)item.comment));
				val.Add((JToken)(object)val2);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
