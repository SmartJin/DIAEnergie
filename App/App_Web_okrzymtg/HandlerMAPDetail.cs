using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using DiaConst;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class HandlerMAPDetail : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string text2 = context.Request.QueryString["PostionTop"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text2) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text2))
		{
			throw new Exception("invalid parameter Ptop");
		}
		string text3 = context.Request.QueryString["PostionLeft"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text3) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text3))
		{
			throw new Exception("invalid parameter PLeft");
		}
		string text4 = context.Request.QueryString["HtmlId"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text4) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text4))
		{
			throw new Exception("invalid parameter HtmlId");
		}
		string text5 = context.Request.QueryString["Comment"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text5) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text5))
		{
			throw new Exception("invalid parameter Comment");
		}
		string text6 = context.Request.QueryString["strHTML"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text6) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text6))
		{
			throw new Exception("invalid parameter strHTML");
		}
		string text7 = context.Request.QueryString["CfgInfo"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text7) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text7))
		{
			throw new Exception("invalid parameter strCfgInfo");
		}
		string kidValue = DaoConst.KidValue;
		string text8 = context.Request.QueryString["UDName"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text8) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text8))
		{
			throw new Exception("invalid parameter UDName");
		}
		string text9 = context.Request.QueryString["DID"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text9) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text9))
		{
			throw new Exception("invalid parameter DID");
		}
		string text10 = context.Request.QueryString["Cddl"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text10) && !new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$").IsMatch(text10))
		{
			throw new Exception("invalid parameter Cddl");
		}
		string text11 = "";
		string connString = DaoConst.ConnString;
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		string text12 = "";
		string s = "Failure";
		string text13 = "";
		string pError = "";
		switch (text)
		{
		case "MAP_SaveDetail":
		{
			bool flag = false;
			string text15 = "";
			string text16 = "";
			DIAE_udMapModel val = DIAE_udSQLRepository.GetObject(text4, kidValue);
			if (val.hid != "")
			{
				if (val.maphtml == "")
				{
					flag = false;
					text15 = text5 + "|" + text2 + "|" + text3 + "|" + text8;
					text16 = text7;
				}
				else
				{
					string[] array4 = val.maphtml.Split(',');
					string[] array5 = val.hl.Split(';');
					for (int k = 0; k <= array4.Length - 1; k++)
					{
						if (array4[k].Split('|')[0] == text5)
						{
							flag = true;
							if (text15 == "")
							{
								text15 = text5 + "|" + text2 + "|" + text3 + "|" + text8;
								text16 = text7;
							}
							else
							{
								text15 = text15 + "," + text5 + "|" + text2 + "|" + text3 + "|" + text8;
								text16 = text16 + ";" + text7;
							}
						}
						else if (text15 == "")
						{
							text15 = array4[k];
							text16 = array5[k];
						}
						else
						{
							text15 = text15 + "," + array4[k];
							text16 = text16 + ";" + array5[k];
						}
					}
				}
				if (!flag)
				{
					text15 = val.maphtml + "," + text5 + "|" + text2 + "|" + text3 + "|" + text8;
					text16 = val.hl + ";" + text7;
				}
				else
				{
					text15 = "," + text15;
					text16 = ";" + text16;
				}
				text11 = "UPDATE DIAE_ud SET maphtml=N'{0}',hl=N'{1}' WHERE hid=N'{2}'";
				s = ((ADODBInterface.ExcuteSQL(connString, string.Format(text11, text15, text16, text4), out pError) != -999) ? "Success" : "Failure");
			}
			context.Response.Write(s);
			break;
		}
		case "DeleteMAPPoint":
		{
			text11 = "SELECT hid,maphtml,hl FROM DIAE_ud WHERE maphtml LIKE N" + Common._Addquotation("%" + text9 + "|%");
			dataTable = ADODBInterface.OpenDataTable(connString, text11, out pError);
			text12 = "";
			string text14 = "";
			if (dataTable.Rows.Count > 0)
			{
				string[] array2 = dataTable.Rows[0]["hl"].ToString().Split(';');
				string[] array3 = dataTable.Rows[0]["maphtml"].ToString().Split(',');
				text12 = "";
				for (int j = 0; j <= array3.Length - 1; j++)
				{
					if (array3[j].Split('|')[0] != text9)
					{
						if (text12 == "")
						{
							text12 = array3[j];
							text14 = array2[j];
						}
						else
						{
							text12 = text12 + "," + array3[j];
							text14 = text14 + ";" + array2[j];
						}
					}
				}
				text11 = "UPDATE DIAE_ud SET maphtml=N" + Common._Addquotation("," + text12) + ",hl=N" + Common._Addquotation(";" + text14) + " WHERE hid=N" + Common._Addquotation(dataTable.Rows[0]["hid"].ToString());
				s = ((ADODBInterface.ExcuteSQL(connString, text11, out pError) != -999) ? "Success" : "Failure");
			}
			context.Response.Write(s);
			break;
		}
		case "ConfigureMAP":
			text11 = "SELECT maphtml,hid,hl FROM DIAE_ud WHERE maphtml LIKE " + Common._Addquotation("%" + text10 + "|%");
			dataTable = ADODBInterface.OpenDataTable(connString, text11, out pError);
			dataTable2.Columns.Clear();
			dataTable2.Columns.Add("hid", typeof(string));
			dataTable2.Columns.Add("ddl", typeof(string));
			dataTable2.Columns.Add("ddltop", typeof(string));
			dataTable2.Columns.Add("ddlleft", typeof(string));
			dataTable2.Columns.Add("ddlname", typeof(string));
			dataTable2.Columns.Add("ddlCfg", typeof(string));
			if (dataTable.Rows.Count > 0)
			{
				string[] array = dataTable.Rows[0]["hl"].ToString().Split(';');
				string[] array2 = dataTable.Rows[0]["maphtml"].ToString().Split(',');
				text13 = dataTable.Rows[0]["hid"].ToString();
				for (int i = 0; i <= array2.Length - 1; i++)
				{
					if (array2[i].Split('|')[0] == text10)
					{
						string[] array3 = array2[i].Split('|');
						DataRow dataRow = dataTable2.NewRow();
						dataRow["hid"] = text13;
						dataRow["ddl"] = array3[0];
						dataRow["ddltop"] = array3[1];
						dataRow["ddlleft"] = array3[2];
						dataRow["ddlname"] = array3[3];
						dataRow["ddlCfg"] = array[i];
						dataTable2.Rows.Add(dataRow);
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject((object)dataTable2, (Formatting)1));
			break;
		case "getMappointID":
			text12 = DataHandlerDBCommon.GetSeq("DIAE_ud_map_seq", "DIAE_Seq_Create", DaoConst.dbType);
			context.Response.Write(text12);
			break;
		}
	}
}
