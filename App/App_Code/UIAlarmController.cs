using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class UIAlarmController : DiaApiBase
{
	[HttpGet]
	public HttpResponseMessage GetAlarmListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		UIAlarmModel uIAlarmModel = DataHandlerCommon.ConvertToJsonObject<UIAlarmModel>(details);
		IEnumerable<DIAE_astMapModel> enumerable = null;
		IEnumerable<DIAE_astMapModel> enumerable2 = null;
		IList<DIAE_astMapModel> list = new List<DIAE_astMapModel>();
		int pTotal = 0;
		DIAE_astQbeModel val = new DIAE_astQbeModel();
		if (uIAlarmModel != null)
		{
			if (uIAlarmModel.details.FirstOrDefault().surtp != "")
			{
				foreach (UIAlarmDetailModel detail in uIAlarmModel.details)
				{
					val = new DIAE_astQbeModel();
					((GenericQbeModel)val).OrderBy = "a.ack desc";
					if (detail.surtp == "EQ")
					{
						val.eid = detail.eid;
					}
					else if (detail.surtp == "AG")
					{
						val.agid = detail.agid;
					}
					else if (detail.surtp == "AGTag")
					{
						val.agid = detail.agid;
						val.tid = detail.tid;
					}
					else
					{
						val.tid = detail.tid;
					}
					val.kid = DaoConst.KidValue;
					enumerable2 = DIAE_astSQLRepository.GetCollection(val, uIAlarmModel.lang, out pTotal);
					if (enumerable2 == null)
					{
						continue;
					}
					foreach (DIAE_astMapModel item in enumerable2)
					{
						if (enumerable != null)
						{
							if (!enumerable.Contains(item))
							{
								item.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item.tp, uIAlarmModel.lang);
								item.cfm = ((item.cfm == "9999-12-31 23:59:59") ? "" : item.cfm);
								item.rtn = ((item.rtn == "9999-12-31 23:59:59") ? "" : item.rtn);
								if (item.cfm == "" && item.rtn == "")
								{
									item.kid = "ack";
								}
								else if (item.cfm == "" && item.rtn != "")
								{
									item.kid = "rtn";
								}
								else if (item.cfm != "" && item.rtn == "")
								{
									item.kid = "cfm";
								}
								list.Add(item);
							}
						}
						else
						{
							item.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item.tp, uIAlarmModel.lang);
							item.cfm = ((item.cfm == "9999-12-31 23:59:59") ? "" : item.cfm);
							item.rtn = ((item.rtn == "9999-12-31 23:59:59") ? "" : item.rtn);
							if (item.cfm == "" && item.rtn == "")
							{
								item.kid = "ack";
							}
							else if (item.cfm == "" && item.rtn != "")
							{
								item.kid = "rtn";
							}
							else if (item.cfm != "" && item.rtn == "")
							{
								item.kid = "cfm";
							}
							list.Add(item);
						}
					}
				}
				enumerable = list.OrderByDescending((DIAE_astMapModel a) => a.ack).Distinct(new PropertyComparer<DIAE_astMapModel>("ahid")).AsEnumerable();
			}
			else
			{
				val = new DIAE_astQbeModel();
				((GenericQbeModel)val).OrderBy = "a.ack desc";
				val.hiers = uIAlarmModel.hiers;
				val.kid = DaoConst.KidValue;
				enumerable2 = DIAE_astSQLRepository.GetCollection(val, uIAlarmModel.lang, out pTotal);
				foreach (DIAE_astMapModel item2 in enumerable2)
				{
					item2.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item2.tp, uIAlarmModel.lang);
					item2.cfm = ((item2.cfm == "9999-12-31 23:59:59") ? "" : item2.cfm);
					item2.rtn = ((item2.rtn == "9999-12-31 23:59:59") ? "" : item2.rtn);
					if (item2.cfm == "" && item2.rtn == "")
					{
						item2.kid = "ack";
					}
					else if (item2.cfm == "" && item2.rtn != "")
					{
						item2.kid = "rtn";
					}
					else if (item2.cfm != "" && item2.rtn == "")
					{
						item2.kid = "cfm";
					}
					list.Add(item2);
				}
				enumerable = list.AsEnumerable();
			}
		}
		IEnumerable<DIAE_astMapModel> source = enumerable.Select((DIAE_astMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		UIAlarm_Res<DIAE_astMapModel> uIAlarm_Res = new UIAlarm_Res<DIAE_astMapModel>();
		uIAlarm_Res.current = current;
		uIAlarm_Res.rowCount = rowCount;
		uIAlarm_Res.total = enumerable.Count();
		uIAlarm_Res.rows = new List<DIAE_astMapModel>();
		uIAlarm_Res.rows = source.ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(uIAlarm_Res);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage GetAlarmList([FromBody] UIAlarmModel pQbes)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		IEnumerable<DIAE_astMapModel> enumerable = null;
		IEnumerable<DIAE_astMapModel> enumerable2 = null;
		IList<DIAE_astMapModel> list = new List<DIAE_astMapModel>();
		int pTotal = 0;
		DIAE_astQbeModel val = new DIAE_astQbeModel();
		if (pQbes != null)
		{
			if (pQbes.details.FirstOrDefault().surtp != "")
			{
				foreach (UIAlarmDetailModel detail in pQbes.details)
				{
					val = new DIAE_astQbeModel();
					((GenericQbeModel)val).OrderBy = "a.ack desc";
					if (detail.surtp == "EQ")
					{
						val.eid = detail.eid;
					}
					else if (detail.surtp == "AG")
					{
						val.agid = detail.agid;
					}
					else
					{
						val.tid = detail.tid;
					}
					enumerable2 = DIAE_astSQLRepository.GetCollectionby(val, pQbes.lang, out pTotal);
					if (enumerable2 != null)
					{
						foreach (DIAE_astMapModel item in enumerable2)
						{
							if (enumerable != null)
							{
								if (!enumerable.Contains(item))
								{
									item.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item.tp, pQbes.lang);
									item.cfm = ((item.cfm == "9999-12-31 23:59:59") ? "" : item.cfm);
									item.rtn = ((item.rtn == "9999-12-31 23:59:59") ? "" : item.rtn);
									if (item.cfm == "" && item.rtn == "")
									{
										item.kid = "ack";
									}
									else if (item.cfm == "" && item.rtn != "")
									{
										item.kid = "rtn";
									}
									else if (item.cfm != "" && item.rtn == "")
									{
										item.kid = "cfm";
									}
									list.Add(item);
								}
							}
							else
							{
								item.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item.tp, pQbes.lang);
								item.cfm = ((item.cfm == "9999-12-31 23:59:59") ? "" : item.cfm);
								item.rtn = ((item.rtn == "9999-12-31 23:59:59") ? "" : item.rtn);
								if (item.cfm == "" && item.rtn == "")
								{
									item.kid = "ack";
								}
								else if (item.cfm == "" && item.rtn != "")
								{
									item.kid = "rtn";
								}
								else if (item.cfm != "" && item.rtn == "")
								{
									item.kid = "cfm";
								}
								list.Add(item);
							}
						}
					}
					enumerable = list.OrderByDescending((DIAE_astMapModel a) => a.ack).AsEnumerable();
				}
			}
			else
			{
				val = new DIAE_astQbeModel();
				((GenericQbeModel)val).OrderBy = "a.ack desc";
				val.hiers = pQbes.hiers;
				enumerable2 = DIAE_astSQLRepository.GetCollectionby(val, pQbes.lang, out pTotal);
				foreach (DIAE_astMapModel item2 in enumerable2)
				{
					item2.tpnm = DataHandlerCommon._GetXMLNode("Event_Alm.htm.xml", "Lev" + item2.tp, pQbes.lang);
					item2.cfm = ((item2.cfm == "9999-12-31 23:59:59") ? "" : item2.cfm);
					item2.rtn = ((item2.rtn == "9999-12-31 23:59:59") ? "" : item2.rtn);
					if (item2.cfm == "" && item2.rtn == "")
					{
						item2.kid = "ack";
					}
					else if (item2.cfm == "" && item2.rtn != "")
					{
						item2.kid = "rtn";
					}
					else if (item2.cfm != "" && item2.rtn == "")
					{
						item2.kid = "cfm";
					}
					list.Add(item2);
				}
				enumerable = list.AsEnumerable();
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(enumerable);
		return convertSuccessJson(jsonFormat);
	}

	public HttpResponseMessage Post(int ahid, string unm)
	{
		if (ahid == 0)
		{
			return convertFailJson("fail");
		}
		string pUnm = DataHandlerCommon.tokenToUser(((ApiController)this).Request.Headers.Authorization.Parameter);
		MessageModel val = DIAE_astSQLRepository.Confirm(ahid, pUnm, DaoConst.KidValue);
		if (val.IsCompleted)
		{
			DIAE_astMapModel val2 = DIAE_astSQLRepository.GetObject(ahid, DaoConst.KidValue);
			string cfm = val2.cfm;
			val.MessagesDesc = "";
			if (val2.cfm == "" && val2.rtn == "")
			{
				val.MessagesDesc = "ack";
			}
			else if (val2.cfm == "" && val2.rtn != "")
			{
				val.MessagesDesc = "rtn";
			}
			else if (val2.cfm != "" && val2.rtn == "")
			{
				val.MessagesDesc = "cfm";
			}
			val.MessagesDesc += cfm;
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAll()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		DIAE_alarmgroupQbeModel val = new DIAE_alarmgroupQbeModel();
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_alarmgroupSQLRepository.GetCollection(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetAlarm([FromUri] int tid)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_almSQLRepository.GetObject(tid, DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetList()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DIAE_alarmgroupQbeModel val = new DIAE_alarmgroupQbeModel();
		int pTotal = 0;
		((GenericQbeModel)val).OrderBy = "name";
		IEnumerable<DIAE_alarmgroupMapModel> collectionby = DIAE_alarmgroupSQLRepository.GetCollectionby(val, out pTotal);
		IEnumerable<ComboItemModel<int, string>> enumerable = null;
		enumerable = ((collectionby == null) ? new List<ComboItemModel<int, string>>().AsEnumerable() : collectionby.Select((DIAE_alarmgroupMapModel a) => new ComboItemModel<int, string>
		{
			Value = a.agid,
			Text = a.name
		}));
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(enumerable);
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage getTagListByHier([FromBody] resultModel tagObj)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		if (tagObj == null)
		{
			return convertFailJson("fail");
		}
		int pTotal = 0;
		List<short> tag_Hiers = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
			{
				hier_id = tagObj.hier_id,
				OrderBy = "name"
			}, out pTotal).ToList())
			select a.hier_id).ToList();
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
		val.Tag_Hiers = tag_Hiers;
		val.Tag_Category = tagObj.tagType.ToUpper();
		if (tagObj.tagType.ToUpper() == "SCRIPT")
		{
			val.Tag_Eqid = 0;
		}
		IList<DIAE_tagViewMapModel> list = new List<DIAE_tagViewMapModel>();
		DIAE_tagViewMapModel val2 = new DIAE_tagViewMapModel();
		using (List<string>.Enumerator enumerator = tagObj.alarms.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string almType = (val.Tag_Alarm = enumerator.Current);
				foreach (DIAE_devicetagMapModel item in DIAE_tagSQLRepository.GetDeviceTagCollection(val))
				{
					val2 = new DIAE_tagViewMapModel();
					((DIAE_devicetagMapModel)val2).eid = item.eid;
					((DIAE_devicetagMapModel)val2).eqnm = item.eqnm;
					((DIAE_devicetagMapModel)val2).tid = item.tid;
					((DIAE_devicetagMapModel)val2).tagnm = item.tagnm;
					val2.almDisplay = DataHandlerCommon.getAlmDisplay(almType);
					list.Add(val2);
				}
			}
		}
		list = (from a in list
			orderby ((DIAE_devicetagMapModel)a).eqnm, ((DIAE_devicetagMapModel)a).tagnm
			select a).ToList();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(list);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage getTagListbyAG([FromUri] int agid, int eid)
	{
		if (agid != 0 && eid != 0)
		{
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_alarmgroupSQLRepository.GetTagList(agid, eid));
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpGet]
	public HttpResponseMessage getEQListbyAG([FromUri] int agid)
	{
		if (agid == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_alarmgroupSQLRepository.GetEQList(agid));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetTotalAE()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_astSQLRepository.GetTotalAE());
		return convertSuccessJson(jsonFormat);
	}
}
