using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Dapper;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

internal class QueryTagResult : QueryResult
{
	private static string error = "";

	protected QueryTagResult()
	{
	}

	public QueryTagResult(DiaQryCondObj qobj)
		: base(qobj)
	{
	}

	public override string GetJsonInfo()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_3c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cac: Expected O, but got Unknown
		//IL_3cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc6: Expected O, but got Unknown
		//IL_3cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd8: Expected O, but got Unknown
		//IL_3cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cea: Expected O, but got Unknown
		//IL_3cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d01: Expected O, but got Unknown
		//IL_3d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d18: Expected O, but got Unknown
		//IL_3d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d36: Expected O, but got Unknown
		//IL_3d3b: Expected O, but got Unknown
		int result = 0;
		if (DiaDbgUtil.ASRT_RETURN(int.TryParse(base.Qobj.TagList[base.Idx], out result)))
		{
			return _Default_;
		}
		List<DIAE_TAGMapModel> list = DIAE_tagSQLRepository.GetTagCollectionWithUnit(new DIAE_TAGQbeModel
		{
			Tag_ID = result,
			Tag_Kid = base.Qobj.KidList[base.Idx]
		}).ToList();
		if (DiaDbgUtil.ASRT_RETURN(1 == list.Count))
		{
			return _Default_;
		}
		base.Qobj.TagList[base.Idx] = list[0].Tag_id.ToString();
		DIAE_TAGMapModel val = list[0];
		string text = val.Tag_Name.Trim();
		int tag_Sc = val.Tag_Sc;
		string typeByTagEn = DiaCommUtil.GetTypeByTagEn((val.Tag_En == null) ? "0" : val.Tag_En.Trim());
		string text2 = val.Tag_Unit.Trim();
		if (base.Qobj.EccList.Count > 0)
		{
			DIAE_carbonMapModel val2 = DIAE_carbonSQLRepository.getObject(base.Qobj.EccList[base.Idx]);
			if (val2 != null)
			{
				text2 = DIAE_unSQLRepository.GetObjectById(val2.UnitId, "en-us").unm;
			}
		}
		DateTime def = new DateTime(1970, 1, 1, 0, 0, 0);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = 0.0;
		string dtype = base.Qobj.Dtype;
		string text3 = "yyyy-MM-dd HH:mm:ss";
		bool hasHeadData = base.Qobj.HasHeadData;
		bool hasBodyData = base.Qobj.HasBodyData;
		bool hasTailData = base.Qobj.HasTailData;
		decimal num4 = 1m;
		double carbonValues = 1.0;
		int num5 = 0;
		DateTime dateTime = base.Qobj.StartTime;
		DateTime endTime = base.Qobj.EndTime;
		int num6 = base.Itvl / 60;
		if ("MT" == dtype && num6 > 1)
		{
			int num7 = dateTime.Minute % num6;
			dateTime = dateTime.AddMinutes(num6 - num7);
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] data_ary = new string[base.Qobj.DataLength];
		int vidx = 0;
		IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
		if (hasHeadData)
		{
			DateTime etime = base.Qobj.StartTime;
			switch (dtype)
			{
			default:
				DiaDbgUtil.ASRT(condition: false);
				break;
			case "Y":
			{
				DateTime dateTime4 = new DateTime(etime.Year, 1, 1).AddYears(1);
				etime = ((hasBodyData || hasTailData) ? dateTime4.AddSeconds(-1.0) : endTime);
				break;
			}
			case "Q":
			{
				int num8 = (etime.Month - 1) / 3 + 1;
				DateTime dateTime3 = new DateTime(etime.Year, 3 * num8 - 2, 1).AddMonths(3);
				etime = ((hasBodyData || hasTailData) ? dateTime3.AddSeconds(-1.0) : endTime);
				break;
			}
			case "M":
			{
				DateTime dateTime5 = new DateTime(etime.Year, etime.Month, 1).AddMonths(1);
				etime = ((hasBodyData || hasTailData) ? dateTime5.AddSeconds(-1.0) : endTime);
				break;
			}
			case "W":
			{
				DateTime date = etime.AddDays((double)(7 - etime.DayOfWeek)).Date;
				etime = ((hasBodyData || hasTailData) ? date.AddSeconds(-1.0) : endTime);
				break;
			}
			case "D":
			{
				DateTime date2 = etime.AddHours(24 - etime.Hour).Date;
				etime = ((hasBodyData || hasTailData) ? date2.AddSeconds(-1.0) : endTime);
				break;
			}
			case "HR":
			{
				DateTime dateTime2 = etime.AddMinutes(60 - etime.Minute);
				etime = ((hasBodyData || hasTailData) ? dateTime2.AddSeconds(-1.0) : endTime);
				break;
			}
			}
			stringBuilder.Clear();
			string text4 = dateTime.Subtract(def).TotalMilliseconds.ToString();
			if (base.Qobj.EccList.Count > 0)
			{
				enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, etime, base.Qobj.EccList[base.Idx]);
				DIAE_carbonSQLRepository.getObject(base.Qobj.EccList[base.Idx]);
				if (enumerable != null)
				{
					num5 = enumerable.Count();
					if (num5 == 0)
					{
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
						}
						else
						{
							string[] array = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_2, array[0] + "(" + array[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
						}
					}
					else if (num5 == 1)
					{
						num4 = enumerable.FirstOrDefault().Value;
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3), num4);
						}
						else
						{
							string[] array2 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_6, array2[0] + "(" + array2[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3), num4);
						}
					}
					else if (num5 > 1)
					{
						string text5 = "";
						int num9 = 1;
						foreach (DIAE_carbonDetailMapModel item in enumerable)
						{
							num4 = item.Value;
							DateTime dateTime6 = new DateTime(item.Year, item.Month, 1).AddMonths(1).AddDays(-1.0);
							if (typeByTagEn.IndexOf('_') == -1)
							{
								text5 = ((!(text5 == "")) ? ((num9 != num5) ? (text5 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime6.ToString(text3), num4)) : (text5 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3), num4))) : string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime6.ToString(text3), num4));
							}
							else
							{
								string[] array3 = typeByTagEn.Split('_');
								text5 = ((!(text5 == "")) ? ((num9 != num5) ? (text5 + string.Format(_HeadOrTailSQL_4, array3[0] + "(" + array3[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime6.ToString(text3), num4)) : (text5 + " union " + string.Format(_HeadOrTailSQL_4, array3[0] + "(" + array3[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3), num4))) : string.Format(_HeadOrTailSQL_4, array3[0] + "(" + array3[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime6.ToString(text3), num4));
							}
							dateTime = dateTime6.AddDays(1.0);
							num9++;
						}
						if (typeByTagEn.ToUpper().IndexOf("AVG") == -1)
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text5, typeByTagEn, tag_Sc);
						}
						else
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text5, "SUM", tag_Sc);
						}
					}
					else if (typeByTagEn.IndexOf('_') == -1)
					{
						stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
					}
					else
					{
						string[] array4 = typeByTagEn.Split('_');
						stringBuilder.AppendFormat(_HeadOrTailSQL_2, array4[0] + "(" + array4[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
					}
				}
				else if (typeByTagEn.IndexOf('_') == -1)
				{
					stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
				}
				else
				{
					string[] array5 = typeByTagEn.Split('_');
					stringBuilder.AppendFormat(_HeadOrTailSQL_2, array5[0] + "(" + array5[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
				}
			}
			else if (typeByTagEn.IndexOf('_') == -1)
			{
				stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
			}
			else
			{
				string[] array6 = typeByTagEn.Split('_');
				stringBuilder.AppendFormat(_HeadOrTailSQL_2, array6[0] + "(" + array6[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), etime.ToString(text3));
			}
			DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
			double? num10 = null;
			bool flag;
			if (flag = dataTable.Rows.Count > 0 && dataTable.Rows[0]["result"] != DBNull.Value)
			{
				num10 = double.Parse(dataTable.Rows[0]["result"].ToString());
				if (base.Qobj.EccList.Count == 0 && "SUM" == typeByTagEn.ToUpper())
				{
					num10 += _GetDeviation(base.Qobj, tag_Sc.ToString(), bHead: true);
				}
				num = Math.Min(num, num10.Value);
				num2 = Math.Max(num2, num10.Value);
				num3 += num10.Value;
			}
			data_ary[vidx++] = text4 + "," + (flag ? num10.ToString() : "null");
			dataTable.Dispose();
			dateTime = etime.AddSeconds(1.0);
		}
		if (dtype == "MT")
		{
			using SqlConnection sqlConnection = new SqlConnection(QueryResult._connString);
			sqlConnection.Open();
			DateTime startDateTime = base.Qobj.StartTime;
			DateTime endDateTime = base.Qobj.EndTime;
			IEnumerable<object> source = SqlMapper.Query((IDbConnection)sqlConnection, "SELECT ROUND(result,3)  as result, ts AS ts, tid as tid \r\n                FROM DIAE_vwdata_h \r\n                WHERE kid = @kid\r\n                AND tid = @tid \r\n                AND ts BETWEEN @startDateTime AND @endDateTime \r\n                ORDER BY ts \r\n                ", (object)new
			{
				startDateTime = startDateTime.ToString(text3),
				endDateTime = endDateTime.ToString(text3),
				kid = base.Qobj.KidList[base.Idx],
				tid = base.Qobj.TagList[base.Idx]
			}, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
			List<object> list2 = source.Where((dynamic x) => x.result != null).ToList();
			List<object> list3 = source.Where((dynamic x) => x.result != null).ToList();
			int saveDataItvl = DiaCommUtil.GetSaveDataItvl();
			int dataInterval = saveDataItvl / 60;
			if (dataInterval > 1)
			{
				int num11 = startDateTime.Minute % num6;
				if (num11 != 0)
				{
					startDateTime = startDateTime.AddMinutes(num6 - num11);
					endDateTime = endDateTime.AddMinutes(num6 - num11);
				}
			}
			int count = (int)(endDateTime - startDateTime).TotalMinutes / dataInterval + 1;
			List<DateTime> list4 = (from x in Enumerable.Range(0, count)
				select startDateTime.AddMinutes(x * dataInterval)).ToList();
			List<DateTime> list5 = list4;
			var dataResult = from seconds in list4
				join query in list2 on (dynamic)seconds equals query.ts into mergeResult
				from m in mergeResult.DefaultIfEmpty()
				select new
				{
					dataX = seconds.Subtract(def).TotalMilliseconds.ToString(),
					dataY = (object)((m == null) ? "null" : m.result.ToString())
				};
			dataResult.ToList().Clear();
			var source2 = from s in list2
				where !dataResult.Any(es => es.dataX == s.ts.Subtract(def).TotalMilliseconds.ToString())
				select new
				{
					dataX = (object)s.ts.Subtract(def).TotalMilliseconds.ToString(),
					dataY = (object)((s.result == null) ? "null" : s.result.ToString())
				};
			if (source2.Count() > 0)
			{
				var first = dataResult.ToList();
				var second = source2.Select(a => new
				{
					dataX = (string)(dynamic)a.dataX,
					dataY = (object)(((dynamic)a.dataY == null) ? "null" : ((dynamic)a.dataY).ToString())
				});
				first = first.Concat(second).ToList();
				dataResult = first.OrderBy(a => a.dataX);
				if (base.Qobj.DataLength != dataResult.Count())
				{
					data_ary = new string[dataResult.Count()];
				}
			}
			var dataResult2 = dataResult;
			var list6 = dataResult2.ToList();
			list6.Clear();
			if (base.Qobj.EccList.Count > 0)
			{
				enumerable = DIAE_carbonSQLRepository.getDetailbyTime(startDateTime, endDateTime, base.Qobj.EccList[base.Idx]);
				if (enumerable != null)
				{
					num5 = enumerable.Count();
					if (num5 == 1)
					{
						carbonValues = Convert.ToDouble(enumerable.FirstOrDefault().Value);
						dataResult2 = from seconds in list4
							join query in list2 on (dynamic)seconds equals query.ts into mergeResult
							from m in mergeResult.DefaultIfEmpty()
							select new
							{
								dataX = seconds.Subtract(def).TotalMilliseconds.ToString(),
								dataY = (object)((m == null) ? "null" : (m.result * carbonValues).ToString())
							};
						var source3 = from s in list2
							where !dataResult2.Any(es => es.dataX == s.ts.Subtract(def).TotalMilliseconds.ToString())
							select new
							{
								dataX = (object)s.ts.Subtract(def).TotalMilliseconds.ToString(),
								dataY = (object)((s.result == null) ? "null" : (s.result * carbonValues).ToString())
							};
						if (source3.Count() > 0)
						{
							var first2 = dataResult2.ToList();
							var second2 = source3.Select(a => new
							{
								dataX = (string)(dynamic)a.dataX,
								dataY = (object)(((dynamic)a.dataY == null) ? "null" : ((dynamic)a.dataY).ToString())
							});
							first2 = first2.Concat(second2).ToList();
							dataResult = first2.OrderBy(a => a.dataX);
						}
						else
						{
							dataResult = dataResult2;
						}
					}
					else if (num5 > 1)
					{
						int num12 = 1;
						foreach (DIAE_carbonDetailMapModel item2 in enumerable)
						{
							carbonValues = Convert.ToDouble(item2.Value);
							DateTime temp1 = new DateTime(item2.Year, item2.Month, 1).AddMonths(1);
							if (num12 == num5)
							{
								list5 = list4.Where((DateTime a) => a >= startDateTime && a < endDateTime).ToList();
								list3 = list2.Where((dynamic x) => x.ts >= startDateTime && x.ts < endDateTime).ToList();
							}
							else
							{
								list5 = list4.Where((DateTime a) => a >= startDateTime && a < temp1).ToList();
								list3 = list2.Where((dynamic x) => x.ts >= startDateTime && x.ts < temp1).ToList();
							}
							dataResult2 = from seconds in list5
								join query in list3 on (dynamic)seconds equals query.ts into mergeResult
								from m in mergeResult.DefaultIfEmpty()
								select new
								{
									dataX = seconds.Subtract(def).TotalMilliseconds.ToString(),
									dataY = (object)((m == null) ? "null" : (m.result * carbonValues).ToString())
								};
							var source4 = from s in list3
								where !dataResult2.Any(es => es.dataX == s.ts.Subtract(def).TotalMilliseconds.ToString())
								select new
								{
									dataX = (object)s.ts.Subtract(def).TotalMilliseconds.ToString(),
									dataY = (object)((s.result == null) ? "null" : (s.result * carbonValues).ToString())
								};
							if (source4.Count() > 0)
							{
								var first3 = dataResult2.ToList();
								var second3 = source4.Select(a => new
								{
									dataX = (string)(dynamic)a.dataX,
									dataY = (object)(((dynamic)a.dataY == null) ? "null" : ((dynamic)a.dataY).ToString())
								});
								first3 = first3.Concat(second3).ToList();
								dataResult2 = first3.OrderBy(a => a.dataX);
							}
							if (dataResult2 != null)
							{
								foreach (var item3 in dataResult2)
								{
									list6.Add(item3);
								}
							}
							startDateTime = temp1;
							num12++;
						}
						dataResult = list6.AsEnumerable();
					}
					else
					{
						dataResult = from seconds in list4
							join query in list2 on (dynamic)seconds equals query.ts into mergeResult
							from m in mergeResult.DefaultIfEmpty()
							select new
							{
								dataX = seconds.Subtract(def).TotalMilliseconds.ToString(),
								dataY = (object)((m == null) ? "null" : m.result.ToString())
							};
						var source5 = from s in list2
							where !dataResult.Any(es => es.dataX == s.ts.Subtract(def).TotalMilliseconds.ToString())
							select new
							{
								dataX = (object)s.ts.Subtract(def).TotalMilliseconds.ToString(),
								dataY = (object)((s.result == null) ? "null" : s.result.ToString())
							};
						if (source5.Count() > 0)
						{
							var first4 = dataResult.ToList();
							var second4 = source5.Select(a => new
							{
								dataX = (string)(dynamic)a.dataX,
								dataY = (object)(((dynamic)a.dataY == null) ? "null" : ((dynamic)a.dataY).ToString())
							});
							first4 = first4.Concat(second4).ToList();
							dataResult = first4.OrderBy(a => a.dataX);
						}
					}
				}
			}
			var list7 = dataResult.ToList();
			list7.ForEach(x =>
			{
				data_ary[vidx++] = x.dataX + "," + (dynamic)x.dataY;
			});
			if (list7.Count > 0)
			{
				IEnumerable<dynamic> enumerable2 = from a in list7
					where (dynamic)a.dataY != null && (dynamic)a.dataY != "null"
					select (dynamic)a.dataY;
				double num13 = 0.0;
				foreach (dynamic item4 in enumerable2)
				{
					double.TryParse(item4, out num13);
					num = Math.Min(num, num13);
					num2 = Math.Max(num2, num13);
					num3 += num13;
				}
			}
		}
		else
		{
			bool flag2 = false;
			while (hasBodyData && dateTime.CompareTo(endTime) < 0)
			{
				DateTime dateTime7 = dateTime;
				switch (dtype)
				{
				case "D":
				{
					DateTime t4 = endTime;
					int num17 = DateTime.Compare(dateTime7.AddDays(1.0), t4);
					if (num17 < 0)
					{
						dateTime7 = dateTime7.AddDays(1.0);
					}
					flag2 = num17 >= 0;
					break;
				}
				case "HR":
				{
					DateTime t2 = endTime;
					int num15 = DateTime.Compare(dateTime7.AddHours(1.0), t2);
					if (num15 < 0)
					{
						dateTime7 = dateTime7.AddHours(1.0);
					}
					flag2 = num15 >= 0;
					break;
				}
				case "MT":
					dateTime7 = dateTime7.AddSeconds(base.Itvl);
					break;
				case "W":
				{
					DataHandlerCommon.GetWeekStartDay();
					DateTime t5 = endTime;
					int num18 = DateTime.Compare(dateTime7.AddDays(7.0), t5);
					if (num18 < 0)
					{
						dateTime7 = dateTime7.AddDays(7.0);
					}
					flag2 = num18 >= 0;
					break;
				}
				case "M":
				{
					DateTime t6 = endTime;
					int num19 = DateTime.Compare(dateTime7.AddMonths(1), t6);
					if (num19 < 0)
					{
						dateTime7 = dateTime7.AddMonths(1);
					}
					flag2 = num19 >= 0;
					break;
				}
				case "Y":
				{
					DateTime t3 = endTime;
					int num16 = DateTime.Compare(dateTime7.AddYears(1), t3);
					if (num16 < 0)
					{
						dateTime7 = dateTime7.AddYears(1);
					}
					flag2 = num16 >= 0;
					break;
				}
				default:
					DiaDbgUtil.ASRT(condition: false);
					break;
				case "Q":
				{
					DateTime t = endTime;
					int num14 = DateTime.Compare(dateTime7.AddMonths(3), t);
					if (num14 < 0)
					{
						dateTime7 = dateTime7.AddMonths(3);
					}
					flag2 = num14 >= 0;
					break;
				}
				}
				if (flag2)
				{
					break;
				}
				stringBuilder.Clear();
				string text6 = dateTime.Subtract(def).TotalMilliseconds.ToString();
				if (base.Qobj.EccList.Count > 0)
				{
					enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, dateTime7, base.Qobj.EccList[base.Idx]);
					DIAE_carbonMapModel val3 = DIAE_carbonSQLRepository.getObject(base.Qobj.EccList[base.Idx]);
					if (enumerable != null)
					{
						num5 = enumerable.Count();
						if (val3 != null)
						{
							text2 = DIAE_unSQLRepository.GetObjectById(val3.UnitId, "en-us").unm;
						}
						if (num5 == 0)
						{
							if (dtype == "W")
							{
								stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime.ToString(text3));
							}
							else
							{
								stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3));
							}
						}
						else if (num5 == 1)
						{
							num4 = enumerable.FirstOrDefault().Value;
							if (typeByTagEn.IndexOf('_') == -1)
							{
								if (dtype == "W")
								{
									stringBuilder.AppendFormat(_BodySQL_3, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime.ToString(text3), num4);
								}
								else
								{
									stringBuilder.AppendFormat(_BodySQL_3, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3), num4);
								}
							}
							else
							{
								string[] array7 = typeByTagEn.Split('_');
								stringBuilder.AppendFormat(_BodySQL_4, array7[0] + "(" + array7[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3), num4);
							}
						}
						else if (num5 > 1)
						{
							string text7 = "";
							int num20 = 1;
							foreach (DIAE_carbonDetailMapModel item5 in enumerable)
							{
								num4 = item5.Value;
								DateTime dateTime8 = new DateTime(item5.Year, item5.Month, 1).AddMonths(1).AddDays(-1.0);
								text7 = ((!(text7 == "")) ? ((typeByTagEn.IndexOf('_') != -1) ? ((num20 != num5) ? (text7 + " union " + string.Format(_BodySQL_6, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime8.ToString(text3), num4)) : (text7 + " union " + string.Format(_BodySQL_6, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.ToString(text3), num4))) : ((num20 != num5) ? (text7 + " union " + string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime8.ToString(text3), num4)) : (text7 + " union " + string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.ToString(text3), num4)))) : ((typeByTagEn.IndexOf('_') != -1) ? string.Format(_BodySQL_6, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime8.ToString(text3), num4) : string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime8.ToString(text3), num4)));
								dateTime = dateTime8.AddDays(1.0);
								num20++;
							}
							if (typeByTagEn.ToUpper().IndexOf("AVG") == -1)
							{
								stringBuilder.AppendFormat("select  ROUND({1}(result),{2}) AS result from ({0}) as a  ", text7, typeByTagEn, tag_Sc);
							}
							else
							{
								stringBuilder.AppendFormat("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text7, "SUM", tag_Sc);
							}
						}
						else if (dtype == "W")
						{
							stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime.ToString(text3), num4);
						}
						else
						{
							stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3));
						}
					}
					else if (dtype == "W")
					{
						stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime.ToString(text3));
					}
					else
					{
						stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3));
					}
				}
				else if (dtype == "W")
				{
					stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime.ToString(text3));
				}
				else
				{
					stringBuilder.AppendFormat(_BodySQL_, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime7.AddSeconds(-1.0).ToString(text3));
				}
				DataTable dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				string text8 = "";
				double result2 = 0.0;
				if (dataTable2.Rows.Count == 0)
				{
					text8 = "null";
				}
				else if (1 == dataTable2.Rows.Count)
				{
					bool num21 = DBNull.Value == dataTable2.Rows[0]["result"];
					DiaDbgUtil.ASRT(!num21);
					double.TryParse(dataTable2.Rows[0]["result"].ToString(), out result2);
					text8 = (num21 ? "null" : result2.ToString());
				}
				else if (!("Q" == dtype) && !("Y" == dtype))
				{
					DataRow dataRow = dataTable2.Rows[dataTable2.Rows.Count - 1];
					bool num22 = DBNull.Value == dataRow["result"];
					DiaDbgUtil.ASRT(!num22);
					double.TryParse(dataTable2.Rows[0]["result"].ToString(), out result2);
					text8 = (num22 ? "null" : result2.ToString());
				}
				else
				{
					double? num23 = null;
					int num24 = 0;
					foreach (DataRow row in dataTable2.Rows)
					{
						if (!DiaDbgUtil.ASRT_CONTINUE(DBNull.Value != row["result"]))
						{
							if (!num23.HasValue)
							{
								num23 = 0.0;
							}
							num23 += double.Parse(row["result"].ToString());
							num24++;
						}
					}
					if (!num23.HasValue)
					{
						text8 = "null";
					}
					else
					{
						if ("AVG" == typeByTagEn)
						{
							num23 = Math.Round(num23.Value / (double)num24, 2);
						}
						if ("AVG_ABS" == typeByTagEn)
						{
							num23 = Math.Round(Math.Abs(num23.Value) / (double)num24, 2);
						}
						text8 = num23.ToString();
					}
				}
				data_ary[vidx++] = text6 + "," + text8;
				if (text8.Trim() != "null")
				{
					num = Math.Min(num, double.Parse(text8.Trim()));
					num2 = Math.Max(num2, double.Parse(text8.Trim()));
					num3 += double.Parse(text8.Trim());
				}
				dataTable2.Dispose();
				dateTime = dateTime7;
			}
		}
		if (hasTailData)
		{
			DateTime dateTime9 = dateTime;
			stringBuilder.Clear();
			if (base.Qobj.EccList.Count > 0)
			{
				enumerable = DIAE_carbonSQLRepository.getDetailbyTime(dateTime, endTime, base.Qobj.EccList[base.Idx]);
				if (enumerable != null)
				{
					num5 = enumerable.Count();
					if (num5 == 0)
					{
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3));
						}
						else
						{
							string[] array8 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_2, array8[0] + "(" + array8[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime9.ToString(text3));
						}
					}
					else if (num5 == 1)
					{
						num4 = enumerable.FirstOrDefault().Value;
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3), num4);
						}
						else
						{
							string[] array9 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_6, array9[0] + "(" + array9[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3), num4);
						}
					}
					else if (num5 > 1)
					{
						string text9 = "";
						int num25 = 1;
						foreach (DIAE_carbonDetailMapModel item6 in enumerable)
						{
							num4 = item6.Value;
							DateTime dateTime10 = new DateTime(item6.Year, item6.Month, 1).AddMonths(1).AddDays(-1.0);
							if (typeByTagEn.IndexOf('_') == -1)
							{
								text9 = ((!(text9 == "")) ? ((num25 != num5) ? (text9 + " union " + string.Format(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), dateTime10.ToString(text3), num4)) : (text9 + " union " + string.Format(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3), num4))) : string.Format(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), dateTime10.ToString(text3), num4));
							}
							else
							{
								string[] array10 = typeByTagEn.Split('_');
								text9 = ((!(text9 == "")) ? ((num25 != num5) ? (text9 + " union " + string.Format(_HeadOrTailSQL_4, array10[0] + "(" + array10[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), dateTime10.ToString(text3), num4)) : (text9 + " union " + string.Format(_HeadOrTailSQL_4, array10[0] + "(" + array10[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3), num4))) : string.Format(_HeadOrTailSQL_4, array10[0] + "(" + array10[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), dateTime10.ToString(text3), num4));
							}
							dateTime9 = dateTime10.AddDays(1.0);
							num25++;
						}
						if (typeByTagEn.ToUpper().IndexOf("AVG") == -1)
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text9, typeByTagEn, tag_Sc);
						}
						else
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text9, "SUM", tag_Sc);
						}
					}
					else if (typeByTagEn.IndexOf('_') == -1)
					{
						stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3));
					}
					else
					{
						string[] array11 = typeByTagEn.Split('_');
						stringBuilder.AppendFormat(_HeadOrTailSQL_2, array11[0] + "(" + array11[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime9.ToString(text3));
					}
				}
				else if (typeByTagEn.IndexOf('_') == -1)
				{
					stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3));
				}
				else
				{
					string[] array12 = typeByTagEn.Split('_');
					stringBuilder.AppendFormat(_HeadOrTailSQL_2, array12[0] + "(" + array12[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime9.ToString(text3));
				}
			}
			else if (typeByTagEn.IndexOf('_') == -1)
			{
				stringBuilder.AppendFormat(_HeadOrTailSQL_, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.KidList[base.Idx], base.Qobj.TagList[base.Idx], dateTime9.ToString(text3), endTime.ToString(text3));
			}
			else
			{
				string[] array13 = typeByTagEn.Split('_');
				stringBuilder.AppendFormat(_HeadOrTailSQL_2, array13[0] + "(" + array13[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdxs[base.Idx]], base.Qobj.TagList[base.Idx], dateTime.ToString(text3), dateTime9.ToString(text3));
			}
			DataTable dataTable3 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
			string text10 = dateTime.Subtract(def).TotalMilliseconds.ToString();
			double? num26 = null;
			bool flag3;
			if (flag3 = dataTable3.Rows.Count > 0 && dataTable3.Rows[0]["result"] != DBNull.Value)
			{
				num26 = double.Parse(dataTable3.Rows[0]["result"].ToString());
				if ("SUM" == typeByTagEn.ToUpper())
				{
					num26 += _GetDeviation(base.Qobj, tag_Sc.ToString(), bHead: false);
				}
				num = Math.Min(num, num26.Value);
				num2 = Math.Max(num2, num26.Value);
				num3 += num26.Value;
			}
			data_ary[vidx++] = text10 + "," + (flag3 ? num26.ToString() : "null");
			dataTable3.Dispose();
			dateTime = dateTime9;
		}
		JObject val4 = new JObject();
		string text11 = val.Tag_Desc.Trim();
		if (text11.Trim().Length == 0)
		{
			text11 = text;
		}
		DIAE_unMapModel val5 = DIAE_unSQLRepository.GetObject(text2, "en-us");
		if (val5 != null)
		{
			text2 = val5.abbreviation;
		}
		((JContainer)val4).Add((object)new JProperty("name", (object)text11));
		object[] array14 = data_ary;
		((JContainer)val4).Add((object)new JProperty("data", array14));
		((JContainer)val4).Add((object)new JProperty("un", (object)text2));
		((JContainer)val4).Add((object)new JProperty("title", (object)text));
		((JContainer)val4).Add((object)new JProperty("min", (object)num));
		((JContainer)val4).Add((object)new JProperty("max", (object)num2));
		((JContainer)val4).Add((object)new JProperty("total", (object)Math.Round(num3, tag_Sc)));
		return ((object)val4).ToString();
	}
}
