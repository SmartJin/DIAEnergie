using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_udController : DiaApiBase
{
	[HttpGet]
	public HttpResponseMessage GetUDCtrlPriv([FromUri] string pHid)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (pHid == "")
		{
			return convertFailJson("fail");
		}
		DIAE_udctrlprivmapQbeModel val = new DIAE_udctrlprivmapQbeModel
		{
			hid = pHid
		};
		int pTotal = 0;
		IEnumerable<DIAE_udctrlprivmapMapModel> collectionby = DIAE_udctrlprivmapSQLRepository.GetCollectionby(val, out pTotal);
		IList<ComboItemModel<int, string>> pValue = new List<ComboItemModel<int, string>>();
		if (collectionby != null)
		{
			pValue = collectionby.Select((DIAE_udctrlprivmapMapModel a) => new ComboItemModel<int, string>
			{
				Text = "",
				Value = a.grp_id
			}).ToList();
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(pValue);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(2, 2)]
	public HttpResponseMessage GETWEAOBJECT([FromUri] int pTid, string lang)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_script_msg val = new DIAE_script_msg();
		if (pTid == 0)
		{
			val.msg = ";;";
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
		}
		DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(pTid, DaoConst.KidValue);
		DIAE_wl_lang val3 = DIAE_wl_langSQLRepository.GetObject(val2.Tag_Reg.Split(';')[0], lang);
		val = DIAE_script_msgSQLRepository.GetObject(pTid);
		val.msg = val2.Tag_Unit + ";" + val3.name + ";" + val.msg;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetUDTP(string pHid)
	{
		DIAE_ud byHid = DIAE_udSQLRepository.GetByHid(pHid);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString((byHid != null) ? "" : byHid.tp);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetPageObject(int pPgid)
	{
		if (pPgid == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pgSQLRepository.GetObject(pPgid, DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	[HttpPut]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Put([FromBody] DIAE_udMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		model.ts = DateTime.Now;
		if (DIAE_udSQLRepository.GetObject(model.hid, model.kid) != null)
		{
			val = DIAE_udSQLRepository.Modify(model);
		}
		else
		{
			val.IsCompleted = false;
			val.MessagesDesc = "";
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_udMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DIAE_udMapModel val2 = DIAE_udSQLRepository.GetObject(model.hid, model.kid);
		if (val2 == null)
		{
			val = DIAE_udSQLRepository.Create(model);
		}
		else if (val2.hid != null)
		{
			val.IsCompleted = false;
			val.MessagesDesc = val2.hid;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage Delete([FromUri] string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (hid == null)
		{
			return convertFailJson("fail");
		}
		int num = DIAE_udSQLRepository.Delete(hid, DaoConst.KidValue);
		val.IsCompleted = true;
		if (num == -999)
		{
			val.IsCompleted = false;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	[ApiBasicAuthenticationFilter(2, 1)]
	public HttpResponseMessage PostPage([FromBody] CopyPageMapModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		DIAE_pgMapModel val2 = new DIAE_pgMapModel();
		DIAE_udQbeModel val3 = new DIAE_udQbeModel();
		if (model.type != "hier")
		{
			val3.pgid = model.toId;
			if (DIAE_udSQLRepository.GetCollection(val3).Count() != 0)
			{
				val.IsCompleted = false;
				val.MessagesDesc = "fail";
				return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
			}
		}
		val2 = DIAE_pgSQLRepository.GetObject(model.pgid, DaoConst.KidValue);
		val2.ts = DateTime.Now;
		if (model.toId == 0)
		{
			DIAE_pgQbeModel val4 = new DIAE_pgQbeModel
			{
				pgnm = val2.pgnm
			};
			int pTotal = 0;
			int result = 0;
			IEnumerable<DIAE_pgMapModel> collectionby = DIAE_pgSQLRepository.GetCollectionby(val4, out pTotal);
			if (pTotal > 0 && int.TryParse(collectionby.LastOrDefault().pgnm.Replace(val2.pgnm, ""), out result) && result == pTotal + 1)
			{
				pTotal++;
			}
			val2.pgnm = val2.pgnm + "_" + (pTotal + 1);
			val2.hier_id = model.hier;
			val = DIAE_pgSQLRepository.Create(val2);
		}
		else
		{
			val2.pgid = model.toId;
			val = DIAE_pgSQLRepository.Modify(val2);
		}
		MessageModel val5 = new MessageModel();
		val5 = val;
		DIAE_pgMapModel val6 = new DIAE_pgMapModel();
		if (model.toId == 0)
		{
			val6 = DataHandlerCommon.ConvertToJsonObject<DIAE_pgMapModel>(val.MessagesDesc);
		}
		val3 = new DIAE_udQbeModel();
		val3.pgid = model.pgid;
		IEnumerable<DIAE_udMultiModel> collection = DIAE_udSQLRepository.GetCollection(val3);
		foreach (DIAE_udMultiModel item in collection)
		{
			item.DIAE_udMap.pgid = ((model.toId == 0) ? val6.pgid : model.toId);
			item.DIAE_udMap.ts = DateTime.Now;
		}
		val = DIAE_udSQLRepository.BatchCreate(collection);
		if (val.IsCompleted)
		{
			val.MessagesDesc = DataHandlerCommon.ConvertToJsonString(val5);
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}
}
