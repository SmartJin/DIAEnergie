using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using DiaConst;
using DiaService;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json.Linq;

internal class QueryEgyLoopResult : QueryResult
{
	private static string error = "";

	protected QueryEgyLoopResult()
	{
	}

	public QueryEgyLoopResult(DiaQryCondObj qobj)
		: base(qobj)
	{
	}

	public override string GetJsonInfo()
	{
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_29fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a11: Expected O, but got Unknown
		//IL_2a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a27: Expected O, but got Unknown
		//IL_2a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a39: Expected O, but got Unknown
		//IL_2a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a4b: Expected O, but got Unknown
		//IL_2a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a62: Expected O, but got Unknown
		//IL_2a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a79: Expected O, but got Unknown
		//IL_2a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a93: Expected O, but got Unknown
		//IL_2a98: Expected O, but got Unknown
		string[] array = new string[base.Qobj.DataLength];
		double?[] array2 = new double?[base.Qobj.DataLength];
		short num = 0;
		short num2 = 0;
		double num3 = -1.0;
		if ("hier" == base.Qobj.TypeList[base.Idx].ToLower())
		{
			num = Convert.ToInt16(base.Qobj.TagList[base.Idx]);
			num2 = Convert.ToInt16(base.Qobj.EqList[base.Idx]);
		}
		else
		{
			num = Convert.ToInt16(base.Qobj.EqList[base.Idx]);
			num2 = Convert.ToInt16(base.Qobj.TagList[base.Idx]);
		}
		List<DIAE_udlooptagmapMapModel> list = new List<DIAE_udlooptagmapMapModel>(DIAE_udloopmapSQLRepository.GetMultiObject(num, num2, base.Qobj.KidList[base.Idx]).DIAE_udlooptagmapMaps);
		StringBuilder stringBuilder = new StringBuilder();
		string dtype = base.Qobj.Dtype;
		string text = "yyyy-MM-dd HH:mm:ss";
		bool hasHeadData = base.Qobj.HasHeadData;
		bool hasBodyData = base.Qobj.HasBodyData;
		bool hasTailData = base.Qobj.HasTailData;
		string text2 = string.Empty;
		int num4 = 0;
		int num5 = 0;
		foreach (DIAE_udlooptagmapMapModel item in (IEnumerable<DIAE_udlooptagmapMapModel>)list)
		{
			DateTime tmpst = base.Qobj.StartTime;
			DateTime endTime = base.Qobj.EndTime;
			int num6 = base.Itvl / 60;
			if ("MT" == dtype && num6 > 1)
			{
				int num7 = tmpst.Minute % num6;
				tmpst = tmpst.AddMinutes(num6 - num7);
			}
			List<DIAE_TAGMapModel> list2 = DIAE_tagSQLRepository.GetTagCollectionWithUnit(new DIAE_TAGQbeModel
			{
				Tag_ID = item.tid,
				Tag_Kid = item.kid
			}).ToList();
			if (list2.Count == 0)
			{
				continue;
			}
			DIAE_TAGMapModel val = list2[0];
			string typeByTagEn = DiaCommUtil.GetTypeByTagEn(val.Tag_En.Trim());
			int tag_Sc = val.Tag_Sc;
			if (num4 == 0)
			{
				text2 = val.Tag_Unit;
			}
			if (base.Qobj.EccList.Count > 0)
			{
				DIAE_carbonMapModel val2 = DIAE_carbonSQLRepository.getObject(base.Qobj.EccList[base.Idx]);
				if (val2 != null)
				{
					text2 = DIAE_unSQLRepository.GetObjectById(val2.UnitId, "en-us").unm;
				}
			}
			DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
			int num8 = 0;
			double?[] array3 = new double?[base.Qobj.DataLength];
			IEnumerable<DIAE_carbonDetailMapModel> enumerable = null;
			int num9 = 0;
			decimal num10 = default(decimal);
			if (hasHeadData)
			{
				DateTime etime = tmpst;
				switch (dtype)
				{
				default:
					DiaDbgUtil.ASRT(condition: false);
					break;
				case "Y":
				{
					DateTime dateTime3 = new DateTime(etime.Year, 1, 1).AddYears(1);
					etime = ((hasBodyData || hasTailData) ? dateTime3.AddSeconds(-1.0) : endTime);
					break;
				}
				case "Q":
				{
					int num11 = (etime.Month - 1) / 3 + 1;
					DateTime dateTime2 = new DateTime(etime.Year, 3 * num11 - 2, 1).AddMonths(3);
					etime = ((hasBodyData || hasTailData) ? dateTime2.AddSeconds(-1.0) : endTime);
					break;
				}
				case "M":
				{
					DateTime dateTime4 = new DateTime(etime.Year, etime.Month, 1).AddMonths(1);
					etime = ((hasBodyData || hasTailData) ? dateTime4.AddSeconds(-1.0) : endTime);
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
					DateTime dateTime = etime.AddMinutes(60 - etime.Minute);
					etime = ((hasBodyData || hasTailData) ? dateTime.AddSeconds(-1.0) : endTime);
					break;
				}
				}
				stringBuilder.Clear();
				if (base.Qobj.EccList.Count > 0)
				{
					enumerable = DIAE_carbonSQLRepository.getDetailbyTime(tmpst, etime, base.Qobj.EccList[base.Idx]);
					num9 = enumerable?.Count() ?? 0;
					if (num9 == 0)
					{
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_1, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdx], item.tid, tmpst.ToString(text), etime.ToString(text));
						}
						else
						{
							string[] array4 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_2, array4[0] + "(" + array4[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdx], item.tid, tmpst.ToString(text), etime.ToString(text));
						}
					}
					else if (num9 == 1)
					{
						num10 = enumerable.FirstOrDefault().Value;
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_5, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), etime.ToString(text), num10);
						}
						else
						{
							string[] array5 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_6, array5[0] + "(" + array5[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), etime.ToString(text), num10);
						}
					}
					else if (num9 > 1)
					{
						string text3 = "";
						int num12 = 1;
						foreach (DIAE_carbonDetailMapModel item2 in enumerable)
						{
							num10 = item2.Value;
							DateTime dateTime5 = new DateTime(item2.Year, item2.Month, 1).AddMonths(1).AddDays(-1.0);
							if (typeByTagEn.IndexOf('_') == -1)
							{
								text3 = ((!(text3 == "")) ? ((num12 != num9) ? (text3 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), dateTime5.ToString(text), num10)) : (text3 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), etime.ToString(text), num10))) : string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), dateTime5.ToString(text), num10));
							}
							else
							{
								string[] array6 = typeByTagEn.Split('_');
								text3 = ((!(text3 == "")) ? ((num12 != num9) ? (text3 + " union " + string.Format(_HeadOrTailSQL_4, array6[0] + "(" + array6[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), dateTime5.ToString(text), num10)) : (text3 + " union " + string.Format(_HeadOrTailSQL_4, array6[0] + "(" + array6[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), etime.ToString(text), num10))) : string.Format(_HeadOrTailSQL_4, array6[0] + "(" + array6[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), dateTime5.ToString(text), num10));
							}
							tmpst = dateTime5.AddDays(1.0);
							num12++;
						}
						if (typeByTagEn.ToUpper().IndexOf("AVG") == -1)
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text3, typeByTagEn, tag_Sc);
						}
						else
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text3, "SUM", tag_Sc);
						}
					}
				}
				else if (typeByTagEn.IndexOf('_') == -1)
				{
					stringBuilder.AppendFormat(_HeadOrTailSQL_1, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdx], item.tid, tmpst.ToString(text), etime.ToString(text));
				}
				else
				{
					string[] array7 = typeByTagEn.Split('_');
					stringBuilder.AppendFormat(_HeadOrTailSQL_2, array7[0] + "(" + array7[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdx], item.tid, tmpst.ToString(text), etime.ToString(text));
				}
				if (num4 == 0)
				{
					array[num8] = tmpst.Subtract(value).TotalMilliseconds.ToString();
				}
				DataTable dataTable = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				bool num13 = dataTable.Rows.Count > 0 && dataTable.Rows[0]["result"] != DBNull.Value;
				string text4 = "";
				if (num13)
				{
					text4 = dataTable.Rows[0]["result"].ToString();
				}
				num3 = ((item.tp != 1) ? (-1.0) : 1.0);
				if (text4.Trim().Length > 0)
				{
					double num14 = double.Parse(text4);
					string value2 = base.Qobj.TagList[base.Idx];
					base.Qobj.TagList[base.Idx] = item.tid.ToString();
					string value3 = base.Qobj.KidList[base.Idx];
					base.Qobj.KidList[base.Idx] = item.kid;
					if ("SUM" == typeByTagEn.ToUpper())
					{
						num14 += _GetDeviation(base.Qobj, tag_Sc.ToString(), bHead: true);
					}
					base.Qobj.TagList[base.Idx] = value2;
					base.Qobj.KidList[base.Idx] = value3;
					array3[num8] = num14 * num3;
				}
				num8++;
				tmpst = etime.AddSeconds(1.0);
				dataTable.Dispose();
			}
			stringBuilder.Clear();
			if (base.Qobj.EccList.Count > 0)
			{
				enumerable = DIAE_carbonSQLRepository.getDetailbyTime(tmpst, endTime, base.Qobj.EccList[base.Idx]);
				num9 = enumerable?.Count() ?? 0;
				if (num9 == 0)
				{
					stringBuilder.AppendFormat(_BodySQL_1, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], item.tid, tmpst.ToString(text), endTime.ToString(text));
				}
				else if (num9 == 1)
				{
					num10 = enumerable.FirstOrDefault().Value;
					stringBuilder.AppendFormat(_BodySQL_3, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], DaoConst.KidValue, item.tid, tmpst.ToString(text), endTime.ToString(text), num10);
				}
				else if (num9 > 1)
				{
					string text5 = "";
					int num15 = 1;
					foreach (DIAE_carbonDetailMapModel item3 in enumerable)
					{
						num10 = item3.Value;
						DateTime dateTime6 = new DateTime(item3.Year, item3.Month, 1).AddMonths(1).AddDays(-1.0);
						if (typeByTagEn.IndexOf('_') == -1)
						{
							text5 = ((!(text5 == "")) ? ((num15 != num9) ? (text5 + " union " + string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), dateTime6.ToString(text), num10)) : (text5 + " union " + string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), endTime.ToString(text), num10))) : string.Format(_BodySQL_5, tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], DaoConst.KidValue, item.tid, tmpst.ToString(text), dateTime6.ToString(text), num10));
						}
						else
						{
							string[] array8 = typeByTagEn.Split('_');
							text5 = ((!(text5 == "")) ? ((num15 != num9) ? (text5 + " union " + string.Format(_BodySQL_6, array8[0] + "(" + array8[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), dateTime6.ToString(text), num10)) : (text5 + " union " + string.Format(_BodySQL_6, array8[0] + "(" + array8[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), endTime.ToString(text), num10))) : string.Format(_BodySQL_6, array8[0] + "(" + array8[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.HeadTblIdxs[base.Idx]], item.tid, tmpst.ToString(text), dateTime6.ToString(text), num10));
						}
						tmpst = dateTime6.AddDays(1.0);
						num15++;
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
			}
			else
			{
				stringBuilder.AppendFormat(_BodySQL_1, tag_Sc, _TBLTYPES_[base.Qobj.BodyTblIdx], item.tid, tmpst.ToString(text), endTime.ToString(text));
			}
			DataTable dataTable2 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
			if (dataTable2.Rows.Count == 0)
			{
				bool flag = false;
				while (hasBodyData && tmpst.CompareTo(endTime) < 0)
				{
					DateTime dateTime7 = tmpst;
					switch (dtype)
					{
					case "D":
					{
						DateTime t4 = endTime;
						int num19 = DateTime.Compare(dateTime7.AddDays(1.0), t4);
						if (num19 < 0)
						{
							dateTime7 = dateTime7.AddDays(1.0);
						}
						flag = num19 >= 0;
						break;
					}
					case "HR":
					{
						DateTime t2 = endTime;
						int num17 = DateTime.Compare(dateTime7.AddHours(1.0), t2);
						if (num17 < 0)
						{
							dateTime7 = dateTime7.AddHours(1.0);
						}
						flag = num17 >= 0;
						break;
					}
					case "MT":
						dateTime7 = dateTime7.AddSeconds(base.Itvl);
						break;
					case "W":
					{
						DateTime t5 = endTime;
						int num20 = DateTime.Compare(dateTime7.AddDays(7.0), t5);
						if (num20 < 0)
						{
							dateTime7 = dateTime7.AddDays(7.0);
						}
						flag = num20 >= 0;
						break;
					}
					case "M":
					{
						DateTime t6 = endTime;
						int num21 = DateTime.Compare(dateTime7.AddMonths(1), t6);
						if (num21 < 0)
						{
							dateTime7 = dateTime7.AddMonths(1);
						}
						flag = num21 >= 0;
						break;
					}
					case "Y":
					{
						DateTime t3 = endTime;
						int num18 = DateTime.Compare(dateTime7.AddYears(1), t3);
						if (num18 < 0)
						{
							dateTime7 = dateTime7.AddYears(1);
						}
						flag = num18 >= 0;
						break;
					}
					default:
						DiaDbgUtil.ASRT(condition: false);
						break;
					case "Q":
					{
						DateTime t = endTime;
						int num16 = DateTime.Compare(dateTime7.AddMonths(3), t);
						if (num16 < 0)
						{
							dateTime7 = dateTime7.AddMonths(3);
						}
						flag = num16 >= 0;
						break;
					}
					}
					if (flag)
					{
						break;
					}
					if (num4 == 0)
					{
						array[num8] = tmpst.Subtract(value).TotalMilliseconds.ToString();
					}
					array3[num8] = null;
					num8++;
					tmpst = dateTime7;
				}
			}
			else
			{
				bool flag2 = false;
				while (hasBodyData && tmpst.CompareTo(endTime) < 0)
				{
					DateTime target = tmpst;
					switch (dtype)
					{
					case "D":
					{
						DateTime t10 = endTime;
						int num25 = DateTime.Compare(target.AddDays(1.0), t10);
						if (num25 < 0)
						{
							target = target.AddDays(1.0);
						}
						flag2 = num25 >= 0;
						break;
					}
					case "HR":
					{
						DateTime t8 = endTime;
						int num23 = DateTime.Compare(target.AddHours(1.0), t8);
						if (num23 < 0)
						{
							target = target.AddHours(1.0);
						}
						flag2 = num23 >= 0;
						break;
					}
					case "MT":
						target = target.AddSeconds(base.Itvl);
						break;
					case "W":
					{
						DateTime t11 = endTime;
						int num26 = DateTime.Compare(target.AddDays(7.0), t11);
						if (num26 < 0)
						{
							target = target.AddDays(7.0);
						}
						flag2 = num26 >= 0;
						break;
					}
					case "M":
					{
						DateTime t12 = endTime;
						int num27 = DateTime.Compare(target.AddMonths(1), t12);
						if (num27 < 0)
						{
							target = target.AddMonths(1);
						}
						flag2 = num27 >= 0;
						break;
					}
					case "Y":
					{
						DateTime t9 = endTime;
						int num24 = DateTime.Compare(target.AddYears(1), t9);
						if (num24 < 0)
						{
							target = target.AddYears(1);
						}
						flag2 = num24 >= 0;
						break;
					}
					default:
						DiaDbgUtil.ASRT(condition: false);
						break;
					case "Q":
					{
						DateTime t7 = endTime;
						int num22 = DateTime.Compare(target.AddMonths(3), t7);
						if (num22 < 0)
						{
							target = target.AddMonths(3);
						}
						flag2 = num22 >= 0;
						break;
					}
					}
					if (flag2)
					{
						break;
					}
					if (num4 == 0)
					{
						array[num8] = tmpst.Subtract(value).TotalMilliseconds.ToString();
					}
					EnumerableRowCollection<double?> enumerableRowCollection = from a in dataTable2.AsEnumerable()
						where a.Field<DateTime>("ts") >= tmpst && a.Field<DateTime>("ts") <= target.AddSeconds(-1.0)
						select a.Field<double?>("result");
					double? num28 = null;
					if (enumerableRowCollection != null)
					{
						if (enumerableRowCollection.Count() == 1)
						{
							if (enumerableRowCollection.FirstOrDefault().HasValue)
							{
								num28 = enumerableRowCollection.FirstOrDefault();
							}
						}
						else if (!("Q" == dtype) && !("Y" == dtype))
						{
							DiaDbgUtil.ASRT(condition: false);
							if (enumerableRowCollection.LastOrDefault().HasValue)
							{
								num28 = enumerableRowCollection.LastOrDefault();
							}
						}
						else
						{
							num28 = 0.0;
							foreach (double? item4 in enumerableRowCollection)
							{
								if (item4.HasValue)
								{
									num28 += item4;
								}
							}
						}
						num3 = ((item.tp != 1) ? (-1.0) : 1.0);
						if (num28.HasValue)
						{
							array3[num8] = num28 * num3;
						}
					}
					else
					{
						array3[num8] = null;
					}
					num8++;
					tmpst = target;
				}
			}
			if (hasTailData)
			{
				DateTime dateTime8 = tmpst;
				stringBuilder.Clear();
				if (base.Qobj.EccList.Count > 0)
				{
					enumerable = DIAE_carbonSQLRepository.getDetailbyTime(tmpst, endTime, base.Qobj.EccList[base.Idx]);
					num9 = enumerable?.Count() ?? 0;
					if (num9 == 0)
					{
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_1, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text));
						}
						else
						{
							string[] array9 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_2, array9[0] + "(" + array9[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text));
						}
					}
					else if (num9 == 1)
					{
						num10 = enumerable.FirstOrDefault().Value;
						if (typeByTagEn.IndexOf('_') == -1)
						{
							stringBuilder.AppendFormat(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], DaoConst.KidValue, item.tid, dateTime8.ToString(text), endTime.ToString(text), num10);
						}
						else
						{
							string[] array10 = typeByTagEn.Split('_');
							stringBuilder.AppendFormat(_HeadOrTailSQL_4, array10[0] + "(" + array10[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text), num10);
						}
					}
					else if (num9 > 1)
					{
						string text6 = "";
						int num29 = 1;
						foreach (DIAE_carbonDetailMapModel item5 in enumerable)
						{
							num10 = item5.Value;
							DateTime dateTime9 = new DateTime(item5.Year, item5.Month, 1).AddMonths(1).AddDays(-1.0);
							if (typeByTagEn.IndexOf('_') == -1)
							{
								text6 = ((!(text6 == "")) ? ((num29 != num9) ? (text6 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], DaoConst.KidValue, item.tid, dateTime8.ToString(text), dateTime9.ToString(text), num10)) : (text6 + " union " + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], DaoConst.KidValue, item.tid, dateTime8.ToString(text), endTime.ToString(text), num10))) : (text6 + string.Format(_HeadOrTailSQL_3, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], DaoConst.KidValue, item.tid, dateTime8.ToString(text), dateTime9.ToString(text), num10)));
							}
							else
							{
								string[] array11 = typeByTagEn.Split('_');
								text6 = ((!(text6 == "")) ? ((num29 != num9) ? (text6 + " union " + string.Format(_HeadOrTailSQL_4, array11[0] + "(" + array11[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), dateTime9.ToString(text), num10)) : (text6 + " union " + string.Format(_HeadOrTailSQL_4, array11[0] + "(" + array11[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text), num10))) : (text6 + string.Format(_HeadOrTailSQL_4, array11[0] + "(" + array11[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), dateTime9.ToString(text), num10)));
							}
							dateTime8 = dateTime9.AddDays(1.0);
							num29++;
						}
						if (typeByTagEn.ToUpper().IndexOf("AVG") == -1)
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result),{2}) AS result from ({0}) as a ", text6, typeByTagEn, tag_Sc);
						}
						else
						{
							stringBuilder.AppendFormat("select  ROUND({1}(result*cnum)/{1}(cnum),{2}) AS result from ({0}) as a ", text6, "SUM", tag_Sc);
						}
					}
				}
				else if (typeByTagEn.IndexOf('_') == -1)
				{
					stringBuilder.AppendFormat(_HeadOrTailSQL_1, typeByTagEn, tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text));
				}
				else
				{
					string[] array12 = typeByTagEn.Split('_');
					stringBuilder.AppendFormat(_HeadOrTailSQL_2, array12[0] + "(" + array12[1] + "(result)) ", tag_Sc, _TBLTYPES_[base.Qobj.TailTblIdx], item.tid, dateTime8.ToString(text), endTime.ToString(text));
				}
				if (num4 == 0)
				{
					array[num8] = tmpst.Subtract(value).TotalMilliseconds.ToString();
				}
				DataTable dataTable3 = ADODBInterface.OpenDataTable(_CONN_, stringBuilder.ToString(), out error);
				bool num30 = dataTable3.Rows.Count > 0 && dataTable3.Rows[0]["result"] != DBNull.Value;
				string text7 = "";
				if (num30)
				{
					text7 = dataTable3.Rows[0]["result"].ToString();
				}
				num3 = ((item.tp != 1) ? (-1.0) : 1.0);
				if (text7.Trim().Length > 0)
				{
					double num31 = double.Parse(text7);
					string value4 = base.Qobj.TagList[base.Idx];
					base.Qobj.TagList[base.Idx] = item.tid.ToString();
					string value5 = base.Qobj.KidList[base.Idx];
					base.Qobj.KidList[base.Idx] = item.kid;
					if ("SUM" == typeByTagEn.ToUpper())
					{
						num31 += _GetDeviation(base.Qobj, tag_Sc.ToString(), bHead: false);
					}
					base.Qobj.TagList[base.Idx] = value4;
					base.Qobj.KidList[base.Idx] = value5;
					array3[num8] = num31 * num3;
				}
				num8++;
				dataTable3.Dispose();
				tmpst = dateTime8;
			}
			for (int num32 = 0; num32 < base.Qobj.DataLength; num32++)
			{
				if (array3[num32].HasValue)
				{
					if (!array2[num32].HasValue)
					{
						array2[num32] = 0.0;
					}
					array2[num32] += array3[num32];
				}
			}
			num5++;
			num4++;
		}
		string[] array13 = new string[base.Qobj.DataLength];
		double num33 = double.MaxValue;
		double num34 = double.MinValue;
		double num35 = 0.0;
		double result = -1.0;
		if (base.Qobj.DispList.Count == 0 || !double.TryParse(base.Qobj.DispList[0], out result))
		{
			result = 1.0;
		}
		for (int num36 = 0; num36 < base.Qobj.DataLength; num36++)
		{
			double? num37 = array2[num36];
			if (num37.HasValue)
			{
				num37 = array2[num36] * result;
				if (base.Qobj.DispList.Count == 0)
				{
					num37 = Math.Abs(num37.Value);
				}
			}
			string text8 = ((!num37.HasValue) ? "null" : num37.ToString());
			array13[num36] = array[num36] + "," + text8;
			if (array2[num36].HasValue)
			{
				num33 = Math.Min(num33, num37.HasValue ? num37.Value : double.MaxValue);
				num34 = Math.Max(num34, num37.HasValue ? num37.Value : double.MinValue);
				num35 += (num37.HasValue ? num37.Value : 0.0);
			}
		}
		string text9 = base.Qobj.NameList[base.Idx];
		if (text9.Trim().Length == 0)
		{
			string text10 = "";
			List<string> list3 = new HierarchyService().GetHierarchyStructList(num);
			if (list3 == null)
			{
				list3 = new List<string>();
			}
			if (list3.Count > 0)
			{
				text10 = string.Join("\\", list3);
			}
			string egyTxtById = new DiaAM().GetEgyTxtById(num2.ToString());
			text9 = $"[{text10.Replace('\\', '|')}]+[{egyTxtById.Replace('\\', '|')}]";
		}
		DIAE_unMapModel val3 = DIAE_unSQLRepository.GetObject(text2, "en-us");
		if (val3 != null)
		{
			text2 = val3.abbreviation;
		}
		JObject val4 = new JObject();
		((JContainer)val4).Add((object)new JProperty("name", (object)text9));
		object[] array14 = array13;
		((JContainer)val4).Add((object)new JProperty("data", array14));
		((JContainer)val4).Add((object)new JProperty("un", (object)text2));
		((JContainer)val4).Add((object)new JProperty("title", (object)text9));
		((JContainer)val4).Add((object)new JProperty("min", (object)num33));
		((JContainer)val4).Add((object)new JProperty("max", (object)num34));
		((JContainer)val4).Add((object)new JProperty("total", (object)(num35 * result)));
		return ((object)val4).ToString();
	}
}
