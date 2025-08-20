using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using API;
using DiaConst;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class DataExchangeController : DiaApiBase
{
	private string errMsgTemplate = "[DiaInquiry - {0}] Invalid Json String";

	private string errMsgTemplate1 = "[DiaInquiry - {0}] Invalid Values";

	public HttpResponseMessage Get()
	{
		return GetCurrentTime();
	}

	[HttpPost]
	[ActionName("GetCarbonValues")]
	public HttpResponseMessage GetCarbonValuesFromBody([FromBody] DIAEnergieCarbonWS model)
	{
		new HttpResponseMessage(HttpStatusCode.BadRequest);
		try
		{
			string text = "";
			if (model == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate, "GetCarbonValues"))
				};
			}
			if (string.IsNullOrEmpty(model.Type))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues - Type"))
				};
			}
			if (model.carbonId == 0)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues - carbonId"))
				};
			}
			if (DIAE_carbonSQLRepository.getObject(model.carbonId) == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues - carbonId"))
				};
			}
			string[] array = ((model.id == null) ? new string[0] : model.id.Split(','));
			if (model.Type.ToLower().StartsWith("realtime"))
			{
				model.Type = "realtime";
			}
			if (model.Type.ToLower() != "realtime")
			{
				if (string.IsNullOrEmpty(model.id))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues - id"))
					};
				}
				if (string.IsNullOrEmpty(model.StartTime) || string.IsNullOrEmpty(model.EndTime))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues-Time"))
					};
				}
				DateTime result = DateTime.Now;
				DateTime result2 = DateTime.Now;
				if (!DateTime.TryParse(model.StartTime, out result))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-StartTime"))
					};
				}
				if (!DateTime.TryParse(model.EndTime, out result2))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-EndTime"))
					};
				}
				if (result > result2)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-Time"))
					};
				}
				List<string> list = new List<string>();
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (text2 != "" && !list.Contains(text2))
					{
						list.Add(text2);
					}
				}
				if (list.Count == 0)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetCarbonValues - id"))
					};
				}
				text = GetDataWithCarbon(array, model);
			}
			else
			{
				text = GetDataWithCarbon(array, model);
			}
			return convertSuccessJson(text);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	[ActionName("GetValues")]
	public HttpResponseMessage GetValues([FromUri] DIAEnergieWS model)
	{
		new HttpResponseMessage(HttpStatusCode.BadRequest);
		try
		{
			string text = "";
			if (model == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate, "GetValues"))
				};
			}
			if (model.Type == "")
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues-Type"))
				};
			}
			string[] tids = ((model.id == null) ? new string[0] : model.id.Split(','));
			if (model.Type.ToLower().StartsWith("realtime"))
			{
				model.Type = "realtime";
			}
			if (model.Type != "realtime")
			{
				if (string.IsNullOrEmpty(model.StartTime) || string.IsNullOrEmpty(model.EndTime))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues-Time"))
					};
				}
				DateTime result = DateTime.Now;
				DateTime result2 = DateTime.Now;
				if (!DateTime.TryParse(model.StartTime, out result))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-StartTime"))
					};
				}
				if (!DateTime.TryParse(model.EndTime, out result2))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-EndTime"))
					};
				}
				if (result > result2)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-Time"))
					};
				}
				text = GetData(tids, model);
			}
			else
			{
				text = GetData(tids, model);
			}
			return convertSuccessJson(text);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	[ActionName("GetValues")]
	public HttpResponseMessage GetValuesFromBody([FromBody] DIAEnergieWS model)
	{
		new HttpResponseMessage(HttpStatusCode.BadRequest);
		try
		{
			string text = "";
			if (model == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate, "GetValues"))
				};
			}
			if (string.IsNullOrEmpty(model.Type))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - Type"))
				};
			}
			string[] array = ((model.id == null) ? new string[0] : model.id.Split(','));
			if (model.Type.ToLower().StartsWith("realtime"))
			{
				model.Type = "realtime";
			}
			if (model.Type.ToLower() != "realtime")
			{
				if (string.IsNullOrEmpty(model.id))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - id"))
					};
				}
				if (string.IsNullOrEmpty(model.StartTime) || string.IsNullOrEmpty(model.EndTime))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues-Time"))
					};
				}
				DateTime result = DateTime.Now;
				DateTime result2 = DateTime.Now;
				if (!DateTime.TryParse(model.StartTime, out result))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-StartTime"))
					};
				}
				if (!DateTime.TryParse(model.EndTime, out result2))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-EndTime"))
					};
				}
				if (result > result2)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-Time"))
					};
				}
				List<string> list = new List<string>();
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (text2 != "" && !list.Contains(text2))
					{
						list.Add(text2);
					}
				}
				if (list.Count == 0)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - id"))
					};
				}
				text = GetData(array, model);
			}
			else
			{
				text = GetData(array, model);
			}
			return convertSuccessJson(text);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	[ActionName("GetDeviceValues")]
	public HttpResponseMessage GetDeviceValues([FromUri] DIAEnergieWS model)
	{
		new HttpResponseMessage(HttpStatusCode.BadRequest);
		try
		{
			if (model == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate, "GetDeviceValues"))
				};
			}
			if (string.IsNullOrEmpty(model.Type))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - Type"))
				};
			}
			if (string.IsNullOrEmpty(model.id))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - id"))
				};
			}
			if (model.Type != "realtime")
			{
				if (string.IsNullOrEmpty(model.StartTime) || string.IsNullOrEmpty(model.EndTime))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues-Time"))
					};
				}
				DateTime result = DateTime.Now;
				DateTime result2 = DateTime.Now;
				if (!DateTime.TryParse(model.StartTime, out result))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-StartTime"))
					};
				}
				if (!DateTime.TryParse(model.EndTime, out result2))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-EndTime"))
					};
				}
				if (result > result2)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-Time"))
					};
				}
			}
			string[] eids = ((model.id == null) ? new string[0] : model.id.Split(','));
			string[] tidsFromEidArray = GetTidsFromEidArray(eids);
			string data = GetData(tidsFromEidArray, model);
			return convertSuccessJson(data);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	[ActionName("GetDeviceValues")]
	public HttpResponseMessage GetDeviceValuesFromBody([FromBody] DIAEnergieWS model)
	{
		new HttpResponseMessage(HttpStatusCode.BadRequest);
		try
		{
			if (model == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate, "GetDeviceValues"))
				};
			}
			if (string.IsNullOrEmpty(model.Type))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - Type"))
				};
			}
			if (string.IsNullOrEmpty(model.id))
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent(string.Format(errMsgTemplate1, "GetValues - id"))
				};
			}
			if (model.Type != "realtime")
			{
				if (string.IsNullOrEmpty(model.StartTime) || string.IsNullOrEmpty(model.EndTime))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate1, "GetValues-Time"))
					};
				}
				DateTime result = DateTime.Now;
				DateTime result2 = DateTime.Now;
				if (!DateTime.TryParse(model.StartTime, out result))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-StartTime"))
					};
				}
				if (!DateTime.TryParse(model.EndTime, out result2))
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-EndTime"))
					};
				}
				if (result > result2)
				{
					return new HttpResponseMessage(HttpStatusCode.BadRequest)
					{
						Content = new StringContent(string.Format(errMsgTemplate, "GetValues-Time"))
					};
				}
			}
			string[] eids = ((model.id == null) ? new string[0] : model.id.Split(','));
			string[] tidsFromEidArray = GetTidsFromEidArray(eids);
			string data = GetData(tidsFromEidArray, model);
			return convertSuccessJson(data);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetTids(string path)
	{
		try
		{
			List<string[]> list = new List<string[]>();
			string[] array = path.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (array2.Length == 2)
				{
					list.Add(new string[2]
					{
						array2[0],
						array2[1]
					});
				}
			}
			if (list.Count == 0)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest);
			}
			string jsonFormat = JsonConvert.SerializeObject((object)DIAE_tagSQLRepository.GetEqTagByEqAndTagNames(list));
			return convertSuccessJson(jsonFormat);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return new HttpResponseMessage(HttpStatusCode.InternalServerError)
			{
				Content = new StringContent(ex.Message)
			};
		}
	}

	[HttpGet]
	public HttpResponseMessage GetWorkDays(DateTime start, DateTime end, short hierarchyCalendarId)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		try
		{
			if (end <= start)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent("The end date cannot be less then or equal to the start date.")
				};
			}
			int num = Convert.ToInt32((end - start).TotalDays) + 1;
			int pTotal = 0;
			if (DIAE_hd_cldSQLRepository.GetObject(hierarchyCalendarId) == null)
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest)
				{
					Content = new StringContent("The calendar id is not existed.")
				};
			}
			int num2 = (from h in DIAE_hdSQLRepository.GetCollectionby(new DIAE_hdQbeModel
				{
					s_time = start.ToString("yyyy-MM-dd"),
					e_time = end.ToString("yyyy-MM-dd"),
					id_cld = hierarchyCalendarId
				}, out pTotal)
				group h by h.ts).Count();
			string jsonFormat = JsonConvert.SerializeObject((object)new
			{
				days = num - num2
			});
			return convertSuccessJson(jsonFormat);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return new HttpResponseMessage(HttpStatusCode.InternalServerError)
			{
				Content = new StringContent(ex.Message)
			};
		}
	}

	[HttpPost]
	[ActionName("WriteTag")]
	[ApiBasicAuthenticationFilter(3, 1)]
	public HttpResponseMessage WriteTag([FromBody] WriteTagModel tagValue)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0087: Expected O, but got Unknown
		string text = "0";
		if (tagValue.tid != 0)
		{
			DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
			API val2 = new API();
			if (val != null)
			{
				string text2 = DataHandlerCommon.aesEncryptBase64($"{tagValue.tid};{tagValue.value.ToString()}", val.vl);
				text = val2.CommandDCS(text2).ToString();
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
		{
			IsCompleted = (text == "0")
		});
		return convertSuccessJson(jsonFormat);
	}

	private string[] GetTidsFromEidArray(string[] eids)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		List<string> list = new List<string>();
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
		int result = 0;
		int pTotal = 0;
		for (int i = 0; i < eids.Length; i++)
		{
			if (!int.TryParse(eids[i], out result) && !(currentKid != ""))
			{
				continue;
			}
			val.Tag_Eqid = result;
			val.Tag_Kid = currentKid;
			val.Tag_Del = "0";
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val, out pTotal);
			if (collectionby == null)
			{
				continue;
			}
			foreach (DIAE_TAGMapModel item in collectionby)
			{
				pTotal = ((item.Tag_Tp == "Visual") ? Convert.ToInt32(item.Tag_Reg) : item.Tag_id);
				list.Add(pTotal.ToString());
			}
		}
		return list.ToArray();
	}

	private string GetData(string[] tids, DIAEnergieWS model)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected O, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		string text = "{}";
		string text2 = model.Type.ToLower();
		JArray val2;
		if (text2 == "realtime")
		{
			ChartParameterModel val = new ChartParameterModel();
			int result = 0;
			val2 = new JArray();
			for (int i = 0; i < tids.Length; i++)
			{
				if (int.TryParse(tids[i], out result) || currentKid != "")
				{
					DIAE_TAGMapModel pTag = DIAE_tagSQLRepository.GetObject(result, currentKid);
					val = new ChartParameterModel();
					val.ChartDeviceID = currentKid;
					val.ChartType = "text";
					val.ChartDataType = "RLT";
					val.ChartDataBaseType = DataHandlerCommon.GetDBType();
					val.ChartConnectionString = DaoConst.ConnString;
					ChartModel val3 = DIAE_udService._GetChartData(pTag, val);
					JObject val4 = new JObject();
					((JContainer)val4).Add((object)new JProperty("key", (object)tids[i]));
					((JContainer)val4).Add((object)new JProperty("value", (object)val3.SeriesValue.ToString()));
					((JContainer)val4).Add((object)new JProperty("status", (object)val3.SeriesStatus));
					val2.Add((JToken)(object)val4);
				}
			}
			return ((object)val2).ToString();
		}
		switch (model.Type.ToLower())
		{
		case "year":
			model.Type = "Y";
			break;
		case "week":
			model.Type = "W";
			break;
		case "month":
			model.Type = "M";
			break;
		case "day":
			model.Type = "D";
			break;
		case "hour":
			model.Type = "HR";
			break;
		case "minute":
			model.Type = "MT";
			break;
		}
		val2 = new JArray();
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(model.StartTime), Convert.ToDateTime(model.EndTime), model.Type.ToUpper());
		for (int j = 0; j < tids.Length; j++)
		{
			diaQryCondObj.AddKid(currentKid);
			diaQryCondObj.AddType("tag");
			diaQryCondObj.AddEq("");
			diaQryCondObj.AddTag(tids[j]);
			diaQryCondObj.AddName("");
			diaQryCondObj.AddShift(0);
		}
		text = new DiaAM().GetHisByCondition(diaQryCondObj);
		JObject val5 = (JObject)JsonConvert.DeserializeObject(text);
		for (int k = 0; k < tids.Length; k++)
		{
			for (int l = 0; l < ((IEnumerable<JToken>)val5["chartinfo"][(object)k][(object)"data"]).Count(); l++)
			{
				if (val5["chartinfo"][(object)k][(object)"data"][(object)l] != null)
				{
					string[] array = ((object)val5["chartinfo"][(object)k][(object)"data"][(object)l]).ToString().Split(',');
					if (array.Length == 2)
					{
						JObject val6 = new JObject();
						((JContainer)val6).Add((object)new JProperty("key", (object)tids[k]));
						((JContainer)val6).Add((object)new JProperty("ts", (object)array[0]));
						((JContainer)val6).Add((object)new JProperty("value", (object)array[1]));
						val2.Add((JToken)(object)val6);
					}
				}
			}
		}
		return ((object)val2).ToString();
	}

	private string GetDataWithCarbon(string[] tids, DIAEnergieCarbonWS model)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected O, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		string text = "{}";
		string text2 = model.Type.ToLower();
		JArray val2;
		if (text2 == "realtime")
		{
			ChartParameterModel val = new ChartParameterModel();
			int result = 0;
			val2 = new JArray();
			for (int i = 0; i < tids.Length; i++)
			{
				if (int.TryParse(tids[i], out result) || currentKid != "")
				{
					DIAE_TAGMapModel pTag = DIAE_tagSQLRepository.GetObject(result, currentKid);
					val = new ChartParameterModel();
					val.ChartDeviceID = currentKid;
					val.ChartType = "text";
					val.ChartDataType = "RLT";
					val.ChartDataBaseType = DataHandlerCommon.GetDBType();
					val.ChartConnectionString = DaoConst.ConnString;
					UDCarbonMapModel val3 = new UDCarbonMapModel();
					val3.carbonId = model.carbonId;
					val3.carbonEnable = 1;
					val.ChartCarbon = DataHandlerCommon.ConvertToJsonString(val3);
					ChartModel val4 = DIAE_udService._GetChartData(pTag, val);
					JObject val5 = new JObject();
					((JContainer)val5).Add((object)new JProperty("key", (object)tids[i]));
					((JContainer)val5).Add((object)new JProperty("value", (object)val4.SeriesValue.ToString()));
					((JContainer)val5).Add((object)new JProperty("status", (object)val4.SeriesStatus));
					val2.Add((JToken)(object)val5);
				}
			}
			return ((object)val2).ToString();
		}
		switch (model.Type.ToLower())
		{
		case "year":
			model.Type = "Y";
			break;
		case "week":
			model.Type = "W";
			break;
		case "month":
			model.Type = "M";
			break;
		case "day":
			model.Type = "D";
			break;
		case "hour":
			model.Type = "HR";
			break;
		case "minute":
			model.Type = "MT";
			break;
		}
		val2 = new JArray();
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(model.StartTime), Convert.ToDateTime(model.EndTime), model.Type.ToUpper());
		for (int j = 0; j < tids.Length; j++)
		{
			diaQryCondObj.AddKid(currentKid);
			diaQryCondObj.AddType("tag");
			diaQryCondObj.AddEq("");
			diaQryCondObj.AddTag(tids[j]);
			diaQryCondObj.AddName("");
			diaQryCondObj.AddShift(0);
			diaQryCondObj.AddEcc(model.carbonId);
		}
		text = new DiaAM().GetHisByCondition(diaQryCondObj);
		JObject val6 = (JObject)JsonConvert.DeserializeObject(text);
		for (int k = 0; k < tids.Length; k++)
		{
			for (int l = 0; l < ((IEnumerable<JToken>)val6["chartinfo"][(object)k][(object)"data"]).Count(); l++)
			{
				if (val6["chartinfo"][(object)k][(object)"data"][(object)l] != null)
				{
					string[] array = ((object)val6["chartinfo"][(object)k][(object)"data"][(object)l]).ToString().Split(',');
					if (array.Length == 2)
					{
						JObject val7 = new JObject();
						((JContainer)val7).Add((object)new JProperty("key", (object)tids[k]));
						((JContainer)val7).Add((object)new JProperty("ts", (object)array[0]));
						((JContainer)val7).Add((object)new JProperty("value", (object)array[1]));
						val2.Add((JToken)(object)val7);
					}
				}
			}
		}
		return ((object)val2).ToString();
	}
}
