using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.QueryModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

public class DiaInquiryController : DiaApiBase
{
	private string errMsgTemplate = "[DiaInquiry - {0}] Invalid Json String";

	private readonly DIAE_udService _udService;

	public DiaInquiryController()
	{
		_udService = new DIAE_udService();
	}

	public HttpResponseMessage Get()
	{
		return GetCurrentTime();
	}

	[HttpPost]
	public HttpResponseMessage PostCalcTagList([FromBody] ChartTagHierModel model)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		try
		{
			if (model == null)
			{
				return convertFailJson("[DiaInquiry - PostCalcTagList] Invalid Json String");
			}
			DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
			{
				Tag_Kid = currentKid,
				Tag_Hiers = model.hiers,
				OrderBy = "tagnm",
				Tag_Search = "1"
			};
			if (model.type != null)
			{
				val.Tag_Tp = model.type;
			}
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val, out pTotal);
			if (collectionby == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<string> itlList = new OverallStdRules().GetItlTagsTypeColl();
			IEnumerable<ComboItemModel<int, string>> pValue = from a in collectionby
				where itlList.IndexOf(a.Tag_Tp.ToUpper()) > -1
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	public HttpResponseMessage GetCalcTagList(string para1, string para2 = "", string type = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		try
		{
			if (para2.Trim().Length == 0)
			{
				para2 = currentKid;
			}
			DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
			val.Tag_Kid = para2;
			val.Tag_Hiers = Array.ConvertAll(para1.Split(','), short.Parse).ToList();
			((GenericQbeModel)val).OrderBy = "tagnm";
			val.Tag_Search = "1";
			DIAE_TAGQbeModel val2 = val;
			if (type != null)
			{
				val2.Tag_Tp = type;
			}
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val2, out pTotal);
			if (collectionby == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<string> itlList = new OverallStdRules().GetItlTagsTypeColl();
			IEnumerable<ComboItemModel<int, string>> pValue = from a in collectionby
				where itlList.IndexOf(a.Tag_Tp.ToUpper()) > -1
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage PostCalcTagListbyModel([FromBody] DiaQueryParaModel para)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		try
		{
			if (para.para2.Trim().Length == 0)
			{
				para.para2 = currentKid;
			}
			DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
			val.Tag_Kid = para.para2;
			val.Tag_Hiers = Array.ConvertAll(para.para1.Split(','), short.Parse).ToList();
			((GenericQbeModel)val).OrderBy = "tagnm";
			val.Tag_Search = "1";
			DIAE_TAGQbeModel val2 = val;
			if (para.type != null)
			{
				val2.Tag_Tp = para.type;
			}
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val2, out pTotal);
			if (collectionby == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<string> itlList = new OverallStdRules().GetItlTagsTypeColl();
			IEnumerable<ComboItemModel<int, string>> pValue = from a in collectionby
				where itlList.IndexOf(a.Tag_Tp.ToUpper()) > -1
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetQueryData([FromBody] DiaQueryConditionModel model)
	{
		try
		{
			if (model == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "GetQueryData"));
			}
			DiaQryCondObj qobj = new DiaQryCondObj(Convert.ToDateTime(model.START), Convert.ToDateTime(model.END), model.INTERVAL.ToUpper());
			string text = "FB,TAG,FAC,CATE,HIER,INPUT";
			string[] tYPE = model.TYPE;
			int num = 0;
			while (true)
			{
				if (num < tYPE.Length)
				{
					string text2 = tYPE[num];
					if (text.Contains(text2.ToUpper()))
					{
						qobj.AddType(text2);
						num++;
						continue;
					}
					throw new Exception(string.Format(errMsgTemplate, "GetQueryData-Type Error"));
				}
				tYPE = model.KID;
				for (num = 0; num < tYPE.Length; num++)
				{
					qobj.AddKid(currentKid);
				}
				int result = 0;
				int result2 = 0;
				int result3 = 0;
				tYPE = model.EQSRC;
				num = 0;
				while (true)
				{
					if (num < tYPE.Length)
					{
						string text3 = tYPE[num];
						if (int.TryParse(text3, out result))
						{
							qobj.AddEq(text3);
							num++;
							continue;
						}
						throw new Exception(string.Format(errMsgTemplate, "GetQueryData-EQSRC Error"));
					}
					tYPE = model.TAGSRC;
					num = 0;
					while (true)
					{
						if (num < tYPE.Length)
						{
							string text4 = tYPE[num];
							if (int.TryParse(text4, out result2))
							{
								qobj.AddTag(text4);
								num++;
								continue;
							}
							throw new Exception(string.Format(errMsgTemplate, "GetQueryData-TAGSRC Error"));
						}
						if (model.CARBONSRC != null)
						{
							tYPE = model.CARBONSRC;
							for (num = 0; num < tYPE.Length; num++)
							{
								if (int.TryParse(tYPE[num], out result3))
								{
									qobj.AddEcc(result3);
									continue;
								}
								throw new Exception(string.Format(errMsgTemplate, "GetQueryData-CARBONSRC Error"));
							}
						}
						model.SHOWNAME.ToList().ForEach(delegate(string nm)
						{
							qobj.AddName(nm ?? "");
						});
						for (int num2 = 0; num2 < model.TYPE.Length; num2++)
						{
							int sht = 0;
							if (model.TYPE[num2] == "FB")
							{
								DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(model.TAGSRC[num2]), currentKid);
								if (val != null)
								{
									sht = Convert.ToInt32(val.Tag_It);
								}
							}
							qobj.AddShift(sht);
						}
						break;
					}
					break;
				}
				break;
			}
			return convertSuccessJson(new DiaAM().GetHisByCondition(qobj));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetQueryEbillData([FromBody] DiaQueryEbillConditionModel model)
	{
		try
		{
			if (model == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "GetQueryEbillData"));
			}
			List<string> list = new List<string>();
			list.Add(string.IsNullOrEmpty(model.KID) ? currentKid : model.KID);
			list.Add(model.TYPE);
			list.Add(model.EQSRC);
			list.Add(model.KWHSRC);
			list.Add(model.SHOWNAME);
			list.Add(model.PFSRC);
			string eBillInfoByCondition = new DiaAM().GetEBillInfoByCondition(list, model.START, model.END, model.EBTYPE, model.VOLTYPE, model.INTERVAL);
			return convertSuccessJson(eBillInfoByCondition);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetPwrConsTagList([FromBody] DIAE_TAGQbeModel qbeModel)
	{
		try
		{
			if (qbeModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "GetPwrConsTagList"));
			}
			if (string.IsNullOrEmpty(qbeModel.Tag_Kid))
			{
				qbeModel.Tag_Kid = currentKid;
			}
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(qbeModel, out pTotal);
			if (collectionby == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<DIAE_TAGMapModel> list = null;
			if (collectionby.Count() > 0)
			{
				list = collectionby.ToList();
				foreach (DIAE_TAGMapModel item in list)
				{
					if (!("VISUAL" != item.Tag_Tp.ToUpper()))
					{
						DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(int.Parse(item.Tag_Reg), item.Tag_Kid);
						item.Tag_Unit = val.Tag_Unit;
					}
				}
			}
			if (list == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<string> uSet = new OverallStdRules().GetPwrConsRelUnitColl();
			IEnumerable<ComboItemModel<int, string>> pValue = from a in list
				where uSet.Any((string un) => un.Equals(a.Tag_Unit, StringComparison.OrdinalIgnoreCase))
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetTagListByUnit([FromBody] DIAE_TAGQbeModel qbeModel)
	{
		try
		{
			if (qbeModel == null)
			{
				throw new Exception(string.Format(errMsgTemplate, "GetTagListByUnit"));
			}
			if (string.IsNullOrEmpty(qbeModel.Tag_Kid))
			{
				qbeModel.Tag_Kid = currentKid;
			}
			int pTotal = 0;
			string realUnit = qbeModel.Tag_Unit;
			qbeModel.Tag_Unit = "";
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(qbeModel, out pTotal);
			if (collectionby == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			List<DIAE_TAGMapModel> list = null;
			if (collectionby.Count() > 0)
			{
				list = collectionby.ToList();
				foreach (DIAE_TAGMapModel item in list)
				{
					if (!("VISUAL" != item.Tag_Tp.ToUpper()))
					{
						DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(int.Parse(item.Tag_Reg), item.Tag_Kid);
						item.Tag_Unit = val.Tag_Unit;
					}
				}
			}
			if (list == null)
			{
				return convertSuccessJson(defaultEmptyArray);
			}
			IEnumerable<ComboItemModel<int, string>> pValue = from a in list
				where a.Tag_Unit.Equals(realUnit, StringComparison.OrdinalIgnoreCase)
				select new ComboItemModel<int, string>
				{
					Text = $"{a.Tag_Name} ({a.Tag_Unit})",
					Value = a.Tag_id
				};
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(pValue));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetDemandAnalysisData([FromBody] DIAE_DmdAnalysisQbeModel model)
	{
		if (model == null)
		{
			throw new Exception("[DiaInquiry - GetDemandAnalysisData] Invalid Json String");
		}
		int result = 0;
		if (!int.TryParse(model.TagId, out result))
		{
			throw new Exception("[DiaInquiry - GetDemandAnalysisData] Invalid TagId");
		}
		try
		{
			if (string.IsNullOrEmpty(model.KID))
			{
				model.KID = currentKid;
			}
			else if (model.KID != currentKid)
			{
				throw new Exception("[DiaInquiry - GetDemandAnalysisData] Invalid KID");
			}
			if (!new string[4] { "15m", "H", "D", "M" }.Contains(model.Period))
			{
				throw new Exception("[DiaInquiry - GetDemandAnalysisData] Invalid Period");
			}
			string subtitle = string.Empty;
			int contract_value = 0;
			string demandAnalysisByCondition = new DiaAM().GetDemandAnalysisByCondition(model.StartDate.ToString(), model.EndDate.ToString(), model.Period, model.KID, model.TagId, ref subtitle, ref contract_value);
			return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(demandAnalysisByCondition));
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetMiscMultiBlineData([FromBody] DIAE_udQbeModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetMiscMultiBlineData] Invalid Json String");
		}
		try
		{
			JArray miscMultiBlineData = _udService.GetMiscMultiBlineData(qbe);
			return GetSucceHttpResponseMessage<JArray>(miscMultiBlineData);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetCO2Data([FromBody] DIAE_udQbeModel qbe)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetCO2Data] Invalid Json String");
		}
		int result = 0;
		DIAE_TAGMapModel val = new DIAE_TAGMapModel();
		if (int.TryParse(qbe.tid, out result))
		{
			val = DIAE_tagSQLRepository.GetObject(result, DaoConst.KidValue);
		}
		try
		{
			JObject val2 = new JObject();
			if (val.Tag_id != 0)
			{
				ChartParameterModel val3 = new ChartParameterModel();
				val3.ChartHid = qbe.hid;
				val3.ChartDataType = "RLT";
				val3.ChartDeviceID = DaoConst.KidValue;
				val3.ChartConnectionString = DaoConst.ConnString;
				val3.ChartType = "text";
				val3.ChartDataBaseType = DataHandlerCommon.GetDBType();
				val3.ChartCarbon = ((qbe.maphtml == "") ? null : qbe.maphtml);
				string text = "";
				short num = 0;
				if (!string.IsNullOrEmpty(val.Tag_Tp))
				{
					if (val.Tag_Tp.ToLower() != "string")
					{
						ChartModel obj = DIAE_udService._GetChartData(val, val3);
						text = obj.SeriesValue.ToString();
						num = obj.SeriesStatus;
					}
					else
					{
						text = DIAE_MsgSQLRepository.GetObject(val.Tag_id).msg;
						num = 2;
					}
					val2 = new JObject();
					((JContainer)val2).Add((object)new JProperty("DataVal", (object)text));
					((JContainer)val2).Add((object)new JProperty("DataSc", (object)((val != null) ? val.Tag_Decimal : 0)));
					((JContainer)val2).Add((object)new JProperty("DataSt", (object)num));
				}
				else
				{
					val2 = new JObject();
					((JContainer)val2).Add((object)new JProperty("DataVal", (object)0));
					((JContainer)val2).Add((object)new JProperty("DataSc", (object)0));
					((JContainer)val2).Add((object)new JProperty("DataSt", (object)2));
				}
			}
			else
			{
				val2 = new JObject();
				((JContainer)val2).Add((object)new JProperty("DataVal", (object)0));
				((JContainer)val2).Add((object)new JProperty("DataSc", (object)0));
				((JContainer)val2).Add((object)new JProperty("DataSt", (object)2));
			}
			return GetSucceHttpResponseMessage(DataHandlerCommon.ConvertToJsonString(val2));
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetMultiItemComparisonData([FromBody] DIAE_udQbeModel qbe)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetMultiSeriesChartData] Invalid Json String");
		}
		ChartParameterModel val = new ChartParameterModel();
		val.ChartDropDownid = qbe.groupId;
		val.ChartHid = qbe.hid;
		val.ChartDeviceID = DaoConst.KidValue;
		val.ChartConnectionString = DaoConst.ConnString;
		val.ChartDataType = qbe.dtype;
		val.ChartClass = qbe.ddtype;
		try
		{
			JArray multiItemResult = _udService.GetMultiItemResult(val);
			return GetSucceHttpResponseMessage<JArray>(multiItemResult);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetTWBillData([FromBody] DiaQueryTWBillConditionModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetTWBillData] Invalid Json String");
		}
		try
		{
			int num = 0;
			string item = "";
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			if (qbe.Tid != 0)
			{
				DIAE_shifttagMapModel val = DIAE_tagSQLRepository.GetObject(qbe.Tid);
				num = ((val != null) ? val.eid : 0);
				if (num != 0)
				{
					DIAE_EQMapModel eQObject = DIAE_eqSQLRepository.GetEQObject(num, DaoConst.KidValue);
					item = ((eQObject != null) ? eQObject.Eq_Name : "");
				}
			}
			list.Add(DaoConst.KidValue);
			list.Add("TAG");
			list.Add(num.ToString());
			list.Add(qbe.Tid.ToString());
			list.Add(item);
			list.Add(qbe.PFTid.ToString());
			list.Add(qbe.DemandTid.ToString());
			list.Add(qbe.CustomPF.ToString());
			list.Add((qbe.PFType == 0) ? "System" : "Custom");
			string eBillInfoByCondition = diaAM.GetEBillInfoByCondition(list, qbe.Start.ToString("yyyy-MM-dd HH:mm:ss"), qbe.End.ToString("yyyy-MM-dd HH:mm:ss"), qbe.EBType, qbe.VolType, "M");
			return GetSucceHttpResponseMessage(eBillInfoByCondition);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetCompSbyDMYData([FromBody] DIAE_udQbeModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetCompSbyDMYData] Invalid Json String");
		}
		try
		{
			JArray compSbyDMYData = _udService.GetCompSbyDMYData(qbe);
			return GetSucceHttpResponseMessage<JArray>(compSbyDMYData);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetCompMbyDMYData([FromBody] DIAE_udQbeModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetCompMbyDMYData] Invalid Json String");
		}
		try
		{
			JArray compMbyDMYData = _udService.GetCompMbyDMYData(qbe);
			return GetSucceHttpResponseMessage<JArray>(compMbyDMYData);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpPost]
	public HttpResponseMessage GetGaugeData([FromBody] DIAE_udQbeModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GetGaugeData] Invalid Json String");
		}
		try
		{
			JArray gaugeData = _udService.GetGaugeData(qbe);
			return GetSucceHttpResponseMessage<JArray>(gaugeData);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetEventListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		UIEventModel val = DataHandlerCommon.ConvertToJsonObject<UIEventModel>(details);
		IEnumerable<string> msgs = val.details.Select((UIEventDetailModel a) => a.tp);
		IEnumerable<DIAE_slogMapModel> enumerable = null;
		int pTotal = 0;
		new DIAE_slogQbeModel();
		enumerable = DIAE_slogSQLRepository.GetCollectionby(new DIAE_slogQbeModel
		{
			OrderBy = "a.ts desc",
			msgs = msgs,
			kid = DaoConst.KidValue
		}, val.lang, out pTotal);
		IEnumerable<DIAE_slogMapModel> source = enumerable.Select((DIAE_slogMapModel a) => a).Skip((current - 1) * rowCount).Take(rowCount);
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new UIEventRes<DIAE_slogMapModel>
		{
			current = current,
			rowCount = rowCount,
			total = enumerable.Count(),
			rows = new List<DIAE_slogMapModel>(),
			rows = source.ToList()
		});
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	public HttpResponseMessage GetTextRankListParameters(int current, int rowCount, string searchPhrase, string details)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		UITextRankModel val = DataHandlerCommon.ConvertToJsonObject<UITextRankModel>(details);
		if (val == null)
		{
			return convertFailJson("[DiaInquiry - GetTextRankListParameters] Invalid Json String");
		}
		ChartParameterModel val2 = new ChartParameterModel();
		val2.ChartHid = val.details.FirstOrDefault().hid;
		val2.ChartDeviceID = DaoConst.KidValue;
		val2.ChartConnectionString = DaoConst.ConnString;
		val2.ChartDataType = val.details.FirstOrDefault().dtype;
		val2.ChartClass = val.details.FirstOrDefault().ddtype;
		val2.ChartType = "column";
		string text = DataHandlerCommon.ConvertToJsonString(_udService.GetMultiItemResult(val2));
		text = text.Substring(1, text.Length - 2);
		UITextRankPropertyModel val3 = DataHandlerCommon.ConvertToJsonObject<UITextRankPropertyModel>(text);
		UITextRankMapModel val4 = new UITextRankMapModel();
		IList<UITextRankMapModel> list = new List<UITextRankMapModel>();
		if (val3.category.Count() > 0)
		{
			int num = 1;
			foreach (UITextRankValueModel datum in val3.data)
			{
				val4 = new UITextRankMapModel();
				val4.ItemNo = num;
				val4.ItemName = datum.name;
				val4.ItemValue = datum.y;
				list.Add(val4);
				num++;
			}
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(new UITextRankRes<UITextRankMapModel>
		{
			current = current,
			rowCount = rowCount,
			total = list.Count(),
			rows = new List<UITextRankMapModel>(),
			rows = list.ToList()
		});
		return convertSuccessJson(jsonFormat);
	}

	[HttpPost]
	public HttpResponseMessage GeButtonCompareResult([FromBody] DIAE_buttonQbeModel qbe)
	{
		if (qbe == null)
		{
			return convertFailJson("[DiaInquiry - GeButtonCompareResult] Invalid Json String");
		}
		try
		{
			MessageModel giverObjs = _udService.GeButtonCompareResult(qbe);
			return GetSucceHttpResponseMessage<MessageModel>(giverObjs);
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	[HttpGet]
	public HttpResponseMessage GetMeterValues(int eid, string hid)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (eid == 0)
		{
			return convertFailJson("[DiaInquiry - GetMeterValues] Invalid Json String");
		}
		try
		{
			IEnumerable<ChartMeterViewModel> meterValues = _udService.GetMeterValues(eid);
			DIAE_udMapModel val = DIAE_udService.GetObject(hid);
			IList<ChartMeterViewModel> list = new List<ChartMeterViewModel>();
			if (val != null)
			{
				string[] array = val.maphtml.Split(';');
				if (array.Length > 6)
				{
					UIMeterPropModel val2 = DataHandlerCommon.ConvertToJsonObject<UIMeterPropModel>(array[6]);
					double result = 0.0;
					double result2 = 0.0;
					bool flag = false;
					if (val2 != null)
					{
						if (val2.enable == 1)
						{
							ChartParameterModel val3 = new ChartParameterModel();
							new DIAE_TAGMapModel();
							val3.ChartDeviceID = DaoConst.KidValue;
							val3.ChartType = "text";
							val3.ChartDataType = "RLT";
							val3.ChartDataBaseType = DataHandlerCommon.GetDBType();
							val3.ChartConnectionString = DaoConst.ConnString;
							new ChartModel();
							switch (val2.src1)
							{
							case "CT":
								result = val2.cons1;
								break;
							case "Tag":
							case "FB":
								if (double.TryParse(DIAE_udService._GetChartData(DIAE_tagSQLRepository.GetObject(val2.tag1, DaoConst.KidValue), val3).SeriesValue.ToString(), out result))
								{
								}
								break;
							}
							switch (val2.src2)
							{
							case "CT":
								result2 = val2.cons2;
								break;
							case "Tag":
							case "FB":
								if (double.TryParse(DIAE_udService._GetChartData(DIAE_tagSQLRepository.GetObject(val2.tag2, DaoConst.KidValue), val3).SeriesValue.ToString(), out result2))
								{
								}
								break;
							}
							switch (val2.op)
							{
							case "E":
								flag = result == result2;
								break;
							case "NE":
								flag = result != result2;
								break;
							case "LE":
								flag = result <= result2;
								break;
							case "L":
								flag = result < result2;
								break;
							case "GE":
								flag = result >= result2;
								break;
							case "G":
								flag = result > result2;
								break;
							}
							if (meterValues != null)
							{
								if (meterValues.Count() != 0)
								{
									foreach (ChartMeterViewModel item in meterValues)
									{
										item.dc = (flag ? 1 : 0);
										list.Add(item);
									}
								}
							}
							else
							{
								list = null;
							}
						}
						else
						{
							list = meterValues.ToList();
						}
					}
					else
					{
						list = meterValues.ToList();
					}
				}
				else
				{
					list = meterValues.ToList();
				}
			}
			else
			{
				list = meterValues.ToList();
			}
			return GetSucceHttpResponseMessage(list.AsEnumerable());
		}
		catch (Exception ex)
		{
			return convertFailJson(ex.Message);
		}
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
