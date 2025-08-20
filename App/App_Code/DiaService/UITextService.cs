using System;
using System.Collections.Generic;
using System.Linq;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class UITextService
{
	public ChartModel GetRLT(int tid, string kid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		ChartParameterModel val = new ChartParameterModel();
		DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(tid, kid);
		if (val2.Tag_Tp == "Visual")
		{
			val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val2.Tag_Reg), kid);
		}
		val = new ChartParameterModel();
		val.ChartDeviceID = kid;
		val.ChartType = "text";
		val.ChartDataType = "RLT";
		val.ChartDataBaseType = DataHandlerCommon.GetDBType();
		val.ChartConnectionString = DaoConst.ConnString;
		ChartModel val3 = new ChartModel();
		if (val2.Tag_Tp.ToLower() != "string")
		{
			val3 = DIAE_udService._GetChartData(val2, val);
			val3.DataVal = val3.SeriesValue.ToString();
			val3.DataSt = val3.SeriesStatus;
		}
		else
		{
			DIAE_msgMapModel val4 = DIAE_MsgSQLRepository.GetObject(val2.Tag_id);
			val3.DataVal = val4.msg;
			val3.DataSt = 2;
		}
		val3.DataSc = ((val2 != null) ? val2.Tag_Decimal : 0);
		return val3;
	}

	public ChartModel GetRLTWithCorVal(int tid, string kid, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		ChartParameterModel val = new ChartParameterModel();
		DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(tid, kid);
		if (val2.Tag_Tp == "Visual")
		{
			val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val2.Tag_Reg), kid);
		}
		val = new ChartParameterModel();
		val.ChartDeviceID = kid;
		val.ChartType = "text";
		val.ChartDataType = "RLT";
		val.ChartDataBaseType = DataHandlerCommon.GetDBType();
		val.ChartConnectionString = DaoConst.ConnString;
		val.ChartCarbon = carbons;
		ChartModel val3 = new ChartModel();
		if (val2.Tag_Tp.ToLower() != "string")
		{
			val3 = DIAE_udService._GetChartData(val2, val);
			val3.DataVal = val3.SeriesValue.ToString();
			val3.DataSt = val3.SeriesStatus;
		}
		else
		{
			DIAE_msgMapModel val4 = DIAE_MsgSQLRepository.GetObject(val2.Tag_id);
			val3.DataVal = val4.msg;
			val3.DataSt = 2;
		}
		val3.DataSc = ((val2 != null) ? val2.Tag_Decimal : 0);
		val3.SeriesName = "";
		IEnumerable<DIAE_tcvMapModel> collections = DIAE_tcvSQLRepository.GetCollections(tid);
		if (collections != null)
		{
			foreach (DIAE_tcvMapModel item in collections)
			{
				if (val3.DataVal == ((DIAE_tcv)item).val)
				{
					val3.SeriesName = ((DIAE_tcv)item).msg;
					break;
				}
			}
		}
		return val3;
	}

	public ChartModel GetRLTWithCorValCond(int tid, string kid, string cond, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		ChartParameterModel val = new ChartParameterModel();
		DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(tid, kid);
		if (val2.Tag_Tp == "Visual")
		{
			val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val2.Tag_Reg), kid);
		}
		val = new ChartParameterModel();
		val.ChartDeviceID = kid;
		val.ChartType = "text";
		val.ChartDataType = "RLT";
		val.ChartDataBaseType = DataHandlerCommon.GetDBType();
		val.ChartConnectionString = DaoConst.ConnString;
		val.ChartCarbon = carbons;
		ChartModel val3 = new ChartModel();
		val3.DataClr = "";
		if (val2.Tag_Tp.ToLower() != "string")
		{
			val3 = DIAE_udService._GetChartData(val2, val);
			val3.DataVal = val3.SeriesValue.ToString();
			val3.DataSt = val3.SeriesStatus;
		}
		else
		{
			DIAE_msgMapModel val4 = DIAE_MsgSQLRepository.GetObject(val2.Tag_id);
			val3.DataVal = val4.msg;
			val3.DataSt = 2;
		}
		val3.DataSc = ((val2 != null) ? val2.Tag_Decimal : 0);
		val3.SeriesName = "";
		IEnumerable<DIAE_tcvMapModel> collections = DIAE_tcvSQLRepository.GetCollections(tid);
		if (collections != null && collections.Count() > 0)
		{
			foreach (DIAE_tcvMapModel item in collections)
			{
				if (val3.DataVal == ((DIAE_tcv)item).val)
				{
					val3.SeriesName = ((DIAE_tcv)item).msg;
					break;
				}
			}
		}
		string[] array = cond.Split(';');
		if (array.Length != 0)
		{
			CompareModel compareModel = new CompareModel();
			compareModel.Val1 = 0f;
			float num = 0f;
			float result = 0f;
			float result2 = 0f;
			for (int i = 0; i < array.Length; i++)
			{
				num = 0f;
				compareModel = new CompareModel();
				if (float.TryParse(val3.DataVal, out num))
				{
					compareModel.Val1 = num;
				}
				compareModel.Val2 = 0f;
				compareModel.Val3 = 0f;
				UITextCondModel uITextCondModel = DataHandlerCommon.ConvertToJsonObject<UITextCondModel>(array[i]);
				if (uITextCondModel == null)
				{
					continue;
				}
				string tp = uITextCondModel.tp1;
				string op = uITextCondModel.op;
				string s = uITextCondModel.tid.ToString();
				string s2 = uITextCondModel.tid2.ToString();
				string s3 = uITextCondModel.eid.ToString();
				string s4 = uITextCondModel.eid2.ToString();
				int result3 = 0;
				int result4 = 0;
				short result5 = 0;
				short result6 = 0;
				short result7 = 0;
				short result8 = 0;
				string kid2 = uITextCondModel.kid;
				string kid3 = uITextCondModel.kid;
				string clr = uITextCondModel.clr;
				string disp = uITextCondModel.disp;
				compareModel.Op = op;
				switch (tp)
				{
				case "CT":
					if (float.TryParse(s, out result))
					{
						compareModel.Val2 = result;
					}
					if (op == "BT" && float.TryParse(s2, out result2))
					{
						compareModel.Val3 = result2;
					}
					break;
				case "LOOP":
					new ChartModel();
					if (short.TryParse(s, out result5) && short.TryParse(s3, out result7))
					{
						s = GetLoopRLT(result5, kid2, result7, disp, uITextCondModel.ecc, "").SeriesValue.ToString();
						if (float.TryParse(s, out result))
						{
							compareModel.Val2 = result;
						}
					}
					if (op == "BT" && short.TryParse(s2, out result6) && short.TryParse(s4, out result8))
					{
						s2 = GetLoopRLT(result5, kid2, result7, disp, uITextCondModel.ecc2, "").SeriesValue.ToString();
						if (float.TryParse(s2, out result2))
						{
							compareModel.Val3 = result2;
						}
					}
					break;
				case "Tag":
				case "FB":
				{
					DIAE_TAGMapModel val5 = new DIAE_TAGMapModel();
					new ChartModel();
					if (int.TryParse(s, out result3))
					{
						val5 = DIAE_tagSQLRepository.GetObject(result3, kid2);
						if (val5.Tag_Tp.ToLower() != "string")
						{
							UDCarbonMapModel val6 = new UDCarbonMapModel();
							if (uITextCondModel.ecc != 0)
							{
								val6.carbonEnable = 1;
								val6.carbonId = uITextCondModel.ecc;
							}
							else
							{
								val6.carbonEnable = 0;
								val6.carbonId = 0;
							}
							val.ChartCarbon = DataHandlerCommon.ConvertToJsonString(val6);
							s = DIAE_udService._GetChartData(val5, val).SeriesValue.ToString();
							if (float.TryParse(s, out result))
							{
								compareModel.Val2 = result;
							}
						}
					}
					if (!(op == "BT") || !int.TryParse(s2, out result4))
					{
						break;
					}
					val5 = DIAE_tagSQLRepository.GetObject(result4, kid3);
					if (val5.Tag_Tp.ToLower() != "string")
					{
						UDCarbonMapModel val7 = new UDCarbonMapModel();
						if (uITextCondModel.ecc2 != 0)
						{
							val7.carbonEnable = 1;
							val7.carbonId = uITextCondModel.ecc;
						}
						else
						{
							val7.carbonEnable = 0;
							val7.carbonId = 0;
						}
						val.ChartCarbon = DataHandlerCommon.ConvertToJsonString(val7);
						s2 = DIAE_udService._GetChartData(val5, val).SeriesValue.ToString();
						if (float.TryParse(s2, out result2))
						{
							compareModel.Val3 = result2;
						}
					}
					break;
				}
				}
				if (CompareResult(compareModel))
				{
					val3.DataClr = clr;
					break;
				}
			}
		}
		return val3;
	}

	private bool CompareResult(CompareModel pComp)
	{
		bool result = false;
		switch (pComp.Op)
		{
		case "GE":
			if (pComp.Val1 >= pComp.Val2)
			{
				result = true;
			}
			break;
		case "NE":
			if (pComp.Val1 != pComp.Val2)
			{
				result = true;
			}
			break;
		case "BT":
			if (pComp.Val1 >= pComp.Val2 && pComp.Val1 <= pComp.Val3)
			{
				result = true;
			}
			break;
		case "E":
			if (pComp.Val1 == pComp.Val2)
			{
				result = true;
			}
			break;
		case "LE":
			if (pComp.Val1 <= pComp.Val2)
			{
				result = true;
			}
			break;
		case "L":
			if (pComp.Val1 < pComp.Val2)
			{
				result = true;
			}
			break;
		case "G":
			if (pComp.Val1 > pComp.Val2)
			{
				result = true;
			}
			break;
		}
		return result;
	}

	public ComboItemModel<string, string> GetCorVal(int tid, string kid, string val)
	{
		ComboItemModel<string, string> val2 = new ComboItemModel<string, string>();
		IEnumerable<DIAE_tcvMapModel> collections = DIAE_tcvSQLRepository.GetCollections(tid);
		if (collections != null)
		{
			foreach (DIAE_tcvMapModel item in collections)
			{
				if (val == ((DIAE_tcv)item).val)
				{
					val2.Value = val;
					val2.Text = ((DIAE_tcv)item).msg;
					break;
				}
			}
		}
		return val2;
	}

	public ChartModel GetLoopRLT(short hierid, string kid, short egyid, string egdis, int ecc, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00b9: Expected O, but got Unknown
		new ChartModel();
		DIAE_loopmapQbeModel val = new DIAE_loopmapQbeModel
		{
			hier_id = hierid,
			egy_id = egyid,
			kid = kid,
			OrderBy = "kid"
		};
		ChartPropertyModel val2 = new ChartPropertyModel();
		val2.eg = egdis;
		val2.ecc = ecc;
		ChartParameterModel val3 = new ChartParameterModel();
		val3.ChartDeviceID = kid;
		val3.ChartType = "text";
		val3.ChartDataType = "RLT";
		val3.ChartDataBaseType = DataHandlerCommon.GetDBType();
		val3.ChartConnectionString = DaoConst.ConnString;
		UDCarbonMapModel val4 = new UDCarbonMapModel();
		val4.carbonEnable = ((val2.ecc != 0) ? 1 : 0);
		val4.carbonId = val2.ecc;
		val3.ChartCarbon = DataHandlerCommon.ConvertToJsonString(val4);
		string pUnit = "";
		return DIAE_udService._GetChartData_Hier(val, val3, val2, out pUnit);
	}

	public ChartModel GetLoopRLTWithCond(short hierid, string kid, short egyid, string egdis, int ecc, string cond, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		ChartModel val = new ChartModel();
		val = GetLoopRLT(hierid, kid, egyid, egdis, ecc, carbons);
		val.DataVal = val.SeriesValue.ToString();
		string[] array = cond.Split(';');
		if (array.Length != 0)
		{
			CompareModel compareModel = new CompareModel();
			compareModel.Val1 = 0f;
			float result = 0f;
			float result2 = 0f;
			float result3 = 0f;
			if (float.TryParse(val.DataVal, out result))
			{
				compareModel.Val1 = result;
			}
			for (int i = 0; i < array.Length; i++)
			{
				compareModel = new CompareModel();
				compareModel.Val1 = result;
				compareModel.Val2 = 0f;
				compareModel.Val3 = 0f;
				UITextCondModel uITextCondModel = DataHandlerCommon.ConvertToJsonObject<UITextCondModel>(array[i]);
				if (uITextCondModel == null)
				{
					continue;
				}
				string tp = uITextCondModel.tp1;
				string op = uITextCondModel.op;
				string s = uITextCondModel.tid.ToString();
				string s2 = uITextCondModel.tid2.ToString();
				string s3 = uITextCondModel.eid.ToString();
				string s4 = uITextCondModel.eid2.ToString();
				int result4 = 0;
				int result5 = 0;
				short result6 = 0;
				short result7 = 0;
				short result8 = 0;
				short result9 = 0;
				string kid2 = uITextCondModel.kid;
				string kid3 = uITextCondModel.kid;
				string clr = uITextCondModel.clr;
				string disp = uITextCondModel.disp;
				compareModel.Op = op;
				switch (tp)
				{
				case "CT":
					if (float.TryParse(s, out result2))
					{
						compareModel.Val2 = result2;
					}
					if (float.TryParse(s2, out result3))
					{
						compareModel.Val3 = result3;
					}
					break;
				case "LOOP":
					new ChartModel();
					if (short.TryParse(s, out result6) && short.TryParse(s3, out result8))
					{
						s = GetLoopRLT(result6, kid2, result8, disp, uITextCondModel.ecc, "").SeriesValue.ToString();
						if (float.TryParse(s, out result2))
						{
							compareModel.Val2 = result2;
						}
					}
					if (op == "BT" && short.TryParse(s2, out result7) && short.TryParse(s4, out result9))
					{
						s2 = GetLoopRLT(result6, kid2, result8, disp, uITextCondModel.ecc2, "").SeriesValue.ToString();
						if (float.TryParse(s2, out result3))
						{
							compareModel.Val3 = result3;
						}
					}
					break;
				case "Tag":
				case "FB":
				{
					ChartParameterModel val2 = new ChartParameterModel();
					val2.ChartDeviceID = kid;
					val2.ChartType = "text";
					val2.ChartDataType = "R";
					val2.ChartDataBaseType = DataHandlerCommon.GetDBType();
					val2.ChartConnectionString = DaoConst.ConnString;
					DIAE_TAGMapModel val3 = new DIAE_TAGMapModel();
					new ChartModel();
					if (int.TryParse(s, out result4))
					{
						val3 = DIAE_tagSQLRepository.GetObject(result4, kid2);
						if (val3.Tag_Tp.ToLower() != "string")
						{
							s = DIAE_udService._GetChartData(val3, val2).SeriesValue.ToString();
							if (float.TryParse(s, out result2))
							{
								compareModel.Val2 = result2;
							}
						}
					}
					if (!(op == "BT") || !int.TryParse(s2, out result5))
					{
						break;
					}
					val3 = DIAE_tagSQLRepository.GetObject(result5, kid3);
					if (val3.Tag_Tp.ToLower() != "string")
					{
						s2 = DIAE_udService._GetChartData(val3, val2).SeriesValue.ToString();
						if (float.TryParse(s2, out result3))
						{
							compareModel.Val3 = result3;
						}
					}
					break;
				}
				}
				if (CompareResult(compareModel))
				{
					val.DataClr = clr;
					break;
				}
			}
		}
		return val;
	}

	public ChartModel GetLoopHistory(short hierid, string kid, short egyid, string egdis, int ecc, string itvtp, int itv, string carbons)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		UDCarbonMapModel val = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(carbons);
		int num = 0;
		decimal carbonValue = default(decimal);
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		ChartModel val2 = new ChartModel();
		DateTime dateTime;
		DateTime now;
		DateTime etime2;
		DateTime etime = (dateTime = (etime2 = (now = DateTime.Now)));
		string[] array = itvtp.Split(';');
		IEnumerable<DIAE_data_d> enumerable2 = null;
		IEnumerable<DIAE_data_d> enumerable3 = null;
		IEnumerable<DIAE_data_d> enumerable4 = null;
		IEnumerable<DIAE_data_d> enumerable5 = null;
		IEnumerable<DIAE_data_d> enumerable6 = null;
		DIAE_data_dQbeModel val3 = new DIAE_data_dQbeModel();
		int pTotal = 0;
		int pTotal2 = 0;
		int pTotal3 = 0;
		int pTotal4 = 0;
		int pTotal5 = 0;
		int pTotal6 = 0;
		DIAE_udloopmapMultiModel multiObject = DIAE_udloopmapSQLRepository.GetMultiObject(hierid, egyid, kid);
		if (multiObject == null)
		{
			return val2;
		}
		val3.tids = multiObject.DIAE_udlooptagmapMaps.Select((DIAE_udlooptagmapMapModel a) => a.tid).AsEnumerable();
		int num2 = 1;
		num2 = Convert.ToInt32(DaoConst.SaveInterval) / 60;
		switch (array[0])
		{
		case "6":
		{
			if (array[1] == "0")
			{
				now = etime2.AddMonths(-etime2.Month + 1).AddDays(-etime2.Day + 1).AddHours(-etime2.Hour)
					.AddMinutes(-etime2.Minute)
					.AddSeconds(-etime2.Second)
					.AddYears(1)
					.AddYears(-itv - 1);
				etime2 = now.AddYears(1);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_cSQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			etime2 = etime2.AddMinutes(-num2);
			DateTime dateTime2 = now;
			DateTime etime3 = etime2;
			etime = now;
			dateTime2 = dateTime2.AddMinutes(-dateTime2.Minute).AddSeconds(-dateTime2.Second);
			val3.stime = dateTime2;
			val3.etime = etime3;
			IEnumerable<DIAE_data_d> collectionby = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal2);
			DateTime dateTime3 = now;
			DateTime dateTime4 = etime2;
			dateTime3 = dateTime3.AddYears(-itv);
			dateTime4 = dateTime4.AddYears(-itv).AddHours(1.0).AddMinutes(-dateTime4.Minute)
				.AddSeconds(-dateTime4.Second);
			val3.stime = dateTime3;
			val3.etime = dateTime4;
			dateTime = dateTime3;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal3);
			DateTime dateTime5 = now;
			DateTime dateTime6 = etime2;
			dateTime5 = dateTime5.AddHours(-dateTime5.Hour).AddMinutes(-dateTime5.Minute).AddSeconds(-dateTime5.Second);
			dateTime6 = dateTime6.AddMinutes(-dateTime6.Minute).AddSeconds(-dateTime6.Second);
			val3.stime = dateTime5;
			val3.etime = dateTime6;
			enumerable4 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal4);
			DateTime dateTime7 = now;
			DateTime dateTime8 = etime2;
			dateTime7 = dateTime7.AddYears(-itv).AddHours(1.0).AddMinutes(-dateTime7.Minute)
				.AddSeconds(-dateTime7.Second);
			dateTime8 = dateTime8.AddYears(-itv).AddDays(1.0).AddHours(-dateTime8.Hour)
				.AddMinutes(-dateTime8.Minute)
				.AddSeconds(-dateTime8.Second);
			val3.stime = dateTime7;
			val3.etime = dateTime8;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal5);
			DateTime dateTime9 = now;
			DateTime dateTime10 = etime2;
			dateTime9 = dateTime9.AddYears(-itv).AddDays(1.0).AddHours(-dateTime9.Hour)
				.AddMinutes(-dateTime9.Minute)
				.AddSeconds(-dateTime9.Second);
			dateTime10 = dateTime10.AddHours(-dateTime10.Hour).AddMinutes(-dateTime10.Minute).AddSeconds(-dateTime10.Second);
			val3.stime = dateTime9;
			val3.etime = dateTime10;
			enumerable2 = Enumerable.Concat(second: DIAE_data_mSQLRepository.GetCollectionby(val3, out pTotal6), first: collectionby.Concat(enumerable3).Concat(enumerable4).Concat(enumerable5));
			break;
		}
		case "5":
		{
			if (array[1] == "0")
			{
				now = etime2.AddDays(-etime2.Day + 1).AddHours(-etime2.Hour).AddMinutes(-etime2.Minute)
					.AddSeconds(-etime2.Second)
					.AddMonths(1)
					.AddMonths(-itv - 1);
				etime2 = now.AddMonths(1);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_ySQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			etime2 = etime2.AddMinutes(-num2);
			DateTime dateTime20 = now;
			DateTime etime5 = etime2;
			etime = now;
			dateTime20 = dateTime20.AddMinutes(-dateTime20.Minute).AddSeconds(-dateTime20.Second);
			val3.stime = dateTime20;
			val3.etime = etime5;
			IEnumerable<DIAE_data_d> collectionby3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal2);
			DateTime dateTime21 = now;
			DateTime dateTime22 = etime2;
			dateTime21 = dateTime21.AddMonths(-itv);
			dateTime22 = dateTime22.AddMonths(-itv).AddHours(1.0).AddMinutes(-dateTime22.Minute)
				.AddSeconds(-dateTime22.Second);
			val3.stime = dateTime21;
			val3.etime = dateTime22;
			dateTime = dateTime21;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal3);
			DateTime dateTime23 = now;
			DateTime dateTime24 = etime2;
			dateTime23 = dateTime23.AddHours(-dateTime23.Hour).AddMinutes(-dateTime23.Minute).AddSeconds(-dateTime23.Second);
			dateTime24 = dateTime24.AddMinutes(-dateTime24.Minute).AddSeconds(-dateTime24.Second);
			val3.stime = dateTime23;
			val3.etime = dateTime24;
			enumerable4 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal4);
			DateTime dateTime25 = now;
			DateTime dateTime26 = etime2;
			dateTime25 = dateTime25.AddMonths(-itv).AddHours(1.0).AddMinutes(-dateTime25.Minute)
				.AddSeconds(-dateTime25.Second);
			dateTime26 = dateTime26.AddMonths(-itv).AddDays(1.0).AddHours(-dateTime26.Hour)
				.AddMinutes(-dateTime26.Minute)
				.AddSeconds(-dateTime26.Second);
			val3.stime = dateTime25;
			val3.etime = dateTime26;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal5);
			DateTime dateTime27 = now;
			DateTime dateTime28 = etime2;
			dateTime27 = dateTime27.AddMonths(-itv).AddDays(1.0).AddHours(-dateTime27.Hour)
				.AddMinutes(-dateTime27.Minute)
				.AddSeconds(-dateTime27.Second);
			dateTime28 = dateTime28.AddHours(-dateTime28.Hour).AddMinutes(-dateTime28.Minute).AddSeconds(-dateTime28.Second);
			val3.stime = dateTime27;
			val3.etime = dateTime28;
			enumerable2 = Enumerable.Concat(second: DIAE_data_mSQLRepository.GetCollectionby(val3, out pTotal6), first: collectionby3.Concat(enumerable3).Concat(enumerable4).Concat(enumerable5));
			break;
		}
		case "4":
		{
			int num4 = 0;
			num4 = ((DataHandlerCommon.GetWeekStartDay() != null) ? Convert.ToInt32(DataHandlerCommon.GetWeekStartDay()) : 0);
			int num5 = (int)(etime2.DayOfWeek - num4);
			if (array[1] == "0")
			{
				now = etime2.AddHours(-etime2.Hour).AddMinutes(-etime2.Minute).AddSeconds(-etime2.Second)
					.AddDays(-num5)
					.AddDays(7.0)
					.AddDays(-itv * 7 - 7);
				etime2 = now.AddDays(1.0);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_wSQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			etime2 = etime2.AddMinutes(-num2);
			DateTime dateTime11 = now;
			DateTime etime4 = etime2;
			etime = now;
			dateTime11 = dateTime11.AddMinutes(-dateTime11.Minute).AddSeconds(-dateTime11.Second);
			val3.stime = dateTime11;
			val3.etime = etime4;
			IEnumerable<DIAE_data_d> collectionby2 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal2);
			DateTime dateTime12 = now;
			DateTime dateTime13 = etime2;
			dateTime12 = dateTime12.AddDays(-itv * 7);
			dateTime13 = dateTime13.AddDays(-itv * 7).AddHours(1.0).AddMinutes(-dateTime13.Minute)
				.AddSeconds(-dateTime13.Second);
			val3.stime = dateTime12;
			val3.etime = dateTime13;
			dateTime = dateTime12;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal3);
			DateTime dateTime14 = now;
			DateTime dateTime15 = etime2;
			dateTime14 = dateTime14.AddHours(-dateTime14.Hour).AddMinutes(-dateTime14.Minute).AddSeconds(-dateTime14.Second);
			dateTime15 = dateTime15.AddMinutes(-dateTime15.Minute).AddSeconds(-dateTime15.Second);
			val3.stime = dateTime14;
			val3.etime = dateTime15;
			enumerable4 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal4);
			DateTime dateTime16 = now;
			DateTime dateTime17 = etime2;
			dateTime16 = dateTime16.AddDays(-itv * 7).AddHours(1.0).AddMinutes(-dateTime16.Minute)
				.AddSeconds(-dateTime16.Second);
			dateTime17 = dateTime17.AddDays(-itv * 7 + 1).AddHours(-dateTime17.Hour).AddMinutes(-dateTime17.Minute)
				.AddSeconds(-dateTime17.Second);
			val3.stime = dateTime16;
			val3.etime = dateTime17;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal5);
			DateTime dateTime18 = now;
			DateTime dateTime19 = etime2;
			dateTime18 = dateTime18.AddDays(-itv * 7 + 1).AddHours(-dateTime18.Hour).AddMinutes(-dateTime18.Minute)
				.AddSeconds(-dateTime18.Second);
			dateTime19 = dateTime19.AddHours(-dateTime19.Hour).AddMinutes(-dateTime19.Minute).AddSeconds(-dateTime19.Second);
			val3.stime = dateTime18;
			val3.etime = dateTime19;
			enumerable2 = Enumerable.Concat(second: DIAE_data_mSQLRepository.GetCollectionby(val3, out pTotal6), first: collectionby2.Concat(enumerable3).Concat(enumerable4).Concat(enumerable5));
			break;
		}
		case "3":
		{
			if (array[1] == "0")
			{
				now = etime2.AddHours(-etime2.Hour).AddMinutes(-etime2.Minute).AddSeconds(-etime2.Second)
					.AddDays(1.0)
					.AddDays(-itv - 1);
				etime2 = now.AddDays(1.0);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_mSQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			etime2 = etime2.AddMinutes(-num2);
			DateTime dateTime34 = now;
			DateTime etime7 = etime2;
			etime = now;
			dateTime34 = dateTime34.AddMinutes(-dateTime34.Minute).AddSeconds(-dateTime34.Second);
			val3.stime = dateTime34;
			val3.etime = etime7;
			IEnumerable<DIAE_data_d> collectionby5 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal2);
			DateTime dateTime35 = now;
			DateTime dateTime36 = etime2;
			dateTime35 = dateTime35.AddDays(-itv);
			dateTime36 = dateTime36.AddDays(-itv).AddHours(1.0).AddMinutes(-dateTime36.Minute)
				.AddSeconds(-dateTime36.Second);
			val3.stime = dateTime35;
			val3.etime = dateTime36;
			dateTime = dateTime35;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal3);
			DateTime dateTime37 = now;
			DateTime dateTime38 = etime2;
			dateTime37 = dateTime37.AddHours(-dateTime37.Hour).AddMinutes(-dateTime37.Minute).AddSeconds(-dateTime37.Second);
			dateTime38 = dateTime38.AddMinutes(-dateTime38.Minute).AddSeconds(-dateTime38.Second);
			val3.stime = dateTime37;
			val3.etime = dateTime38;
			enumerable4 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal4);
			DateTime dateTime39 = now;
			DateTime dateTime40 = etime2;
			dateTime39 = dateTime39.AddDays(-itv).AddHours(1.0).AddMinutes(-dateTime39.Minute)
				.AddSeconds(-dateTime39.Second);
			dateTime40 = dateTime40.AddDays(-itv + 1).AddHours(-dateTime40.Hour).AddMinutes(-dateTime40.Minute)
				.AddSeconds(-dateTime40.Second);
			val3.stime = dateTime39;
			val3.etime = dateTime40;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal5);
			DateTime dateTime41 = now;
			DateTime dateTime42 = etime2;
			dateTime41 = dateTime41.AddDays(-itv + 1).AddHours(-dateTime41.Hour).AddMinutes(-dateTime41.Minute)
				.AddSeconds(-dateTime41.Second);
			dateTime42 = dateTime42.AddHours(-dateTime42.Hour).AddMinutes(-dateTime42.Minute).AddSeconds(-dateTime42.Second);
			val3.stime = dateTime41;
			val3.etime = dateTime42;
			enumerable2 = Enumerable.Concat(second: DIAE_data_mSQLRepository.GetCollectionby(val3, out pTotal6), first: collectionby5.Concat(enumerable3).Concat(enumerable4).Concat(enumerable5));
			break;
		}
		case "2":
		{
			if (array[1] == "0")
			{
				now = etime2.AddMinutes(-etime2.Minute).AddSeconds(-etime2.Second).AddHours(1.0)
					.AddHours(-itv - 1);
				etime2 = now.AddHours(1.0);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			if (itv == 1)
			{
				now = etime2.AddHours(-itv);
				val3.stime = now;
				val3.etime = etime2;
				dateTime = val3.stime;
				etime = val3.etime;
				enumerable2 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal);
				break;
			}
			etime2 = etime2.AddMinutes(-num2);
			DateTime dateTime29 = now;
			DateTime etime6 = etime2;
			etime = now;
			dateTime29 = dateTime29.AddMinutes(-dateTime29.Minute).AddSeconds(-dateTime29.Second);
			val3.stime = dateTime29;
			val3.etime = etime6;
			IEnumerable<DIAE_data_d> collectionby4 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal2);
			DateTime dateTime30 = now;
			DateTime dateTime31 = etime2;
			dateTime30 = dateTime30.AddHours(-itv);
			dateTime31 = dateTime31.AddHours(-itv + 1).AddMinutes(-dateTime31.Minute).AddSeconds(-dateTime31.Second);
			val3.stime = dateTime30;
			val3.etime = dateTime31;
			dateTime = dateTime30;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal3);
			DateTime dateTime32 = now;
			DateTime dateTime33 = etime2;
			dateTime33 = dateTime33.AddMinutes(-dateTime33.Minute).AddSeconds(-dateTime33.Second);
			dateTime32 = dateTime33.AddHours(-itv + 1).AddMinutes(-dateTime33.Minute).AddSeconds(-dateTime33.Second);
			val3.stime = dateTime32;
			val3.etime = dateTime33;
			enumerable2 = Enumerable.Concat(second: DIAE_data_dSQLRepository.GetCollectionby(val3, out pTotal4), first: collectionby4.Concat(enumerable3));
			break;
		}
		case "1":
		{
			int num3 = etime2.Minute % num2;
			if (array[1] == "0")
			{
				now = etime2.AddSeconds(-etime2.Second).AddMinutes(-num3 - num2).AddMinutes(num2)
					.AddMinutes(-itv * num2 - num2);
				etime2 = now.AddMinutes(num2);
			}
			else
			{
				etime2 = etime2.AddMinutes(-num2).AddMinutes(-num3);
				now = etime2.AddMinutes(-itv * num2);
			}
			val3.stime = now;
			val3.etime = etime2;
			dateTime = val3.stime;
			etime = val3.etime;
			enumerable2 = DIAE_data_hSQLRepository.GetCollectionby(val3, out pTotal);
			break;
		}
		}
		if (val != null && val.carbonEnable == 1)
		{
			enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, etime, val.carbonId);
			num = carbons?.Count() ?? 0;
		}
		double? num6 = 0.0;
		DateTime preTime = dateTime;
		if (enumerable2 != null)
		{
			if (num == 0)
			{
				foreach (DIAE_data_d item in enumerable2)
				{
					num6 += ((!item.result.HasValue) ? new double?(0.0) : item.result);
				}
			}
			else if (num == 1)
			{
				foreach (DIAE_data_d item2 in enumerable2)
				{
					num6 += ((!item2.result.HasValue) ? new double?(0.0) : (item2.result * (double)carbonValue));
				}
			}
			else if (num >= 2)
			{
				foreach (DIAE_carbonDetailMapModel item3 in enumerable)
				{
					DateTime tempTime1 = new DateTime(item3.Year, item3.Month, 1).AddMonths(1).AddDays(-1.0);
					var anon = (from a in enumerable2
						where a.result.HasValue && a.ts <= tempTime1 && a.ts > preTime
						group a by a.tid into b
						select new
						{
							result = b.Sum((DIAE_data_d d) => d.result * Convert.ToDouble(carbonValue))
						}).FirstOrDefault();
					preTime = tempTime1;
					num6 += ((anon != null) ? ((!anon.result.HasValue) ? ((double?)null) : anon.result) : ((double?)null));
				}
			}
		}
		num6 *= double.Parse(egdis);
		val2.SeriesValue = Convert.ToDecimal(num6);
		val2.DataVal = num6.ToString();
		return val2;
	}

	public ChartModel GetLoopHistoryWithCond(short hierid, string kid, short egyid, string egdis, int ecc, string itvtp, int itv, string cond, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		ChartModel val = new ChartModel();
		val = GetLoopHistory(hierid, kid, egyid, egdis, ecc, itvtp, itv, carbons);
		string[] array = cond.Split(';');
		if (array.Length != 0)
		{
			CompareModel compareModel = new CompareModel();
			compareModel.Val1 = 0f;
			float num = 0f;
			float result = 0f;
			float result2 = 0f;
			for (int i = 0; i < array.Length; i++)
			{
				num = 0f;
				compareModel = new CompareModel();
				if (float.TryParse(val.DataVal, out num))
				{
					compareModel.Val1 = num;
				}
				compareModel.Val2 = 0f;
				compareModel.Val3 = 0f;
				UITextCondModel uITextCondModel = DataHandlerCommon.ConvertToJsonObject<UITextCondModel>(array[i]);
				if (uITextCondModel == null)
				{
					continue;
				}
				string tp = uITextCondModel.tp1;
				string op = uITextCondModel.op;
				string s = uITextCondModel.tid.ToString();
				string s2 = uITextCondModel.tid2.ToString();
				string s3 = uITextCondModel.eid.ToString();
				string s4 = uITextCondModel.eid2.ToString();
				int result3 = 0;
				int result4 = 0;
				short result5 = 0;
				short result6 = 0;
				short result7 = 0;
				short result8 = 0;
				_ = uITextCondModel.kid;
				_ = uITextCondModel.kid;
				string clr = uITextCondModel.clr;
				string disp = uITextCondModel.disp;
				compareModel.Op = op;
				switch (tp)
				{
				case "CT":
					if (float.TryParse(s, out result))
					{
						compareModel.Val2 = result;
					}
					if (op == "BT" && float.TryParse(s2, out result2))
					{
						compareModel.Val3 = result2;
					}
					break;
				case "LOOP":
					new ChartModel();
					if (short.TryParse(s, out result5) && short.TryParse(s3, out result7) && float.TryParse(GetLoopHistory(result5, kid, result7, disp, uITextCondModel.ecc, itvtp, itv, "").SeriesValue.ToString(), out result))
					{
						compareModel.Val2 = result;
					}
					if (op == "BT" && short.TryParse(s2, out result6) && short.TryParse(s4, out result8) && float.TryParse(GetLoopHistory(result6, kid, result8, disp, uITextCondModel.ecc2, itvtp, itv, "").SeriesValue.ToString(), out result2))
					{
						compareModel.Val3 = result2;
					}
					break;
				case "Tag":
				case "FB":
					new ChartModel();
					if (int.TryParse(s, out result3) && float.TryParse(GetHisWithCorVal(result3, kid, itvtp, itv, "").SeriesValue.ToString(), out result))
					{
						compareModel.Val2 = result;
					}
					if (op == "BT" && int.TryParse(s2, out result4) && float.TryParse(GetHisWithCorVal(result4, kid, itvtp, itv, "").SeriesValue.ToString(), out result2))
					{
						compareModel.Val3 = result2;
					}
					break;
				}
				if (CompareResult(compareModel))
				{
					val.DataClr = clr;
					break;
				}
			}
		}
		return val;
	}

	public ChartTimeModel GetTimebyTid(string pData, string pConti, int pTid, int pItv)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		DIAE_TAGMapModel val = new DIAE_TAGMapModel();
		val = DIAE_tagSQLRepository.GetObject(pTid, DaoConst.KidValue);
		if (val.Tag_Tp == "Visual")
		{
			val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val.Tag_Reg), DaoConst.KidValue);
		}
		if (val.Tag_Tp == null)
		{
			val.Tag_Tp = "";
		}
		ChartTimeModel val2 = new ChartTimeModel();
		string scriptType = DataHandlerCommon.GetScriptType();
		DateTime dateTime2;
		DateTime dateTime = (dateTime2 = DateTime.Now);
		int num = 1;
		num = Convert.ToInt32(DaoConst.SaveInterval) / 60;
		switch (pData)
		{
		case "6":
			if (pConti == "0")
			{
				dateTime2 = dateTime.AddMonths(-dateTime.Month + 1).AddDays(-dateTime.Day + 1).AddHours(-dateTime.Hour)
					.AddMinutes(-dateTime.Minute)
					.AddSeconds(-dateTime.Second)
					.AddYears(1)
					.AddYears(-pItv - 1);
				dateTime = dateTime2.AddYears(1);
			}
			else
			{
				dateTime2 = dateTime.AddYears(-pItv);
			}
			break;
		case "5":
			if (pConti == "0")
			{
				dateTime2 = dateTime.AddDays(-dateTime.Day + 1).AddHours(-dateTime.Hour).AddMinutes(-dateTime.Minute)
					.AddSeconds(-dateTime.Second)
					.AddMonths(1)
					.AddMonths(-pItv - 1);
				dateTime = dateTime2.AddMonths(1);
			}
			else
			{
				dateTime2 = dateTime.AddMonths(-pItv);
			}
			break;
		case "4":
		{
			int num2 = 0;
			num2 = ((DataHandlerCommon.GetWeekStartDay() != null) ? Convert.ToInt32(DataHandlerCommon.GetWeekStartDay()) : 0);
			int num3 = (int)(dateTime.DayOfWeek - num2);
			if (pConti == "0")
			{
				dateTime2 = dateTime.AddHours(-dateTime.Hour).AddMinutes(-dateTime.Minute).AddSeconds(-dateTime.Second)
					.AddDays(-num3)
					.AddDays(7.0)
					.AddDays(-pItv * 7 - 7);
				dateTime = dateTime2.AddDays(7.0);
			}
			else
			{
				dateTime2 = dateTime.AddDays(-pItv * 7);
			}
			break;
		}
		case "3":
			if (pConti == "0")
			{
				dateTime2 = dateTime.AddHours(-dateTime.Hour).AddMinutes(-dateTime.Minute).AddSeconds(-dateTime.Second)
					.AddDays(1.0)
					.AddDays(-pItv - 1);
				dateTime = dateTime2.AddDays(1.0);
			}
			else
			{
				dateTime2 = dateTime.AddDays(-pItv);
			}
			break;
		case "2":
			if (pConti == "0")
			{
				dateTime2 = dateTime.AddMinutes(-dateTime.Minute).AddSeconds(-dateTime.Second).AddHours(1.0)
					.AddHours(-pItv - 1);
				dateTime = dateTime2.AddHours(1.0);
			}
			else
			{
				dateTime2 = dateTime.AddHours(-pItv);
			}
			break;
		case "1":
			if (pConti == "0")
			{
				if (scriptType.Contains(val.Tag_Tp))
				{
					dateTime2 = dateTime.AddSeconds(-dateTime.Second).AddMinutes(-pItv - 1);
					dateTime = dateTime2.AddMinutes(1.0);
				}
				else
				{
					dateTime2 = dateTime.AddSeconds(-dateTime.Second).AddMinutes(1.0).AddMinutes(-num)
						.AddMinutes(-pItv - 1);
					dateTime = dateTime2.AddMinutes(1.0);
				}
			}
			else
			{
				dateTime = dateTime.AddMinutes(-num);
				dateTime2 = dateTime.AddMinutes(-pItv);
			}
			break;
		}
		val2.ChartStartTime = dateTime2.ToString("yyyy/MM/dd HH:mm:ss");
		val2.ChartEndTime = dateTime.ToString("yyyy/MM/dd HH:mm:ss");
		return val2;
	}

	public ChartModel GetHisWithCorVal(int tid, string kid, string itvtp, int itv, string carbons)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_26c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_26cc: Expected O, but got Unknown
		//IL_1cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Expected O, but got Unknown
		//IL_274f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2756: Expected O, but got Unknown
		//IL_1d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2c: Expected O, but got Unknown
		//IL_2afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b05: Expected O, but got Unknown
		UDCarbonMapModel val = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(carbons);
		int num = 0;
		decimal carbonValue = default(decimal);
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		ChartModel val2 = new ChartModel();
		DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(tid, kid);
		if (val3.Tag_Tp == "Visual")
		{
			val3 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val3.Tag_Reg), kid);
		}
		short num2 = 0;
		if (val3 != null)
		{
			DIAE_shiftMapModel val4 = DIAE_shiftSQLRepository.Get(Convert.ToInt16(val3.Tag_Table));
			if (val4 != null && val4.end_time > 2400)
			{
				num2 = val4.start_time;
			}
		}
		string scriptType = DataHandlerCommon.GetScriptType();
		if (val3 == null)
		{
			return val2;
		}
		DateTime now = DateTime.Now;
		DateTime dateTime = now;
		DateTime etime = now;
		DateTime dateTime2 = now;
		DateTime dateTime3 = now;
		IEnumerable<DIAE_data_d> enumerable2 = null;
		IEnumerable<DIAE_data_d> enumerable3 = null;
		IEnumerable<DIAE_data_d> enumerable4 = null;
		IEnumerable<DIAE_data_d> enumerable5 = null;
		IEnumerable<DIAE_data_d> enumerable6 = null;
		IEnumerable<DIAE_data_d> enumerable7 = null;
		IList<DIAE_data_d> list = new List<DIAE_data_d>();
		DIAE_data_dQbeModel val5 = new DIAE_data_dQbeModel();
		string[] array = itvtp.Split(';');
		int pTotal = 0;
		int pTotal2 = 0;
		int pTotal3 = 0;
		int pTotal4 = 0;
		int pTotal5 = 0;
		int pTotal6 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		val5.tid = val3.Tag_id;
		int num8 = 1;
		num8 = Convert.ToInt32(DaoConst.SaveInterval) / 60;
		switch (array[0])
		{
		case "6":
		{
			if (array[1] == "0")
			{
				if (num2 != 0 && now.Month == 1 && now.Day == 1 && Convert.ToInt32(now.Hour + now.Minute.ToString().PadLeft(2, '0')) < num2)
				{
					etime = etime.AddDays(-1.0);
				}
				dateTime = etime.AddMonths(-etime.Month + 1).AddDays(-etime.Day + 1).AddHours(-etime.Hour)
					.AddMinutes(-etime.Minute)
					.AddSeconds(-etime.Second)
					.AddYears(1)
					.AddYears(-itv - 1);
				etime = dateTime.AddYears(1);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				if (val != null)
				{
					if (val.carbonEnable == 1)
					{
						enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime2, dateTime3, val.carbonId);
						num = enumerable?.Count() ?? 0;
						carbonValue = ((enumerable == null) ? 1m : enumerable.FirstOrDefault().Value);
					}
					else
					{
						num = 0;
						carbonValue = 1m;
					}
				}
				enumerable2 = ((num < 2) ? DIAE_data_cSQLRepository.GetCollectionby(val5, out pTotal) : DIAE_data_ySQLRepository.GetCollectionby(val5, out pTotal));
				break;
			}
			etime = etime.AddMinutes(-num8);
			DateTime dateTime13 = dateTime;
			DateTime etime3 = etime;
			dateTime3 = dateTime;
			dateTime13 = dateTime13.AddMinutes(-dateTime13.Minute).AddSeconds(-dateTime13.Second);
			val5.stime = dateTime13;
			val5.etime = etime3;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
			DateTime dateTime14 = dateTime;
			DateTime dateTime15 = etime;
			dateTime14 = dateTime14.AddYears(-itv);
			dateTime15 = dateTime15.AddYears(-itv).AddHours(1.0).AddMinutes(-dateTime15.Minute)
				.AddSeconds(-dateTime15.Second);
			val5.stime = dateTime14;
			val5.etime = dateTime15;
			enumerable4 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal3);
			DateTime dateTime16 = dateTime;
			DateTime dateTime17 = etime;
			dateTime16 = dateTime16.AddHours(-dateTime16.Hour).AddMinutes(-dateTime16.Minute).AddSeconds(-dateTime16.Second);
			dateTime17 = dateTime17.AddMinutes(-dateTime17.Minute).AddSeconds(-dateTime17.Second);
			val5.stime = dateTime16;
			val5.etime = dateTime17;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal4);
			DateTime dateTime18 = dateTime;
			DateTime dateTime19 = etime;
			dateTime18 = dateTime18.AddYears(-itv).AddHours(1.0).AddMinutes(-dateTime18.Minute)
				.AddSeconds(-dateTime18.Second);
			dateTime19 = dateTime19.AddYears(-itv).AddDays(1.0).AddHours(-dateTime19.Hour)
				.AddMinutes(-dateTime19.Minute)
				.AddSeconds(-dateTime19.Second);
			val5.stime = dateTime18;
			val5.etime = dateTime19;
			dateTime2 = dateTime19;
			enumerable6 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal5);
			DateTime dateTime20 = dateTime;
			DateTime dateTime21 = etime;
			dateTime20 = dateTime20.AddYears(-itv).AddDays(1.0).AddHours(-dateTime20.Hour)
				.AddMinutes(-dateTime20.Minute)
				.AddSeconds(-dateTime20.Second);
			dateTime21 = dateTime21.AddHours(-dateTime21.Hour).AddMinutes(-dateTime21.Minute).AddSeconds(-dateTime21.Second);
			val5.stime = dateTime20;
			val5.etime = dateTime21;
			enumerable7 = DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal6);
			enumerable2 = enumerable3.Concat(enumerable4).Concat(enumerable5).Concat(enumerable6)
				.Concat(enumerable7);
			break;
		}
		case "5":
		{
			if (array[1] == "0")
			{
				if (num2 != 0 && now.Day == 1 && Convert.ToInt32(now.Hour + now.Minute.ToString().PadLeft(2, '0')) < num2)
				{
					etime = etime.AddDays(-1.0);
				}
				dateTime = etime.AddDays(-etime.Day + 1).AddHours(-etime.Hour).AddMinutes(-etime.Minute)
					.AddSeconds(-etime.Second)
					.AddMonths(1)
					.AddMonths(-itv - 1);
				etime = dateTime.AddMonths(1);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				enumerable2 = DIAE_data_ySQLRepository.GetCollectionby(val5, out pTotal);
				break;
			}
			etime = etime.AddMinutes(-num8);
			DateTime dateTime22 = dateTime;
			DateTime etime4 = etime;
			dateTime3 = dateTime;
			dateTime22 = dateTime22.AddMinutes(-dateTime22.Minute).AddSeconds(-dateTime22.Second);
			val5.stime = dateTime22;
			val5.etime = etime4;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
			DateTime dateTime23 = dateTime;
			DateTime dateTime24 = etime;
			dateTime23 = dateTime23.AddMonths(-itv);
			dateTime24 = dateTime24.AddMonths(-itv).AddHours(1.0).AddMinutes(-dateTime24.Minute)
				.AddSeconds(-dateTime24.Second);
			val5.stime = dateTime23;
			val5.etime = dateTime24;
			dateTime2 = dateTime23;
			enumerable4 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal3);
			DateTime dateTime25 = dateTime;
			DateTime dateTime26 = etime;
			dateTime25 = dateTime25.AddHours(-dateTime25.Hour).AddMinutes(-dateTime25.Minute).AddSeconds(-dateTime25.Second);
			dateTime26 = dateTime26.AddMinutes(-dateTime26.Minute).AddSeconds(-dateTime26.Second);
			val5.stime = dateTime25;
			val5.etime = dateTime26;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal4);
			DateTime dateTime27 = dateTime;
			DateTime dateTime28 = etime;
			dateTime27 = dateTime27.AddMonths(-itv).AddHours(1.0).AddMinutes(-dateTime27.Minute)
				.AddSeconds(-dateTime27.Second);
			dateTime28 = dateTime28.AddMonths(-itv).AddDays(1.0).AddHours(-dateTime28.Hour)
				.AddMinutes(-dateTime28.Minute)
				.AddSeconds(-dateTime28.Second);
			val5.stime = dateTime27;
			val5.etime = dateTime28;
			enumerable6 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal5);
			DateTime dateTime29 = dateTime;
			DateTime dateTime30 = etime;
			dateTime29 = dateTime29.AddMonths(-itv).AddDays(1.0).AddHours(-dateTime29.Hour)
				.AddMinutes(-dateTime29.Minute)
				.AddSeconds(-dateTime29.Second);
			dateTime30 = dateTime30.AddHours(-dateTime30.Hour).AddMinutes(-dateTime30.Minute).AddSeconds(-dateTime30.Second);
			val5.stime = dateTime29;
			val5.etime = dateTime30;
			enumerable7 = DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal6);
			enumerable2 = enumerable3.Concat(enumerable4).Concat(enumerable5).Concat(enumerable6)
				.Concat(enumerable7);
			break;
		}
		case "4":
		{
			int num10 = 0;
			num10 = ((DataHandlerCommon.GetWeekStartDay() != null) ? Convert.ToInt32(DataHandlerCommon.GetWeekStartDay()) : 0);
			int num11 = (int)(etime.DayOfWeek - num10);
			if (array[1] == "0")
			{
				if (num2 != 0 && now.DayOfWeek == DayOfWeek.Sunday && Convert.ToInt32(now.Hour + now.Minute.ToString().PadLeft(2, '0')) < num2)
				{
					etime = etime.AddDays(-1.0);
				}
				dateTime = etime.AddHours(-etime.Hour).AddMinutes(-etime.Minute).AddSeconds(-etime.Second)
					.AddDays(-num11)
					.AddDays(7.0)
					.AddDays(-itv * 7 - 7);
				etime = dateTime.AddDays(7.0);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				if (val != null)
				{
					if (val.carbonEnable == 1)
					{
						enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime2, dateTime3, val.carbonId);
						num = enumerable?.Count() ?? 0;
						carbonValue = ((enumerable == null) ? 1m : enumerable.FirstOrDefault().Value);
					}
					else
					{
						num = 0;
						carbonValue = 1m;
					}
				}
				enumerable2 = ((num < 2) ? DIAE_data_wSQLRepository.GetCollectionby(val5, out pTotal) : DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal));
				break;
			}
			etime = etime.AddMinutes(-num8);
			DateTime dateTime31 = dateTime;
			DateTime etime5 = etime;
			dateTime3 = dateTime;
			dateTime31 = dateTime31.AddMinutes(-dateTime31.Minute).AddSeconds(-dateTime31.Second);
			val5.stime = dateTime31;
			val5.etime = etime5;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
			DateTime dateTime32 = dateTime;
			DateTime dateTime33 = etime;
			dateTime32 = dateTime32.AddDays(-itv * 7);
			dateTime33 = dateTime33.AddDays(-itv * 7).AddHours(1.0).AddMinutes(-dateTime33.Minute)
				.AddSeconds(-dateTime33.Second);
			val5.stime = dateTime32;
			dateTime2 = dateTime32;
			val5.etime = dateTime33;
			enumerable4 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal3);
			DateTime dateTime34 = dateTime;
			DateTime dateTime35 = etime;
			dateTime34 = dateTime34.AddHours(-dateTime34.Hour).AddMinutes(-dateTime34.Minute).AddSeconds(-dateTime34.Second);
			dateTime35 = dateTime35.AddMinutes(-dateTime35.Minute).AddSeconds(-dateTime35.Second);
			val5.stime = dateTime34;
			val5.etime = dateTime35;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal4);
			DateTime dateTime36 = dateTime;
			DateTime dateTime37 = etime;
			dateTime36 = dateTime36.AddDays(-itv * 7).AddHours(1.0).AddMinutes(-dateTime36.Minute)
				.AddSeconds(-dateTime36.Second);
			dateTime37 = dateTime37.AddDays(-itv * 7 + 1).AddHours(-dateTime37.Hour).AddMinutes(-dateTime37.Minute)
				.AddSeconds(-dateTime37.Second);
			val5.stime = dateTime36;
			val5.etime = dateTime37;
			enumerable6 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal5);
			DateTime dateTime38 = dateTime;
			DateTime dateTime39 = etime;
			dateTime38 = dateTime38.AddDays(-itv * 7 + 1).AddHours(-dateTime38.Hour).AddMinutes(-dateTime38.Minute)
				.AddSeconds(-dateTime38.Second);
			dateTime39 = dateTime39.AddHours(-dateTime39.Hour).AddMinutes(-dateTime39.Minute).AddSeconds(-dateTime39.Second);
			val5.stime = dateTime38;
			val5.etime = dateTime39;
			enumerable7 = DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal6);
			enumerable2 = enumerable3.Concat(enumerable4).Concat(enumerable5).Concat(enumerable6)
				.Concat(enumerable7);
			break;
		}
		case "3":
		{
			if (array[1] == "0")
			{
				if (num2 != 0 && Convert.ToInt32(now.Hour + now.Minute.ToString().PadLeft(2, '0')) < num2)
				{
					etime = etime.AddDays(-1.0);
				}
				dateTime = etime.AddHours(-etime.Hour).AddMinutes(-etime.Minute).AddSeconds(-etime.Second)
					.AddDays(1.0)
					.AddDays(-itv - 1);
				etime = dateTime.AddDays(1.0);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				enumerable2 = DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal);
				break;
			}
			etime = etime.AddMinutes(-num8);
			DateTime dateTime4 = dateTime;
			DateTime etime2 = etime;
			dateTime3 = dateTime;
			dateTime4 = dateTime4.AddMinutes(-dateTime4.Minute).AddSeconds(-dateTime4.Second);
			val5.stime = dateTime4;
			val5.etime = etime2;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
			DateTime dateTime5 = dateTime;
			DateTime dateTime6 = etime;
			dateTime5 = dateTime5.AddDays(-itv);
			dateTime6 = dateTime6.AddDays(-itv).AddHours(1.0).AddMinutes(-dateTime6.Minute)
				.AddSeconds(-dateTime6.Second);
			val5.stime = dateTime5;
			dateTime2 = dateTime5;
			val5.etime = dateTime6;
			enumerable4 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal3);
			DateTime dateTime7 = dateTime;
			DateTime dateTime8 = etime;
			dateTime7 = dateTime7.AddHours(-dateTime7.Hour).AddMinutes(-dateTime7.Minute).AddSeconds(-dateTime7.Second);
			dateTime8 = dateTime8.AddMinutes(-dateTime8.Minute).AddSeconds(-dateTime8.Second);
			val5.stime = dateTime7;
			val5.etime = dateTime8;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal4);
			DateTime dateTime9 = dateTime;
			DateTime dateTime10 = etime;
			dateTime9 = dateTime9.AddDays(-itv).AddHours(1.0).AddMinutes(-dateTime9.Minute)
				.AddSeconds(-dateTime9.Second);
			dateTime10 = dateTime10.AddDays(-itv + 1).AddHours(-dateTime10.Hour).AddMinutes(-dateTime10.Minute)
				.AddSeconds(-dateTime10.Second);
			val5.stime = dateTime9;
			val5.etime = dateTime10;
			enumerable6 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal5);
			DateTime dateTime11 = dateTime;
			DateTime dateTime12 = etime;
			dateTime11 = dateTime11.AddDays(-itv + 1).AddHours(-dateTime11.Hour).AddMinutes(-dateTime11.Minute)
				.AddSeconds(-dateTime11.Second);
			dateTime12 = dateTime12.AddHours(-dateTime12.Hour).AddMinutes(-dateTime12.Minute).AddSeconds(-dateTime12.Second);
			val5.stime = dateTime11;
			val5.etime = dateTime12;
			enumerable7 = DIAE_data_mSQLRepository.GetCollectionby(val5, out pTotal6);
			enumerable2 = enumerable3.Concat(enumerable4).Concat(enumerable5).Concat(enumerable6)
				.Concat(enumerable7);
			break;
		}
		case "2":
		{
			if (array[1] == "0")
			{
				dateTime = etime.AddMinutes(-etime.Minute).AddSeconds(-etime.Second).AddHours(1.0)
					.AddHours(-itv - 1);
				etime = dateTime.AddHours(1.0);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				enumerable2 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal);
				enumerable5 = enumerable2;
				break;
			}
			if (itv == 1)
			{
				dateTime = etime.AddHours(-itv);
				val5.stime = dateTime;
				val5.etime = etime;
				dateTime2 = val5.stime;
				dateTime3 = val5.etime;
				enumerable2 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
				enumerable3 = enumerable2;
				break;
			}
			etime = etime.AddMinutes(-num8);
			DateTime dateTime40 = dateTime;
			dateTime3 = dateTime;
			DateTime etime6 = etime;
			dateTime40 = dateTime40.AddMinutes(-dateTime40.Minute).AddSeconds(-dateTime40.Second);
			val5.stime = dateTime40;
			val5.etime = etime6;
			enumerable3 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal2);
			DateTime dateTime41 = dateTime;
			DateTime dateTime42 = etime;
			dateTime41 = dateTime41.AddHours(-itv);
			dateTime42 = dateTime42.AddHours(-itv + 1).AddMinutes(-dateTime42.Minute).AddSeconds(-dateTime42.Second);
			val5.stime = dateTime41;
			val5.etime = dateTime42;
			dateTime2 = dateTime41;
			enumerable4 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal3);
			DateTime dateTime43 = dateTime;
			DateTime dateTime44 = etime;
			dateTime44 = dateTime44.AddMinutes(-dateTime44.Minute).AddSeconds(-dateTime44.Second);
			dateTime43 = dateTime44.AddHours(-itv + 1).AddMinutes(-dateTime44.Minute).AddSeconds(-dateTime44.Second);
			val5.stime = dateTime43;
			val5.etime = dateTime44;
			enumerable5 = DIAE_data_dSQLRepository.GetCollectionby(val5, out pTotal4);
			enumerable2 = enumerable3.Concat(enumerable4).Concat(enumerable5);
			break;
		}
		case "1":
		{
			int num9 = etime.Minute % num8;
			if (array[1] == "0")
			{
				if (scriptType.Contains(val3.Tag_Tp))
				{
					dateTime = etime.AddSeconds(-etime.Second).AddMinutes(-num9).AddMinutes(-itv * num8 - num8);
					etime = dateTime.AddMinutes(num8);
				}
				else
				{
					dateTime = etime.AddSeconds(-etime.Second).AddMinutes(-num9).AddMinutes(-itv * num8 - num8);
					etime = dateTime.AddMinutes(num8);
				}
			}
			else
			{
				etime = etime.AddMinutes(-num8).AddMinutes(-num9);
				dateTime = etime.AddMinutes(-itv * num8);
			}
			val5.stime = dateTime;
			val5.etime = etime;
			dateTime2 = val5.stime;
			dateTime3 = val5.etime;
			enumerable2 = DIAE_data_hSQLRepository.GetCollectionby(val5, out pTotal);
			enumerable3 = enumerable2;
			break;
		}
		}
		if (val != null)
		{
			if (val.carbonEnable == 1)
			{
				enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime2, dateTime3, val.carbonId);
				num = enumerable?.Count() ?? 0;
				carbonValue = ((enumerable == null) ? 1m : enumerable.FirstOrDefault().Value);
			}
			else
			{
				num = 0;
				carbonValue = 1m;
			}
		}
		string text = DIAE_udService._GetFuncName(val3.Tag_Unit);
		val2.DataSc = ((val3 != null) ? val3.Tag_Decimal : 0);
		DateTime preTime = dateTime2;
		switch (text)
		{
		case "sum":
			if (enumerable2 == null)
			{
				break;
			}
			if (num == 0)
			{
				var anon7 = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Sum((DIAE_data_d d) => d.result)
					}).FirstOrDefault();
				val2.TextValue = ((anon7 == null) ? ((decimal?)null) : ((!anon7.result.HasValue) ? ((decimal?)null) : ((decimal?)anon7.result)));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else if (num == 1)
			{
				var anon8 = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Sum((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
					}).FirstOrDefault();
				val2.TextValue = ((anon8 == null) ? ((decimal?)null) : ((!anon8.result.HasValue) ? ((decimal?)null) : ((decimal?)anon8.result)));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else
			{
				if (num < 2)
				{
					break;
				}
				double? num14 = null;
				foreach (DIAE_carbonDetailMapModel carbonMap3 in enumerable)
				{
					carbonValue = carbonMap3.Value;
					new DateTime(carbonMap3.Year, carbonMap3.Month, 1);
					DIAE_carbonDetailMapModel val8 = (from a in enumerable
						where a.YM > carbonMap3.YM
						orderby a.YM
						select a).FirstOrDefault();
					DateTime tempTime3 = ((val8 == null) ? dateTime3 : new DateTime(val8.Year, val8.Month, 1));
					var anon9 = (from a in enumerable2
						where a.result.HasValue && a.ts < tempTime3 && a.ts >= preTime
						group a by a.tid into b
						select new
						{
							result = b.Sum((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
						}).FirstOrDefault();
					if (anon9 != null && anon9.result.HasValue)
					{
						num14 = ((!num14.HasValue) ? 0.0 : num14.Value) + anon9.result.Value;
					}
					preTime = tempTime3;
				}
				val2.TextValue = (decimal)num14.Value;
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			break;
		case "avg":
			if (array[1] == "0")
			{
				if (enumerable2 == null)
				{
					break;
				}
				if (num == 0)
				{
					var anon10 = (from a in enumerable2
						where a.result.HasValue
						group a by a.tid into b
						select new
						{
							result = b.Average((DIAE_data_d d) => d.result)
						}).FirstOrDefault();
					val2.TextValue = ((anon10 == null) ? ((decimal?)null) : ((!anon10.result.HasValue) ? ((decimal?)null) : ((decimal?)anon10.result)));
					val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
				}
				else if (num == 1)
				{
					var anon11 = (from a in enumerable2
						where a.result.HasValue
						group a by a.tid into b
						select new
						{
							result = b.Average((DIAE_data_d d) => d.result * Convert.ToDouble(carbonValue))
						}).FirstOrDefault();
					val2.TextValue = ((anon11 == null) ? ((decimal?)null) : ((!anon11.result.HasValue) ? ((decimal?)null) : ((decimal?)anon11.result)));
					val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
				}
				else
				{
					if (num < 2)
					{
						break;
					}
					decimal? num15 = null;
					decimal num16 = default(decimal);
					List<CarbonCalMapModel> list2 = new List<CarbonCalMapModel>();
					CarbonCalMapModel val9 = new CarbonCalMapModel();
					preTime = dateTime2;
					foreach (DIAE_carbonDetailMapModel carbonMap4 in enumerable)
					{
						carbonValue = carbonMap4.Value;
						val9 = new CarbonCalMapModel();
						new DateTime(carbonMap4.Year, carbonMap4.Month, 1);
						DIAE_carbonDetailMapModel val10 = (from a in enumerable
							where a.YM > carbonMap4.YM
							orderby a.YM
							select a).FirstOrDefault();
						DateTime tempTime4 = ((val10 == null) ? dateTime3 : new DateTime(val10.Year, val10.Month, 1));
						var anon12 = (from a in enumerable2
							where a.result.HasValue && a.ts < tempTime4 && a.ts >= preTime
							group a by a.tid into b
							select new
							{
								count = b.Count(),
								result = b.Average((DIAE_data_d d) => d.result * Convert.ToDouble(carbonValue))
							}).FirstOrDefault();
						preTime = tempTime4;
						if (anon12 != null)
						{
							val9.count = anon12.count;
							if (!num15.HasValue)
							{
								num15 = (decimal?)anon12.result;
							}
							else if (num15 < (decimal?)anon12.result)
							{
								num15 = (decimal?)anon12.result;
							}
						}
						val9.value = num15;
						list2.Add(val9);
					}
					num16 = list2.Select((CarbonCalMapModel x) => x.count).Sum();
					num15 = list2.Select((CarbonCalMapModel x) => x.value).Sum();
					val2.TextValue = ((!(num16 != 0m)) ? ((decimal?)null) : (num15.HasValue ? new decimal?(Math.Round((num15 / (decimal?)num16).Value, val3.Tag_Decimal)) : ((decimal?)null)));
					val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
				}
				break;
			}
			enumerable2 = null;
			if (num == 0)
			{
				list = new List<DIAE_data_d>();
				if (enumerable3 != null)
				{
					foreach (DIAE_data_d item in enumerable3)
					{
						list.Add(item);
					}
				}
				if (enumerable4 != null)
				{
					foreach (DIAE_data_d item2 in enumerable4)
					{
						list.Add(item2);
					}
				}
				if (enumerable5 != null)
				{
					foreach (DIAE_data_d item3 in enumerable5)
					{
						item3.result *= 60.0;
						list.Add(item3);
					}
				}
				if (enumerable6 != null)
				{
					foreach (DIAE_data_d item4 in enumerable6)
					{
						item4.result *= 60.0;
						list.Add(item4);
					}
				}
				if (enumerable7 != null)
				{
					foreach (DIAE_data_d item5 in enumerable7)
					{
						item5.result = item5.result * 60.0 * 24.0;
						list.Add(item5);
					}
				}
				pTotal = pTotal2 + pTotal3 + pTotal4 * 60 + pTotal5 * 60 + pTotal6 * 60 * 24;
				pTotal = ((pTotal == 0) ? 1 : pTotal);
				var anon13 = (from a in list.AsEnumerable()
					group a by a.tid into b
					select new
					{
						result = b.Sum((DIAE_data_d d) => d.result)
					}).FirstOrDefault();
				val2.TextValue = ((anon13 == null) ? ((decimal?)null) : ((!anon13.result.HasValue) ? ((decimal?)null) : new decimal?(Math.Round((decimal)anon13.result.Value / (decimal)pTotal, val3.Tag_Decimal))));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else if (num == 1)
			{
				list = new List<DIAE_data_d>();
				if (enumerable3 != null)
				{
					foreach (DIAE_data_d item6 in enumerable3)
					{
						list.Add(item6);
					}
				}
				if (enumerable4 != null)
				{
					foreach (DIAE_data_d item7 in enumerable4)
					{
						list.Add(item7);
					}
				}
				if (enumerable5 != null)
				{
					foreach (DIAE_data_d item8 in enumerable5)
					{
						item8.result *= 60.0;
						list.Add(item8);
					}
				}
				if (enumerable6 != null)
				{
					foreach (DIAE_data_d item9 in enumerable6)
					{
						item9.result *= 60.0;
						list.Add(item9);
					}
				}
				if (enumerable7 != null)
				{
					foreach (DIAE_data_d item10 in enumerable7)
					{
						item10.result = item10.result * 60.0 * 40.0;
						list.Add(item10);
					}
				}
				pTotal = pTotal2 + pTotal3 + pTotal4 * 60 + pTotal5 * 60 + pTotal6 * 60 * 24;
				pTotal = ((pTotal == 0) ? 1 : pTotal);
				var anon14 = (from a in list.AsEnumerable()
					group a by a.tid into b
					select new
					{
						result = b.Sum((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
					}).FirstOrDefault();
				val2.TextValue = ((anon14 == null) ? ((decimal?)null) : ((!anon14.result.HasValue) ? ((decimal?)null) : new decimal?(Math.Round((decimal)anon14.result.Value / (decimal)pTotal, val3.Tag_Decimal))));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else
			{
				if (num < 2)
				{
					break;
				}
				List<CarbonCalMapModel> list3 = new List<CarbonCalMapModel>();
				CarbonCalMapModel val11 = new CarbonCalMapModel();
				decimal? num17 = null;
				decimal num18 = default(decimal);
				foreach (DIAE_carbonDetailMapModel carbonMap5 in enumerable)
				{
					num3 = 0;
					num4 = 0;
					num5 = 0;
					num6 = 0;
					num7 = 0;
					list = new List<DIAE_data_d>();
					carbonValue = carbonMap5.Value;
					val11 = new CarbonCalMapModel();
					new DateTime(carbonMap5.Year, carbonMap5.Month, 1);
					DIAE_carbonDetailMapModel val12 = (from a in enumerable
						where a.YM > carbonMap5.YM
						orderby a.YM
						select a).FirstOrDefault();
					DateTime tempTime5 = ((val12 == null) ? dateTime3 : new DateTime(val12.Year, val12.Month, 1));
					if (enumerable3 != null)
					{
						IEnumerable<DIAE_data_d> enumerable8 = enumerable3.Where((DIAE_data_d a) => a.ts < tempTime5 && a.ts >= preTime);
						num3 = enumerable8.Count();
						foreach (DIAE_data_d item11 in enumerable8)
						{
							list.Add(item11);
						}
					}
					if (enumerable4 != null)
					{
						IEnumerable<DIAE_data_d> enumerable9 = enumerable4.Where((DIAE_data_d a) => a.ts < tempTime5 && a.ts >= preTime);
						num4 = enumerable9.Count();
						foreach (DIAE_data_d item12 in enumerable9)
						{
							list.Add(item12);
						}
					}
					if (enumerable5 != null)
					{
						IEnumerable<DIAE_data_d> enumerable10 = enumerable5.Where((DIAE_data_d a) => a.ts < tempTime5 && a.ts >= preTime);
						num5 = enumerable10.Count();
						foreach (DIAE_data_d item13 in enumerable10)
						{
							item13.result *= 60.0;
							list.Add(item13);
						}
					}
					if (enumerable6 != null)
					{
						IEnumerable<DIAE_data_d> enumerable11 = enumerable6.Where((DIAE_data_d a) => a.ts < tempTime5 && a.ts >= preTime);
						num6 = enumerable11.Count();
						foreach (DIAE_data_d item14 in enumerable11)
						{
							item14.result *= 60.0;
							list.Add(item14);
						}
					}
					if (enumerable7 != null)
					{
						IEnumerable<DIAE_data_d> enumerable12 = enumerable7.Where((DIAE_data_d a) => a.ts < tempTime5 && a.ts >= preTime);
						num7 = enumerable12.Count();
						foreach (DIAE_data_d item15 in enumerable12)
						{
							item15.result = item15.result * 60.0 * 24.0;
							list.Add(item15);
						}
					}
					pTotal = num3 + num4 + num5 * 60 + num6 * 60 + num7 * 60 * 24;
					var anon15 = (from a in list
						group a by a.tid into b
						select new
						{
							result = b.Sum((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
						}).FirstOrDefault();
					val11 = new CarbonCalMapModel();
					val11.count = pTotal;
					num17 = ((anon15 == null) ? ((decimal?)null) : ((!anon15.result.HasValue) ? ((decimal?)null) : ((decimal?)anon15.result)));
					val11.value = num17;
					list3.Add(val11);
					preTime = tempTime5;
				}
				num18 = list3.Select((CarbonCalMapModel x) => x.count).Sum();
				num17 = list3.Select((CarbonCalMapModel x) => x.value).Sum();
				val2.TextValue = ((!(num18 != 0m)) ? ((decimal?)null) : (num17.HasValue ? new decimal?(Math.Round((num17 / (decimal?)num18).Value, val3.Tag_Decimal)) : ((decimal?)null)));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			break;
		case "min":
			if (enumerable2 == null)
			{
				break;
			}
			if (num == 0)
			{
				var anon4 = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Min((DIAE_data_d d) => d.result)
					}).FirstOrDefault();
				val2.TextValue = ((anon4 == null) ? ((decimal?)null) : ((decimal?)anon4.result));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else if (num == 1)
			{
				var anon5 = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Min((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
					}).FirstOrDefault();
				val2.TextValue = ((anon5 == null) ? ((decimal?)null) : ((decimal?)anon5.result));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else
			{
				if (num < 2)
				{
					break;
				}
				double? num13 = null;
				foreach (DIAE_carbonDetailMapModel carbonMap2 in enumerable)
				{
					carbonValue = carbonMap2.Value;
					new DateTime(carbonMap2.Year, carbonMap2.Month, 1);
					DIAE_carbonDetailMapModel val7 = (from a in enumerable
						where a.YM > carbonMap2.YM
						orderby a.YM
						select a).FirstOrDefault();
					DateTime tempTime2 = ((val7 == null) ? dateTime3 : new DateTime(val7.Year, val7.Month, 1));
					var anon6 = (from a in enumerable2
						where a.result.HasValue && a.ts < tempTime2 && a.ts >= preTime
						group a by a.tid into b
						select new
						{
							result = b.Min((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
						}).FirstOrDefault();
					preTime = tempTime2;
					if (anon6 == null)
					{
						continue;
					}
					if (!num13.HasValue)
					{
						if (anon6.result.HasValue)
						{
							num13 = anon6.result.Value;
						}
					}
					else if (anon6.result.HasValue && num13 > anon6.result.Value)
					{
						num13 = anon6.result;
					}
				}
				val2.TextValue = ((!num13.HasValue) ? ((decimal?)null) : ((decimal?)num13));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			break;
		case "max":
			if (enumerable2 == null)
			{
				break;
			}
			if (num == 0)
			{
				var anon = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Max((DIAE_data_d d) => d.result)
					}).FirstOrDefault();
				val2.TextValue = ((anon == null) ? ((decimal?)null) : ((decimal?)anon.result));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else if (num == 1)
			{
				var anon2 = (from a in enumerable2
					where a.result.HasValue
					group a by a.tid into b
					select new
					{
						result = b.Max((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
					}).FirstOrDefault();
				val2.TextValue = ((anon2 == null) ? ((decimal?)null) : ((decimal?)anon2.result));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			else
			{
				if (num < 2)
				{
					break;
				}
				double? num12 = null;
				foreach (DIAE_carbonDetailMapModel carbonMap in enumerable)
				{
					carbonValue = carbonMap.Value;
					new DateTime(carbonMap.Year, carbonMap.Month, 1);
					DIAE_carbonDetailMapModel val6 = (from a in enumerable
						where a.YM > carbonMap.YM
						orderby a.YM
						select a).FirstOrDefault();
					DateTime tempTime1 = ((val6 == null) ? dateTime3 : new DateTime(val6.Year, val6.Month, 1));
					var anon3 = (from a in enumerable2
						where a.result.HasValue && a.ts < tempTime1 && a.ts >= preTime
						group a by a.tid into b
						select new
						{
							result = b.Max((DIAE_data_d d) => d.result) * Convert.ToDouble(carbonValue)
						}).FirstOrDefault();
					preTime = tempTime1;
					if (anon3 == null)
					{
						continue;
					}
					if (!num12.HasValue)
					{
						if (anon3.result.HasValue)
						{
							num12 = anon3.result.Value;
						}
					}
					else if (anon3.result.HasValue && num12 < anon3.result.Value)
					{
						num12 = anon3.result;
					}
				}
				val2.TextValue = ((!num12.HasValue) ? ((decimal?)null) : ((decimal?)num12));
				val2.SeriesValue = ((!val2.TextValue.HasValue) ? 0m : val2.TextValue.Value);
			}
			break;
		}
		val2.SeriesValue = Math.Round(val2.SeriesValue, val2.DataSc);
		val2.DataVal = val2.SeriesValue.ToString();
		val2.TextValue = ((!val2.TextValue.HasValue) ? ((decimal?)null) : new decimal?(Math.Round(val2.TextValue.Value, val2.DataSc)));
		val2.DataVal = ((!val2.TextValue.HasValue) ? "" : val2.TextValue.ToString());
		IEnumerable<DIAE_tcvMapModel> collections = DIAE_tcvSQLRepository.GetCollections(tid);
		val2.SeriesName = "";
		if (collections != null)
		{
			foreach (DIAE_tcvMapModel item16 in collections)
			{
				if (val2.DataVal == ((DIAE_tcv)item16).val)
				{
					val2.SeriesName = ((DIAE_tcv)item16).msg;
					break;
				}
			}
		}
		return val2;
	}

	public ChartModel GetHisWithCorValWithCond(int tid, string kid, string itvtp, int itv, string cond, string carbons)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		ChartModel val = new ChartModel();
		val = GetHisWithCorVal(tid, kid, itvtp, itv, carbons);
		string[] array = cond.Split(';');
		if (array.Length != 0)
		{
			CompareModel compareModel = new CompareModel();
			compareModel.Val1 = 0f;
			float num = 0f;
			float result = 0f;
			float result2 = 0f;
			for (int i = 0; i < array.Length; i++)
			{
				num = 0f;
				if (!val.TextValue.HasValue)
				{
					continue;
				}
				compareModel = new CompareModel();
				if (float.TryParse(val.DataVal, out num))
				{
					compareModel.Val1 = num;
				}
				compareModel.Val2 = 0f;
				compareModel.Val3 = 0f;
				UITextCondModel uITextCondModel = DataHandlerCommon.ConvertToJsonObject<UITextCondModel>(array[i]);
				if (uITextCondModel == null)
				{
					continue;
				}
				string tp = uITextCondModel.tp1;
				string op = uITextCondModel.op;
				string s = uITextCondModel.tid.ToString();
				string s2 = uITextCondModel.tid2.ToString();
				string s3 = uITextCondModel.eid.ToString();
				string s4 = uITextCondModel.eid2.ToString();
				int result3 = 0;
				int result4 = 0;
				short result5 = 0;
				short result6 = 0;
				short result7 = 0;
				short result8 = 0;
				_ = uITextCondModel.kid;
				_ = uITextCondModel.kid;
				string clr = uITextCondModel.clr;
				string disp = uITextCondModel.disp;
				compareModel.Op = op;
				switch (tp)
				{
				case "CT":
					if (float.TryParse(s, out result))
					{
						compareModel.Val2 = result;
					}
					if (op == "BT" && float.TryParse(s2, out result2))
					{
						compareModel.Val3 = result2;
					}
					break;
				case "LOOP":
				{
					ChartModel val3 = new ChartModel();
					if (short.TryParse(s, out result5) && short.TryParse(s3, out result7))
					{
						val3 = GetLoopHistory(result5, kid, result7, disp, uITextCondModel.ecc, itvtp, itv, "");
						if (!val3.TextValue.HasValue)
						{
							continue;
						}
						if (float.TryParse(val3.SeriesValue.ToString(), out result))
						{
							compareModel.Val2 = result;
						}
					}
					if (op == "BT" && short.TryParse(s2, out result6) && short.TryParse(s4, out result8))
					{
						val3 = GetLoopHistory(result6, kid, result8, disp, uITextCondModel.ecc2, itvtp, itv, "");
						if (!val3.TextValue.HasValue)
						{
							continue;
						}
						if (float.TryParse(val3.SeriesValue.ToString(), out result2))
						{
							compareModel.Val3 = result2;
						}
					}
					break;
				}
				case "Tag":
				case "FB":
				{
					ChartModel val2 = new ChartModel();
					if (int.TryParse(s, out result3))
					{
						val2 = GetHisWithCorVal(result3, kid, itvtp, itv, "");
						if (!val2.TextValue.HasValue)
						{
							continue;
						}
						if (float.TryParse(val2.SeriesValue.ToString(), out result))
						{
							compareModel.Val2 = result;
						}
					}
					if (op == "BT" && int.TryParse(s2, out result4))
					{
						val2 = GetHisWithCorVal(result4, kid, itvtp, itv, "");
						if (!val2.TextValue.HasValue)
						{
							continue;
						}
						if (float.TryParse(val2.SeriesValue.ToString(), out result2))
						{
							compareModel.Val3 = result2;
						}
					}
					break;
				}
				}
				if (CompareResult(compareModel))
				{
					val.DataClr = clr;
					break;
				}
			}
		}
		return val;
	}
}
