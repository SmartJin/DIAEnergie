using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Lib.Domain;
using Lib.Domain.MapModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class Dia_AchieveGoal
{
	public static string _GetACHGData(string kid, string pid, string hid)
	{
		string result = "[]";
		new DataTable();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string eccid = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		dynamic val = "";
		string tlnm = "";
		DIAE_ud byHid = DIAE_udSQLRepository.GetByHid(hid);
		if (byHid == null)
		{
			return result;
		}
		try
		{
			text = byHid.html;
			text2 = byHid.tid;
			text4 = byHid.udtp;
			text3 = byHid.hl;
			val = JObject.Parse(text);
			if (text4 == "")
			{
				return result;
			}
			string text9 = val.dtype;
			_ = (string)val.chk;
			text5 = val.biis;
			text6 = val.bihs;
			text8 = val.pgids;
			string[] array = ((text2.IndexOf(';') != -1) ? text2.Split(';') : new string[1] { text2 });
			string[] array2 = ((text3.IndexOf(';') != -1) ? text3.Split(';') : new string[1] { text3 });
			string[] array3 = ((text4.IndexOf(';') != -1) ? text4.Split(';') : new string[1] { text4 });
			string[] array4 = ((text5.IndexOf(';') != -1) ? text5.Split(';') : new string[1] { text5 });
			string[] array5 = ((text6.IndexOf(';') != -1) ? text6.Split(';') : new string[1] { text6 });
			string[] array6 = ((text8.IndexOf(';') != -1) ? text8.Split(';') : new string[1] { text8 });
			DateTime[] array7 = Dia_UtilRate._GetURDate("P" + text9, "Y");
			string text10 = array7[0].ToString("yyyy-MM-dd HH:mm:00");
			string edt = array7[1].ToString("yyyy-MM-dd HH:mm:00");
			switch (text9)
			{
			case "Q":
			case "Y":
			case "M":
				tlnm = "Y";
				break;
			}
			if (text9 == "D")
			{
				tlnm = "M";
			}
			if (text9 == "W")
			{
				tlnm = "M";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				IHICT_History iHICT_History = new HICT_Tag(int.Parse(array[i]), kid);
				if (array3[i] == "LOOP")
				{
					iHICT_History = new HICT_Loop(array2[i], array[i], kid, eccid);
				}
				text7 = _GetBIVal(array4[i], array5[i], text9, iHICT_History._GetAllData(text10, edt, tlnm), array6[i], text10);
				stringBuilder.Append(text7);
				if (i != array.Length - 1)
				{
					stringBuilder.Append(',');
				}
			}
			return "[" + stringBuilder.ToString() + "]";
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	private static string _GetBIVal(string biid, string bihid, string bitype, string json, string pgid, string sdate)
	{
		string result = json;
		DataTable dataTable = (DataTable)JsonConvert.DeserializeObject(json, typeof(DataTable));
		new DataTable();
		DataColumn dataColumn = new DataColumn("goalresult", typeof(string));
		dataColumn.DefaultValue = "";
		dataTable.Columns.Add(dataColumn);
		DataColumn dataColumn2 = new DataColumn("toppgid", typeof(string));
		dataColumn2.DefaultValue = "0";
		if (pgid != "")
		{
			dataColumn2.DefaultValue = pgid;
		}
		dataTable.Columns.Add(dataColumn2);
		int year = Convert.ToDateTime(sdate).Year;
		int vMonth = Convert.ToDateTime(sdate).Month;
		IEnumerable<DIAE_biMapModel> enumerable = null;
		enumerable = DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(biid), Convert.ToInt16(bihid), 1, year, vMonth);
		double num = 0.0;
		if (bitype == "Y")
		{
			vMonth = DateTime.Now.Month - 1;
		}
		if (enumerable != null)
		{
			IEnumerable<double> source = from a in enumerable
				where a.ts.Month == vMonth
				select a.value;
			source.FirstOrDefault();
			num = source.FirstOrDefault();
		}
		for (int num2 = 0; num2 < dataTable.Rows.Count; num2++)
		{
			dataTable.Rows[num2]["goalresult"] = num.ToString();
		}
		if (dataTable.Rows.Count > 0)
		{
			result = JsonConvert.SerializeObject((object)dataTable, (Formatting)1);
		}
		return result;
	}
}
