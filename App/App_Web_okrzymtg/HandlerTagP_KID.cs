using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using API;
using Dapper;
using DiaConst;
using DiaService;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class HandlerTagP_KID : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_138e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1395: Expected O, but got Unknown
		//IL_1262: Unknown result type (might be due to invalid IL or missing references)
		//IL_1269: Expected O, but got Unknown
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fd: Expected O, but got Unknown
		//IL_11fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1209: Unknown result type (might be due to invalid IL or missing references)
		//IL_1213: Expected O, but got Unknown
		//IL_1213: Unknown result type (might be due to invalid IL or missing references)
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1229: Expected O, but got Unknown
		//IL_122e: Expected O, but got Unknown
		//IL_10f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Expected O, but got Unknown
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Expected O, but got Unknown
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Expected O, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected O, but got Unknown
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12db: Expected O, but got Unknown
		//IL_1188: Unknown result type (might be due to invalid IL or missing references)
		//IL_118d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_119f: Expected O, but got Unknown
		//IL_119f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Expected O, but got Unknown
		//IL_1303: Unknown result type (might be due to invalid IL or missing references)
		//IL_130a: Expected O, but got Unknown
		//IL_1354: Expected O, but got Unknown
		//IL_11b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c2: Expected O, but got Unknown
		//IL_11c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d9: Expected O, but got Unknown
		//IL_11de: Expected O, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Expected O, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Expected O, but got Unknown
		//IL_04e1: Expected O, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected O, but got Unknown
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Expected O, but got Unknown
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Expected O, but got Unknown
		//IL_06fa: Expected O, but got Unknown
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Expected O, but got Unknown
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Expected O, but got Unknown
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Expected O, but got Unknown
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Expected O, but got Unknown
		//IL_09c0: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.Form["kid"] ?? string.Empty;
		string text2 = context.Request.Form["ttype"] ?? string.Empty;
		string text3 = "";
		new DataTable();
		DataTable dataTable = new DataTable();
		string text4 = "";
		string eg = context.Request.Form["Egdis"] ?? string.Empty;
		string text5 = context.Request.Form["Ecc"] ?? string.Empty;
		string hid = context.Request.Form["hid"] ?? string.Empty;
		if (context.Request.Form["tbid"] != null)
		{
		}
		string text6 = context.Request.Form["eid"] ?? string.Empty;
		string text7 = context.Request.Form["tid"] ?? string.Empty;
		string text8 = context.Request.Form["pVal"] ?? string.Empty;
		string arg = context.Request.Form["tidstate"] ?? string.Empty;
		string text9 = context.Request.Form["Cddl"] ?? string.Empty;
		string text10 = context.Request.Form["tidval"] ?? string.Empty;
		string text11 = context.Request.Form["tidval1"] ?? string.Empty;
		string text12 = context.Request.Form["pinstat"] ?? string.Empty;
		ChartParameterModel val = new ChartParameterModel();
		DynamicParameters val2 = new DynamicParameters();
		switch (text2)
		{
		case "GetTagInfo":
			dataTable = new DataTable();
			dataTable.Columns.Add("SC", typeof(int));
			dataTable.Columns.Add("TP", typeof(string));
			dataTable.Columns.Add("TAGNM", typeof(string));
			if (text7 != "" && text != "")
			{
				DIAE_TAGMapModel val22 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text7), text);
				if (val22 != null && val22.Tag_id != 0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["SC"] = val22.Tag_Decimal;
					dataRow["TP"] = val22.Tag_Tp;
					dataRow["TAGNM"] = val22.Tag_Name;
					dataTable.Rows.Add(dataRow);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
			break;
		case "ReadCorStatus":
		{
			string text16 = "0";
			string text17 = "show";
			string text18 = "";
			string text19 = "N";
			DIAE_ud byHid = DIAE_udSQLRepository.GetByHid(hid);
			if (byHid != null)
			{
				string[] array = byHid.maphtml.Split(';');
				if (array[0] == "1")
				{
					text17 = array[1];
					text16 = "1";
					string[] array2 = byHid.udnm.Split(';');
					string text20 = array2[3];
					string text21 = array2[2];
					string text22 = array2[4];
					string s2 = "";
					float result2 = 0f;
					float result3 = 0f;
					float result4 = 0f;
					int result;
					if (text21 == "LOOP")
					{
						ChartModel val12 = new ChartModel();
						if (!(text20 == "") && !(text == "") && !(text22 == ""))
						{
							DIAE_loopmapQbeModel val13 = new DIAE_loopmapQbeModel();
							short hier_id2 = Convert.ToInt16(text20);
							short egy_id2 = Convert.ToInt16(text22);
							val13.hier_id = hier_id2;
							val13.egy_id = egy_id2;
							val13.kid = text;
							((GenericQbeModel)val13).OrderBy = "kid";
							ChartPropertyModel val14 = new ChartPropertyModel();
							val14.eg = "-1";
							val14.ecc = ((!(text5 == "")) ? Convert.ToInt32(text5) : 0);
							val = new ChartParameterModel();
							val.ChartDeviceID = text;
							val.ChartType = "text";
							val.ChartDataType = "R";
							val.ChartDataBaseType = DataHandlerCommon.GetDBType();
							val.ChartConnectionString = DaoConst.ConnString;
							string pUnit2 = "";
							val12 = DIAE_udService._GetChartData_Hier(val13, val, val14, out pUnit2);
						}
						else
						{
							val12.SeriesValue = 0m;
						}
						s2 = val12.SeriesValue.ToString();
					}
					else if (int.TryParse(text20, out result) || text != "")
					{
						DIAE_TAGMapModel pTag = DIAE_tagSQLRepository.GetObject(result, text);
						val = new ChartParameterModel();
						val.ChartDeviceID = text;
						val.ChartType = "text";
						val.ChartDataType = "RLT";
						val.ChartDataBaseType = DataHandlerCommon.GetDBType();
						val.ChartConnectionString = DaoConst.ConnString;
						s2 = DIAE_udService._GetChartData(pTag, val).SeriesValue.ToString();
					}
					if (float.TryParse(s2, out result2) && array[2] != "")
					{
						for (int i = 2; i < array.GetLength(0); i++)
						{
							string[] array3 = array[i].Split(',');
							string s3 = "";
							if (array3[1] == "CT")
							{
								s3 = array3[2];
							}
							else if (array3[1] == "LOOP")
							{
								string value = array3[3];
								string value2 = array3[2];
								string text23 = array3[4];
								ChartModel val15 = new ChartModel();
								if (!(text20 == "") && !(text23 == "") && !(text22 == ""))
								{
									DIAE_loopmapQbeModel val16 = new DIAE_loopmapQbeModel();
									short hier_id3 = Convert.ToInt16(value2);
									short egy_id3 = Convert.ToInt16(value);
									val16.hier_id = hier_id3;
									val16.egy_id = egy_id3;
									val16.kid = text23;
									((GenericQbeModel)val16).OrderBy = "kid";
									ChartPropertyModel val17 = new ChartPropertyModel();
									val17.eg = "-1";
									val17.ecc = ((!(text5 == "")) ? Convert.ToInt32(text5) : 0);
									val = new ChartParameterModel();
									val.ChartDeviceID = text23;
									val.ChartType = "text";
									val.ChartDataType = "R";
									val.ChartDataBaseType = DataHandlerCommon.GetDBType();
									val.ChartConnectionString = DaoConst.ConnString;
									string pUnit3 = "";
									val15 = DIAE_udService._GetChartData_Hier(val16, val, val17, out pUnit3);
								}
								else
								{
									val15.SeriesValue = 0m;
								}
								s3 = val15.SeriesValue.ToString();
							}
							else if (int.TryParse(array3[2], out result) || text != "")
							{
								DIAE_TAGMapModel pTag2 = DIAE_tagSQLRepository.GetObject(result, text);
								val = new ChartParameterModel();
								val.ChartDeviceID = text;
								val.ChartType = "text";
								val.ChartDataType = "RLT";
								val.ChartDataBaseType = DataHandlerCommon.GetDBType();
								val.ChartConnectionString = DaoConst.ConnString;
								s3 = DIAE_udService._GetChartData(pTag2, val).SeriesValue.ToString();
							}
							if (float.TryParse(s3, out result3))
							{
								string s4 = "";
								switch (array3[0])
								{
								case "GE":
									if (result2 >= result3)
									{
										text17 = array3[9];
										text18 = result2 + " >= " + result3;
										text19 = "Y";
									}
									break;
								case "NE":
									if (result2 != result3)
									{
										text17 = array3[9];
										text18 = result2 + " != " + result3;
										text19 = "Y";
									}
									break;
								case "BT":
									if (array3[5] == "CT")
									{
										s4 = array3[6];
									}
									else if (array3[5] == "LOOP")
									{
										string value3 = array3[7];
										string value4 = array3[6];
										string text24 = array3[8];
										ChartModel val18 = new ChartModel();
										if (!(text20 == "") && !(text24 == "") && !(text22 == ""))
										{
											DIAE_loopmapQbeModel val19 = new DIAE_loopmapQbeModel();
											short hier_id4 = Convert.ToInt16(value4);
											short egy_id4 = Convert.ToInt16(value3);
											val19.hier_id = hier_id4;
											val19.egy_id = egy_id4;
											val19.kid = text24;
											((GenericQbeModel)val19).OrderBy = "kid";
											ChartPropertyModel val20 = new ChartPropertyModel();
											val20.eg = "-1";
											val20.ecc = ((!(text5 == "")) ? Convert.ToInt32(text5) : 0);
											val = new ChartParameterModel();
											val.ChartDeviceID = text24;
											val.ChartType = "text";
											val.ChartDataType = "R";
											val.ChartDataBaseType = DataHandlerCommon.GetDBType();
											val.ChartConnectionString = DaoConst.ConnString;
											string pUnit4 = "";
											val18 = DIAE_udService._GetChartData_Hier(val19, val, val20, out pUnit4);
										}
										else
										{
											val18.SeriesValue = 0m;
										}
										s4 = val18.SeriesValue.ToString();
									}
									else if (int.TryParse(array3[6], out result) || text != "")
									{
										DIAE_TAGMapModel pTag3 = DIAE_tagSQLRepository.GetObject(result, text);
										val = new ChartParameterModel();
										val.ChartDeviceID = text;
										val.ChartType = "text";
										val.ChartDataType = "RLT";
										val.ChartDataBaseType = DataHandlerCommon.GetDBType();
										val.ChartConnectionString = DaoConst.ConnString;
										s4 = DIAE_udService._GetChartData(pTag3, val).SeriesValue.ToString();
									}
									if (float.TryParse(s4, out result4) && result2 >= result3 && result2 <= result4)
									{
										text17 = array3[9];
										text18 = result2 + " >= " + result3 + " and " + result2 + " <= " + result4;
										text19 = "Y";
									}
									break;
								case "E":
									if (result2 == result3)
									{
										text17 = array3[9];
										text18 = result2 + " = " + result3;
										text19 = "Y";
									}
									break;
								case "LE":
									if (result2 <= result3)
									{
										text17 = array3[9];
										text18 = result2 + " <= " + result3;
										text19 = "Y";
									}
									break;
								case "L":
									if (result2 < result3)
									{
										text17 = array3[9];
										text18 = result2 + " < " + result3;
										text19 = "Y";
									}
									break;
								case "G":
									if (result2 > result3)
									{
										text17 = array3[9];
										text18 = result2 + " > " + result3;
										text19 = "Y";
									}
									break;
								}
							}
							else
							{
								text17 = array3[9];
								text18 = "Data Error";
							}
							if (text19 == "Y")
							{
								break;
							}
						}
					}
					else
					{
						text18 = "Default";
					}
				}
				else
				{
					text16 = "0";
					text17 = "show";
				}
			}
			context.Response.Write(text16 + ";" + text17 + ";" + text18 + ";" + text19);
			break;
		}
		case "SetMeterTagList":
			if (text9 != "" && text != "")
			{
				val2 = new DynamicParameters();
				using SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString);
				val2.Add("kid", (object)text.Trim(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val2.Add("hid", (object)text9.Trim(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val2.Add("html", (object)(text10 + "~" + text11), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text3 = "update DIAE_ud set html=@html where hid=@hid and kid=@kid ";
				SqlMapper.Execute((IDbConnection)sqlConnection2, text3, (object)val2, (IDbTransaction)null, (int?)null, (CommandType?)null);
				break;
			}
			break;
		case "ReadCorVal":
		{
			string s5 = "[]";
			if (text7 != "" && text != "")
			{
				val2 = new DynamicParameters();
				using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
				val2.Add("kid", (object)text.Trim(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val2.Add("tid", (object)text7.Trim(), (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				text3 = "select val,msg from DIAE_tcv where tid=@tid and KID=@kid and del<>'1' ";
				IEnumerable<DIAE_tcvMapModel> enumerable = SqlMapper.Query<DIAE_tcvMapModel>((IDbConnection)sqlConnection, text3, (object)val2, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
				if (enumerable != null)
				{
					foreach (DIAE_tcvMapModel item in enumerable)
					{
						if (text8 == ((DIAE_tcv)item).val)
						{
							ComboItemModel<string, string> val21 = new ComboItemModel<string, string>();
							val21.Value = text8;
							val21.Text = ((DIAE_tcv)item).msg;
							s5 = "[" + DataHandlerCommon.ConvertToJsonString(val21) + "]";
							break;
						}
					}
				}
			}
			context.Response.Write(s5);
			break;
		}
		case "SetMeterPinStatus":
		{
			DIAE_udMapModel val23 = DIAE_udSQLRepository.GetObject(text9, text);
			if (val23 == null)
			{
				break;
			}
			val23.ts = DateTime.Now;
			if (!string.IsNullOrEmpty(val23.maphtml))
			{
				string[] array4 = val23.maphtml.Split(';');
				string text25 = "";
				string[] array5 = text12.Split(';');
				for (int j = 0; j < 3; j++)
				{
					text25 = ((j != 0) ? (text25 + ";" + array5[j]) : (text25 + array5[j]));
				}
				for (int k = 3; k < array4.Length; k++)
				{
					text25 = text25 + ";" + array4[k];
				}
				val23.maphtml = text25;
				DIAE_udSQLRepository.Modify(val23);
			}
			break;
		}
		case "GetTagState":
		{
			int result = 0;
			string text15 = "";
			short num = 0;
			string s = "{'DataVal':'','DataSc':0}";
			if (int.TryParse(text7, out result) || text != "")
			{
				DIAE_TAGMapModel val9 = DIAE_tagSQLRepository.GetObject(result, text);
				if (val9.Tag_Tp != null)
				{
					val = new ChartParameterModel();
					val.ChartDeviceID = text;
					val.ChartType = "text";
					val.ChartDataType = "RLT";
					val.ChartDataBaseType = DataHandlerCommon.GetDBType();
					val.ChartConnectionString = DaoConst.ConnString;
					if (val9.Tag_Tp.ToLower() != "string")
					{
						ChartModel obj = DIAE_udService._GetChartData(val9, val);
						text15 = obj.SeriesValue.ToString();
						num = obj.SeriesStatus;
					}
					else
					{
						text15 = DIAE_MsgSQLRepository.GetObject(val9.Tag_id).msg;
						num = 2;
					}
					JObject val10 = new JObject();
					((JContainer)val10).Add((object)new JProperty("DataVal", (object)text15));
					((JContainer)val10).Add((object)new JProperty("DataSc", (object)((val9 != null) ? val9.Tag_Decimal : 0)));
					((JContainer)val10).Add((object)new JProperty("DataSt", (object)num));
					s = ((object)val10).ToString();
				}
				else
				{
					JObject val11 = new JObject();
					((JContainer)val11).Add((object)new JProperty("DataVal", (object)0));
					((JContainer)val11).Add((object)new JProperty("DataSc", (object)0));
					((JContainer)val11).Add((object)new JProperty("DataSt", (object)2));
					s = ((object)val11).ToString();
				}
			}
			context.Response.Write(s);
			break;
		}
		case "GetLOOPVal":
		{
			ChartModel val6 = new ChartModel();
			if (!(text7 == "") && !(text == "") && !(text6 == ""))
			{
				DIAE_loopmapQbeModel val7 = new DIAE_loopmapQbeModel();
				short hier_id = Convert.ToInt16(text7);
				short egy_id = Convert.ToInt16(text6);
				val7.hier_id = hier_id;
				val7.egy_id = egy_id;
				val7.kid = text;
				((GenericQbeModel)val7).OrderBy = "kid";
				ChartPropertyModel val8 = new ChartPropertyModel();
				val8.eg = eg;
				val8.ecc = ((!(text5 == "")) ? Convert.ToInt32(text5) : 0);
				val = new ChartParameterModel();
				val.ChartDeviceID = text;
				val.ChartType = "text";
				val.ChartDataType = "R";
				val.ChartDataBaseType = DataHandlerCommon.GetDBType();
				val.ChartConnectionString = DaoConst.ConnString;
				string pUnit = "";
				val6 = DIAE_udService._GetChartData_Hier(val7, val, val8, out pUnit);
			}
			else
			{
				val6.SeriesValue = 0m;
			}
			context.Response.Write(val6.SeriesValue.ToString());
			break;
		}
		case "SetTagState":
		{
			API val3 = new API();
			DIAE_pmtMapModel val4 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
			string text13 = "";
			if (val4 != null)
			{
				string text14 = DataHandlerCommon.aesEncryptBase64($"{text7};{arg}", val4.vl);
				text13 = val3.CommandDCS(text14).ToString();
			}
			if (text7 != "" && text != "")
			{
				DIAE_rltMapModel val5 = DIAE_rltSQLRepository.GetObject(Convert.ToInt16(text7));
				text4 = ((val5 == null) ? "0" : ((DIAE_rlt)val5).result.ToString());
			}
			text4 = text4 + ";" + text13;
			context.Response.Write(text4);
			break;
		}
		}
	}
}
