using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Web;
using DiaConst;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class HandlerDialog_KID : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_13b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b8: Expected O, but got Unknown
		//IL_1168: Unknown result type (might be due to invalid IL or missing references)
		//IL_116f: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string text2 = context.Request.QueryString["KID"] ?? string.Empty;
		if (text2 != "" && text2 != DaoConst.KidValue)
		{
			throw new Exception("Invalid Parameter");
		}
		string text3 = context.Request.QueryString["DelDID"] ?? string.Empty;
		if (text3 != "" && text3 != DaoConst.KidValue)
		{
			throw new Exception("Invalid Parameter");
		}
		string text4 = context.Request.QueryString["UDTP"] ?? string.Empty;
		string text5 = context.Request.QueryString["TID"] ?? string.Empty;
		string value = context.Request.QueryString["HL"] ?? string.Empty;
		string text6 = context.Request.QueryString["ECC"] ?? string.Empty;
		string pHid = context.Request.QueryString["Cddl"] ?? string.Empty;
		string pHid2 = context.Request.QueryString["Dddl"] ?? string.Empty;
		string connString = DaoConst.ConnString;
		string text7 = "";
		DataTable dataTable = new DataTable();
		new DataTable();
		switch (text)
		{
		case "GetEccEnable":
			context.Response.Write(DataHandlerCommon.GetEnable("ECC"));
			break;
		case "ConfigureAll":
		{
			DIAE_udpgMapModel objectWithPage = DIAE_udSQLRepository.GetObjectWithPage(pHid, text2);
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(objectWithPage));
			context.Response.End();
			break;
		}
		case "ConfigurePieCompare":
		{
			DIAE_udpgMapModel objectWithPage2 = DIAE_udSQLRepository.GetObjectWithPage(pHid, text2);
			if (objectWithPage2 == null)
			{
				break;
			}
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("HID", typeof(string));
			dataTable3.Columns.Add("CT", typeof(long));
			dataTable3.Columns.Add("CL", typeof(long));
			dataTable3.Columns.Add("IW", typeof(long));
			dataTable3.Columns.Add("IH", typeof(long));
			dataTable3.Columns.Add("CM", typeof(string));
			dataTable3.Columns.Add("TBID", typeof(string));
			dataTable3.Columns.Add("FN", typeof(string));
			dataTable3.Columns.Add("FNID", typeof(string));
			dataTable3.Columns.Add("UDNM", typeof(string));
			dataTable3.Columns.Add("HTML", typeof(string));
			dataTable3.Columns.Add("PType", typeof(string));
			dataTable3.Columns.Add("PValue1", typeof(string));
			dataTable3.Columns.Add("PValue2", typeof(string));
			dataTable3.Columns.Add("EN", typeof(string));
			dataTable3.Columns.Add("UDTP", typeof(string));
			dataTable3.Columns.Add("KID", typeof(string));
			dataTable3.Columns.Add("KL", typeof(string));
			dataTable3.Columns.Add("MAPHTML", typeof(string));
			dataTable3.Columns.Add("HIER_ID", typeof(string));
			string[] array10 = ((DIAE_udMapModel)objectWithPage2).tid.Split(';');
			string[] array11 = ((DIAE_udMapModel)objectWithPage2).html.Split('|');
			string[] array12 = ((array11.Length == 0) ? ((DIAE_udMapModel)objectWithPage2).html.Split(';') : array11[0].Split(';'));
			for (int num4 = 0; num4 <= array10.Length - 1; num4++)
			{
				DataRow dataRow = dataTable3.NewRow();
				dataRow["HID"] = ((DIAE_udMapModel)objectWithPage2).hid;
				dataRow["CT"] = ((DIAE_udMapModel)objectWithPage2).ct;
				dataRow["CL"] = ((DIAE_udMapModel)objectWithPage2).cl;
				dataRow["IW"] = ((DIAE_udMapModel)objectWithPage2).iw;
				dataRow["IH"] = ((DIAE_udMapModel)objectWithPage2).ih;
				dataRow["CM"] = ((DIAE_udMapModel)objectWithPage2).cm;
				dataRow["UDNM"] = ((DIAE_udMapModel)objectWithPage2).udnm;
				dataRow["UDTP"] = ((DIAE_udMapModel)objectWithPage2).udtp;
				dataRow["HTML"] = ((DIAE_udMapModel)objectWithPage2).html;
				dataRow["EN"] = ((DIAE_udMapModel)objectWithPage2).hl;
				dataRow["KID"] = ((DIAE_udMapModel)objectWithPage2).kid;
				dataRow["KL"] = ((DIAE_udMapModel)objectWithPage2).kl;
				dataRow["MAPHTML"] = ((DIAE_udMapModel)objectWithPage2).maphtml;
				dataRow["HIER_ID"] = objectWithPage2.hier_id;
				text7 = "select (select TNM from DIAE_tl where tbid=DIAE_Tag.TBID) as TNM,TAGNM,eid from DIAE_Tag where TID=" + Common._Addquotation(array10[num4].Trim()) + " and kid=" + Common._Addquotation(((DIAE_udMapModel)objectWithPage2).kid);
				string pError = "";
				dataTable = ADODBInterface.OpenDataTable(connString, text7, out pError);
				if (dataTable.Rows.Count > 0)
				{
					dataRow["TBID"] = dataTable.Rows[0]["TNM"];
					dataRow["FNID"] = array10[num4].Trim();
					dataRow["FN"] = dataTable.Rows[0]["TAGNM"];
				}
				if (array12.Length != 0)
				{
					dataRow["PType"] = array12[0];
					dataRow["PValue1"] = ((array12.Length >= 2) ? array12[1] : "");
					dataRow["PValue2"] = ((array12.Length >= 3) ? array12[2] : "");
				}
				dataTable3.Rows.Add(dataRow);
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable3, (Formatting)1));
			break;
		}
		case "ConfigurePie":
		{
			DIAE_udMapModel val7 = DIAE_udSQLRepository.GetObject(pHid, text2);
			if (val7 == null || !(val7.hid != ""))
			{
				break;
			}
			DIAE_pgMapModel val8 = DIAE_pgSQLRepository.GetObject(val7.pgid, val7.kid);
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("HID", typeof(string));
			dataTable2.Columns.Add("CT", typeof(long));
			dataTable2.Columns.Add("CL", typeof(long));
			dataTable2.Columns.Add("IW", typeof(long));
			dataTable2.Columns.Add("IH", typeof(long));
			dataTable2.Columns.Add("CM", typeof(string));
			dataTable2.Columns.Add("TBID", typeof(string));
			dataTable2.Columns.Add("FN", typeof(string));
			dataTable2.Columns.Add("FNID", typeof(string));
			dataTable2.Columns.Add("UDNM", typeof(string));
			dataTable2.Columns.Add("HTML", typeof(string));
			dataTable2.Columns.Add("HL", typeof(string));
			dataTable2.Columns.Add("EN", typeof(string));
			dataTable2.Columns.Add("UDTP", typeof(string));
			dataTable2.Columns.Add("FRE", typeof(string));
			dataTable2.Columns.Add("OPT", typeof(string));
			dataTable2.Columns.Add("KID", typeof(string));
			dataTable2.Columns.Add("KL", typeof(string));
			dataTable2.Columns.Add("MAPHTML", typeof(string));
			dataTable2.Columns.Add("HIER_ID", typeof(string));
			dataTable2.Columns.Add("CTY", typeof(string));
			dataTable2.Columns.Add("UN", typeof(string));
			int result = 0;
			bool flag = true;
			string[] array = val7.tid.Split(';');
			string[] array2 = val7.kl.Split(';');
			for (int j = 0; j <= array.Length - 1; j++)
			{
				DataRow dataRow = dataTable2.NewRow();
				dataRow["HID"] = val7.hid;
				dataRow["CT"] = val7.ct;
				dataRow["CL"] = val7.cl;
				dataRow["IW"] = val7.iw;
				dataRow["IH"] = val7.ih;
				dataRow["CM"] = val7.cm;
				dataRow["UDNM"] = val7.udnm;
				dataRow["HTML"] = val7.html;
				dataRow["HL"] = val7.hl;
				dataRow["UDTP"] = val7.udtp;
				dataRow["FRE"] = val7.fre;
				dataRow["KID"] = val7.kid;
				dataRow["MAPHTML"] = val7.maphtml;
				IEnumerable<hierstag> enumerable = null;
				if ("tmp_Fan_;tmp_Pump_;tmp_Rocker_;tmp_Knob_;tmp_Light_;tmp_CO2_;tmp_Weather3_".Contains(val7.tp))
				{
					string[] array3 = array[j].Split(';');
					enumerable = DIAE_tagSQLRepository.getTagHierbyId(array3);
					string[] array4 = array3;
					foreach (string tid in array4)
					{
						hierstag val9 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid)).FirstOrDefault();
						if (val9 != null)
						{
							dataRow["HIER_ID"] = val9.hier_id;
						}
						else
						{
							dataRow["HIER_ID"] = val8.hier;
						}
					}
				}
				else if (val7.tp == "tmp_Alarm_")
				{
					IEnumerable<UIAlarmSourcePropertyMapModel> enumerable2 = DataHandlerCommon.ConvertToJsonObject<IEnumerable<UIAlarmSourcePropertyMapModel>>(dataRow["HTML"].ToString());
					if (enumerable2 != null)
					{
						List<short> list = new List<short>();
						foreach (UIAlarmSourcePropertyMapModel item in enumerable2)
						{
							switch (item.surtp)
							{
							case "AGTag":
							case "FB":
							case "Tag":
							{
								string[] array6 = item.tid.ToString().Split(';');
								enumerable = DIAE_tagSQLRepository.getTagHierbyId(array6);
								string[] array4 = array6;
								foreach (string tid2 in array4)
								{
									hierstag val11 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid2)).FirstOrDefault();
									if (val11 != null)
									{
										list.Add(val11.hier_id);
									}
									else
									{
										list.Add(val8.hier);
									}
								}
								break;
							}
							case "AG":
								list.Add(val8.hier);
								break;
							case "EQ":
							{
								string[] array5 = item.eid.ToString().Split(';');
								enumerable = DIAE_eqSQLRepository.getEqHierbyId(array5);
								string[] array4 = array5;
								foreach (string eid in array4)
								{
									hierstag val10 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(eid)).FirstOrDefault();
									if (val10 != null)
									{
										list.Add(val10.hier_id);
									}
									else
									{
										list.Add(val8.hier);
									}
								}
								break;
							}
							}
						}
						dataRow["HIER_ID"] = string.Join(",", list.ToArray());
					}
				}
				else if (val7.tp == "tmp_Text_")
				{
					string text10 = val7.udnm.Split(';')[0];
					if (text10 == "Tag" || text10 == "FB")
					{
						string[] array7 = val7.udnm.Split(';')[1].Split(';');
						enumerable = DIAE_tagSQLRepository.getTagHierbyId(array7);
						string[] array4 = array7;
						foreach (string tid3 in array4)
						{
							hierstag val12 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid3)).FirstOrDefault();
							if (val12 != null)
							{
								dataRow["HIER_ID"] = val12.hier_id;
							}
							else
							{
								dataRow["HIER_ID"] = val8.hier;
							}
						}
					}
				}
				else if (val7.tp == "tmp_InternalInput_")
				{
					InternalInputMapModel val13 = DataHandlerCommon.ConvertToJsonObject<InternalInputMapModel>(val7.html);
					if (val13.tid != 0)
					{
						string[] array8 = val13.tid.ToString().Split(';');
						enumerable = DIAE_tagSQLRepository.getTagHierbyId(array8);
						string[] array4 = array8;
						foreach (string tid4 in array4)
						{
							hierstag val14 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid4)).FirstOrDefault();
							if (val14 != null)
							{
								dataRow["HIER_ID"] = val14.hier_id;
							}
							else
							{
								dataRow["HIER_ID"] = val8.hier;
							}
						}
					}
					else
					{
						dataRow["HIER_ID"] = val8.hier;
					}
				}
				else if (val7.tp == "tmp_ColorOnOff_")
				{
					ColorOnOffMapModel val15 = DataHandlerCommon.ConvertToJsonObject<ColorOnOffMapModel>(val7.html);
					if (val15.tid != "")
					{
						string[] array9 = val15.tid.Split(';');
						enumerable = DIAE_tagSQLRepository.getTagHierbyId(array9);
						string[] array4 = array9;
						foreach (string tid5 in array4)
						{
							hierstag val16 = enumerable.Where((hierstag a) => a.tid == Convert.ToInt32(tid5)).FirstOrDefault();
							if (val16 != null)
							{
								dataRow["HIER_ID"] = val16.hier_id;
							}
							else
							{
								dataRow["HIER_ID"] = val8.hier;
							}
						}
					}
					else
					{
						dataRow["HIER_ID"] = val8.hier;
					}
				}
				else
				{
					dataRow["HIER_ID"] = val8.hier;
				}
				DIAE_TAGMapModel val17 = new DIAE_TAGMapModel();
				if (flag = int.TryParse(array[j], out result))
				{
					val17 = DIAE_tagSQLRepository.GetObject(result, array2[j].Trim());
					if (val17 != null)
					{
						dataRow["FN"] = val17.Tag_Name;
						dataRow["FNID"] = val17.Tag_id;
					}
				}
				dataRow["KL"] = array2[j].Trim();
				dataRow["UDTP"] = ((val7.udtp.Split(';').Length != 0) ? val7.udtp.Split(';')[j] : "");
				dataRow["EN"] = ((val7.hl.ToString().Split(';').Length != 0) ? val7.hl.Split(';')[j] : "");
				if ((val7.tp.Contains("Weather2") || val7.tp.Contains("Weather3")) && flag)
				{
					DIAE_script_msg val18 = DIAE_script_msgSQLRepository.GetObject(result);
					DIAE_wl_lang val19 = DIAE_wl_langSQLRepository.GetObject(val17.Tag_Reg.Split(';')[0], HttpContext.Current.Request.Cookies["_lang"].Value);
					val18.msg = val17.Tag_Unit + ";" + val19.name + ";" + val18.msg;
					dataRow["OPT"] = DataHandlerCommon.ConvertToJsonString(val18);
				}
				dataTable2.Rows.Add(dataRow);
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable2, (Formatting)1));
			break;
		}
		case "DeletePie":
			if (DIAE_udSQLRepository.GetObject(pHid2, text3) != null)
			{
				DIAE_udSQLRepository.Delete(pHid2, text3);
			}
			break;
		case "windowfont":
		{
			JArray val6 = new JArray();
			FontFamily[] families = new InstalledFontCollection().Families;
			int num3 = families.Length;
			for (int i = 0; i < num3; i++)
			{
				string name = families[i].Name;
				val6.Add(JToken.op_Implicit(name));
			}
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(val6));
			context.Response.End();
			break;
		}
		case "GetUnitByInfo":
		{
			string text8 = text4.ToUpper();
			string text9 = "";
			new StringBuilder();
			text2 = DaoConst.KidValue;
			if (text5 == "")
			{
				context.Response.Write(text9);
				break;
			}
			if ("TAG" == text8)
			{
				DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text5), text2);
				if (val != null)
				{
					if (val.Tag_Tp == "Visual")
					{
						DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val.Tag_Reg), text2);
						val.Tag_Unit = val2.Tag_Unit;
					}
					text9 = val.Tag_Unit;
				}
			}
			else if ("FB" == text8)
			{
				DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(text5), text2);
				if (val3 != null)
				{
					if (val3.Tag_Tp == "Visual")
					{
						DIAE_TAGMapModel val4 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val3.Tag_Reg), text2);
						val3.Tag_Unit = val4.Tag_Unit;
					}
					text9 = val3.Tag_Unit;
				}
			}
			else if ("HIER" == text8 || "CATE" == text8)
			{
				short num = 0;
				short num2 = 0;
				if ("HIER" == text8)
				{
					num = Convert.ToInt16(text5);
					num2 = Convert.ToInt16(value);
				}
				else
				{
					num = Convert.ToInt16(value);
					num2 = Convert.ToInt16(text5);
				}
				DIAE_udloopmapMultiModel multiObject = DIAE_udloopmapSQLRepository.GetMultiObject(num, num2, text2);
				if (multiObject != null && multiObject.DIAE_udlooptagmapMaps != null)
				{
					using IEnumerator<DIAE_udlooptagmapMapModel> enumerator = multiObject.DIAE_udlooptagmapMaps.GetEnumerator();
					if (enumerator.MoveNext())
					{
						DIAE_udlooptagmapMapModel current = enumerator.Current;
						text9 = DIAE_tagSQLRepository.GetObject(current.tid, current.kid).Tag_Unit;
					}
				}
			}
			if (text6 != "")
			{
				DIAE_carbonMapModel val5 = DIAE_carbonSQLRepository.getObject(Convert.ToInt32(text6));
				if (val5 != null)
				{
					text9 = val5.Unm;
				}
			}
			if (text9 == "")
			{
				text9 = " ";
			}
			context.Response.Write(text9);
			break;
		}
		}
	}
}
