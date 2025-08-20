using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Web;
using Dapper;
using DiaConst;
using DiaService;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Lib.Domain.ViewModels.WebApi;

public class HandlerPageP_KID : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1646: Expected O, but got Unknown
		//IL_2010: Unknown result type (might be due to invalid IL or missing references)
		//IL_2015: Unknown result type (might be due to invalid IL or missing references)
		//IL_201d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2025: Unknown result type (might be due to invalid IL or missing references)
		//IL_202d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2037: Expected O, but got Unknown
		//IL_207e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2085: Expected O, but got Unknown
		//IL_20c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c8: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected O, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Expected O, but got Unknown
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_109f: Expected O, but got Unknown
		//IL_10a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Expected O, but got Unknown
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Expected O, but got Unknown
		//IL_1130: Unknown result type (might be due to invalid IL or missing references)
		//IL_1137: Expected O, but got Unknown
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Expected O, but got Unknown
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Expected O, but got Unknown
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc7: Expected O, but got Unknown
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd7: Expected O, but got Unknown
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e89: Expected O, but got Unknown
		//IL_0e89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Expected O, but got Unknown
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d43: Expected O, but got Unknown
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb0: Expected O, but got Unknown
		//IL_0df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Expected O, but got Unknown
		//IL_0f89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Expected O, but got Unknown
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		HttpFileCollection files = context.Request.Files;
		string text = context.Request.Form["ttype"] ?? string.Empty;
		string text2 = context.Request.Form["KID"] ?? string.Empty;
		string text3 = context.Request.Form["KL"] ?? string.Empty;
		string text4 = context.Request.Form["strHTML"] ?? string.Empty;
		string text5 = context.Request.Form["GN"] ?? string.Empty;
		string text6 = context.Request.Form["FN"] ?? string.Empty;
		string text7 = context.Request.Form["EN"] ?? string.Empty;
		string text8 = context.Request.Form["HtmlId"] ?? string.Empty;
		string text9 = context.Request.Form["PostionTop"] ?? string.Empty;
		string text10 = context.Request.Form["PostionLeft"] ?? string.Empty;
		string text11 = context.Request.Form["PageTableNum"] ?? string.Empty;
		string text12 = context.Request.Form["ICO"] ?? string.Empty;
		string text13 = context.Request.Form["HL"] ?? string.Empty;
		string s = context.Request.Form["PostionHeight"] ?? string.Empty;
		string s2 = context.Request.Form["PostionWidth"] ?? string.Empty;
		string text14 = context.Request.Form["PostionZindex"] ?? string.Empty;
		string text15 = context.Request.Form["Comment"] ?? string.Empty;
		string text16 = context.Request.Form["CType"] ?? string.Empty;
		string text17 = context.Request.Form["PYear"] ?? string.Empty;
		string text18 = context.Request.Form["PMonth"] ?? string.Empty;
		string text19 = context.Request.Form["PDay"] ?? string.Empty;
		string text20 = context.Request.Form["UDName"] ?? string.Empty;
		string text21 = "";
		string text22 = context.Request.QueryString["UType"] ?? string.Empty;
		if ("Y" == context.Request.Form["FormFlag"])
		{
			text22 = context.Request.Form["UType"] ?? string.Empty;
		}
		if (context.Request.QueryString["SLang"] != null)
		{
		}
		string s3 = context.Request.Form["aligntop"] ?? string.Empty;
		string s4 = context.Request.Form["alignleft"] ?? string.Empty;
		string s5 = context.Request.Form["pagenum"] ?? string.Empty;
		string tp = context.Request.Form["aligntp"] ?? string.Empty;
		string text23 = context.Request.Form["moveid"] ?? string.Empty;
		string text24 = context.Request.Form["NewHtmlId"] ?? string.Empty;
		string s6 = context.Request.Form["did"] ?? string.Empty;
		string text25 = context.Request.Form["maphtml"] ?? string.Empty;
		string stringToUnescape = context.Request.Form["jdata"];
		string text26 = "";
		string pError = "";
		StringBuilder stringBuilder = new StringBuilder();
		DataTable dataTable = new DataTable();
		new DataTable();
		new DataTable();
		MessageModel val = new MessageModel();
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		DIAE_udMapModel val2 = new DIAE_udMapModel();
		PageUDInfoMapModel val3 = new PageUDInfoMapModel();
		IList<PageUDInfoMapModel> list = new List<PageUDInfoMapModel>();
		DIAE_shifttagMapModel val4 = new DIAE_shifttagMapModel();
		switch (text)
		{
		case "RecoverItems":
		{
			string connStr2 = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());
			foreach (PageUDInfoMapModel item in DataHandlerCommon.ConvertToJsonObject<IEnumerable<PageUDInfoMapModel>>(Uri.UnescapeDataString(stringToUnescape)))
			{
				if (!string.IsNullOrEmpty(item.hid.ToString()) && !string.IsNullOrEmpty(item.kid.ToString()) && item.pgid != 0)
				{
					Dictionary<string, string> paraDict2 = new Dictionary<string, string>
					{
						{
							"@kid",
							item.kid.ToString()
						},
						{
							"@udnm",
							item.udnm.ToString()
						},
						{
							"@tid",
							item.tid.ToString()
						},
						{
							"@udtp",
							item.udtp.ToString()
						},
						{
							"@hid",
							item.hid.ToString()
						},
						{
							"@ct",
							item.ct.ToString()
						},
						{
							"@cl",
							item.cl.ToString()
						},
						{
							"@tp",
							item.tp.ToString()
						},
						{
							"@pgid",
							item.pgid.ToString()
						},
						{
							"@hl",
							item.hl.ToString()
						},
						{
							"@iw",
							item.iw.ToString()
						},
						{
							"@ih",
							item.ih.ToString()
						},
						{
							"@iz",
							item.iz.ToString()
						},
						{ "@ft", "0" },
						{ "@fc", "0" },
						{
							"@html",
							item.html.ToString()
						},
						{
							"@kl",
							item.kl.ToString()
						},
						{
							"@maphtml",
							item.maphtml.ToString()
						},
						{
							"@cm",
							item.cm.ToString()
						},
						{
							"@ts",
							DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
						}
					};
					text21 = "INSERT INTO DIAE_ud (kid, udnm, tid, udtp, hid, ct, cl, tp, pgid, hl, iw, ih, iz, ft, fc, html, kl, maphtml, cm, ts) VALUES ";
					text21 += "(@kid, @udnm, @tid, @udtp, @hid, @ct, @cl, @tp, @pgid, @hl, @iw, @ih, @iz, @ft, @fc, @html, @kl, @maphtml, @cm, @ts)";
					ADODB_MSSQL.ExecuteSqlWithParameters(connStr2, text21, paraDict2);
				}
			}
			context.Response.End();
			break;
		}
		case "SaveUDItems":
		{
			string connStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());
			foreach (PageUDInfoMapModel item2 in DataHandlerCommon.ConvertToJsonObject<IEnumerable<PageUDInfoMapModel>>(Uri.UnescapeDataString(stringToUnescape)))
			{
				if (!string.IsNullOrEmpty(item2.hid.ToString()) && item2.pgid != 0)
				{
					Dictionary<string, string> paraDict = new Dictionary<string, string>
					{
						{
							"@udnm",
							item2.udnm.ToString()
						},
						{
							"@tid",
							item2.tid.ToString()
						},
						{
							"@udtp",
							item2.udtp.ToString()
						},
						{
							"@ct",
							item2.ct.ToString()
						},
						{
							"@cl",
							item2.cl.ToString()
						},
						{
							"@tp",
							item2.tp.ToString()
						},
						{
							"@hl",
							item2.hl.ToString()
						},
						{
							"@iw",
							item2.iw.ToString()
						},
						{
							"@ih",
							item2.ih.ToString()
						},
						{
							"@iz",
							item2.iz.ToString()
						},
						{
							"@html",
							item2.html.ToString()
						},
						{
							"@maphtml",
							item2.maphtml.ToString()
						},
						{
							"@cm",
							item2.cm.ToString()
						},
						{
							"@hid",
							item2.hid.ToString()
						},
						{
							"@kid",
							item2.kid.ToString()
						},
						{
							"@pgid",
							item2.pgid.ToString()
						}
					};
					text21 = "UPDATE DIAE_ud SET udnm=@udnm, tid=@tid, udtp=@udtp, ct=@ct, cl=@cl, tp=@tp, hl=@hl, iw=@iw, ih=@ih, iz=@iz, html=@html, maphtml=@maphtml, cm=@cm ";
					text21 += "WHERE hid=@hid AND kid=@kid AND pgid=@pgid";
					ADODB_MSSQL.ExecuteSqlWithParameters(connStr, text21, paraDict);
				}
			}
			context.Response.End();
			break;
		}
		case "GetUDcontent":
		{
			int num4 = 0;
			int num5 = 0;
			val2 = DIAE_udSQLRepository.GetObject(text8, text2);
			if (val2 != null)
			{
				val3 = new PageUDInfoMapModel();
				val3.kid = val2.kid;
				val3.ih = val2.ih;
				val3.iw = val2.iw;
				val3.iz = val2.iz;
				val3.ct = val2.ct;
				val3.cl = val2.cl;
				val3.tid = val2.tid;
				val3.hl = val2.hl;
				val3.hid = text24;
				val3.udnm = val2.udnm;
				val3.udtp = val2.udtp;
				val3.fre = val2.fre;
				val3.tp = val2.tp;
				val3.html = val2.html;
				val3.cm = val2.cm;
				val3.kl = val2.kl;
				val3.kid = val2.kid;
				string maphtml = ",";
				if (val2.tp.Contains("Weather"))
				{
					int result8 = 0;
					if (int.TryParse(val2.tid, out result8))
					{
						DIAE_TAGMapModel val11 = DIAE_tagSQLRepository.GetObject(result8, val2.kid);
						DIAE_script_msg val12 = DIAE_script_msgSQLRepository.GetObject(result8);
						DIAE_wl_lang val13 = DIAE_wl_langSQLRepository.GetObject(val11.Tag_Reg.Split(';')[0], HttpContext.Current.Request.Cookies["_lang"].Value);
						val12.msg = val11.Tag_Unit + ";" + val13.name + ";" + val12.msg;
						val3.OPT = DataHandlerCommon.ConvertToJsonString(val12);
					}
				}
				else
				{
					maphtml = val2.maphtml;
				}
				val3.maphtml = maphtml;
				if (text11 == val2.pgid.ToString())
				{
					num4 = 10;
					num5 = 1;
				}
				int value = Convert.ToInt32(val2.ct) + num4;
				int value2 = Convert.ToInt32(val2.cl) + num4;
				int value3 = Convert.ToInt32(val2.iz) + num5;
				val2.hid = text24;
				val2.ct = value;
				val2.cl = value2;
				val2.iz = value3;
				val2.pgid = Convert.ToInt32(text11);
				val2.maphtml = maphtml;
				val = DIAE_udSQLRepository.Create(val2);
				if (val.IsCompleted)
				{
					if ("tmp_Fan_,tmp_Light_,tmp_Pump_,tmp_Rocker_,tmp_Knob_,tmp_InputVal_,tmp_ColorOnOff_".Contains(val2.tp))
					{
						IList<DIAE_udctrlprivmapMapModel> list4 = new List<DIAE_udctrlprivmapMapModel>();
						DIAE_udctrlprivmapMapModel val14 = new DIAE_udctrlprivmapMapModel();
						DIAE_udctrlprivmapQbeModel val15 = new DIAE_udctrlprivmapQbeModel();
						int pTotal = 0;
						val15.kid = val2.kid;
						val15.hid = text8; //@audit-info htmlId使用处
						IEnumerable<DIAE_udctrlprivmapMapModel> collectionby = DIAE_udctrlprivmapSQLRepository.GetCollectionby(val15, out pTotal);
						if (collectionby != null)
						{
							foreach (DIAE_udctrlprivmapMapModel item3 in collectionby)
							{
								val14 = new DIAE_udctrlprivmapMapModel();
								val14.grp_id = item3.grp_id;
								val14.hid = text24;
								val14.kid = item3.kid;
								val14.grp_name = item3.grp_name;
								list4.Add(val14);
							}
							val = DIAE_udctrlprivmapSQLRepository.MultiCreate(list4);
						}
					}
					if (val2.tp.Contains("MultiSeriesCurChart"))
					{
						IEnumerable<DIAE_udgroupmapMapModel> collectionby2 = DIAE_udgroupmapSQLRepository.GetCollectionby(new DIAE_udgroupmapQbeModel
						{
							hid = text8     // @audit-info htmlId使用处 SQL注入
						});
						IList<DIAE_udgroupmapMapModel> list5 = new List<DIAE_udgroupmapMapModel>();
						DIAE_udgroupmapMapModel val16 = new DIAE_udgroupmapMapModel();
						if (collectionby2.Count() > 0)
						{
							foreach (DIAE_udgroupmapMapModel item4 in collectionby2)
							{
								val16 = new DIAE_udgroupmapMapModel();
								val16.hid = text24;
								val16.kid = item4.kid;
								val16.groupid = item4.groupid;
								val16.mapid = 0;
								list5.Add(val16);
							}
							val = DIAE_udgroupmapSQLRepository.Create(list5);
						}
					}
					if (val2.tp.Contains("MAP"))
					{
						string[] array3 = val2.hl.Split(';');
						DIAE_udmapmapMapModel val17 = new DIAE_udmapmapMapModel();
						ChartMapPropertyModel val18 = new ChartMapPropertyModel();
						string text35 = "";
						if (array3.Length > 1)
						{
							for (int num6 = 1; num6 <= array3.Length - 1; num6++)
							{
								val17 = new DIAE_udmapmapMapModel();
								val17.hid = text24;
								val17.kid = val2.kid;
								val17.mid = "tmp_Mpoint_" + text24.Replace("resize_", "") + DataHandlerDBCommon.GetSeq("DIAE_ud_map_seq", "DIAE_Seq_Create", DataHandlerCommon.GetDBType());
								val18 = DataHandlerCommon.ConvertToJsonObject<ChartMapPropertyModel>(array3[num6]);
								val17.prop = DataHandlerCommon.ConvertToJsonString(val18);
								val = DIAE_udmapmapSQLRepository.Create(val17);
								if (val.IsCompleted)
								{
									text35 = text35 + ";" + val17.prop;
								}
							}
						}
						else
						{
							DIAE_udMultiModel multiObject = DIAE_udSQLRepository.GetMultiObject(text8, text2);
							if (multiObject.DIAE_udmapmapMaps != null)
							{
								foreach (DIAE_udmapmapMapModel dIAE_udmapmapMap in multiObject.DIAE_udmapmapMaps)
								{
									val17 = new DIAE_udmapmapMapModel();
									val17.hid = text24;
									val17.kid = dIAE_udmapmapMap.kid;
									val17.mid = "tmp_Mpoint_" + text24.Replace("resize_", "") + DataHandlerDBCommon.GetSeq("DIAE_ud_map_seq", "DIAE_Seq_Create", DataHandlerCommon.GetDBType());
									val18 = DataHandlerCommon.ConvertToJsonObject<ChartMapPropertyModel>(dIAE_udmapmapMap.prop);
									val18.mid = val17.mid;
									val17.prop = DataHandlerCommon.ConvertToJsonString(val18);
									val = DIAE_udmapmapSQLRepository.Create(val17);
									if (val.IsCompleted)
									{
										text35 = text35 + ";" + val17.prop;
									}
								}
							}
						}
						val3.hl = text35;
					}
				}
			}
			list.Add(val3);
			context.Response.ContentType = "application/json";
			context.Response.Charset = "utf-8";
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(list));
			context.Response.End();
			break;
		}
		case "BindtoDLL_Table":
		{
			val = new MessageModel();
			val.IsCompleted = true;
			UDTagMapModel val5 = new UDTagMapModel();
			IList<UDTagMapModel> list2 = new List<UDTagMapModel>();
			string[] array = text8.Split('_');
			if (array.Length != 2)
			{
				throw new Exception("invalid parameter htmlId");
			}
			if (array[0] != "resize")
			{
				throw new Exception("invalid parameter htmlId");
			}
			int result4 = 0;
			if (!int.TryParse(array[1], out result4))
			{
				throw new Exception("invalid parameter htmlId");
			}
			if (files.Count > 0)
			{
				if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
				{
					MessageModel val6 = new MessageModel();
					val6.IsCompleted = false;
					val6.MessagesDesc = "invalid filename";
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(val6));
					context.Response.End();
				}
				string text27 = "~/UploadFile/SWF/";
				string text28 = "";
				string text29 = text13;
				if (text12.Contains("Pic") && text20.Split(';')[0] == "Custom")
				{
					text29 = "#" + text29;
				}
				string format = "url(\"UploadFile/IMG/{0}\")";
				string format2 = "<a href='{0}' target=\"_self\">{1}</a>";
				string format3 = "<img src='{0}' width='100%' height='100%' />";
				string format4 = "<embed src='{0}' width='100%' height='100%' wmode='transparent' />";
				string format5 = " <video width='100%' height='100%' controls><source src='{0}' type='video/mp4'></video>";
				foreach (string file in context.Request.Files)
				{
					_ = context.Request.Files[file];
					text28 = text8 + Path.GetFileName(files[0].FileName);
					string webConfigSetting;
					switch (Path.GetExtension(files[0].FileName).ToLower())
					{
					case ".mp4":
						text27 = "~/UploadFile/MP4/";
						text4 = string.Format(format5, text27.Replace("~/", "") + text28);
						goto IL_13d9;
					case ".png":
					case ".bmp":
					case ".jpg":
					case ".gif":
					case ".jpeg":
						text27 = "~/UploadFile/IMG/";
						if (!text12.Contains("MAP"))
						{
							text4 = string.Format(format3, text27.Replace("~/", "") + text28);
							text4 = string.Format(format2, text29, text4);
						}
						else
						{
							text4 = string.Format(format, text28);
						}
						goto IL_13d9;
					case ".swf":
						text27 = "~/UploadFile/SWF/";
						text4 = string.Format(format4, text27.Replace("~/", "") + text28);
						goto IL_13d9;
					default:
						{
							throw new Exception("invalid file extension");
						}
						IL_13d9:
						webConfigSetting = DataHandlerCommon.GetWebConfigSetting("APPath", out pError);
						if (files[0].FileName != "")
						{
							string text30 = webConfigSetting + "UploadFile\\" + text27.Replace("~/UploadFile/", "");
							string filename = text30 + text28;
							if (!Directory.Exists(text30))
							{
								Directory.CreateDirectory(text30);
							}
							try
							{
								files[0].SaveAs(filename);
							}
							catch (Exception ex)
							{
								val.IsCompleted = false;
								val.MessagesDesc = ex.Message.ToString();
								val5.msg = DataHandlerCommon.ConvertToJsonString(val);
								list2.Add(val5);
								context.Response.Write(DataHandlerCommon.ConvertToJsonString(list2));
								context.Response.End();
								goto end_IL_14a1;
							}
						}
						break;
					}
					continue;
					end_IL_14a1:
					break;
				}
			}
			string text31 = "";
			text31 = text16 switch
			{
				"Day" => text16 + ";" + text19, 
				"Month" => text16 + ";" + text18, 
				"Year" => text16 + ";" + text17, 
				_ => text4, 
			};
			text5.Split(':');
			text6.Split(':');
			string text32 = ((!(text12 != "tmp_Alarm_") || !(text12 != "tmp_Event_")) ? text22 : text22.Replace(':', ';'));
			string text33 = text7.Replace(':', ';');
			string text34 = text6.Replace(':', ';');
			if (text7 != "")
			{
				text13 = text33;
			}
			if (text6 == "")
			{
				using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
				if (text5 != "")
				{
					text34 = SqlMapper.Query<DIAE_tlMapModel>((IDbConnection)sqlConnection, "select * from DIAE_tl where lower(tnm) =@tnm and kid=@kid", (object)new
					{
						tnm = text5.ToLower(),
						kid = text2
					}, (IDbTransaction)null, true, (int?)null, (CommandType?)null).FirstOrDefault().tbid.ToString();
				}
			}
			val2 = DIAE_udSQLRepository.GetObject(text8, text2);
			DynamicParameters val7 = new DynamicParameters();
			int result5 = 0;
			int result6 = 0;
			int.TryParse(s2, out result5);
			int.TryParse(s, out result6);
			if (val2 != null)
			{
				text21 = "update DIAE_UD set TID=@tid,IW=@iw,IH=@ih ,UDNM =@udnm, CM=@cm,HL=@hl,TS=@ts,HTML=@html,MAPHTML=@maphtml,UDTP=@udtp,KL=@kl where HID =@hid and kid=@kid";
				val7.Add("tid", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("iw", (object)result5, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ih", (object)result6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("udnm", (object)text20, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("cm", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("hl", (object)text13, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ts", (object)$"{DateTime.Now:yyyy/MM/dd HH:mm:ss}", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("html", (object)text31, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("maphtml", (object)text25, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("udtp", (object)text32, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("hid", (object)text8, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("kid", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			else
			{
				text21 = "insert into DIAE_UD (UDNM,TID,HID,CT,CL,TP,PGID,HL,IW,IH,FT,FC,CM,TS,HTML,UDTP,IZ,KID,KL,MAPHTML)values (@udnm,@tid,@hid,@ct,@cl,@tp,@pgid,@hl,@iw,@ih,@ft,@fc,@cm,@ts,@html,@udtp,@iz,@kid,@kl,@maphtml)";
				val7.Add("udnm", (object)text20, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("tid", (object)text34, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("hid", (object)text8, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ct", (object)text9, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("cl", (object)text10, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("tp", (object)text12, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("pgid", (object)text11, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("hl", (object)text13, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("iw", (object)result5, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ih", (object)result6, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ft", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("fc", (object)"0", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("cm", (object)text15, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("ts", (object)$"{DateTime.Now:yyyy/MM/dd HH:mm:ss}", (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("html", (object)text31, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("udtp", (object)text32, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("iz", (object)text14, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("kid", (object)text2, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("kl", (object)text3, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
				val7.Add("maphtml", (object)text25, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			}
			using (TransactionScope transactionScope = new TransactionScope())
			{
				using (SqlConnection sqlConnection2 = new SqlConnection(DaoConst.ConnString))
				{
					SqlMapper.Execute((IDbConnection)sqlConnection2, text21, (object)val7, (IDbTransaction)null, (int?)null, (CommandType?)null);
				}
				if (string.Compare(text32, "SrcSwitchButton", ignoreCase: true) == 0)
				{
					int num = Convert.ToInt32(text34);
					DIAE_ud_src_btn_group btnGroup = DIAE_ud_src_btn_groupSQLRepository.GetById(num);
					DIAE_ud_src_btn_group_map val8 = (from x in DIAE_ud_src_btn_group_map_SQLRepository.GetByBgid(num)
						where x.tgid == btnGroup.active_tgid
						select x).FirstOrDefault();
					if (val8 != null)
					{
						new SrcSwitchButtonService().UpdateSrcSwitchActiveState(val8.btn_hid);
					}
				}
				if (string.Compare(text12, "tmp_SrcButton_", StringComparison.OrdinalIgnoreCase) == 0)
				{
					bool num2 = dataTable.Rows.Count <= 0;
					int btnGroupId = Convert.ToInt32(context.Request.Form["btnGroupId"]);
					int tagGroupId = Convert.ToInt32(context.Request.Form["tagGroupId"]);
					bool isActive = Convert.ToBoolean(context.Request.Form["isActive"]);
					SrcSwitchButtonViewModel srcBtn = new SrcSwitchButtonViewModel
					{
						componentId = text8,
						tagGroupId = tagGroupId,
						btnGroupId = btnGroupId,
						isActive = isActive
					};
					SrcSwitchButtonService srcSwitchButtonService = new SrcSwitchButtonService();
					if (num2)
					{
						srcSwitchButtonService.CreateSrcSwitchButton(srcBtn);
					}
					else
					{
						srcSwitchButtonService.UpdateSrcSwitchButton(srcBtn);
					}
				}
				else if (string.Compare(text12, "tmp_MultiSeriesCurChart_", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ChartPropertyModel val9 = DataHandlerCommon.ConvertToJsonObject<ChartPropertyModel>(text31);
					IList<DIAE_udgroupmapMapModel> list3 = new List<DIAE_udgroupmapMapModel>();
					DIAE_udgroupmapMapModel val10 = new DIAE_udgroupmapMapModel();
					if (val9 != null && val9.ugrps != null && val9.ugrps.Count() > 0)
					{
						foreach (int ugrp in val9.ugrps)
						{
							val10 = new DIAE_udgroupmapMapModel();
							val10.hid = text8;
							val10.kid = DaoConst.KidValue;
							val10.groupid = ugrp;
							val10.mapid = 0;
							list3.Add(val10);
						}
						new DIAE_udgroupmapService().Create(list3);
					}
				}
				transactionScope.Complete();
			}
			val2 = DIAE_udSQLRepository.GetObject(text8, text2);
			text26 = val2.tid;
			string[] array2 = text26.Split(';');
			text34 = "";
			int result7 = 0;
			for (int num3 = 0; num3 <= array2.Length - 1; num3++)
			{
				if (array2[num3] != "")
				{
					if (int.TryParse(array2[num3], out result7))
					{
						val4 = DIAE_tagSQLRepository.GetObject(result7);
						text34 = ((val4 == null) ? (text34 + Common._Power_SC(array2[num3]) + ";") : (text34 + val4.un + ";"));
					}
					else
					{
						text34 += ";";
					}
				}
			}
			val5.tid = text26;
			val5.un = text34;
			val5.msg = DataHandlerCommon.ConvertToJsonString(val);
			list2.Add(val5);
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(list2));
			break;
		}
		case "SaveLocation":
		{
			bool flag = true;
			bool flag2 = true;
			if (!int.TryParse(s5, out result))
			{
				throw new Exception("Invalid parameter pagenum");
			}
			if (!int.TryParse(s3, out result2))
			{
				flag = false;
			}
			if (!int.TryParse(s4, out result3))
			{
				flag2 = false;
			}
			DIAE_udMapModel val19 = DIAE_udSQLRepository.GetObject(text23, text2);
			if (val19 != null)
			{
				if (!flag2)
				{
					result3 = val19.cl.Value;
				}
				if (!flag)
				{
					result2 = val19.ct.Value;
				}
				val = DIAE_udSQLRepository.UpdateLocation(tp, result2, result3, text23, result);
			}
			break;
		}
		case "DeletePage":
			if (!int.TryParse(s6, out result))
			{
				throw new Exception("Invalid parameter DID");
			}
			val = DIAE_pgSQLRepository.Delete(result);
			if (!val.IsCompleted)
			{
				stringBuilder.Append(val.MessagesDesc);
			}
			context.Response.Write(stringBuilder.ToString());
			break;
		}
	}
}
