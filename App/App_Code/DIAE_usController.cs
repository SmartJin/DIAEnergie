using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DIAE_usController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(4, 2)]
	public HttpResponseMessage GetDIAE_usListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		string text = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		DIAE_usQbeModel val = DataHandlerCommon.ConvertToJsonObject<DIAE_usQbeModel>(details);
		if (text == "")
		{
			throw new Exception("error");
		}
		((GenericQbeModel)val).AuthUser = text;
		new List<DIAE_usMapModel>();
		int pTotal = 0;
		if (val == null)
		{
			throw new Exception("invalid parameter");
		}
		string text2 = "a.kid,a.uid,a.unm,a.cnm,a.em,a.mp ,a.dept";
		List<string> list = ((GenericQbeModel)val).OrderBy.Split(',').ToList();
		bool flag = true;
		foreach (string item in list)
		{
			if (!text2.Contains(item))
			{
				flag = false;
			}
		}
		if (!flag)
		{
			throw new Exception("invalid parameter");
		}
		IEnumerable<DIAE_usMapModel> collectionby = DIAE_usSQLRepository.GetCollectionby(val, ((GenericQbeModel)val).Lang, out pTotal);
		IEnumerable<DIAE_usMapModel> source = collectionby.Select((DIAE_usMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		DIAE_us_Res<DIAE_usMapModel> dIAE_us_Res = new DIAE_us_Res<DIAE_usMapModel>();
		dIAE_us_Res.current = current;
		dIAE_us_Res.rowCount = rowCount;
		dIAE_us_Res.total = collectionby.Count();
		dIAE_us_Res.rows = new List<DIAE_usMapModel>();
		dIAE_us_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_us_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(4, 2)]
	public HttpResponseMessage Get([FromUri] DIAE_usQbeModel qbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		JArray val = new JArray();
		JObject val2 = new JObject();
		int pTotal = 0;
		if (qbe == null)
		{
			return convertFailJson("fail");
		}
		string authUser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		((GenericQbeModel)qbe).AuthUser = authUser;
		qbe.kid = currentKid;
		((GenericQbeModel)qbe).OrderBy = "a.unm";
		IEnumerable<DIAE_usMapModel> collectionby = DIAE_usSQLRepository.GetCollectionby(qbe, ((GenericQbeModel)qbe).Lang, out pTotal);
		if (collectionby != null)
		{
			foreach (DIAE_usMapModel item in collectionby)
			{
				val2 = new JObject();
				((JContainer)val2).Add((object)new JProperty("uid", (object)item.uid));
				((JContainer)val2).Add((object)new JProperty("unm", (object)item.unm));
				((JContainer)val2).Add((object)new JProperty("cnm", (object)item.cnm));
				((JContainer)val2).Add((object)new JProperty("dept", (object)((item.dept == null) ? "" : item.dept)));
				((JContainer)val2).Add((object)new JProperty("em", (object)((item.em == null) ? "" : item.em)));
				((JContainer)val2).Add((object)new JProperty("mp", (object)((item.mp == null) ? "" : item.mp)));
				((JContainer)val2).Add((object)new JProperty("grp", (object)"..."));
				((JContainer)val2).Add((object)new JProperty("grpid", (object)DataHandlerCommon.Base64Encode(item.uid.ToString())));
				((JContainer)val2).Add((object)new JProperty("cm", (object)((item.cm == null) ? "" : item.cm)));
				((JContainer)val2).Add((object)new JProperty("log_name", (object)item.log_name));
				((JContainer)val2).Add((object)new JProperty("hm_name", (object)item.hm_name));
				val.Add((JToken)(object)val2);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(4, 2)]
	public HttpResponseMessage GetObject([FromUri] int Id)
	{
		if (Id == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_usSQLRepository.GetMultiObject(Id));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetUsersByPrivGrp([FromUri] string pGrpId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (pGrpId == "")
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_usSQLRepository.GetCollection(new DIAE_usQbeModel
		{
			grp_id = new List<int> { Convert.ToInt32(pGrpId) },
			OrderBy = "cnm",
			AuthUser = "",
			kid = DaoConst.KidValue
		}));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GETPGLISTBYGP([FromUri] string pGrp_id)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		string[] array = pGrp_id.Split(',');
		string kidValue = DaoConst.KidValue;
		short result = 0;
		IList<short> list = new List<short>();
		IList<DIAE_hierarchyMapModel> list2 = new List<DIAE_hierarchyMapModel>();
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (!short.TryParse(array[i], out result))
			{
				continue;
			}
			foreach (DIAE_privgrphiermapMapModel dIAE_privgrphiermapMap in DIAE_privgrpSQLRepository.GetMultiObject(result, kidValue, "en-us").DIAE_privgrphiermapMaps)
			{
				if (!list.Contains(dIAE_privgrphiermapMap.hier_id))
				{
					list.Add(dIAE_privgrphiermapMap.hier_id);
					list2.Add(DIAE_hierarchySQLRepository.GetObject(dIAE_privgrphiermapMap.hier_id, kidValue));
				}
			}
		}
		int pTotal = 0;
		DIAE_pgQbeModel val = new DIAE_pgQbeModel();
		IList<short> hier_id = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(list2)
			select a.hier_id).ToList();
		val.hier_id = hier_id;
		val.tp = "ud";
		((GenericQbeModel)val).OrderBy = "pgnm";
		IList<ComboItemModel<int, string>> pValue = new List<ComboItemModel<int, string>>();
		if (list.Count() > 0)
		{
			pValue = (from a in DIAE_pgSQLRepository.GetCollectionby(val, out pTotal)
				orderby a.pgnm, a.pgid
				select new ComboItemModel<int, string>
				{
					Value = a.pgid,
					Text = a.pgnm
				}).ToList();
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(4, 1)]
	public HttpResponseMessage Put([FromBody] DIAE_usMultiModel model)
	{
		if (model == null)
		{
			return convertFailJson("fail");
		}
		string kidValue = DaoConst.KidValue;
		model.DIAE_usMap.kid = kidValue;
		foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in model.DIAE_privusergrpMaps)
		{
			dIAE_privusergrpMap.kid = kidValue;
		}
		foreach (DIAE_uspgmapMapModel dIAE_uspgmapMap in model.DIAE_uspgmapMaps)
		{
			dIAE_uspgmapMap.kid = kidValue;
		}
		foreach (DIAE_pgplayMapModel dIAE_pgplayMap in model.DIAE_pgplayMaps)
		{
			dIAE_pgplayMap.kid = kidValue;
		}
		model.DIAE_usMap.cnm = HttpUtility.HtmlEncode(model.DIAE_usMap.cnm);
		model.DIAE_usMap.cm = HttpUtility.HtmlEncode(model.DIAE_usMap.cm);
		model.DIAE_usMap.dept = HttpUtility.HtmlEncode(model.DIAE_usMap.dept);
		model.DIAE_usMap.unm = HttpUtility.HtmlEncode(model.DIAE_usMap.unm);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_usSQLRepository.Modify(model));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(4, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_usMultiModel model)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (model == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		DIAE_usMapModel val2 = DIAE_usSQLRepository.GetObject(model.DIAE_usMap.unm);
		string kidValue = DaoConst.KidValue;
		if (val2 != null)
		{
			val.IsCompleted = false;
			val.MessagesDesc = val2.unm + " is duplicated";
		}
		else
		{
			model.DIAE_usMap.kid = kidValue;
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in model.DIAE_privusergrpMaps)
			{
				dIAE_privusergrpMap.kid = kidValue;
			}
			foreach (DIAE_uspgmapMapModel dIAE_uspgmapMap in model.DIAE_uspgmapMaps)
			{
				dIAE_uspgmapMap.kid = kidValue;
			}
			foreach (DIAE_pgplayMapModel dIAE_pgplayMap in model.DIAE_pgplayMaps)
			{
				dIAE_pgplayMap.kid = kidValue;
			}
			model.DIAE_usMap.cnm = HttpUtility.HtmlEncode(model.DIAE_usMap.cnm);
			model.DIAE_usMap.cm = HttpUtility.HtmlEncode(model.DIAE_usMap.cm);
			model.DIAE_usMap.dept = HttpUtility.HtmlEncode(model.DIAE_usMap.dept);
			model.DIAE_usMap.unm = HttpUtility.HtmlEncode(model.DIAE_usMap.unm);
			val = DIAE_usSQLRepository.Create(model);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(4, 1)]
	public HttpResponseMessage Delete([FromBody] DeleteModel ids)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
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
			if (int.TryParse(array[i], out result))
			{
				num = DIAE_usSQLRepository.Delete(result);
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
