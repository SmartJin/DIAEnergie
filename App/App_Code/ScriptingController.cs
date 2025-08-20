using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class ScriptingController : DiaApiBase
{
	private string errMsgTemplate = "[Scripting - {0}] Invalid Json String";

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetUdloopmap([FromUri] short hierId, short energyId)
	{
		if (hierId != 0 && energyId != 0)
		{
			string text = "";
			try
			{
				text = DataHandlerCommon.ConvertToJsonString(DIAE_udloopmapSQLRepository.GetObject(hierId, energyId));
			}
			catch (ArgumentException)
			{
				return convertFailJson("Incorrected Parameter");
			}
			catch (Exception ex2)
			{
				return convertFailJson(ex2.Message);
			}
			return convertSuccessJson(text);
		}
		return convertFailJson("Hierarchy and Energy Id Required!");
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetInterval()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DataHandlerDBCommon._GetPMTValue("RTI", DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetAlarm([FromUri] int tid)
	{
		DIAE_alm pValue = DIAE_almSQLRepository.GetObject(tid, DaoConst.KidValue);
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetValues([FromUri] string type, string tids)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		DataHandlerCommon.ConvertToJsonString(DataHandlerDBCommon._GetPMTValue("RTI", DaoConst.KidValue));
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(tids))
		{
			string pKid = currentKid;
			string empty = string.Empty;
			try
			{
				string[] array = tids.Split(',');
				HashSet<int> hashSet = new HashSet<int>();
				int result = 0;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (int.TryParse(array2[i], out result))
					{
						hashSet.Add(result);
						continue;
					}
					throw new Exception("Error");
				}
				tids = string.Join(",", hashSet);
				List<DIAE_rltMapModel> list = new List<DIAE_rltMapModel>();
				IEnumerator<DIAE_script_msg> enumerator = DIAE_script_msgSQLRepository.GetByTids(tids).GetEnumerator();
				while (enumerator.MoveNext())
				{
					DIAE_script_msg current = enumerator.Current;
					list.Add(new DIAE_rltMapModel
					{
						tid = current.tid,
						dispText = current.msg,
						ts = current.ts,
						isError = true
					});
					hashSet.Remove(current.tid);
				}
				IEnumerable<DIAE_rltMapModel> enumerable = new List<DIAE_rltMapModel>().AsEnumerable();
				if (hashSet.Count > 0)
				{
					tids = string.Join(",", hashSet);
					enumerable = DIAE_rltSQLRepository.GetByTids(tids, "rlt");
					IEnumerator<DIAE_rltMapModel> enumerator2 = enumerable.GetEnumerator();
					string[] array3 = tids.Split(',');
					HashSet<string> hashSet2 = new HashSet<string>();
					array2 = array3;
					foreach (string item in array2)
					{
						hashSet2.Add(item);
					}
					while (enumerator2.MoveNext())
					{
						DIAE_rltMapModel current2 = enumerator2.Current;
						hashSet2.Remove(((DIAE_rlt)current2).tid.ToString());
					}
					if (hashSet2.Count > 0)
					{
						tids = string.Join(",", hashSet2);
						IEnumerable<DIAE_rltMapModel> byTids = DIAE_rltSQLRepository.GetByTids(tids, "rlt_h");
						enumerable = enumerable.Concat(byTids);
					}
				}
				enumerable = list.Concat(enumerable);
				List<DIAE_rltMapModel> list2 = new List<DIAE_rltMapModel>();
				foreach (DIAE_rltMapModel item2 in enumerable.AsEnumerable())
				{
					DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(((DIAE_rlt)item2).tid, pKid);
					item2.tagSts = val2.Tag_Sts;
					item2.recalculateSts = val2.Tag_Recalculate;
					item2.type = val2.Tag_Tp;
					list2.Add(item2);
				}
				empty = DataHandlerCommon.ConvertToJsonString(list2);
			}
			catch (Exception ex)
			{
				val.MessagesDesc = ex.Message;
				empty = DataHandlerCommon.ConvertToJsonString(val);
				return convertFailJson(empty);
			}
			return convertSuccessJson(empty);
		}
		return convertFailJson(DataHandlerCommon.ConvertToJsonString(val));
	}
}
