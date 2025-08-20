using System;
using System.Collections.Generic;
using System.Linq;
using Lib.Domain;
using Lib.Domain.MapModels;
using Newtonsoft.Json.Linq;

internal class QueryFacResult : QueryResult
{
	private static string error = "";

	protected QueryFacResult()
	{
	}

	public QueryFacResult(DiaQryCondObj qobj)
		: base(qobj)
	{
	}

	public override string GetJsonInfo()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Expected O, but got Unknown
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected O, but got Unknown
		//IL_0523: Expected O, but got Unknown
		int result = 0;
		string text = "";
		string[] array = new string[base.Qobj.DataLength];
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = 0.0;
		string text2 = "";
		if (DiaDbgUtil.ASRT_RETURN(int.TryParse(base.Qobj.TagList[base.Idx], out result)))
		{
			return _Default_;
		}
		DateTime tmpst = base.Qobj.StartTime;
		_ = base.Qobj.EndTime;
		string dtype = base.Qobj.Dtype;
		int bi_type = 0;
		int num4 = 12;
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
		if (!(dtype == "D"))
		{
			if (dtype == "M")
			{
				bi_type = 1;
				num4 = 12;
			}
		}
		else
		{
			bi_type = 0;
			num4 = tmpst.AddMonths(1).AddDays(-1.0).Day;
		}
		array = new string[num4];
		DIAE_bii val = new DIAE_bii();
		IEnumerable<DIAE_biMapModel> enumerable = null;
		enumerable = DIAE_biSQLRepository.GetCollectionsBy(Convert.ToInt32(base.Qobj.EqList[base.Idx]), Convert.ToInt16(base.Qobj.FacList[base.Idx]), bi_type, tmpst.Year, tmpst.Month);
		val = DIAE_biiSQLRepository.GetObject(Convert.ToInt32(base.Qobj.EqList[base.Idx]));
		text2 = ((val == null) ? "" : val.unit);
		string text3 = "";
		string text4 = tmpst.Subtract(value).TotalMilliseconds.ToString();
		if (enumerable.Count() != 0)
		{
			int j;
			for (j = 1; j <= num4; j++)
			{
				if (dtype == "D")
				{
					text4 = tmpst.AddDays(j - 1).Subtract(value).TotalMilliseconds.ToString();
					IEnumerable<DIAE_biMapModel> source = enumerable.Where((DIAE_biMapModel a) => a.ts == tmpst.AddDays(j - 1));
					if (source.Count() == 0)
					{
						text3 = "null";
					}
					else
					{
						text3 = source.FirstOrDefault().value.ToString();
						num3 += Convert.ToDouble(text3);
						num = Math.Min(num, Convert.ToDouble(text3));
						num2 = Math.Max(num2, Convert.ToDouble(text3));
					}
				}
				else if (dtype == "M")
				{
					text4 = tmpst.AddMonths(j - 1).Subtract(value).TotalMilliseconds.ToString();
					IEnumerable<DIAE_biMapModel> source2 = enumerable.Where((DIAE_biMapModel a) => a.ts.Month == j);
					if (source2.Count() == 0)
					{
						text3 = "null";
					}
					else
					{
						text3 = source2.FirstOrDefault().value.ToString();
						num3 += Convert.ToDouble(text3);
						num = Math.Min(num, Convert.ToDouble(text3));
						num2 = Math.Max(num2, Convert.ToDouble(text3));
					}
				}
				array[j - 1] = text4 + "," + text3;
			}
		}
		else
		{
			for (int num5 = 1; num5 <= num4; num5++)
			{
				text3 = "null";
				if (dtype == "D")
				{
					text4 = tmpst.AddDays(num5 - 1).Subtract(value).TotalMilliseconds.ToString();
				}
				else if (dtype == "M")
				{
					text4 = tmpst.AddMonths(num5 - 1).Subtract(value).TotalMilliseconds.ToString();
				}
				array[num5 - 1] = text4 + "," + text3;
			}
		}
		JObject val2 = new JObject();
		string text5 = base.Qobj.NameList[base.Idx];
		if (text5.Trim().Length == 0)
		{
			text5 = "";
		}
		((JContainer)val2).Add((object)new JProperty("name", (object)text5));
		object[] array2 = array;
		((JContainer)val2).Add((object)new JProperty("data", array2));
		((JContainer)val2).Add((object)new JProperty("un", (object)text2));
		((JContainer)val2).Add((object)new JProperty("title", (object)text));
		((JContainer)val2).Add((object)new JProperty("min", (object)num));
		((JContainer)val2).Add((object)new JProperty("max", (object)num2));
		((JContainer)val2).Add((object)new JProperty("total", (object)Math.Round(num3, 0)));
		return ((object)val2).ToString();
	}
}
