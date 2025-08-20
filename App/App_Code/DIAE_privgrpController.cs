using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DIAE_privgrpController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(16, 2)]
	public HttpResponseMessage GetDIAE_privgrpListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		string authUser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		DIAE_privgrpQbeModel obj = DataHandlerCommon.ConvertToJsonObject<DIAE_privgrpQbeModel>(details);
		new List<DIAE_privgrpMapModel>();
		int pTotal = 0;
		if (obj == null)
		{
			throw new Exception("invalid parameter");
		}
		((GenericQbeModel)obj).AuthUser = authUser;
		obj.kid = DaoConst.KidValue;
		IEnumerable<DIAE_privgrpMapModel> collectionby = DIAE_privgrpSQLRepository.GetCollectionby(obj, out pTotal);
		IEnumerable<DIAE_privgrpMapModel> enumerable = collectionby.Select((DIAE_privgrpMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		IList<DIAE_privgrpMapModel> list = new List<DIAE_privgrpMapModel>();
		foreach (DIAE_privgrpMapModel item in enumerable)
		{
			item.menu = ((item.menu == "1") ? "Y" : "N");
			list.Add(item);
		}
		DIAE_privgrp_Res<DIAE_privgrpMapModel> dIAE_privgrp_Res = new DIAE_privgrp_Res<DIAE_privgrpMapModel>();
		dIAE_privgrp_Res.current = current;
		dIAE_privgrp_Res.rowCount = rowCount;
		dIAE_privgrp_Res.total = collectionby.Count();
		dIAE_privgrp_Res.rows = new List<DIAE_privgrpMapModel>();
		dIAE_privgrp_Res.rows = list.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(dIAE_privgrp_Res);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage Get(DIAE_privgrpQbeModel qbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		JArray val = new JArray();
		JObject val2 = new JObject();
		int pTotal = 0;
		string authUser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		((GenericQbeModel)qbe).AuthUser = authUser;
		qbe.kid = currentKid;
		foreach (DIAE_privgrpMapModel item in DIAE_privgrpSQLRepository.GetCollectionby(qbe, out pTotal))
		{
			val2 = new JObject();
			((JContainer)val2).Add((object)new JProperty("grp_id", (object)item.grp_id));
			((JContainer)val2).Add((object)new JProperty("name", (object)item.name));
			((JContainer)val2).Add((object)new JProperty("kid", (object)item.kid));
			((JContainer)val2).Add((object)new JProperty("ts", (object)item.ts));
			((JContainer)val2).Add((object)new JProperty("hiers", (object)item.hiers));
			((JContainer)val2).Add((object)new JProperty("grp", (object)"..."));
			((JContainer)val2).Add((object)new JProperty("cm", (object)item.cm));
			((JContainer)val2).Add((object)new JProperty("menu", (object)((item.menu == "1") ? "Y" : "N")));
			val.Add((JToken)(object)val2);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetObject(int pUid, string pLang)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		string pUser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		string kidValue = DaoConst.KidValue;
		IEnumerable<DIAE_privgrpMultiModel> multiObject = DIAE_privgrpSQLRepository.GetMultiObject(pUser, kidValue, pLang);
		IList<DIAE_privfuncmapMapModel> list = new List<DIAE_privfuncmapMapModel>();
		DIAE_privfuncmapMapModel val = new DIAE_privfuncmapMapModel();
		foreach (DIAE_privgrpMultiModel item in multiObject)
		{
			foreach (DIAE_privfuncmapMapModel vUsMap in item.DIAE_privfuncmapMaps)
			{
				if (list.Where((DIAE_privfuncmapMapModel a) => a.kid == vUsMap.kid && a.func_id == vUsMap.func_id).Count() == 0)
				{
					val = new DIAE_privfuncmapMapModel();
					val.func_id = vUsMap.func_id;
					val.func_name = vUsMap.func_name;
					val.func_enabled = vUsMap.func_enabled;
					val.kid = vUsMap.kid;
					val.lev_id = vUsMap.lev_id;
					list.Add(val);
					continue;
				}
				foreach (DIAE_privfuncmapMapModel item2 in list)
				{
					if (item2.func_id == vUsMap.func_id && item2.kid == vUsMap.kid && vUsMap.lev_id < item2.lev_id)
					{
						item2.lev_id = vUsMap.lev_id;
						break;
					}
				}
			}
		}
		DIAE_privgrpMultiModel val2 = new DIAE_privgrpMultiModel();
		val2 = ((pUid == 0) ? DIAE_privfuncSQLRepository.GetMultiObject(pLang, kidValue) : DIAE_privgrpSQLRepository.GetMultiObject_Func(pUid, kidValue, pLang));
		foreach (DIAE_privfuncmapMapModel dIAE_privfuncmapMap in val2.DIAE_privfuncmapMaps)
		{
			foreach (DIAE_privfuncmapMapModel item3 in list)
			{
				if (dIAE_privfuncmapMap.func_id == item3.func_id && dIAE_privfuncmapMap.kid == item3.kid)
				{
					if (item3.lev_id == 3)
					{
						dIAE_privfuncmapMap.func_enabled = false;
					}
					else
					{
						dIAE_privfuncmapMap.func_enabled = true;
					}
				}
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val2);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetPrivGrpList()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		string pUser = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		string kidValue = DaoConst.KidValue;
		IList<int> list = new List<int>();
		list = DIAE_privgrpSQLRepository.GetHierList(pUser, kidValue).ToList().ConvertAll<int>(DataHandlerCommon.TransToInt);
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(from a in DIAE_privgrpSQLRepository.GetCollectionby(new DIAE_privgrpQbeModel
			{
				kid = kidValue,
				hier_id = list.AsEnumerable(),
				OrderBy = "name"
			}, out pTotal)
			select new ComboItemModel<int, string>
			{
				Value = a.grp_id,
				Text = a.name
			});
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetPrivGrpDetail(string pUid, string pLang)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		IList<DIAE_privgrpMultiModel> list = new List<DIAE_privgrpMultiModel>();
		DIAE_privgrpMultiModel val = new DIAE_privgrpMultiModel();
		DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		int result = 0;
		if (pUid != "" && !int.TryParse(pUid, out result))
		{
			pUid = DataHandlerCommon.Base64Decode(pUid);
		}
		new DIAE_usMultiModel();
		if (int.TryParse(pUid, out result))
		{
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in DIAE_usSQLRepository.GetMultiObject(result).DIAE_privusergrpMaps)
			{
				val = DIAE_privgrpSQLRepository.GetMultiObject(dIAE_privusergrpMap.grp_id, dIAE_privusergrpMap.kid, pLang);
				list.Add(val);
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage getIsShwMenu(string pLang)
	{
		int num = 0;
		DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter));
		if (val != null && val.uid != 0)
		{
			num = DIAE_usSQLRepository.getIsShwMenu(val.uid);
		}
		return convertSuccessJson(num.ToString());
	}

	public HttpResponseMessage GetPrivObject(string pLang)
	{
		bool flag = false;
		DIAE_usMultiModel multiObject = DIAE_usSQLRepository.GetMultiObject(DIAE_usSQLRepository.GetObject(DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter)).uid);
		if (multiObject.DIAE_privusergrpMaps != null)
		{
			foreach (DIAE_privusergrpMapModel dIAE_privusergrpMap in multiObject.DIAE_privusergrpMaps)
			{
				if (dIAE_privusergrpMap.menu == 1)
				{
					flag = true;
					break;
				}
			}
		}
		string jsonFormat = (flag ? "1" : "0");
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetAuthority(string pLang)
	{
		string kidValue = DaoConst.KidValue;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_privgrpSQLRepository.GetMultiObject(DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter), kidValue, pLang));
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetAuthorityMain(string pLang)
	{
		string kidValue = DaoConst.KidValue;
		IEnumerable<DIAE_privgrpMultiModel> multiObject = DIAE_privgrpSQLRepository.GetMultiObject(DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter), kidValue, pLang);
		IList<DIAE_privfuncmapMapModel> list = new List<DIAE_privfuncmapMapModel>();
		foreach (DIAE_privgrpMultiModel item in multiObject)
		{
			foreach (DIAE_privfuncmapMapModel map in item.DIAE_privfuncmapMaps)
			{
				if (map.lev_id != 3 && map.parent == 1 && list.Where((DIAE_privfuncmapMapModel a) => a.func_id == map.func_id).Count() == 0)
				{
					list.Add(map);
				}
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage GetPrivGrpCollection(string pLang)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		int pTotal = 0;
		DIAE_privgrpQbeModel val = new DIAE_privgrpQbeModel();
		List<int> hier_id = new List<int>();
		val.hier_id = hier_id;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(from a in DIAE_privgrpSQLRepository.GetCollectionby(val, out pTotal)
			orderby a.name
			select new ComboItemModel<int, string>
			{
				Value = a.grp_id,
				Text = a.name
			});
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(16, 1)]
	public HttpResponseMessage Put([FromBody] DIAE_privgrpMultiModel model)
	{
		if (model == null)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_privgrpSQLRepository.Modify(model));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(16, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_privgrpMultiModel model)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		int pTotal = 0;
		if (model == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		DIAE_privgrpQbeModel val2 = new DIAE_privgrpQbeModel
		{
			name = model.DIAE_privgrpMap.name
		};
		IList<int> source = new List<int>();
		val2.hier_id = source.AsEnumerable();
		((GenericQbeModel)val2).OrderBy = "name";
		IEnumerable<DIAE_privgrpMapModel> collectionby = DIAE_privgrpSQLRepository.GetCollectionby(val2, out pTotal);
		if (pTotal > 0)
		{
			val.IsCompleted = false;
			val.MessagesDesc = collectionby.FirstOrDefault().name + " is duplicated";
		}
		else
		{
			val = DIAE_privgrpSQLRepository.Create(model);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[ApiBasicAuthenticationFilter(16, 1)]
	public HttpResponseMessage Delete([FromBody] DeleteModel ids)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (ids == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		MessageModel val2 = new MessageModel();
		val.MessagesDesc = "";
		val.IsCompleted = true;
		string deletes = ids.deletes;
		int result = 0;
		IList<MessageModel> list = new List<MessageModel>();
		string[] array = deletes.Split(';');
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (int.TryParse(array[i], out result))
			{
				val2 = DIAE_privgrpSQLRepository.Delete(result);
				list.Add(val2);
			}
		}
		bool isCompleted = true;
		string text = "";
		foreach (MessageModel item in list)
		{
			if (!item.IsCompleted)
			{
				isCompleted = false;
				text += ((text == "") ? item.MessagesDesc : ("," + val2.MessagesDesc));
			}
		}
		val.IsCompleted = isCompleted;
		val.MessagesDesc = text;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
