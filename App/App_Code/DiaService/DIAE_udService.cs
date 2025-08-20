using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Dapper;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DiaService;

public class DIAE_udService
{
	public class CMDModel
	{
		public string name;

		public List<DIAE_data_h> series;
	}

	public JArray GetMiscMultiBlineData(DIAE_udQbeModel udQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected O, but got Unknown
		ChartPropertyModel val = new ChartPropertyModel();
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
		DIAE_udMapModel val2 = DIAE_udSQLRepository.GetObject(udQbe.hid, udQbe.kid);
		string[] array = new string[0];
		string[] array2 = new string[0];
		string[] array3 = new string[0];
		string[] array4 = new string[0];
		int[] array5 = new int[0];
		int[] array6 = new int[0];
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<short> list4 = new List<short>();
		string[] array7 = new string[0];
		new JArray();
		dynamic val3 = null;
		DIAE_EQMapModel val4 = new DIAE_EQMapModel();
		DIAE_pgMapModel val5 = new DIAE_pgMapModel();
		DIAE_TAGMapModel val6 = new DIAE_TAGMapModel();
		DIAE_hierarchyMapModel val7 = new DIAE_hierarchyMapModel();
		DIAE_energytypeMapModel val8 = new DIAE_energytypeMapModel();
		short result = 1;
		string name = "";
		DIAE_biimapQbeModel val9 = new DIAE_biimapQbeModel();
		ChartMMBTimeModel val10 = new ChartMMBTimeModel();
		string text = "";
		int num = 1;
		bool flag = false;
		List<DateTime> list5 = new List<DateTime>();
		string text2 = "";
		if (val2 == null)
		{
			return JArray.Parse("[]");
		}
		if (val2.hid == "")
		{
			return JArray.Parse("[]");
		}
		if (!string.IsNullOrEmpty(val2.html))
		{
			val = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(val2.html);
			if (val == null)
			{
				return JArray.Parse("[]");
			}
			array = val2.udtp.Split(';');
			array2 = val2.hl.Split(';');
			array3 = val2.tid.Split(';');
			array4 = val2.kl.Split(';');
			array5 = ((val.fhiers == null) ? new int[0] : val.fhiers.ToArray());
			if (val.eccs != null)
			{
				array6 = val.eccs.ToArray();
			}
			string[] array8 = array4;
			foreach (string kid in array8)
			{
				diaQryCondObj.AddKid(kid);
			}
			array8 = array;
			foreach (string type in array8)
			{
				diaQryCondObj.AddType(type);
			}
			array8 = array2;
			foreach (string eq in array8)
			{
				diaQryCondObj.AddEq(eq);
			}
			array8 = array3;
			foreach (string tag in array8)
			{
				diaQryCondObj.AddTag(tag);
			}
			int[] array9 = array6;
			foreach (int ecc in array9)
			{
				diaQryCondObj.AddEcc(ecc);
			}
			array9 = array5;
			foreach (int fac in array9)
			{
				diaQryCondObj.AddFac(fac);
			}
			val3 = JObject.Parse(val2.html);
			array7 = ((JToken)(JArray)val3.dataclrs).ToObject<string[]>();
			int num2 = 0;
			array8 = array;
			foreach (string text3 in array8)
			{
				if ("Tag" == text3)
				{
					val4 = DIAE_eqSQLRepository.GetObject(Convert.ToInt32(array2[num2]));
					if (val4 != null)
					{
						name = val4.Eq_Name;
						val5 = DIAE_pgSQLRepository.GetObject(val4.Eq_Pgid, val4.Eq_Kid);
						if (val5 != null)
						{
							list4.Add(val5.hier);
						}
					}
					diaQryCondObj.AddName(name);
					diaQryCondObj.AddShift(0);
				}
				else if ("FB" == text3)
				{
					val4 = DIAE_eqSQLRepository.GetObject(Convert.ToInt32(array2[num2]));
					if (val4 != null)
					{
						name = val4.Eq_Name;
					}
					val6 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(array3[num2]), array4[num2]);
					int sht = 0;
					if (val6 != null)
					{
						sht = Convert.ToInt32(val6.Tag_It);
						list4.Add(val6.Tag_HierId);
					}
					diaQryCondObj.AddName(name);
					diaQryCondObj.AddShift(sht);
				}
				else if ("Hier" == text3)
				{
					val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(array3[num2]), array4[num2]);
					val8 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(array2[num2]), array4[num2]);
					if (val != null)
					{
						short.TryParse(val.eg, out result);
					}
					diaQryCondObj.AddName(val7.name + "-" + val8.name);
					diaQryCondObj.AddDisplay(result.ToString());
					diaQryCondObj.AddShift(0);
					list4.Add(Convert.ToInt16(array3[num2]));
				}
				else if ("Cate" == text3)
				{
					val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(array2[num2]), array4[num2]);
					val8 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(array3[num2]), array4[num2]);
					if (val != null)
					{
						short.TryParse(val.eg, out result);
					}
					diaQryCondObj.AddName(val8.name + "-" + val7.name);
					diaQryCondObj.AddDisplay(result.ToString());
					diaQryCondObj.AddShift(0);
					list4.Add(Convert.ToInt16(array2[num2]));
				}
				else if ("Input" == text3)
				{
					list.Add($"\"{array2[num2]}\"");
					list2.Add(array3[num2]);
					list3.Add($"\"{array7[num2]}\"");
					diaQryCondObj.AddName(array2[num2]);
					diaQryCondObj.AddShift(0);
				}
				else if ("Fac" == text3)
				{
					int value2 = val.fhiers.ToArray()[num2];
					val9.bii_id = Convert.ToInt32(array3[num2]);
					val9.hier_id = Convert.ToInt16(value2);
					text = (from a in DIAE_biimapSQLRepository.GetCollectionsBy(val9)
						select a.name).Distinct().FirstOrDefault();
					string text4 = (from a in DIAE_biiSQLRepository.GetCollectionsBy(new DIAE_biiQbeModel
						{
							bii_type = Convert.ToInt32(array3[num2]),
							bii_id = Convert.ToInt32(array2[num2])
						})
						select a.name).Distinct().FirstOrDefault();
					val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(value2), array4[num2]);
					diaQryCondObj.AddName(val7.name + " " + text + " " + text4);
					diaQryCondObj.AddShift(0);
				}
				num2++;
			}
			text = (string.IsNullOrEmpty(udQbe.dtype) ? val.dtype : udQbe.dtype);
			flag = (string.IsNullOrEmpty(udQbe.dtype) ? ("Y" == val.chk) : (udQbe.chk == "Y"));
			num = (string.IsNullOrEmpty(udQbe.dtype) ? ((val.dval == 0) ? 1 : val.dval) : udQbe.dval);
			val10 = _GetMMBTimeModel(text, flag, num);
			diaQryCondObj.SetTime(val10.start, val10.end);
			diaQryCondObj.SetDataType(val10.prd);
			if (text == "W" || text == "M")
			{
				list5 = _GetHolidaybyHierId(list4, val10.start, val10.end);
			}
			if (list5.Count > 0)
			{
				for (int num3 = 0; num3 <= list5.Count - 1; num3++)
				{
					text2 += ((text2 == "") ? list5[num3].Subtract(value).TotalMilliseconds.ToString() : ("," + list5[num3].Subtract(value).TotalMilliseconds));
				}
			}
		}
		string text5 = new DiaAM().GetHisByCondition(diaQryCondObj);
		if (text5 == "" && diaQryCondObj.TypeList.Count() == 1 && diaQryCondObj.TypeList.FirstOrDefault() == "")
		{
			text5 = "{}";
		}
		string text6 = ((list.Count == 0) ? "" : string.Join(",", list));
		string text7 = ((list2.Count == 0) ? "" : string.Join(",", list2));
		string text8 = ((list3.Count == 0) ? "" : string.Join(",", list3));
		string text9 = "{\"blineinfo\":[{\"name\":[" + text6 + "],\"value\":[" + text7 + "],";
		text9 = text9 + "\"color\":[" + text8 + "]}]}";
		string arg = "{\"plotbandsinfo\":[" + text2 + "]}";
		return JArray.Parse($"[{text5},{text9},{arg}]");
	}

	public ChartMMBTimeModel _GetMMBTimeModel(string DateType, bool CheckThis, int diff)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		DateTime now = DateTime.Now;
		DateTime start = now;
		DateTime end = now;
		string prd = "";
		ChartMMBTimeModel val = new ChartMMBTimeModel();
		switch (DateType)
		{
		case "Y":
			if (CheckThis)
			{
				start = new DateTime(now.Year, 1, 1, 0, 0, 0);
				end = start.AddMonths(12).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				start = end.AddMonths(-11);
				end = end.AddMonths(1).AddSeconds(-1.0);
			}
			prd = "M";
			break;
		case "Q":
			if (CheckThis)
			{
				start = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				if (start.Month % 3 == 0)
				{
					start = start.AddMonths(-2);
				}
				else if (2 == start.Month % 3)
				{
					start = start.AddMonths(-1);
				}
				end = start.AddMonths(3).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				start = end.AddMonths(-2);
				end = end.AddMonths(1).AddSeconds(-1.0);
			}
			prd = "M";
			break;
		case "M":
			if (CheckThis)
			{
				start = new DateTime(now.Year, now.Month, 1, 0, 0, 0);
				end = start.AddMonths(1).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = end.AddDays(-29.0);
				end = end.AddDays(1.0).AddSeconds(-1.0);
			}
			prd = "D";
			break;
		case "W":
			if (CheckThis)
			{
				start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = start.AddDays(-1 * (int)start.DayOfWeek);
				end = start.AddDays(7.0).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				start = end.AddDays(-6.0);
				end = end.AddDays(1.0).AddSeconds(-1.0);
			}
			prd = "D";
			break;
		case "D":
			if (CheckThis)
			{
				start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				end = start.AddDays(1.0).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				start = end.AddHours(-23.0);
				end = end.AddHours(1.0).AddSeconds(-1.0);
			}
			prd = "Hr";
			break;
		case "HR":
			if (CheckThis)
			{
				start = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
				end = start.AddHours(diff).AddSeconds(-1.0);
			}
			else
			{
				end = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
				start = end.AddHours(-diff);
			}
			prd = "MT";
			break;
		}
		val.prd = prd;
		val.start = start;
		val.end = end;
		return val;
	}

	public List<DateTime> _GetHolidaybyHierId(List<short> hierlist, DateTime stime, DateTime etime)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		List<DateTime> result = new List<DateTime>();
		int pTotal = 0;
		IEnumerable<DIAE_hierarchyMapModel> collectionby = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			hiers = hierlist
		}, out pTotal);
		if (collectionby != null)
		{
			List<short> id_clds = collectionby.Select((DIAE_hierarchyMapModel a) => a.id_cld).Distinct().ToList();
			IEnumerable<DIAE_hdMapModel> collectionby2 = DIAE_hdSQLRepository.GetCollectionby(new DIAE_hdQbeModel
			{
				id_clds = id_clds,
				s_time = stime.ToString("yyyy-MM-dd"),
				e_time = etime.ToString("yyyy-MM-dd")
			}, out pTotal);
			if (collectionby2 != null)
			{
				result = collectionby2.Select((DIAE_hdMapModel a) => a.ts).Distinct().ToList();
			}
		}
		return result;
	}

	public JArray _GetChart(string hid, string kid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartParameterModel val = new ChartParameterModel();
		val.ChartDeviceID = kid;
		val.ChartHid = hid;
		val.ChartConnectionString = DaoConst.ConnString;
		val.ChartDataBaseType = DataHandlerCommon.GetDBType();
		return GetMultiItemResult(val);
	}

	public JArray GetMultiItemResult(ChartParameterModel pPara)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Expected O, but got Unknown
		//IL_044c: Expected O, but got Unknown
		//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Expected O, but got Unknown
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Expected O, but got Unknown
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Expected O, but got Unknown
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Expected O, but got Unknown
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Expected O, but got Unknown
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected O, but got Unknown
		//IL_0bc1: Expected O, but got Unknown
		//IL_0e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Expected O, but got Unknown
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2f: Expected O, but got Unknown
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Expected O, but got Unknown
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6d: Expected O, but got Unknown
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Expected O, but got Unknown
		//IL_0f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f76: Expected O, but got Unknown
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Expected O, but got Unknown
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc5: Expected O, but got Unknown
		//IL_1012: Unknown result type (might be due to invalid IL or missing references)
		//IL_1019: Expected O, but got Unknown
		//IL_1358: Unknown result type (might be due to invalid IL or missing references)
		//IL_1362: Expected O, but got Unknown
		//IL_136a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1374: Expected O, but got Unknown
		//IL_137c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1386: Expected O, but got Unknown
		//IL_1049: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Expected O, but got Unknown
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1009: Expected O, but got Unknown
		//IL_10ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b7: Expected O, but got Unknown
		//IL_108d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1097: Expected O, but got Unknown
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Expected O, but got Unknown
		//IL_120d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1214: Expected O, but got Unknown
		//IL_1214: Unknown result type (might be due to invalid IL or missing references)
		//IL_121b: Expected O, but got Unknown
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Expected O, but got Unknown
		//IL_1253: Unknown result type (might be due to invalid IL or missing references)
		//IL_125d: Expected O, but got Unknown
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Expected O, but got Unknown
		//IL_1287: Unknown result type (might be due to invalid IL or missing references)
		//IL_1291: Expected O, but got Unknown
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ae: Expected O, but got Unknown
		//IL_12c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Expected O, but got Unknown
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Expected O, but got Unknown
		//IL_0884: Expected O, but got Unknown
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_1323: Unknown result type (might be due to invalid IL or missing references)
		//IL_132d: Expected O, but got Unknown
		string text = "";
		JObject val = new JObject();
		DIAE_udMapModel val2 = DIAE_udSQLRepository.GetObject(pPara.ChartHid, pPara.ChartDeviceID);
		DIAE_udgroupdetailQbeModel val3 = new DIAE_udgroupdetailQbeModel();
		ChartPropertyModel val4 = new ChartPropertyModel();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string pUnit = "";
		short num = 0;
		short num2 = 0;
		string text6 = "";
		string text7 = "";
		string[] vKids = new string[0];
		string[] array = new string[0];
		string[] array2 = new string[0];
		string[] array3 = new string[0];
		string[] array4 = new string[0];
		string[] array5 = new string[0];
		string[] array6 = new string[0];
		JArray val5 = new JArray();
		ChartTimeModel val6 = new ChartTimeModel();
		ChartModel val7 = new ChartModel();
		DIAE_TAGMapModel val8 = new DIAE_TAGMapModel();
		DIAE_hierarchyMapModel val9 = new DIAE_hierarchyMapModel();
		DIAE_energytypeMapModel val10 = new DIAE_energytypeMapModel();
		new DIAE_loopmapQbeModel();
		DIAE_udgroupMapModel val11 = new DIAE_udgroupMapModel();
		ChartPropertyModel val12 = new ChartPropertyModel();
		IEnumerable<DIAE_udgroupdetailMapModel> enumerable = null;
		DIAE_unMapModel val13 = new DIAE_unMapModel();
		if (val2 != null)
		{
			text2 = val2.kl;
			text3 = val2.tid;
			text4 = val2.udtp;
			text5 = val2.hl;
			vKids = text2.Split(';');
			array = text3.Split(';');
			array2 = text4.Split(';');
			array3 = text5.Split(';');
			if (pPara.ChartDropDownid != 0)
			{
				text3 = pPara.ChartDropDownid.ToString();
				array = text3.Split(';');
				text4 = "Group";
				array2 = text4.Split(';');
			}
			string.Compare(text4, "SrcSwitchButton", StringComparison.OrdinalIgnoreCase);
			val4 = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(val2.html);
			if (array.Length >= 1)
			{
				int num3 = array.Length;
				int i;
				for (i = 0; i <= num3 - 1; i++)
				{
					if (!(array[i] != ""))
					{
						continue;
					}
					if (array2[i] != "Group")
					{
						pPara.ChartisHoliday = val4.chk == "Y";
						pPara.ChartType = val4.sertp;
						pPara.ChartDataType = ((pPara.ChartDataType == "") ? val4.dtype : pPara.ChartDataType);
						pPara.ChartClass = ((pPara.ChartClass == "") ? val4.ddtype : pPara.ChartClass);
						val6 = _GetTimeModel(pPara.ChartClass, pPara.ChartDataType);
						pPara.ChartEndTime = val6.ChartEndTime;
						pPara.ChartStartTime = val6.ChartStartTime;
						if (val4.carbons != null && val4.carbons.Count() >= i + 1)
						{
							pPara.ChartCarbon = val4.carbons.ToArray()[i];
						}
					}
					if (!(array2[i] == "Tag") && !(array2[i] == "FB") && !(array2[i] == "SCRIPT"))
					{
						if (array2[i] == "LOOP")
						{
							DIAE_udloopmapMapModel val14 = DIAE_udloopmapSQLRepository.GetObject(Convert.ToInt16(array[i]));
							val9 = DIAE_hierarchySQLRepository.GetObject(val14.hier_id, vKids[i]);
							val10 = DIAE_energytypeSQLRepository.GetObject(val14.egy_id, vKids[i]);
							DIAE_loopmapQbeModel val15 = new DIAE_loopmapQbeModel
							{
								hier_id = val14.hier_id,
								kid = vKids[i],
								egy_id = val14.egy_id,
								OrderBy = "kid"
							};
							if (val4.eccs != null && val4.eccs.Count() >= i)
							{
								val4.ecc = val4.eccs.ToArray()[i];
							}
							val7 = _GetChartData_Hier(val15, pPara, val4, out pUnit);
							if (pUnit != "tag")
							{
								val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
								if (val13 != null)
								{
									pUnit = val13.abbreviation;
								}
							}
							else
							{
								val13 = DIAE_unSQLRepository.GetObject(DIAE_tagSQLRepository.GetObject(Convert.ToInt16(val8.Tag_Reg), vKids[i]).Tag_Unit, "en-us");
								if (val13 != null)
								{
									pUnit = val13.abbreviation;
								}
							}
							string text8 = ((val9 != null) ? val9.name : "Undefined");
							string text9 = ((val10 != null) ? val10.name : "Undefined");
							val7.SeriesName = text8 + "-" + text9;
							val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
						}
						else if (!(array2[i] == "Hier") && !(array2[i] == "Cate"))
						{
							if (array2[i] == "Ipt")
							{
								val7 = new ChartModel();
								val7.SeriesName = array[i];
								val7.SeriesValue = Convert.ToDecimal(array3[i]);
								val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartDataType));
							}
							else if (array2[i] == "Group")
							{
								int num4 = 0;
								num4 = (val3.groupid = ((pPara.ChartDropDownid == 0) ? Convert.ToInt32(array[i]) : pPara.ChartDropDownid));
								val11 = DIAE_udgroupSQLRepository.GetObject(num4);
								val2.udnm = val11.groupname;
								enumerable = DIAE_udgroupdetailSQLRepository.GetCollectionby(val3);
								if (enumerable != null)
								{
									array4 = enumerable.FirstOrDefault().tid.Split(';');
									array5 = enumerable.FirstOrDefault().hl.Split(';');
									val12 = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(enumerable.FirstOrDefault().html);
									val4 = val12;
									val4.ugrp = 1;
									val6 = _GetTimeModel(val12.ddtype, val12.dtype);
									pPara.ChartEndTime = val6.ChartEndTime;
									pPara.ChartStartTime = val6.ChartStartTime;
									pPara.ChartisHoliday = val12.chk == "Y";
									pPara.ChartType = val12.sertp;
									pPara.ChartDataType = val12.dtype;
									pPara.ChartClass = val12.ddtype;
									if (array4.Length != 0)
									{
										array6 = enumerable.FirstOrDefault().udtp.Split(';');
										array = array4;
										array3 = array5;
										for (int j = 0; j <= array4.Length - 1; j++)
										{
											if (val4.carbons != null && val4.carbons.Count() >= j + 1)
											{
												pPara.ChartCarbon = val4.carbons.ToArray()[j];
											}
											switch (array6[j])
											{
											case "Ipt":
												val7 = new ChartModel();
												val7.SeriesName = array4[j];
												val7.SeriesValue = Convert.ToDecimal(array5[j]);
												val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartDataType));
												break;
											case "Hier":
											case "Cate":
											{
												if (array6[j] == "Hier")
												{
													num = Convert.ToInt16(array4[j]);
													num2 = Convert.ToInt16(array5[j]);
												}
												else
												{
													num = Convert.ToInt16(array5[j]);
													num2 = Convert.ToInt16(array4[j]);
												}
												val9 = DIAE_hierarchySQLRepository.GetObject(num, DaoConst.KidValue);
												val10 = DIAE_energytypeSQLRepository.GetObject(num2, DaoConst.KidValue);
												DIAE_loopmapQbeModel val16 = new DIAE_loopmapQbeModel
												{
													hier_id = num,
													kid = DaoConst.KidValue,
													egy_id = num2,
													OrderBy = "kid"
												};
												val7 = new ChartModel();
												val7 = _GetChartData_Hier(val16, pPara, val12, out pUnit);
												val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
												if (val13 != null)
												{
													pUnit = val13.abbreviation;
												}
												text6 = ((val9 != null) ? val9.name : "Undefined");
												text7 = ((val10 != null) ? val10.name : "Undefined");
												val7.SeriesName = ((array6[j] == "Hier") ? (text6 + "-" + text7) : (text7 + "-" + text6));
												val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
												break;
											}
											case "Tag":
											case "FB":
												val8 = new DIAE_TAGMapModel();
												val8 = DIAE_tagSQLRepository.GetObject(Convert.ToInt16(array4[j]), DaoConst.KidValue);
												val7 = _GetChartData(val8, pPara);
												val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
												pUnit = val8.Tag_Unit;
												val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
												if (val13 != null)
												{
													pUnit = val13.abbreviation;
												}
												break;
											}
										}
									}
								}
							}
							else if (string.Equals(array2[i], "SrcSwitchButton", StringComparison.CurrentCultureIgnoreCase))
							{
								foreach (DIAE_TAGMapModel item in from eachTag in DIAE_tag_group_mapSQLRepository.GetByGroupId(DIAE_ud_src_btn_groupSQLRepository.GetById(Convert.ToInt32(text3)).active_tgid)
									select DIAE_tagSQLRepository.GetObject(eachTag.tid, vKids[i]))
								{
									val7 = _GetChartData(item, pPara);
									val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
									pUnit = item.Tag_Unit;
									if (pUnit != "tag")
									{
										val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
										if (val13 != null)
										{
											pUnit = val13.abbreviation;
										}
									}
									else
									{
										val13 = DIAE_unSQLRepository.GetObject(DIAE_tagSQLRepository.GetObject(Convert.ToInt16(val8.Tag_Reg), vKids[i]).Tag_Unit, "en-us");
										if (val13 != null)
										{
											pUnit = val13.abbreviation;
										}
									}
								}
							}
						}
						else
						{
							short num6 = 0;
							short num7 = 0;
							if (array2[i] == "Hier")
							{
								num6 = Convert.ToInt16(array[i]);
								num7 = Convert.ToInt16(array3[i]);
							}
							else
							{
								num6 = Convert.ToInt16(array3[i]);
								num7 = Convert.ToInt16(array[i]);
							}
							val9 = DIAE_hierarchySQLRepository.GetObject(num6, vKids[i]);
							val10 = DIAE_energytypeSQLRepository.GetObject(num7, vKids[i]);
							DIAE_loopmapQbeModel val17 = new DIAE_loopmapQbeModel
							{
								hier_id = num6,
								kid = vKids[i],
								egy_id = num7,
								OrderBy = "kid"
							};
							if (val4.eccs != null && val4.eccs.Count() >= i)
							{
								val4.ecc = val4.eccs.ToArray()[i];
							}
							val7 = _GetChartData_Hier(val17, pPara, val4, out pUnit);
							if (pUnit != "tag")
							{
								val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
								if (val13 != null)
								{
									pUnit = val13.abbreviation;
								}
							}
							else
							{
								val13 = DIAE_unSQLRepository.GetObject(DIAE_tagSQLRepository.GetObject(Convert.ToInt16(val8.Tag_Reg), vKids[i]).Tag_Unit, "en-us");
								if (val13 != null)
								{
									pUnit = val13.abbreviation;
								}
							}
							string text10 = ((val9 != null) ? val9.name : "Undefined");
							string text11 = ((val10 != null) ? val10.name : "Undefined");
							val7.SeriesName = ((array2[i] == "Hier") ? (text10 + "-" + text11) : (text11 + "-" + text10));
							val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
						}
					}
					else
					{
						val8 = DIAE_tagSQLRepository.GetObject(Convert.ToInt16(array[i]), vKids[i]);
						val7 = _GetChartData(val8, pPara);
						val5.Add((JToken)(object)_GetItemJsonArray(val7, pPara.ChartType));
						pUnit = val8.Tag_Unit;
						if (pUnit != "tag")
						{
							val13 = DIAE_unSQLRepository.GetObject(pUnit, "en-us");
							if (val13 != null)
							{
								pUnit = val13.abbreviation;
							}
						}
						else
						{
							val13 = DIAE_unSQLRepository.GetObject(DIAE_tagSQLRepository.GetObject(Convert.ToInt16(val8.Tag_Reg), vKids[i]).Tag_Unit, "en-us");
							if (val13 != null)
							{
								pUnit = val13.abbreviation;
							}
						}
					}
					if (val4.ugrp == 1)
					{
						num3 = 1;
					}
					if (!string.IsNullOrEmpty(pPara.ChartCarbon))
					{
						UDCarbonMapModel val18 = new UDCarbonMapModel();
						val18 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(pPara.ChartCarbon);
						if (val18.carbonEnable == 1)
						{
							DIAE_carbonMapModel val19 = DIAE_carbonSQLRepository.getObject(val18.carbonId);
							if (val19 != null)
							{
								pUnit = val19.Unm;
							}
						}
					}
					if (!pPara.ChartType.Contains("column") && !pPara.ChartType.Contains("bar"))
					{
						if (pPara.ChartType.Contains("pie"))
						{
							if (i == 0)
							{
								((JContainer)val).Add((object)new JProperty("name", (object)val2.udnm));
								((JContainer)val).Add((object)new JProperty("un", (object)pUnit));
								((JContainer)val).Add((object)new JProperty("tagval", (object)val7.SeriesValue));
							}
							if (i == num3 - 1)
							{
								((JContainer)val).Add((object)new JProperty("data", (object)val5));
								text += ((object)val).ToString();
							}
						}
						continue;
					}
					if (i == num3 - 1)
					{
						((JContainer)val).Add((object)new JProperty("name", (object)val2.udnm));
						((JContainer)val).Add((object)new JProperty("un", (object)pUnit));
						JArray val20 = new JArray();
						JArray val21 = new JArray();
						JArray val22 = new JArray();
						double num8 = 0.0;
						int count = ((JContainer)val5).Count;
						for (int num9 = 0; num9 <= count - 1; num9++)
						{
							num8 += ((val5[num9][(object)1] == null) ? 0.0 : Convert.ToDouble(((object)val5[num9][(object)1]).ToString()));
						}
						double num10 = 0.0;
						for (int num11 = 0; num11 <= count - 1; num11++)
						{
							JObject val23 = new JObject();
							val21.Add((JToken)new JValue(((object)val5[num11][(object)0]).ToString()));
							((JContainer)val23).Add((object)new JProperty("name", (object)((object)val5[num11][(object)0]).ToString()));
							((JContainer)val23).Add((object)new JProperty("y", (object)val5[num11][(object)1]));
							if (val4.dataclrs != null)
							{
								((JContainer)val23).Add((object)new JProperty("color", (object)((val4.dataclrs.Count() > num11) ? val4.dataclrs.ElementAt(num11) : new DiaCommUtil().GetRandomRbgaColorString())));
							}
							val20.Add((JToken)(object)val23);
							JObject val24 = new JObject();
							if (num8 != 0.0)
							{
								((JContainer)val24).Add((object)new JProperty("name", (object)((object)val5[num11][(object)0]).ToString()));
								if (val4.dataclrs != null)
								{
									((JContainer)val24).Add((object)new JProperty("color", (object)((val4.dataclrs.Count() > num11) ? val4.dataclrs.ElementAt(num11) : new DiaCommUtil().GetRandomRbgaColorString())));
								}
								if (num11 == count - 1)
								{
									((JContainer)val24).Add((object)new JProperty("y", (object)100));
								}
								else
								{
									num10 += ((val5[num11][(object)1] == null) ? 0.0 : Convert.ToDouble(((object)val5[num11][(object)1]).ToString()));
									((JContainer)val24).Add((object)new JProperty("y", (object)(Math.Round(num10 / num8, 2) * 100.0)));
								}
								val22.Add((JToken)(object)val24);
							}
						}
						if (val4.order == "Y")
						{
							val22.Clear();
							num10 = 0.0;
							if (!val4.sertp.Contains("stack"))
							{
								IEnumerable<JToken> enumerable2 = ((IEnumerable<JToken>)val20).OrderBy((JToken p) => p[(object)"y"]);
								enumerable2 = ((!(val4.ordertype == "desc")) ? ((IEnumerable<JToken>)val20).OrderBy((JToken p) => p[(object)"y"]) : ((IEnumerable<JToken>)val20).OrderByDescending((JToken p) => p[(object)"y"]));
								val20 = new JArray();
								val21 = new JArray();
								int num12 = 0;
								foreach (JToken item2 in enumerable2)
								{
									num12++;
									val20.Add(item2);
									val21.Add((JToken)new JValue(item2.Value<string>((object)"name")));
									JObject val25 = new JObject();
									if (num8 != 0.0)
									{
										((JContainer)val25).Add((object)new JProperty("name", (object)item2.Value<string>((object)"name")));
										((JContainer)val25).Add((object)new JProperty("color", (object)item2.Value<string>((object)"color")));
										if (enumerable2.Count() == num12)
										{
											((JContainer)val25).Add((object)new JProperty("y", (object)100));
										}
										else
										{
											num10 += ((item2[(object)"y"] == null) ? 0.0 : Convert.ToDouble(item2[(object)"y"]));
											((JContainer)val25).Add((object)new JProperty("y", (object)(Math.Round(num10 / num8, 2) * 100.0)));
										}
										val22.Add((JToken)(object)val25);
									}
								}
							}
						}
						((JContainer)val).Add((object)new JProperty("category", (object)val21));
						((JContainer)val).Add((object)new JProperty("data", (object)val20));
						((JContainer)val).Add((object)new JProperty("target", (object)val22));
					}
					if (i == num3 - 1)
					{
						text += ((object)val).ToString();
					}
				}
			}
		}
		return JArray.Parse("[" + text + "]");
	}

	public static ChartTimeModel _GetTimeModel(string pDetail, string pType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartTimeModel val = new ChartTimeModel();
		DateTime now = DateTime.Now;
		int num = Convert.ToInt16(pDetail);
		switch (pType)
		{
		case "Y":
			switch (pDetail)
			{
			case "0":
				val.ChartStartTime = now.ToString("yyyy-01-01 00:00:00");
				val.ChartEndTime = now.AddYears(1).ToString("yyyy-01-01 00:00:00");
				break;
			case "1":
				val.ChartStartTime = now.AddYears(-num).ToString("yyyy-MM-dd HH:mm:ss");
				val.ChartEndTime = now.ToString("yyyy-MM-dd HH:mm:ss");
				break;
			case "2":
				val.ChartStartTime = now.AddYears(-1).ToString("yyyy-01-01 00:00:00");
				val.ChartEndTime = now.ToString("yyyy-01-01 00:00:00");
				break;
			case "3":
				val.ChartStartTime = now.AddYears(-1).ToString("yyyy-01-01 00:00:00");
				val.ChartEndTime = now.ToString("yyyy-01-01 00:00:00");
				break;
			}
			break;
		case "Q":
			switch (pDetail)
			{
			case "0":
			{
				ChartTimeModel daysOfSeason3 = DataHandlerCommon.GetDaysOfSeason(now.Year, now.Month);
				val.ChartStartTime = daysOfSeason3.ChartStartTime;
				val.ChartEndTime = Convert.ToDateTime(daysOfSeason3.ChartEndTime).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			case "1":
				val.ChartStartTime = now.AddMonths(-num * 3).ToString("yyyy-MM-dd HH:mm:ss");
				val.ChartEndTime = now.ToString("yyyy-MM-dd HH:mm:ss");
				break;
			case "2":
			{
				ChartTimeModel daysOfSeason2 = DataHandlerCommon.GetDaysOfSeason(now.Year, now.Month);
				val.ChartStartTime = Convert.ToDateTime(daysOfSeason2.ChartStartTime).AddYears(-1).ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = Convert.ToDateTime(daysOfSeason2.ChartEndTime).AddYears(-1).ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			case "3":
			{
				ChartTimeModel daysOfSeason = DataHandlerCommon.GetDaysOfSeason(now.Year, now.Month);
				val.ChartStartTime = Convert.ToDateTime(daysOfSeason.ChartStartTime).AddMonths(-3).ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = Convert.ToDateTime(daysOfSeason.ChartEndTime).AddMonths(-3).AddDays(1.0)
					.ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			}
			break;
		case "M":
			switch (pDetail)
			{
			case "0":
				val.ChartStartTime = now.ToString("yyyy-MM-01 00:00:00");
				val.ChartEndTime = now.AddMonths(1).ToString("yyyy-MM-01 00:00:00");
				break;
			case "1":
				val.ChartStartTime = now.AddMonths(-num).ToString("yyyy-MM-dd HH:mm:ss");
				val.ChartEndTime = now.ToString("yyyy-MM-dd HH:mm:ss");
				break;
			case "2":
				val.ChartStartTime = now.AddYears(-1).ToString("yyyy-MM-01 00:00:00");
				val.ChartEndTime = now.AddMonths(1).AddYears(-1).ToString("yyyy-MM-01 00:00:00");
				break;
			case "3":
				val.ChartStartTime = now.AddMonths(-1).ToString("yyyy-MM-01 00:00:00");
				val.ChartEndTime = now.ToString("yyyy-MM-01 00:00:00");
				break;
			}
			break;
		case "W":
			switch (pDetail)
			{
			case "0":
			{
				int weekNum3 = Common.GetWeekNum(now);
				ChartTimeModel daysOfWeeks3 = DataHandlerCommon.GetDaysOfWeeks(now.Year, weekNum3);
				val.ChartStartTime = daysOfWeeks3.ChartStartTime;
				val.ChartEndTime = Convert.ToDateTime(daysOfWeeks3.ChartEndTime).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			case "1":
				val.ChartStartTime = now.AddDays(-num * 7).ToString("yyyy-MM-dd HH:mm:ss");
				val.ChartEndTime = now.ToString("yyyy-MM-dd HH:mm:ss");
				break;
			case "2":
			{
				int weekNum2 = Common.GetWeekNum(now);
				ChartTimeModel daysOfWeeks2 = DataHandlerCommon.GetDaysOfWeeks(now.AddYears(-1).Year, weekNum2);
				val.ChartStartTime = daysOfWeeks2.ChartStartTime;
				val.ChartEndTime = Convert.ToDateTime(daysOfWeeks2.ChartEndTime).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			case "3":
			{
				int weekNum = Common.GetWeekNum(now);
				ChartTimeModel daysOfWeeks = DataHandlerCommon.GetDaysOfWeeks(now.Year, weekNum);
				val.ChartStartTime = daysOfWeeks.ChartStartTime;
				val.ChartEndTime = Convert.ToDateTime(daysOfWeeks.ChartEndTime).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			}
			break;
		case "D":
			switch (pDetail)
			{
			case "0":
				val.ChartStartTime = now.ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = now.AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
				break;
			case "1":
				val.ChartStartTime = now.AddDays(-num).ToString("yyyy-MM-dd HH:mm:ss");
				val.ChartEndTime = now.ToString("yyyy-MM-dd HH:mm:ss");
				break;
			case "2":
				val.ChartStartTime = now.AddYears(-1).ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = now.AddDays(1.0).AddYears(-1).ToString("yyyy-MM-dd 00:00:00");
				break;
			case "3":
				val.ChartStartTime = now.AddDays(-1.0).ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = now.ToString("yyyy-MM-dd 00:00:00");
				break;
			}
			break;
		}
		return val;
	}

	public static JArray _GetItemJsonArray(ChartModel pDatas, string pChartType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0028: Expected O, but got Unknown
		JArray val = new JArray();
		val.Add((JToken)new JValue(pDatas.SeriesName));
		val.Add((JToken)new JValue(pDatas.SeriesValue));
		return val;
	}

	public static string _GetTableName(string pType)
	{
		string[] array = new string[7] { "D", "W", "M", "Q", "Y", "R", "RLT" };
		return (new string[7] { "DIAE_vwdata_h", "DIAE_vwdata_d", "DIAE_vwdata_d", "DIAE_vwdata_m", "DIAE_vwdata_m", "DIAE_vwrlt", "DIAE_rlt" })[Array.IndexOf(array, pType)];
	}

	public static string _GetFuncName(string pUnit)
	{
		string text = "sum";
		DIAE_unMapModel val = DIAE_unSQLRepository.GetObject(pUnit, "zh-tw");
		if (val != null)
		{
			string vEnable = val.en;
			return (from a in DataHandlerCommon.GetUNType()
				where a.tp == vEnable
				select a.tpid).FirstOrDefault();
		}
		return "avg";
	}

	public static string _GetHoliday(string pStart, string pEnd, string pChartDataType, short pHier, string pTable)
	{
		string text = "";
		if (pHier == 0)
		{
			text = " and not exists  (select ts from diae_hd where {2}.ts >=diae_hd.ts and {2}.ts < dateadd(day,1,diae_hd.ts) and  ts >= '{0}' and ts < '{1}' )";
			return string.Format(text, pStart, pEnd, pTable);
		}
		text = " and not exists  (select ts from diae_hd where id_cld =(select id_cld from diae_hierarchy where hier_id={3} ) and {2}.ts >=diae_hd.ts and {2}.ts < dateadd(day,1,diae_hd.ts) and  ts >= '{0}' and ts < '{1}' )";
		return string.Format(text, pStart, pEnd, pTable, pHier);
	}

	public static ChartModel _GetChartData_Hier(DIAE_loopmapQbeModel vLoop, ChartParameterModel pPara, ChartPropertyModel pPro, out string pUnit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartModel val = new ChartModel();
		decimal seriesValue = default(decimal);
		val.SeriesName = "";
		val.SeriesValue = 0m;
		pUnit = "";
		string text = DataHandlerCommon.GetEnable("ECC").ToLower();
		double num = 0.0;
		DateTime ts = ((pPara.ChartDataType == "R") ? DateTime.Now : Convert.ToDateTime(pPara.ChartStartTime));
		UDCarbonMapModel val2 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(pPara.ChartCarbon);
		text = "false";
		if (val2 != null && val2.carbonEnable == 1)
		{
			text = "true";
			num = ((IHICT_History)new HICT_Loop(vLoop.hier_id.ToString(), vLoop.egy_id.ToString(), vLoop.kid.ToString(), pPro.ecc.ToString()))._GetEccVal(ts, vLoop.egy_id, pPro.ecc);
		}
		num = ((num == 0.0) ? 1.0 : num);
		DIAE_udloopmapMultiModel multiObject = DIAE_udloopmapSQLRepository.GetMultiObject(vLoop.hier_id, vLoop.egy_id, vLoop.kid);
		if (multiObject.DIAE_udloopmapMap != null)
		{
			if (multiObject.DIAE_udloopmapMap.udloopmapid != 0 && multiObject.DIAE_udlooptagmapMaps != null)
			{
				foreach (DIAE_TAGMapModel dIAE_tagMap in multiObject.DIAE_tagMaps)
				{
					if (dIAE_tagMap.Tag_id == 0)
					{
						continue;
					}
					if (pUnit == "")
					{
						if (text == "true")
						{
							DIAE_carbonMapModel val3 = DIAE_carbonSQLRepository.getObject(pPro.ecc);
							if (val3 != null)
							{
								DIAE_unMapModel objectById = DIAE_unSQLRepository.GetObjectById(val3.UnitId, "en-us");
								if (objectById != null)
								{
									pUnit = objectById.unm;
								}
							}
						}
						else
						{
							pUnit = dIAE_tagMap.Tag_Unit;
						}
					}
					ChartModel val4 = _GetChartData(dIAE_tagMap, pPara);
					if (dIAE_tagMap.Tag_Type == "1")
					{
						seriesValue += Convert.ToDecimal(val4.SeriesValue);
					}
					else
					{
						seriesValue -= Convert.ToDecimal(val4.SeriesValue);
					}
				}
			}
			decimal result = default(decimal);
			val.SeriesValue = seriesValue;
			if (decimal.TryParse(pPro.eg, out result))
			{
				seriesValue *= result;
			}
			seriesValue *= Convert.ToDecimal(num);
			val.SeriesValue = seriesValue;
			if (pPara.ChartType.Contains("pie"))
			{
				val.SeriesValue = Math.Abs(val.SeriesValue);
			}
		}
		else
		{
			val.SeriesValue = 0m;
		}
		return val;
	}

	public static ChartModel _GetChartData(DIAE_TAGMapModel pTag, ChartParameterModel pPara)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Expected O, but got Unknown
		ChartModel val = new ChartModel();
		DIAE_TAGMapModel val2 = new DIAE_TAGMapModel();
		ChartParameterModel val3 = new ChartParameterModel();
		DateTime now = DateTime.Now;
		val2 = pTag;
		val3 = pPara;
		string text = "";
		string text2 = "DIAE_vwdata";
		string[] source = new string[4] { "W", "M", "Q", "Y" };
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string scriptType = DataHandlerCommon.GetScriptType();
		int tag_Sc = val2.Tag_Sc;
		string text7 = "";
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		int num = 0;
		decimal num2 = default(decimal);
		if (val2.Tag_It == "3")
		{
			if (pPara.ChartDataType == "D" && pPara.ChartClass == "0" && val2.Tag_Table != 0)
			{
				DIAE_shiftMapModel val4 = DIAE_shiftSQLRepository.Get(Convert.ToInt16(val2.Tag_Table));
				if (val4 != null && val4.end_time > 2400 && Convert.ToInt32(now.Hour + now.Minute.ToString().PadLeft(2, '0')) < val4.start_time)
				{
					val3.ChartStartTime = Convert.ToDateTime(val3.ChartStartTime).AddDays(-1.0).ToString("yyyy-MM-dd HH:mm:ss");
					val3.ChartEndTime = Convert.ToDateTime(val3.ChartEndTime).AddDays(-1.0).ToString("yyyy-MM-dd HH:mm:ss");
				}
			}
			if (pPara.ChartDataType == "W" || pPara.ChartDataType == "M" || (pPara.ChartDataType == "D" && pPara.ChartClass == "0"))
			{
				val3.ChartDataType = "Y";
			}
		}
		UDCarbonMapModel val5 = new UDCarbonMapModel();
		if (val3.ChartCarbon != null && val3.ChartCarbon.Length != 0)
		{
			val5 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(val3.ChartCarbon);
			if (val5 != null && val5.carbonEnable == 1)
			{
				enumerable = ((val3.ChartDataType == "R" || val3.ChartDataType == "RLT") ? DIAE_carbonSQLRepository.getDetailbyTime(DateTime.Now, DateTime.Now, val5.carbonId) : DIAE_carbonSQLRepository.getDetailbyTime(Convert.ToDateTime(val3.ChartStartTime), Convert.ToDateTime(val3.ChartEndTime), val5.carbonId));
				num = enumerable?.Count() ?? 0;
			}
		}
		text2 = _GetTableName(val3.ChartDataType);
		if (val3.ChartDataType == "D")
		{
			if (val3.ChartClass == "2")
			{
				text2 = "DIAE_vwdata_m";
			}
			else if (val3.ChartClass == "3")
			{
				text2 = "DIAE_vwdata_m";
			}
		}
		if (val3.ChartDataType == "W")
		{
			if (val3.ChartClass == "2")
			{
				text2 = "DIAE_vwdata_m";
			}
			else if (val3.ChartClass == "3")
			{
				text2 = "DIAE_vwdata_m";
			}
		}
		if (val3.ChartDataType == "M")
		{
			if (val3.ChartClass == "2")
			{
				text2 = "DIAE_vwdata_m";
			}
			else if (val3.ChartClass == "3")
			{
				text2 = "DIAE_vwdata_m";
			}
		}
		if (val2.Tag_Tp == "Visual")
		{
			val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val2.Tag_Reg), val2.Tag_Kid);
		}
		text6 = _GetFuncName(val2.Tag_Unit);
		text7 = text6;
		val.SeriesName = ((val2.Tag_Desc == "") ? val2.Tag_Name : val2.Tag_Desc);
		if (num == 0)
		{
			if (!val3.ChartisHoliday && source.Contains(val3.ChartDataType))
			{
				text = _GetHoliday(val3.ChartStartTime, val3.ChartEndTime, val3.ChartDataType, val2.Tag_HierId, text2);
			}
			text3 += " where (result IS NOT NULL)";
			text3 += " and tid = {2}";
			if (!(val3.ChartDataType == "R") && !(val3.ChartDataType == "RLT"))
			{
				text4 = "select  {0} as result  From {1}";
				text3 += " and ts >= '{3}' and  ts < '{4}'";
				if (text6.IndexOf('_') == -1)
				{
					text6 = $" {text6}(result)";
				}
				else
				{
					string[] array = text6.Split('_');
					text6 = array[0] + "(" + array[1] + "(result))";
				}
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, val3.ChartStartTime, val3.ChartEndTime);
			}
			else
			{
				text4 = "select  {0} as result,ts  From {1}";
				text6 = "result";
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id);
			}
		}
		else if (num == 1)
		{
			num2 = enumerable.FirstOrDefault().Value;
			if (!val3.ChartisHoliday && source.Contains(val3.ChartDataType))
			{
				text = _GetHoliday(val3.ChartStartTime, val3.ChartEndTime, val3.ChartDataType, val2.Tag_HierId, text2);
			}
			text3 += " where (result IS NOT NULL)";
			text3 += " and tid = {2}";
			if (!(val3.ChartDataType == "R") && !(val3.ChartDataType == "RLT"))
			{
				text4 = "select  {0}*{5} as result  From {1}";
				text3 += " and ts >= '{3}' and  ts < '{4}'";
				if (text6.IndexOf('_') == -1)
				{
					text6 = $" {text6}(result)";
				}
				else
				{
					string[] array2 = text6.Split('_');
					text6 = array2[0] + "(" + array2[1] + "(result))";
				}
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, val3.ChartStartTime, val3.ChartEndTime, num2);
			}
			else
			{
				text4 = "select  {0}*{3} as result,ts  From {1}";
				text6 = "result";
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, num2);
			}
		}
		else if (num == 2)
		{
			string text8 = "";
			if (text6.IndexOf('_') == -1)
			{
				text6 = $" {text6}(result)";
			}
			else
			{
				string[] array3 = text6.Split('_');
				text6 = array3[0] + "(" + array3[1] + "(result))";
			}
			string chartEndTime = val3.ChartEndTime;
			string text9 = val3.ChartStartTime;
			int num3 = 1;
			foreach (DIAE_carbonDetailMapModel item in enumerable)
			{
				text3 = "";
				text3 += " where (result IS NOT NULL)";
				text3 += " and tid = {2}";
				text3 += " and ts >= '{3}' and  ts < '{4}'";
				text4 = ((text7.ToUpper().IndexOf("AVG") != -1) ? "select  {0}*{5} as result,count(*) as cnum  From {1}" : "select  {0}*{5} as result  From {1}");
				num2 = item.Value;
				DateTime dateTime = new DateTime(item.Year, item.Month, 1).AddMonths(1);
				chartEndTime = ((num3 != num) ? dateTime.ToString("yyyy-MM-dd HH:mm:ss") : val3.ChartEndTime);
				if (!val3.ChartisHoliday && source.Contains(val3.ChartDataType))
				{
					text = _GetHoliday(text9, chartEndTime, val3.ChartDataType, val2.Tag_HierId, text2);
				}
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, text9, chartEndTime, num2);
				text8 = ((!(text8 == "")) ? (text8 + " union " + text5 + text) : (text5 + text));
				text5 = "";
				text = "";
				text5 = ((text7.ToUpper().IndexOf("AVG") != -1) ? string.Format("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text8, "SUM", tag_Sc) : string.Format("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text8, text7, tag_Sc));
				text9 = chartEndTime;
				num3++;
			}
		}
		else if (num > 2)
		{
			string text10 = "";
			if (text6.IndexOf('_') == -1)
			{
				text6 = $" {text6}(result)";
			}
			else
			{
				string[] array4 = text6.Split('_');
				text6 = array4[0] + "(" + array4[1] + "(result))";
			}
			string chartEndTime2 = val3.ChartEndTime;
			string text11 = val3.ChartStartTime;
			int num4 = 1;
			foreach (DIAE_carbonDetailMapModel item2 in enumerable)
			{
				text3 = "";
				text3 += " where (result IS NOT NULL)";
				text3 += " and tid = {2}";
				text3 += " and ts >= '{3}' and  ts < '{4}'";
				text4 = ((text7.ToUpper().IndexOf("AVG") != -1) ? "select  {0}*{5} as result,count(*) as cnum  From {1}" : "select  {0}*{5} as result  From {1}");
				num2 = item2.Value;
				DateTime temp = new DateTime(item2.Year, item2.Month, 1);
				temp.AddMonths(1);
				if (num4 == num)
				{
					chartEndTime2 = val3.ChartEndTime;
				}
				else
				{
					DIAE_carbonDetailMapModel val6 = (from a in enumerable
						where a.YM > Convert.ToInt32(temp.Year + temp.Month.ToString().PadLeft(2, '0'))
						orderby a.YM
						select a).FirstOrDefault();
					chartEndTime2 = new DateTime(val6.Year, val6.Month, 1).ToString("yyyy-MM-dd HH:mm:ss");
				}
				if (!val3.ChartisHoliday && source.Contains(val3.ChartDataType))
				{
					text = _GetHoliday(text11, chartEndTime2, val3.ChartDataType, val2.Tag_HierId, text2);
				}
				text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, text11, chartEndTime2, num2);
				text10 = ((!(text10 == "")) ? (text10 + " union " + text5 + text) : (text5 + text));
				text5 = "";
				text = "";
				text5 = ((text7.ToUpper().IndexOf("AVG") != -1) ? string.Format("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text10, "SUM", tag_Sc) : string.Format("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text10, text7, tag_Sc));
				text11 = chartEndTime2;
				num4++;
			}
		}
		double result = 0.0;
		DIAE_data_h val7 = new DIAE_data_h();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val7 = SqlMapper.Query<DIAE_data_h>((IDbConnection)sqlConnection, text5 + text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
			if (val7 != null)
			{
				if (double.TryParse(val7.result.ToString(), out result))
				{
					val.SeriesValue = Convert.ToDecimal(result);
				}
			}
			else if (scriptType.Contains(val2.Tag_Tp) && val3.ChartDataType == "RLT")
			{
				text2 = _GetTableName("R");
				if (num == 0)
				{
					text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id);
				}
				else
				{
					text4 = "select ROUND({0}*{3},{4}) as result,ts  From {1}";
					text5 = string.Format(text4 + text3, text6, text2, val2.Tag_id, num2, tag_Sc);
				}
				DIAE_data_h val8 = SqlMapper.Query<DIAE_data_h>((IDbConnection)sqlConnection, text5 + text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
				if (val8 != null && double.TryParse(val8.result.ToString(), out result))
				{
					val.SeriesValue = Convert.ToDecimal(result);
				}
			}
		}
		if (pPara.ChartDataType == "RLT")
		{
			if (scriptType.Contains(val2.Tag_Tp))
			{
				DIAE_script_msg val9 = DIAE_script_msgSQLRepository.GetObject(val2.Tag_id);
				if (val9 != null)
				{
					val.SeriesStatus = val9.status;
				}
			}
			else if (val7 != null)
			{
				string s = DataHandlerDBCommon._GetPMTValue("RTI", val2.Tag_Kid);
				int result2 = 0;
				if (int.TryParse(s, out result2))
				{
					DateTime dateTime2 = Convert.ToDateTime(val7.ts.ToString());
					if (DataHandlerDBCommon.GetDBTime(pPara.ChartDataBaseType) > dateTime2.AddSeconds(result2 + 120))
					{
						val.SeriesStatus = 1;
					}
				}
			}
		}
		if (val3.ChartType.Contains("pie"))
		{
			val.SeriesValue = Math.Abs(val.SeriesValue);
		}
		return val;
	}

	public JArray GetCompSbyDMYData(DIAE_udQbeModel udQbe)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected O, but got Unknown
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		dynamic val = "";
		JArray result = new JArray();
		string kidValue = DaoConst.KidValue;
		DynamicParameters val2 = new DynamicParameters();
		val2.Add("hid", (object)udQbe.hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		val2.Add("kid", (object)kidValue, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		text = "select *  from DIAE_ud where hid=@hid and kid=@kid ";
		DIAE_udMapModel val3 = new DIAE_udMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val3 = SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		UDCarbonMapModel val4 = new UDCarbonMapModel();
		if (val3 == null)
		{
			return result;
		}
		if (val3.hid == "")
		{
			return result;
		}
		try
		{
			text4 = val3.html;
			text5 = val3.tid;
			text6 = val3.udtp;
			text7 = val3.maphtml;
			val4 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(text7);
			val = JObject.Parse(text4);
			if (!string.IsNullOrEmpty(udQbe.dtype))
			{
				val.dtype = udQbe.dtype;
			}
			if (!string.IsNullOrEmpty(udQbe.serI))
			{
				val.serI = udQbe.serI;
			}
			if (!string.IsNullOrEmpty(udQbe.serII))
			{
				val.serII = udQbe.serII;
			}
			if (text6 == "")
			{
				return result;
			}
			DIAE_TAGMapModel val5 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text5), DaoConst.KidValue);
			_ = val5.Tag_Unit;
			string start = "0000";
			if (val5 != null && val5.Tag_It == "3")
			{
				DIAE_shiftMapModel val6 = DIAE_shiftSQLRepository.Get(Convert.ToInt16(val5.Tag_Table));
				if (Convert.ToInt32(val6.end_time) > 2400)
				{
					start = val6.start_time.ToString().PadLeft(4, '0');
				}
			}
			string text8 = val.dtype;
			if (udQbe.dtype != "")
			{
				text8 = udQbe.dtype;
			}
			ChartTimeModel val7 = new ChartTimeModel();
			ChartTimeModel val8 = new ChartTimeModel();
			string ser = val.serI;
			string ser2 = val.serII;
			string serY = val.serIYear;
			string serY2 = val.serIIYear;
			val7 = _GetCompSbyDMYTimeNewModel(text8, ser, serY, start);
			val8 = _GetCompSbyDMYTimeNewModel(text8, ser2, serY2, start);
			if (text8 == "Q")
			{
				text8 = "Y";
			}
			if (text8 == "W")
			{
				text8 = "M";
			}
			IHICT_History iHICT_History = new HICT_Tag(int.Parse(text5), kidValue);
			if (text6 == "LOOP")
			{
				iHICT_History = ((val4 == null) ? new HICT_Loop(text5, kidValue, "") : ((val4.carbonEnable != 1) ? new HICT_Loop(text5, kidValue, "") : new HICT_Loop(text5, kidValue, val4.carbonId.ToString())));
			}
			text2 = iHICT_History._GetDataWithCarbon(val7.ChartStartTime, val7.ChartEndTime, text8, text7);
			text3 = iHICT_History._GetDataWithCarbon(val8.ChartStartTime, val8.ChartEndTime, text8, text7);
			return JArray.Parse($" [ {text2} , {text3} ]  ");
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static ChartTimeModel _GetCompSbyDMYTimeNewModel(string interval, string ser, string serY, string start)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartTimeModel val = new ChartTimeModel();
		string text = "";
		string text2 = "";
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (ser != "")
		{
			num2 = Convert.ToInt16(ser);
		}
		if (serY != "")
		{
			num3 = Convert.ToInt16(serY);
		}
		DateTime now = DateTime.Now;
		switch (interval)
		{
		default:
			text = now.ToString("yyyy-MM-dd");
			break;
		case "Y":
			num = num2;
			if (start != "0000" && now.Day == 1 && now.Month == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = ((num2 != 0 || num3 == 0) ? now.AddYears(num2).ToString("yyyy-01-01") : now.AddYears(num3).ToString("yyyy-01-01"));
			text2 = DateTime.Parse(text).AddYears(1).AddDays(-1.0)
				.ToString("yyyy-MM-dd");
			break;
		case "Q":
			if (start != "0000" && now.Day == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			num = (now.Month + 2) / 3 * 3 - 2;
			now = new DateTime(now.Year, num, 1).AddYears(num3);
			text = now.AddMonths(3 * num2).ToString("yyyy-MM-01");
			text2 = now.AddMonths(3 * num2 + 3).AddDays(-1.0).ToString("yyyy-MM-dd");
			break;
		case "M":
			num = num2;
			if (start != "0000" && now.Day == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = now.AddYears(num3).AddMonths(num).ToString("yyyy-MM-01");
			text2 = DateTime.Parse(text).AddMonths(1).AddDays(-1.0)
				.ToString("yyyy-MM-dd");
			break;
		case "W":
			if (start != "0000" && now.DayOfWeek == DayOfWeek.Sunday && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			num = (int)(now.DayOfWeek - 0);
			if (num3 == 0)
			{
				now = now.AddYears(num3).AddDays(-num);
			}
			else
			{
				int weekOfYear = new GregorianCalendar().GetWeekOfYear(now, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
				now = Convert.ToDateTime(DataHandlerCommon.GetDaysOfWeeks(now.AddYears(num3).Year, weekOfYear).ChartStartTime);
			}
			text = now.AddDays(7 * num2).ToString("yyyy-MM-dd");
			text2 = now.AddDays(7 * num2).AddDays(6.0).ToString("yyyy-MM-dd");
			break;
		case "D":
			num = num2;
			if (start != "0000" && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = now.AddYears(num3).AddDays(num).ToString("yyyy-MM-dd");
			text2 = text;
			break;
		}
		text2 += " 23:59:59";
		val.ChartStartTime = text;
		val.ChartEndTime = text2;
		return val;
	}

	public static ChartTimeModel _GetCompSbyDMYTimeModel(string interval, string ser, string start)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartTimeModel val = new ChartTimeModel();
		string text = "";
		string text2 = "";
		int num = 0;
		int num2 = 0;
		if (ser != "")
		{
			num2 = Convert.ToInt16(ser);
		}
		DateTime now = DateTime.Now;
		switch (interval)
		{
		default:
			text = now.ToString("yyyy-MM-dd");
			break;
		case "Y":
			num = num2;
			if (start != "0000" && now.Day == 1 && now.Month == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = now.AddYears(num).ToString("yyyy-01-01");
			text2 = DateTime.Parse(text).AddYears(1).AddDays(-1.0)
				.ToString("yyyy-MM-dd");
			break;
		case "Q":
			if (start != "0000" && now.Day == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			num = (now.Month + 2) / 3 * 3 - 2;
			now = new DateTime(now.Year, num, 1);
			text = now.AddMonths(3 * num2).ToString("yyyy-MM-01");
			text2 = now.AddMonths(3 * num2 + 3).AddDays(-1.0).ToString("yyyy-MM-dd");
			break;
		case "M":
			num = num2;
			if (start != "0000" && now.Day == 1 && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = now.AddMonths(num).ToString("yyyy-MM-01");
			text2 = DateTime.Parse(text).AddMonths(1).AddDays(-1.0)
				.ToString("yyyy-MM-dd");
			break;
		case "W":
			if (start != "0000" && now.DayOfWeek == DayOfWeek.Sunday && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			num = (int)(now.DayOfWeek - 0);
			now = now.AddDays(-num);
			text = now.AddDays(7 * num2).ToString("yyyy-MM-dd");
			text2 = now.AddDays(7 * num2).AddDays(6.0).ToString("yyyy-MM-dd");
			break;
		case "D":
			num = num2;
			if (start != "0000" && Convert.ToInt32(now.Hour.ToString() + now.Minute) < Convert.ToInt32(start))
			{
				now.AddDays(-1.0);
			}
			text = now.AddDays(num).ToString("yyyy-MM-dd");
			text2 = text;
			break;
		}
		text2 += " 23:59:59";
		val.ChartStartTime = text;
		val.ChartEndTime = text2;
		return val;
	}

	public JArray GetCompMbyDMYData(DIAE_udQbeModel udQbe)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		string text = "";
		JArray result = new JArray();
		List<string> list = new List<string>();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		dynamic val = "";
		string kidValue = DaoConst.KidValue;
		text = $"select *  from DIAE_ud where hid='{udQbe.hid}' and kid='{kidValue}' ";
		DIAE_udMapModel val2 = new DIAE_udMapModel();
		using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
		{
			val2 = SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text, (object)null, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
		}
		if (val2 == null)
		{
			return result;
		}
		if (val2.hid == "")
		{
			return result;
		}
		try
		{
			text2 = val2.html;
			text3 = val2.tid;
			text4 = val2.udtp;
			text5 = val2.hl;
			IEnumerable<string> enumerable = DataHandlerCommon.ConvertToJsonObject<IEnumerable<string>>(val2.maphtml);
			val = JObject.Parse(text2);
			if (text4 == "")
			{
				return result;
			}
			DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text3.Split(';')[0]), DaoConst.KidValue);
			string start = "0000";
			if (val3 != null && val3.Tag_It == "3")
			{
				DIAE_shiftMapModel val4 = DIAE_shiftSQLRepository.Get(Convert.ToInt16(val3.Tag_Table));
				if (Convert.ToInt32(val4.end_time) > 2400)
				{
					start = val4.start_time.ToString().PadLeft(4, '0');
				}
			}
			string text6 = val.dtype;
			if (udQbe.dtype != "")
			{
				text6 = udQbe.dtype;
			}
			ChartTimeModel val5 = new ChartTimeModel();
			ChartTimeModel val6 = new ChartTimeModel();
			string ser = val.serI;
			string ser2 = val.serII;
			val5 = _GetCompSbyDMYTimeModel(text6, ser, start);
			val6 = _GetCompSbyDMYTimeModel(text6, ser2, start);
			if (text6 == "Q")
			{
				text6 = "Y";
			}
			if (text6 == "W")
			{
				text6 = "M";
			}
			List<string> list2 = text3.Split(';').ToList();
			List<string> list3 = text4.Split(';').ToList();
			List<string> list4 = text5.Split(';').ToList();
			string name = "";
			string text7 = "";
			string text8 = "";
			DIAE_hierarchyMapModel val7 = new DIAE_hierarchyMapModel();
			DIAE_energytypeMapModel val8 = new DIAE_energytypeMapModel();
			for (int i = 0; i < list2.Count(); i++)
			{
				IHICT_History iHICT_History = new HICT_Tag(int.Parse(list2[i]), kidValue);
				if (list3[i] == "FB" || list3[i] == "Tag")
				{
					DIAE_TAGMapModel val9 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(list2[i]), kidValue);
					name = ((val9 != null) ? val9.Tag_Desc : "");
				}
				if (list3[i] == "Cate")
				{
					iHICT_History = new HICT_Loop(list4[i], list2[i], kidValue, "");
					val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(list4[i]), kidValue);
					text7 = ((val7 != null) ? val7.name : "");
					val8 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(list2[i]), kidValue);
					text8 = ((val8 != null) ? val8.name : "");
					name = text8 + "-" + text7;
				}
				if (list3[i] == "Loop")
				{
					iHICT_History = new HICT_Loop(list2[i], list4[i], kidValue, "");
					val7 = DIAE_hierarchySQLRepository.GetObject(Convert.ToInt16(list2[i]), kidValue);
					text7 = ((val7 != null) ? val7.name : "");
					val8 = DIAE_energytypeSQLRepository.GetObject(Convert.ToInt16(list4[i]), kidValue);
					text8 = ((val8 != null) ? val8.name : "");
					name = text7 + "-" + text8;
				}
				List<DIAE_data_h> list5 = new List<DIAE_data_h>();
				List<DIAE_data_h> list6 = new List<DIAE_data_h>();
				list5 = JsonConvert.DeserializeObject<List<DIAE_data_h>>(iHICT_History._GetDataWithCarbon(val5.ChartStartTime, val5.ChartEndTime, text6, (enumerable != null) ? enumerable.ToArray()[i] : ""));
				list6 = JsonConvert.DeserializeObject<List<DIAE_data_h>>(iHICT_History._GetDataWithCarbon(val6.ChartStartTime, val6.ChartEndTime, text6, (enumerable != null) ? enumerable.ToArray()[i] : ""));
				CMDModel cMDModel = new CMDModel
				{
					name = name,
					series = list5
				};
				CMDModel cMDModel2 = new CMDModel
				{
					name = name,
					series = list6
				};
				list.Add(JsonConvert.SerializeObject((object)cMDModel));
				list.Add(JsonConvert.SerializeObject((object)cMDModel2));
			}
			return JArray.Parse("[" + string.Join(",", list) + "]");
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public JArray GetGaugeData(DIAE_udQbeModel pPara)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected O, but got Unknown
		//IL_0450: Expected O, but got Unknown
		string kidValue = DaoConst.KidValue;
		string text = "";
		new JObject();
		JObject val = new JObject();
		DIAE_udMapModel val2 = DIAE_udSQLRepository.GetObject(pPara.hid, kidValue);
		ChartParameterModel val3 = new ChartParameterModel();
		DateTime now = DateTime.Now;
		val3.ChartStartTime = now.AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
		val3.ChartEndTime = now.ToString("yyyy-MM-dd 00:00:00");
		val3.ChartDataType = "RLT";
		val3.ChartDeviceID = kidValue;
		val3.ChartHid = pPara.hid;
		val3.ChartDataBaseType = DataHandlerCommon.GetDBType();
		val3.ChartType = "Gauge";
		new JArray();
		new JArray();
		string pUnit = "";
		string text2 = "---";
		ChartModel val4 = new ChartModel();
		if (val2 != null)
		{
			UDCarbonMapModel val5 = DataHandlerCommon.ConvertToJsonObject<UDCarbonMapModel>(val2.maphtml);
			string kl = val2.kl;
			string tid = val2.tid;
			string udtp = val2.udtp;
			string hl = val2.hl;
			string[] array = kl.Split(';');
			string[] array2 = tid.Split(';');
			hl.Split(';');
			string[] array3 = udtp.Split(';');
			if (array2.Length >= 1)
			{
				new JArray();
				val2.html.Split(';');
				for (int i = 0; i <= array2.Length - 1; i++)
				{
					if (!(array2[i] != ""))
					{
						continue;
					}
					if (!(array3[i] == "Tag") && !(array3[i] == "SCRIPT"))
					{
						if (array3[i] == "LOOP")
						{
							short num = 0;
							short num2 = 0;
							dynamic val6 = JsonConvert.DeserializeObject(new HICT_Loop(array2[i], array[i], "")._GetConf());
							num = val6[0].hier_id;
							num2 = val6[0].egy_id;
							DIAE_loopmapQbeModel val7 = new DIAE_loopmapQbeModel();
							DIAE_hierarchyMapModel val8 = DIAE_hierarchySQLRepository.GetObject(num, array[i]);
							DIAE_energytypeMapModel val9 = DIAE_energytypeSQLRepository.GetObject(num2, array[i]);
							val7.hier_id = num;
							val7.egy_id = num2;
							val7.kid = array[i];
							((GenericQbeModel)val7).OrderBy = "kid";
							ChartPropertyModel val10 = new ChartPropertyModel();
							val10.eg = "-1";
							text2 = ((array3[i] == "LOOP") ? (val8.name + "-" + val9.name) : (val9.name + "-" + val8.name));
							val4 = _GetChartData_Hier(val7, val3, val10, out pUnit);
						}
					}
					else
					{
						DIAE_TAGMapModel val11 = DIAE_tagSQLRepository.GetObject(Convert.ToInt16(array2[i]), array[i]);
						pUnit = val11.Tag_Unit;
						text2 = val11.Tag_Desc;
						if (val11.Tag_Tp == "Visual")
						{
							val11 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val11.Tag_Reg), val11.Tag_Kid);
						}
						val4 = _GetChartData(val11, val3);
					}
				}
			}
			decimal num3 = 1m;
			if (val5 != null && val5.carbonEnable == 1)
			{
				IEnumerable<DIAE_carbonDetailMapModel> detailbyTime = DIAE_carbonSQLRepository.getDetailbyTime(DateTime.Now, DateTime.Now, val5.carbonId);
				if (detailbyTime != null && detailbyTime.Count() > 0)
				{
					num3 = detailbyTime.FirstOrDefault().Value;
				}
			}
			((JContainer)val).Add((object)new JProperty("name", (object)text2));
			((JContainer)val).Add((object)new JProperty("data", (object)(val4.SeriesValue * num3)));
			((JContainer)val).Add((object)new JProperty("DataSt", (object)val4.SeriesStatus));
			text = ((object)val).ToString();
		}
		return JArray.Parse("[" + text + "]");
	}

	public static DIAE_udMapModel GetObject(string hid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DIAE_udMapModel val = new DIAE_udMapModel();
		DynamicParameters val2 = new DynamicParameters();
		using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
		string text = "select * from diae_ud where hid=@hid";
		val2.Add("hid", (object)hid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
		return SqlMapper.Query<DIAE_udMapModel>((IDbConnection)sqlConnection, text, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault();
	}

	public MessageModel GeButtonCompareResult(DIAE_buttonQbeModel udQbe)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		decimal num = default(decimal);
		decimal num2 = default(decimal);
		decimal num3 = default(decimal);
		string kidValue = DaoConst.KidValue;
		string dBType = DataHandlerCommon.GetDBType();
		string connString = DaoConst.ConnString;
		ChartParameterModel val2 = new ChartParameterModel();
		ChartModel val3 = new ChartModel();
		DIAE_TAGMapModel val4 = new DIAE_TAGMapModel();
		DIAE_loopmapQbeModel val5 = new DIAE_loopmapQbeModel();
		if (udQbe.conditions.Count() == 3)
		{
			int num4 = 0;
			foreach (DIAE_buttonConditionMapModel condition in udQbe.conditions)
			{
				switch (condition.tp)
				{
				case "Loop":
				{
					val5.hier_id = Convert.ToInt16(condition.hier);
					val5.egy_id = Convert.ToInt16(condition.egy);
					val5.kid = kidValue;
					((GenericQbeModel)val5).OrderBy = "kid";
					val2 = new ChartParameterModel();
					ChartPropertyModel val6 = new ChartPropertyModel();
					val6.eg = "1";
					val6.ecc = condition.ecc;
					val2.ChartDeviceID = kidValue;
					val2.ChartType = "text";
					val2.ChartDataType = "R";
					val2.ChartDataBaseType = dBType;
					val2.ChartConnectionString = connString;
					string pUnit = "";
					val3 = _GetChartData_Hier(val5, val2, val6, out pUnit);
					switch (num4)
					{
					case 1:
						num2 = val3.SeriesValue;
						break;
					case 0:
						num = val3.SeriesValue;
						break;
					}
					break;
				}
				case "FB":
				case "Tag":
					val2 = new ChartParameterModel();
					val2.ChartDeviceID = kidValue;
					val2.ChartType = "text";
					val2.ChartDataType = "RLT";
					val2.ChartDataBaseType = dBType;
					val2.ChartConnectionString = connString;
					val4 = DIAE_tagSQLRepository.GetObject(condition.tid, kidValue);
					if (val4.Tag_Tp.ToLower() != "string")
					{
						val3 = _GetChartData(val4, val2);
					}
					switch (num4)
					{
					case 1:
						num2 = val3.SeriesValue;
						break;
					case 0:
						num = val3.SeriesValue;
						break;
					}
					break;
				case "CT":
					switch (num4)
					{
					case 1:
						num2 = condition.val;
						break;
					case 0:
						num = condition.val;
						break;
					}
					break;
				}
				if (udQbe.op == "BT" && num4 == 2)
				{
					switch (condition.tp)
					{
					case "Loop":
					{
						val5.hier_id = Convert.ToInt16(condition.hier);
						val5.egy_id = Convert.ToInt16(condition.egy);
						val5.kid = kidValue;
						((GenericQbeModel)val5).OrderBy = "kid";
						val2 = new ChartParameterModel();
						ChartPropertyModel val7 = new ChartPropertyModel();
						val7.eg = "1";
						val7.ecc = condition.ecc;
						val2.ChartDeviceID = kidValue;
						val2.ChartType = "text";
						val2.ChartDataType = "R";
						val2.ChartDataBaseType = dBType;
						val2.ChartConnectionString = connString;
						string pUnit2 = "";
						val3 = _GetChartData_Hier(val5, val2, val7, out pUnit2);
						num3 = val3.SeriesValue;
						break;
					}
					case "FB":
					case "Tag":
						val2 = new ChartParameterModel();
						val2.ChartDeviceID = kidValue;
						val2.ChartType = "text";
						val2.ChartDataType = "RLT";
						val2.ChartDataBaseType = dBType;
						val2.ChartConnectionString = connString;
						val4 = DIAE_tagSQLRepository.GetObject(condition.tid, kidValue);
						if (val4.Tag_Tp.ToLower() != "string")
						{
							val3 = _GetChartData(val4, val2);
						}
						num3 = val3.SeriesValue;
						break;
					case "CT":
						num3 = condition.val;
						break;
					}
				}
				num4++;
			}
		}
		switch (udQbe.op)
		{
		case "GE":
			val.IsCompleted = num >= num2;
			break;
		case "NE":
			val.IsCompleted = num != num2;
			break;
		case "BT":
			val.IsCompleted = num >= num2 && num <= num3;
			break;
		case "E":
			val.IsCompleted = num == num2;
			break;
		case "LE":
			val.IsCompleted = num <= num2;
			break;
		case "L":
			val.IsCompleted = num < num2;
			break;
		case "G":
			val.IsCompleted = num > num2;
			break;
		}
		val.MessagesDesc = $"{num};{num2};{num3}";
		return val;
	}

	public IEnumerable<ChartMeterViewModel> GetMeterValues(int eid)
	{
		return DIAE_tagSQLRepository.GetMeterTagWithValueCollectionUD(eid);
	}
}
