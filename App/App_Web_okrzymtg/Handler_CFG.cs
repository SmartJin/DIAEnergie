using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Web;
using API;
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

public class Handler_CFG : IHttpHandler
{
	private class cfgmodle
	{
		public int getpage { get; set; }

		public string stid { get; set; }

		public int tid { get; set; }

		public string tagnm { get; set; }

		public string reg { get; set; }

		public string tp { get; set; }

		public int sc { get; set; }

		public string un { get; set; }

		public int rw { get; set; }

		public string ae { get; set; }

		public string cm { get; set; }

		public string ts { get; set; }

		public string dc { get; set; }

		public string rlt { get; set; }
	}

	private static string ConnectionStringConfig = DaoConst.ConnString;

	private const string TsFieldName = "ts";

	private const string KidFieldName = "kid";

	private const string PwFieldName = "pw";

	private const string PhFieldName = "ph";

	private const string TpFieldName = "tp";

	private const string CmFieldName = "cm";

	private const string PgnmFieldName = "pgnm";

	private const string ImgFieldName = "img";

	private const string DelFieldName = "del";

	private const string PgidFieldName = "pgid";

	private const string DIAE_uspgmapName = "DIAE_uspgmap";

	private const string DIAE_pgplayName = "DIAE_pgplay";

	private const string DIAE_hierarchyName = "DIAE_hierarchy";

	private const string DIAE_udName = "DIAE_ud";

	private const string EidFieldName = "eid";

	private const string CidFieldName = "cid";

	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Expected O, but got Unknown
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Expected O, but got Unknown
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Expected O, but got Unknown
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Expected O, but got Unknown
		//IL_22ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f5: Expected O, but got Unknown
		//IL_230a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2311: Expected O, but got Unknown
		//IL_232d: Unknown result type (might be due to invalid IL or missing references)
		//IL_236f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2376: Expected O, but got Unknown
		//IL_2379: Unknown result type (might be due to invalid IL or missing references)
		//IL_2380: Expected O, but got Unknown
		//IL_2380: Unknown result type (might be due to invalid IL or missing references)
		//IL_2387: Expected O, but got Unknown
		//IL_2387: Unknown result type (might be due to invalid IL or missing references)
		//IL_238e: Expected O, but got Unknown
		//IL_18f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f29: Expected O, but got Unknown
		//IL_19ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19aba: Expected O, but got Unknown
		//IL_19bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bf0: Expected O, but got Unknown
		//IL_601f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6026: Expected O, but got Unknown
		//IL_19c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ca2: Expected O, but got Unknown
		//IL_13c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c9a: Expected O, but got Unknown
		//IL_44f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4500: Expected O, but got Unknown
		//IL_454d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4556: Expected O, but got Unknown
		//IL_278a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2793: Expected O, but got Unknown
		//IL_19099: Unknown result type (might be due to invalid IL or missing references)
		//IL_190a2: Expected O, but got Unknown
		//IL_170d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_170e2: Expected O, but got Unknown
		//IL_912c: Unknown result type (might be due to invalid IL or missing references)
		//IL_9132: Expected O, but got Unknown
		//IL_9139: Unknown result type (might be due to invalid IL or missing references)
		//IL_9140: Expected O, but got Unknown
		//IL_16a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a24: Expected O, but got Unknown
		//IL_15506: Unknown result type (might be due to invalid IL or missing references)
		//IL_1550f: Expected O, but got Unknown
		//IL_1512a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15133: Expected O, but got Unknown
		//IL_12da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12db0: Expected O, but got Unknown
		//IL_11071: Unknown result type (might be due to invalid IL or missing references)
		//IL_11077: Expected O, but got Unknown
		//IL_11077: Unknown result type (might be due to invalid IL or missing references)
		//IL_11080: Expected O, but got Unknown
		//IL_1374c: Unknown result type (might be due to invalid IL or missing references)
		//IL_13753: Expected O, but got Unknown
		//IL_92a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_92a6: Expected O, but got Unknown
		//IL_16a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a80: Expected O, but got Unknown
		//IL_12dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e01: Expected O, but got Unknown
		//IL_f1fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_f205: Expected O, but got Unknown
		//IL_cb33: Unknown result type (might be due to invalid IL or missing references)
		//IL_cb3c: Expected O, but got Unknown
		//IL_ae08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1564c: Unknown result type (might be due to invalid IL or missing references)
		//IL_15655: Expected O, but got Unknown
		//IL_12e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e6c: Expected O, but got Unknown
		//IL_9497: Unknown result type (might be due to invalid IL or missing references)
		//IL_94a0: Expected O, but got Unknown
		//IL_111a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_111af: Expected O, but got Unknown
		//IL_a16c: Unknown result type (might be due to invalid IL or missing references)
		//IL_a175: Expected O, but got Unknown
		//IL_a2fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_a306: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		MessageModel pValue = new MessageModel();
		IList<MappingListMapModel> list = new List<MappingListMapModel>();
		MappingListMapModel val2 = new MappingListMapModel();
		if (context.Request.QueryString["snid"] != null)
		{
		}
		string text = context.Request.QueryString["HID"] ?? string.Empty;
		string text2 = context.Request.QueryString["oriHID"] ?? string.Empty;
		string text3 = context.Request.QueryString["CT"] ?? string.Empty;
		string text4 = context.Request.QueryString["CL"] ?? string.Empty;
		string text5 = context.Request.QueryString["LN"] ?? string.Empty;
		string value = context.Request.QueryString["LF"] ?? string.Empty;
		string text6 = context.Request.QueryString["TX"] ?? string.Empty;
		string text7 = context.Request.QueryString["TY"] ?? string.Empty;
		string text8 = context.Request.QueryString["ttype"] ?? string.Empty;
		string text9 = context.Request.QueryString["fstat"] ?? string.Empty;
		string text10 = context.Request.QueryString["pgnm"] ?? string.Empty;
		string text11 = context.Request.QueryString["hrid"] ?? string.Empty;
		string text12 = context.Request.QueryString["ohrid"] ?? string.Empty;
		string text13 = context.Request.QueryString["did"] ?? string.Empty;
		string text14 = context.Request.QueryString["width"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text14))
		{
			int result = 0;
			if (!int.TryParse(text14, out result))
			{
				throw new Exception("error");
			}
		}
		string text15 = context.Request.QueryString["height"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text15))
		{
			int result2 = 0;
			if (!int.TryParse(text15, out result2))
			{
				throw new Exception("error");
			}
		}
		if (context.Request.QueryString["TableName"] != null)
		{
		}
		string text16 = context.Request.QueryString["HHID"] ?? string.Empty;
		string text17 = context.Request.QueryString["dtype"] ?? string.Empty;
		string text18 = context.Request.QueryString["etype"] ?? string.Empty;
		string text19 = context.Request.QueryString["CHNM"] ?? string.Empty;
		string text20 = context.Request.QueryString["AD"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text20))
		{
			Regex regex = new Regex("^((?![\\'\\*\\=\\;\\+\\&\\$\\#\\%]).)*$");
			if (!regex.IsMatch(text20))
			{
				throw new Exception("invalid parameter AD");
			}
		}
		string text21 = context.Request.QueryString["PO"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text21))
		{
			int result3 = 0;
			if (!int.TryParse(text21, out result3))
			{
				throw new Exception("invalid parameter PO");
			}
		}
		string text22 = context.Request.QueryString["BR"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text22))
		{
			Regex regex2 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex2.IsMatch(text22))
			{
				throw new Exception("invalid parameter BR");
			}
		}
		string text23 = context.Request.QueryString["CP"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text23))
		{
			Regex regex3 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex3.IsMatch(text23))
			{
				throw new Exception("invalid parameter CP");
			}
		}
		string text24 = context.Request.QueryString["TP"] ?? string.Empty;
		string text25 = context.Request.QueryString["DN"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text25))
		{
			Regex regex4 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex4.IsMatch(text25))
			{
				throw new Exception("invalid parameter DN");
			}
		}
		string text26 = context.Request.QueryString["US"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text26))
		{
			Regex regex5 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex5.IsMatch(text26))
			{
				throw new Exception("invalid parameter US");
			}
		}
		string text27 = context.Request.QueryString["PW"] ?? string.Empty;
		string text28 = context.Request.QueryString["SH"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text28))
		{
			Regex regex6 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex6.IsMatch(text28))
			{
				throw new Exception("invalid parameter SH");
			}
		}
		string text29 = context.Request.QueryString["CM"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text29))
		{
			Regex regex7 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex7.IsMatch(text29))
			{
				throw new Exception("invalid parameter CM");
			}
		}
		string hid = context.Request.QueryString["CH"] ?? string.Empty;
		string text30 = context.Request.QueryString["BS"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text30))
		{
			Regex regex8 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex8.IsMatch(text30))
			{
				throw new Exception("invalid parameter BS");
			}
		}
		string text31 = context.Request.QueryString["PR"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text31))
		{
			Regex regex9 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex9.IsMatch(text31))
			{
				throw new Exception("invalid parameter PR");
			}
		}
		string text32 = context.Request.QueryString["SB"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text32))
		{
			Regex regex10 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex10.IsMatch(text32))
			{
				throw new Exception("invalid parameter SB");
			}
		}
		string text33 = context.Request.QueryString["FC"] ?? string.Empty;
		string text34 = context.Request.QueryString["MD"] ?? string.Empty;
		string text35 = context.Request.QueryString["MDEX"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text35))
		{
			Regex regex11 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex11.IsMatch(text35))
			{
				throw new Exception("invalid parameter MDEX");
			}
		}
		string text36 = context.Request.QueryString["ST"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text36))
		{
			Regex regex12 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex12.IsMatch(text36))
			{
				throw new Exception("invalid parameter ST");
			}
		}
		string account = context.Request.QueryString["ACCOUNT"] ?? string.Empty;
		string password = context.Request.QueryString["PASSWORD"] ?? string.Empty;
		string mode = context.Request.QueryString["MODE"] ?? string.Empty;
		string dXDefault = context.Request.QueryString["DX"] ?? string.Empty;
		string dXList = context.Request.QueryString["DXList"] ?? string.Empty;
		string text37 = context.Request.QueryString["mp_id"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text37))
		{
			Regex regex13 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex13.IsMatch(text37))
			{
				throw new Exception("invalid parameter mp_id");
			}
		}
		string text38 = context.Request.QueryString["mp_tb"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text38))
		{
			Regex regex14 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex14.IsMatch(text38))
			{
				throw new Exception("invalid parameter mp_tb");
			}
		}
		string text39 = context.Request.QueryString["mp_key"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text39))
		{
			Regex regex15 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex15.IsMatch(text39))
			{
				throw new Exception("invalid parameter mp_key");
			}
		}
		string text40 = context.Request.QueryString["mp_it"] ?? string.Empty;
		HttpFileCollection files = context.Request.Files;
		HttpPostedFile httpPostedFile = context.Request.Files["Visual_IMG"];
		byte[] array = new byte[0];
		if (files.Count > 0 && httpPostedFile.ContentLength > 0)
		{
			string text41 = "jpg|JPG|jepg|JEPG|bmp|BMP|png|PNG|gif|GIF";
			string value2 = Path.GetExtension(files[0].FileName).Replace(".", "");
			if (!text41.Split('|').Contains(value2))
			{
				val = new MessageModel();
				val.IsCompleted = false;
				val.MessagesDesc = "invalid extension";
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
				context.Response.End();
			}
			if (DataHandlerCommon.checkFileName_Special(files[0].FileName))
			{
				throw new Exception(" Invalid file name");
			}
			foreach (string file in context.Request.Files)
			{
				HttpPostedFile httpPostedFile2 = context.Request.Files[file];
				array = new byte[httpPostedFile2.InputStream.Length];
				httpPostedFile2.InputStream.Read(array, 0, array.Length);
			}
		}
		int result4 = 0;
		DynamicParameters val3 = new DynamicParameters();
		string text42 = context.Request.QueryString["scid"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text42))
		{
			Regex regex16 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex16.IsMatch(text42))
			{
				throw new Exception("invalid parameter scid");
			}
		}
		string text43 = context.Request.QueryString["tgid"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text43))
		{
			Regex regex17 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex17.IsMatch(text43))
			{
				throw new Exception("invalid parameter tgid");
			}
		}
		string text44 = context.Request.QueryString["getid_ems"] ?? string.Empty;
		string text45 = context.Request.QueryString["itid"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text45))
		{
			Regex regex18 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\/\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex18.IsMatch(text45))
			{
				throw new Exception("invalid parameter itid");
			}
		}
		string text46 = context.Request.QueryString["L1"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text46))
		{
			Regex regex19 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex19.IsMatch(text46))
			{
				throw new Exception("invalid parameter L1");
			}
		}
		string text47 = context.Request.QueryString["L2"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text47))
		{
			Regex regex20 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex20.IsMatch(text47))
			{
				throw new Exception("invalid parameter L2");
			}
		}
		if (context.Request.QueryString["IDs"] != null)
		{
		}
		string text48 = context.Request.QueryString["tid"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text48))
		{
			Regex regex21 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex21.IsMatch(text48))
			{
				throw new Exception("invalid parameter strtid");
			}
		}
		string empty = string.Empty;
		string text49 = context.Request.QueryString["EID"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text49))
		{
			Regex regex22 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex22.IsMatch(text49))
			{
				throw new Exception("invalid parameter EID");
			}
		}
		string text50 = context.Request.QueryString["page"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text50))
		{
			Regex regex23 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex23.IsMatch(text50))
			{
				throw new Exception("invalid parameter Page");
			}
		}
		string text51 = context.Request.QueryString["filter"] ?? string.Empty;
		string text52 = context.Request.QueryString["keyword"] ?? string.Empty;
		DIAE_EQMapModel val4 = new DIAE_EQMapModel();
		if (text51 != string.Empty)
		{
			Regex regex24 = new Regex("^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]+$");
			if (!regex24.IsMatch(text51))
			{
				context.Response.ContentType = "application/json";
				context.Response.Charset = "utf-8";
				val = new MessageModel();
				val.IsCompleted = false;
				val.MessagesDesc = "invalid parameter Filter";
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(val));
				context.Response.End();
			}
		}
		if (!string.IsNullOrEmpty(text52))
		{
			Regex regex25 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex25.IsMatch(text52))
			{
				throw new Exception("invalid parameter Keyword");
			}
		}
		if (!string.IsNullOrEmpty(text10))
		{
			Regex regex26 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex26.IsMatch(text10))
			{
				throw new Exception("invalid parameter PName");
			}
		}
		if (!string.IsNullOrEmpty(text29))
		{
			Regex regex27 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex27.IsMatch(text29))
			{
				throw new Exception("invalid parameter CM");
			}
		}
		if (!string.IsNullOrEmpty(text34))
		{
			Regex regex28 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex28.IsMatch(text34))
			{
				throw new Exception("invalid parameter MD");
			}
		}
		if (!string.IsNullOrEmpty(text33))
		{
			Regex regex29 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex29.IsMatch(text33))
			{
				throw new Exception("invalid parameter FC");
			}
		}
		if (!string.IsNullOrEmpty(text19))
		{
			Regex regex30 = new Regex("^((?![\\\\'\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex30.IsMatch(text19))
			{
				throw new Exception("invalid parameter CHNM");
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Regex regex31 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex31.IsMatch(text))
			{
				throw new Exception("invalid parameter HID");
			}
		}
		if (!string.IsNullOrEmpty(text16))
		{
			Regex regex32 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex32.IsMatch(text16))
			{
				throw new Exception("invalid parameter HHID");
			}
		}
		if (!string.IsNullOrEmpty(text13))
		{
			Regex regex33 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex33.IsMatch(text13))
			{
				throw new Exception("invalid parameter DID");
			}
		}
		string text53 = context.Request.QueryString["ori_source"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text53))
		{
			Regex regex34 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\/\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex34.IsMatch(text53))
			{
				throw new Exception("invalid parameter ori_source");
			}
		}
		string text54 = context.Request.QueryString["mems_address_define"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text54))
		{
			Regex regex35 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex35.IsMatch(text54))
			{
				throw new Exception("invalid parameter mems_address_define");
			}
		}
		string text55 = context.Request.QueryString["mems_desc"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text55))
		{
			Regex regex36 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex36.IsMatch(text55))
			{
				throw new Exception("invalid parameter mems_desc");
			}
		}
		string text56 = context.Request.QueryString["L2N"] ?? string.Empty;
		string text57 = context.Request.QueryString["com_rw"] ?? string.Empty;
		string reg = context.Request.QueryString["com_addr"] ?? string.Empty;
		string tagnm = context.Request.QueryString["com_name"] ?? string.Empty;
		string un = context.Request.QueryString["com_unit"] ?? string.Empty;
		string text58 = context.Request.QueryString["com_decimal"] ?? string.Empty;
		string tp = context.Request.QueryString["com_data_type"] ?? string.Empty;
		string text59 = context.Request.QueryString["com_wrable"] ?? string.Empty;
		string search = context.Request.QueryString["com_shable"] ?? string.Empty;
		string re = context.Request.QueryString["com_saveable"] ?? string.Empty;
		string su = context.Request.QueryString["com_su"] ?? string.Empty;
		string iuid = context.Request.QueryString["com_iuid"] ?? string.Empty;
		string ae = context.Request.QueryString["com_alarm"] ?? string.Empty;
		string hhe = context.Request.QueryString["com_hihialm"] ?? string.Empty;
		string s = context.Request.QueryString["com_hihialmv"] ?? string.Empty;
		string text60 = context.Request.QueryString["com_hihialmc"] ?? string.Empty;
		string he = context.Request.QueryString["com_hialm"] ?? string.Empty;
		string s2 = context.Request.QueryString["com_hialmv"] ?? string.Empty;
		string text61 = context.Request.QueryString["com_hialmc"] ?? string.Empty;
		string le = context.Request.QueryString["com_loalm"] ?? string.Empty;
		string s3 = context.Request.QueryString["com_loalmv"] ?? string.Empty;
		string text62 = context.Request.QueryString["com_loalmc"] ?? string.Empty;
		string lle = context.Request.QueryString["com_loloalm"] ?? string.Empty;
		string s4 = context.Request.QueryString["com_loloalmv"] ?? string.Empty;
		string text63 = context.Request.QueryString["com_loloalmc"] ?? string.Empty;
		string s5 = context.Request.QueryString["com_pi"] ?? string.Empty;
		string hpe = context.Request.QueryString["com_hipv"] ?? string.Empty;
		string s6 = context.Request.QueryString["com_hipvv"] ?? string.Empty;
		string text64 = context.Request.QueryString["com_hipvc"] ?? string.Empty;
		string lpe = context.Request.QueryString["com_lopv"] ?? string.Empty;
		string s7 = context.Request.QueryString["com_lopvv"] ?? string.Empty;
		string text65 = context.Request.QueryString["com_lopvc"] ?? string.Empty;
		string ee = context.Request.QueryString["com_ee"] ?? string.Empty;
		string eemd = context.Request.QueryString["com_eemd"] ?? string.Empty;
		if (context.Request.QueryString["com_evtalarm"] != null)
		{
		}
		string text66 = context.Request.QueryString["com_desc"] ?? string.Empty;
		string text67 = context.Request.QueryString["com_Scale"] ?? string.Empty;
		string text68 = context.Request.QueryString["com_Offset"] ?? string.Empty;
		string dIACloudTagId = context.Request.QueryString["com_DIACloudTag"] ?? string.Empty;
		string text69 = context.Request.QueryString["com_abbreviation"] ?? string.Empty;
		string text70 = context.Request.QueryString["com_AFDD"] ?? string.Empty;
		string text71 = context.Request.QueryString["com_AFDDClassification"] ?? string.Empty;
		string text72 = context.Request.QueryString["com_AFDDAbnormal"] ?? string.Empty;
		string text73 = context.Request.QueryString["com_AFDDSuggestion"] ?? string.Empty;
		if (!string.IsNullOrEmpty(text60))
		{
			Regex regex37 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex37.IsMatch(text60))
			{
				throw new Exception("invalid parameter com_hihialmc");
			}
		}
		if (!string.IsNullOrEmpty(text61))
		{
			Regex regex38 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex38.IsMatch(text61))
			{
				throw new Exception("invalid parameter com_hialmc");
			}
		}
		if (!string.IsNullOrEmpty(text62))
		{
			Regex regex39 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex39.IsMatch(text62))
			{
				throw new Exception("invalid parameter com_loalmc");
			}
		}
		if (!string.IsNullOrEmpty(text63))
		{
			Regex regex40 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex40.IsMatch(text63))
			{
				throw new Exception("invalid parameter com_loloalmc");
			}
		}
		if (!string.IsNullOrEmpty(text64))
		{
			Regex regex41 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex41.IsMatch(text64))
			{
				throw new Exception("invalid parameter com_hipvc");
			}
		}
		if (!string.IsNullOrEmpty(text65))
		{
			Regex regex42 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex42.IsMatch(text65))
			{
				throw new Exception("invalid parameter com_lopvc");
			}
		}
		if (!string.IsNullOrEmpty(text66))
		{
			Regex regex43 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex43.IsMatch(text66))
			{
				throw new Exception("invalid parameter com_desc");
			}
		}
		if (!string.IsNullOrEmpty(text69))
		{
			Regex regex44 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
			if (!regex44.IsMatch(text69))
			{
				throw new Exception("invalid parameter com_abbreviation");
			}
		}
		string text74 = "',--,1=1,;";
		string[] array2 = text74.Split(',');
		string[] array3 = array2;
		int num = 0;
		string text75;
		while (true)
		{
			if (num < array3.Length)
			{
				text75 = array3[num];
				if (!text71.ToLower().Contains(text75))
				{
					if (!text72.ToLower().Contains(text75))
					{
						if (text73.ToLower().Contains(text75))
						{
							break;
						}
						num++;
						continue;
					}
					throw new Exception("invalid character:" + text75);
				}
				throw new Exception("invalid character:" + text75);
			}
			string text76 = context.Request.QueryString["Etag"] ?? string.Empty;
			string text77 = context.Request.QueryString["Epid"] ?? string.Empty;
			string text78 = context.Request.QueryString["Epn"] ?? string.Empty;
			string text79 = context.Request.QueryString["Epc"] ?? string.Empty;
			string text80 = context.Request.QueryString["Epae"] ?? string.Empty;
			string text81 = context.Request.QueryString["Epav"] ?? string.Empty;
			string text82 = context.Request.QueryString["Eoid"] ?? string.Empty;
			string text83 = context.Request.QueryString["Eon"] ?? string.Empty;
			string text84 = context.Request.QueryString["Eoc"] ?? string.Empty;
			string text85 = context.Request.QueryString["Eoae"] ?? string.Empty;
			string text86 = context.Request.QueryString["Eoav"] ?? string.Empty;
			string text87 = context.Request.QueryString["Efid"] ?? string.Empty;
			string text88 = context.Request.QueryString["Efn"] ?? string.Empty;
			string text89 = context.Request.QueryString["Efc"] ?? string.Empty;
			string text90 = context.Request.QueryString["Efae"] ?? string.Empty;
			string text91 = context.Request.QueryString["Efav"] ?? string.Empty;
			string text92 = context.Request.QueryString["Edid"] ?? string.Empty;
			string text93 = context.Request.QueryString["Edn"] ?? string.Empty;
			string text94 = context.Request.QueryString["Edc"] ?? string.Empty;
			string text95 = context.Request.QueryString["Edae"] ?? string.Empty;
			string text96 = context.Request.QueryString["Edav"] ?? string.Empty;
			string text97 = context.Request.QueryString["Ewid"] ?? string.Empty;
			string text98 = context.Request.QueryString["Ewn"] ?? string.Empty;
			string text99 = context.Request.QueryString["Ewc"] ?? string.Empty;
			string text100 = context.Request.QueryString["Ewae"] ?? string.Empty;
			string text101 = context.Request.QueryString["Ewav"] ?? string.Empty;
			string text102 = context.Request.QueryString["Emid"] ?? string.Empty;
			string text103 = context.Request.QueryString["Emn"] ?? string.Empty;
			string text104 = context.Request.QueryString["Emc"] ?? string.Empty;
			string text105 = context.Request.QueryString["Emae"] ?? string.Empty;
			string text106 = context.Request.QueryString["Emav"] ?? string.Empty;
			string text107 = context.Request.QueryString["Eyid"] ?? string.Empty;
			string text108 = context.Request.QueryString["Eyn"] ?? string.Empty;
			string text109 = context.Request.QueryString["Eyc"] ?? string.Empty;
			string text110 = context.Request.QueryString["Eyae"] ?? string.Empty;
			string text111 = context.Request.QueryString["Eyav"] ?? string.Empty;
			int result5 = 0;
			if (!string.IsNullOrEmpty(text76) && !int.TryParse(text76, out result5))
			{
				throw new Exception("invalid parameter Etag");
			}
			if (!string.IsNullOrEmpty(text77) && text77 != "-" && !int.TryParse(text77, out result5))
			{
				throw new Exception("invalid parameter Epid");
			}
			if (!string.IsNullOrEmpty(text79))
			{
				Regex regex45 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex45.IsMatch(text79))
				{
					throw new Exception("invalid parameter Epc");
				}
			}
			if (!string.IsNullOrEmpty(text78))
			{
				Regex regex46 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex46.IsMatch(text78))
				{
					throw new Exception("invalid parameter Epn");
				}
			}
			if (!string.IsNullOrEmpty(text80))
			{
				Regex regex47 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex47.IsMatch(text80))
				{
					throw new Exception("invalid parameter Epae");
				}
			}
			if (!string.IsNullOrEmpty(text81))
			{
				Regex regex48 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex48.IsMatch(text81))
				{
					throw new Exception("invalid parameter Epav");
				}
			}
			if (!string.IsNullOrEmpty(text82) && text82 != "-" && !int.TryParse(text82, out result5))
			{
				throw new Exception("invalid parameter Eoid");
			}
			if (!string.IsNullOrEmpty(text84))
			{
				Regex regex49 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex49.IsMatch(text84))
				{
					throw new Exception("invalid parameter Eoc");
				}
			}
			if (!string.IsNullOrEmpty(text83))
			{
				Regex regex50 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex50.IsMatch(text83))
				{
					throw new Exception("invalid parameter Eon");
				}
			}
			if (!string.IsNullOrEmpty(text85))
			{
				Regex regex51 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex51.IsMatch(text85))
				{
					throw new Exception("invalid parameter Eoae");
				}
			}
			if (!string.IsNullOrEmpty(text86))
			{
				Regex regex52 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex52.IsMatch(text86))
				{
					throw new Exception("invalid parameter Eoav");
				}
			}
			if (!string.IsNullOrEmpty(text87) && text87 != "-" && !int.TryParse(text87, out result5))
			{
				throw new Exception("invalid parameter Efid");
			}
			if (!string.IsNullOrEmpty(text89))
			{
				Regex regex53 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex53.IsMatch(text89))
				{
					throw new Exception("invalid parameter Efc");
				}
			}
			if (!string.IsNullOrEmpty(text88))
			{
				Regex regex54 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex54.IsMatch(text88))
				{
					throw new Exception("invalid parameter Efn");
				}
			}
			if (!string.IsNullOrEmpty(text90))
			{
				Regex regex55 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex55.IsMatch(text90))
				{
					throw new Exception("invalid parameter Efae");
				}
			}
			if (!string.IsNullOrEmpty(text91))
			{
				Regex regex56 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex56.IsMatch(text91))
				{
					throw new Exception("invalid parameter Efav");
				}
			}
			if (!string.IsNullOrEmpty(text92) && text92 != "-" && !int.TryParse(text92, out result5))
			{
				throw new Exception("invalid parameter Edid");
			}
			if (!string.IsNullOrEmpty(text94))
			{
				Regex regex57 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex57.IsMatch(text94))
				{
					throw new Exception("invalid parameter Edc");
				}
			}
			if (!string.IsNullOrEmpty(text93))
			{
				Regex regex58 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\/\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex58.IsMatch(text93))
				{
					throw new Exception("invalid parameter Edn");
				}
			}
			if (!string.IsNullOrEmpty(text95))
			{
				Regex regex59 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex59.IsMatch(text95))
				{
					throw new Exception("invalid parameter Edae");
				}
			}
			if (!string.IsNullOrEmpty(text96))
			{
				Regex regex60 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex60.IsMatch(text96))
				{
					throw new Exception("invalid parameter Edav");
				}
			}
			if (!string.IsNullOrEmpty(text97) && text97 != "-" && !int.TryParse(text97, out result5))
			{
				throw new Exception("invalid parameter Ewid");
			}
			if (!string.IsNullOrEmpty(text99))
			{
				Regex regex61 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex61.IsMatch(text99))
				{
					throw new Exception("invalid parameter Ewc");
				}
			}
			if (!string.IsNullOrEmpty(text98))
			{
				Regex regex62 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex62.IsMatch(text98))
				{
					throw new Exception("invalid parameter Ewn");
				}
			}
			if (!string.IsNullOrEmpty(text100))
			{
				Regex regex63 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex63.IsMatch(text100))
				{
					throw new Exception("invalid parameter Ewae");
				}
			}
			if (!string.IsNullOrEmpty(text101))
			{
				Regex regex64 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex64.IsMatch(text101))
				{
					throw new Exception("invalid parameter Ewav");
				}
			}
			if (!string.IsNullOrEmpty(text102) && text102 != "-" && !int.TryParse(text102, out result5))
			{
				throw new Exception("invalid parameter Emid");
			}
			if (!string.IsNullOrEmpty(text104))
			{
				Regex regex65 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex65.IsMatch(text104))
				{
					throw new Exception("invalid parameter Emc");
				}
			}
			if (!string.IsNullOrEmpty(text103))
			{
				Regex regex66 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex66.IsMatch(text103))
				{
					throw new Exception("invalid parameter Emn");
				}
			}
			if (!string.IsNullOrEmpty(text105))
			{
				Regex regex67 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex67.IsMatch(text105))
				{
					throw new Exception("invalid parameter Emae");
				}
			}
			if (!string.IsNullOrEmpty(text106))
			{
				Regex regex68 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex68.IsMatch(text106))
				{
					throw new Exception("invalid parameter Emav");
				}
			}
			if (!string.IsNullOrEmpty(text107) && text107 != "-" && !int.TryParse(text107, out result5))
			{
				throw new Exception("invalid parameter Eyid");
			}
			if (!string.IsNullOrEmpty(text109))
			{
				Regex regex69 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex69.IsMatch(text109))
				{
					throw new Exception("invalid parameter Eyc");
				}
			}
			if (!string.IsNullOrEmpty(text108))
			{
				Regex regex70 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex70.IsMatch(text108))
				{
					throw new Exception("invalid parameter Eyn");
				}
			}
			if (!string.IsNullOrEmpty(text110))
			{
				Regex regex71 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex71.IsMatch(text110))
				{
					throw new Exception("invalid parameter Eyae");
				}
			}
			if (!string.IsNullOrEmpty(text111))
			{
				Regex regex72 = new Regex("^((?![\\\\'\\\\/\\\\*\\\\=\\\\;\\\\:\\\\+\\\\&\\\\$\\\\#\\\\%]).)*$");
				if (!regex72.IsMatch(text111))
				{
					throw new Exception("invalid parameter Eyav");
				}
			}
			string text112 = context.Request.QueryString["sKID"] ?? string.Empty;
			string text113 = context.Request.QueryString["pastetype"] ?? string.Empty;
			string text114 = context.Request.QueryString["srcPage"] ?? string.Empty;
			string text115 = context.Request.QueryString["pgcnt"] ?? string.Empty;
			int num2 = ((text115 == "") ? 19 : Convert.ToInt32(text115));
			DIAE_chMapModel val5 = new DIAE_chMapModel();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			DIAE_shifttagMapModel val6 = new DIAE_shifttagMapModel();
			string pSql = "";
			string text116 = "";
			string text117 = "";
			string text118 = "";
			new JObject();
			string text119 = "";
			ConfigurationManager.AppSettings["Ohyeh"].ToString();
			string text120 = "";
			string pError = "";
			string text121 = "";
			text121 = DataHandlerDBCommon.GetDeviceID();
			text112 = text121;
			DIAE_TAGQbeModel val7 = new DIAE_TAGQbeModel();
			int pTotal = 0;
			DIAE_eq val8 = new DIAE_eq();
			DIACloudConfigMapModel val9 = new DIACloudConfigMapModel();
			DIAE_equipMapModel val10 = new DIAE_equipMapModel();
			int result6 = 0;
			string pError2 = "";
			if (text.Trim() != "")
			{
				string[] array4 = text.Split(',');
				array3 = array4;
				foreach (string text122 in array3)
				{
					string[] array5 = text122.Split('_');
					pError2 = "{0} : {1}";
					string message = string.Format(pError2, DaoConst.invalidParameter, "htmlid");
					int result7 = 0;
					if (array5.Length != 2)
					{
						if (array5.Length > 5)
						{
							throw new Exception(message);
						}
						if (array5[1] != "DIALink")
						{
							throw new Exception(message);
						}
						if (!"QLink;DIALDev".Contains(array5[0]))
						{
							throw new Exception(message);
						}
						if (!int.TryParse(array5[2], out result7))
						{
							throw new Exception(message);
						}
					}
					else if (!int.TryParse(array5[1], out result7))
					{
						throw new Exception(message);
					}
				}
			}
			int num3 = Convert.ToInt32(m_chk());
			string s8 = "0";
			switch (text8)
			{
			case "GetEmsData_Detail":
				dataTable = ADODBInterface.OpenDataTable(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("SELECT eq1.eid,eq1.eqnm,eq1.md,eq1.tp,eq1.hid,eq1.tl,eq1.pgid FROM eq eq1,eq eq2 WHERE eq1.rt = ltrim(to_char(eq2.eid,'999999'),' ') AND eq2.tp = 'ICS' AND eq1.del = '0' and eq1.kid=" + Common._Addquotation(text121) + "  and eq2.kid=" + Common._Addquotation(text121) + "order by eq1.eqnm") : ("SELECT eq1.eid,eq1.eqnm,eq1.md,eq1.tp,eq1.hid,eq1.tl,eq1.pgid FROM DIAE_eq eq1,DIAE_eq eq2 WHERE eq1.rt = ltrim(eq2.eid) AND eq2.tp = 'ICS' AND eq1.del = '0' and eq1.kid=" + Common._Addquotation(text121) + "  and eq2.kid=" + Common._Addquotation(text121) + "order by eq1.eqnm"), pConnStr: ConnectionStringConfig, pError: out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "GetEmsData_Detail_IFD":
				if (!int.TryParse(text49, out result4))
				{
					throw new Exception("invalid parameter");
				}
				pSql = "Select eid,eqnm,md,tp,hid,tl from DIAE_eq where rt = " + Convert.ToInt32(text49) + " and del='0' and kid=" + Common._Addquotation(text121) + " order by eid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "MP_Q_Add":
			{
				new DataTable();
				new DataTable();
				using StreamReader streamReader3 = new StreamReader(context.Request.InputStream);
				empty = streamReader3.ReadToEnd();
				if (string.IsNullOrEmpty(empty))
				{
					break;
				}
				string[] array18 = Regex.Split(empty, ",", RegexOptions.IgnoreCase);
				array3 = array18;
				foreach (string text156 in array3)
				{
					if (!("1" == t_chk()))
					{
						DIAE_mtMapModel val17 = DIAE_mtSQLRepository.GetObject(text156.ToString().Replace("\"", "").ToString()
							.Replace("[", "")
							.ToString()
							.Replace("]", ""));
						if (val17 != null)
						{
							DIAE_calcTagMapModel val18 = new DIAE_calcTagMapModel();
							val18.eid = Convert.ToInt32(text46);
							val18.tbid = 0;
							val18.reg = val17.reg;
							val18.tagnm = val17.tag;
							val18.un = val17.un;
							val18.sc = val17.sc;
							val18.tp = val17.tp;
							val18.rw = 0;
							val18.search = "1";
							val18.su = "1";
							val18.re = "1";
							val18.rd = val17.mapping_index;
							val18.ae = "0";
							val18.cm = text66;
							val18.sts = 1;
							val18.it = "0";
							val18.del = "0";
							val18.kid = text121;
							val18.ts = DateTime.Now;
							val18.abbreviation = val17.tag;
							DIAE_tagSQLRepository.Create(val18);
						}
						continue;
					}
					break;
				}
				break;
			}
			case "GetCHData":
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("Page is invalid");
				}
				pSql = "select cid,chnm,tp,pt,hid,hr,ct,cl,leng,cm from DIAE_ch where del='0' and kid=" + Common._Addquotation(text121) + " and pgid=" + text50 + " order by cid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "dialog_json":
				switch (text17)
				{
				case "Series":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select cid,chnm,tp,pt,cm,(select tp from DIAE_eq where eid=ch.hr and del='0' and kid=" + Common._Addquotation(text121) + ") as rtp from DIAE_ch as ch where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "ICS":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eqnm,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_DB_name":
				{
					string text186 = "";
					text186 = "Data Source=" + text20 + ((text21 == "") ? "" : ("," + text21)) + ";Initial Catalog=master;Persist Security Info=True;User ID=" + text26 + ";Password=" + text27 + ";";
					pSql = "SELECT name FROM sys.databases WHERE  state <> 6    AND database_id > 4   AND HAS_DBACCESS([name]) = 1 ";
					try
					{
						dataTable = ADODBInterface.OpenDataTable(text186, pSql, out pError2);
						context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
						break;
					}
					catch (Exception ex5)
					{
						context.Response.StatusCode = 500;
						context.Response.Write(ex5.Message);
						break;
					}
				}
				case "get_lan_list":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("error");
					}
					pSql = "select hid,chnm from DIAE_ch where tp = 'ModBus-TCP' and del='0' and pgid=" + result6 + " and hid!='iENLink_1' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "VFD":
				case "HMI":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eid,eqnm,pt,tpt,md,(select hid from DIAE_ch where DIAE_ch.cid=DIAE_eq.cid and kid=" + Common._Addquotation(text121) + ") as ch,search,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "GetEQImg":
				{
					string dBType = DataHandlerCommon.GetDBType();
					string connStr = DataHandlerCommon.GetConnStr(dBType);
					byte[] array19 = new byte[0];
					pSql = "Select img from DIAE_eq where eid=@pgid";
					array19 = PageCommon.getPageimg("CFG", connStr, dBType, pSql, text16.ToString(), text121, out pError);
					context.Response.ContentType = "image/png";
					context.Response.BinaryWrite(array19);
					break;
				}
				case "Wire":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select cid,chnm,cm from DIAE_ch where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "APF":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eid,eqnm,pt,tpt,md,(select hid from DIAE_ch where DIAE_ch.cid=DIAE_eq.cid and kid=" + Common._Addquotation(text121) + ") as ch,search,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_eq_dc":
				{
					dataTable2.Columns.Clear();
					dataTable2.Columns.Add("hid", typeof(string));
					dataTable2.Columns.Add("cid", typeof(string));
					dataTable2.Columns.Add("rt", typeof(string));
					dataTable2.Columns.Add("dc", typeof(string));
					dataTable2.Columns.Add("sts", typeof(string));
					pSql = "Select hid,(select hid from DIAE_ch where eq0.cid=DIAE_ch.cid and kid=" + Common._Addquotation(text121) + ") as cid,(select hid from DIAE_eq where to_char(eid,'FM999999')= eq0.rt and kid=" + Common._Addquotation(text121) + ") as rt,dc from DIAE_eq as eq0 where tp<>'ICS' and del='0' and kid=" + Common._Addquotation(text121) + " and pgid=" + text50 + " order by dc desc";
					if (DataHandlerCommon.GetDBType() == "MSSQL")
					{
						pSql = "Select hid,(select hid from DIAE_ch where eq0.cid=DIAE_ch.cid and kid=" + Common._Addquotation(text121) + ") as cid,(select hid from DIAE_eq where eid= eq0.rt and kid=" + Common._Addquotation(text121) + ") as rt,dc,tp,eid from DIAE_eq as eq0 where tp<>'ICS' and del='0' and kid=" + Common._Addquotation(text121) + " and pgid=" + text50 + " order by dc desc";
					}
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					for (int num39 = 0; num39 <= dataTable.Rows.Count - 1; num39++)
					{
						DataRow dataRow = dataTable2.NewRow();
						dataRow["hid"] = dataTable.Rows[num39]["hid"].ToString();
						dataRow["cid"] = dataTable.Rows[num39]["cid"].ToString();
						dataRow["rt"] = dataTable.Rows[num39]["rt"].ToString();
						dataRow["dc"] = dataTable.Rows[num39]["dc"].ToString();
						string text187 = dataTable.Rows[num39]["tp"].ToString().ToUpper();
						if (text187 == "VISUAL")
						{
							IEnumerable<ChartMeterViewModel> meterTagWithValueCollection = DIAE_tagSQLRepository.GetMeterTagWithValueCollection(Convert.ToInt32(dataTable.Rows[num39]["eid"].ToString()));
							IEnumerable<ChartMeterViewModel> source3 = meterTagWithValueCollection.Where((ChartMeterViewModel x) => x.dc == 0);
							dataRow["dc"] = ((source3.Count() > 0) ? "0" : "1");
						}
						else
						{
							_ = text187 == "MODBUS";
						}
						if (dataTable.Rows[num39]["hid"].ToString() == "IEN_1")
						{
							pSql = "select vl from DIAE_pmt where pnm='SYNC' and kid=" + Common._Addquotation(text121);
							text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							dataRow["sts"] = text116;
							pSql = "Select dc from DIAE_eq where hid='IEN_1' and dc='1' and del='0' and kid=" + Common._Addquotation(text121);
							DataTable dataTable15 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							if (dataTable15.Rows.Count > 0)
							{
								dataRow["dc"] = "1";
							}
						}
						else
						{
							dataRow["sts"] = "-";
						}
						dataTable2.Rows.Add(dataRow);
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable2, (Formatting)1));
					break;
				}
				case "get_ch_list":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "select hid,chnm from DIAE_ch where del='0' and pgid=" + text50 + " and tp!='QLink' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "getChild":
				{
					string[] array20 = text13.Split('_');
					if (array20[0] == "LAN" || array20[0] == "Series" || array20[0] == "CHZigbee" || array20[0] == "Wire")
					{
						pSql = "select count(CID) as C from EQ where CID in (select CID from CH where HID=" + Common._Addquotation(text13) + " and kid=" + Common._Addquotation(text121) + ") and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					}
					context.Response.Write((text116 != "0") ? "Y" : "N");
					break;
				}
				case "get_map_data":
				{
					string text188 = "";
					string text189 = text13.Substring(0, text13.IndexOf("_"));
					string text190 = "";
					string text191 = "";
					string text192 = "";
					if (!(text189 == "ICS") && !(text189 == "Visual"))
					{
						pSql = "Select eid,tp,rt,pgid,(select hier_id from DIAE_pg where pgid=eq.pgid) as hierid from DIAE_eq eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable.Rows.Count > 0)
						{
							text190 = dataTable.Rows[0]["pgid"].ToString();
							text191 = dataTable.Rows[0]["hierid"].ToString();
							string text193 = dataTable.Rows[0]["rt"].ToString();
							string text194 = dataTable.Rows[0]["eid"].ToString();
							string text195 = dataTable.Rows[0]["tp"].ToString();
							string text196 = dataTable.Rows[0]["tp"].ToString();
							text192 = dataTable.Rows[0]["rt"].ToString();
							string text197 = text194;
							string text198 = text195;
							pSql = "select eid from DIAE_eq where md = 'ICS' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							if (text116 == text193)
							{
								text188 = text194;
								text189 = text195;
								text192 = "";
							}
							else
							{
								string text199 = "N";
								string text200 = "N";
								string text201 = "";
								string text202 = "";
								while (text199 == "N")
								{
									if (text193.Trim() == "")
									{
										text199 = "Y";
										text188 = text116;
										text189 = "ICS";
										text192 = "";
										continue;
									}
									pSql = "Select eid,tp,rt from DIAE_eq where eid=" + text193 + " and kid=" + Common._Addquotation(text121);
									dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
									text193 = ((dataTable.Rows.Count > 0) ? dataTable.Rows[0]["rt"].ToString() : "");
									if (text193.Trim() == "")
									{
										text199 = "Y";
										text188 = text116;
										text189 = "ICS";
										text192 = "";
									}
									else
									{
										if (dataTable.Rows.Count <= 0)
										{
											continue;
										}
										if (dataTable.Rows[0]["tp"].ToString() == "Router")
										{
											text200 = "Y";
											if (text194.Trim() != "")
											{
												pSql = "Select eid,tp from DIAE_eq where eid=" + text194 + " and kid=" + Common._Addquotation(text121);
												DataTable dataTable18 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
												text201 = dataTable18.Rows[0]["eid"].ToString();
												text202 = dataTable18.Rows[0]["tp"].ToString();
												pSql = "Select eid,tp,rt from DIAE_eq where eid=" + dataTable.Rows[0]["rt"].ToString() + " and kid=" + Common._Addquotation(text121);
												dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
											}
										}
										text193 = dataTable.Rows[0]["rt"].ToString();
										text195 = dataTable.Rows[0]["tp"].ToString();
										text194 = dataTable.Rows[0]["eid"].ToString();
										if (!(text116 == text193) && !(text195 == "ICS"))
										{
											text200 = "N";
											continue;
										}
										text199 = "Y";
										if (text200 == "Y")
										{
											text188 = text201;
											text189 = text202;
										}
										else
										{
											text188 = dataTable.Rows[0]["eid"].ToString();
											text189 = dataTable.Rows[0]["tp"].ToString();
										}
										if (text196 == "DIALDev")
										{
											text188 = text197;
											text189 = text198;
										}
										else
										{
											text192 = "";
										}
									}
								}
							}
						}
					}
					else
					{
						pSql = "Select eid,pgid,(select hier_id from DIAE_pg where pgid=eq.pgid) as hierid from DIAE_eq eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						text188 = dataTable.Rows[0]["eid"].ToString();
						text189 = text13.Substring(0, text13.IndexOf("_"));
						text190 = dataTable.Rows[0]["pgid"].ToString();
						text191 = dataTable.Rows[0]["hierid"].ToString();
						text192 = "";
					}
					context.Response.Write(text188 + ";" + text189 + ";" + text190 + ";" + text191 + ";" + text192);
					break;
				}
				case "get_series_list":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "select hid,chnm from DIAE_ch where (tp = 'ModBUS-RTU' or tp = 'ModBUS-ASCII') and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "getEnergyTbid":
				{
					string text185 = "";
					int result32 = 0;
					pSql = "select tbid from DIAE_tl where tnm='DIAE_energy' and kid=" + Common._Addquotation(text121);
					text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					text185 = (int.TryParse(text116.ToString(), out result32) ? text116.ToString() : "-");
					context.Response.Write(text185);
					break;
				}
				case "DVP":
				case "AH500":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eid,eqnm,tp,pt,tpt,md,(select hid from DIAE_ch where DIAE_ch.cid=DIAE_eq.cid and kid=" + Common._Addquotation(text121) + ") as ch,search,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "LAN":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select cid,chnm,tp,pt,cm from DIAE_ch where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_DIALink_data":
					dataTable2.Columns.Clear();
					dataTable2.Columns.Add("Link_Eid", typeof(string));
					dataTable2.Columns.Add("Link_ad", typeof(string));
					dataTable2.Columns.Add("Link_po", typeof(string));
					if (!int.TryParse(text46, out result4))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "select pt,rt from DIAE_eq where tp = 'DIALDev' and eid=" + text46 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable.Rows.Count > 0)
					{
						DataRow dataRow = dataTable2.NewRow();
						dataRow["Link_Eid"] = dataTable.Rows[0]["pt"].ToString().Substring(dataTable.Rows[0]["pt"].ToString().IndexOf(";") + 1);
						pSql = "select SUBSTRING(pt, CHARINDEX(';', pt) + 1, LEN(pt)) as adpo from DIAE_eq where tp = 'DIALink' and eid=" + dataTable.Rows[0]["rt"].ToString() + " and kid=" + Common._Addquotation(text121);
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						dataRow["Link_ad"] = text116.Substring(0, text116.IndexOf(";"));
						dataRow["Link_po"] = text116.Substring(text116.IndexOf(";") + 1);
						dataTable2.Rows.Add(dataRow);
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable2, (Formatting)1));
					break;
				case "get_PGID":
					if (!int.TryParse(text13, out result4))
					{
						throw new Exception("invalid parameter DID in get_PGID");
					}
					pSql = "Select pgid from DIAE_eq where eid = " + result4 + " and kid=" + Common._Addquotation(text121);
					text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(text116);
					break;
				case "getInterval":
				{
					string s9 = "30";
					pSql = "select vl from DIAE_pmt where pnm='RTI' and kid=" + Common._Addquotation(text121);
					text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					if (text116 != "")
					{
						s9 = text116;
					}
					context.Response.Write(s9);
					break;
				}
				case "Check_Page_cfg":
				{
					DIAE_pgQbeModel val31 = new DIAE_pgQbeModel();
					IList<short> list3 = new List<short>();
					short item = Convert.ToInt16(text13);
					list3.Add(item);
					val31.hier_id = list3;
					val31.del = "0";
					DIAE_pgSQLRepository.GetCollectionby(val31, out pTotal);
					int pTotal3 = 0;
					DIAE_TAGQbeModel val32 = new DIAE_TAGQbeModel();
					val32.Tag_Hiers = list3.ToList();
					DIAE_tagSQLRepository.GetCollectionby(val32, out pTotal3);
					context.Response.Write((pTotal + pTotal3).ToString());
					break;
				}
				case "SVRed":
					pSql = "Select count(md) as C from DIAE_eq where md = 'ICS' and del = '0' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable.Rows.Count > 0)
					{
						context.Response.Write((dataTable.Rows[0][0].ToString().Trim() == "0") ? "N" : "Y");
					}
					else
					{
						context.Response.Write("N");
					}
					break;
				case "Get_IP_Set":
				{
					string s10 = "N";
					if (text13.Substring(0, text13.IndexOf("_")) == "OPCC")
					{
						s10 = "Y";
					}
					else
					{
						if (!int.TryParse(text50, out result6))
						{
							throw new Exception("invalid parameter Page in Get_IP_Set");
						}
						Regex regex73 = new Regex("^(([01]?[0-9][0-9]?|2[0-4][0-9]|25[0-5])[.]){3}([01]?[0-9][0-9]?|25[0-5]|2[0-4][0-9])$");
						Regex regex74 = new Regex("^[0-9]*$");
						pSql = "Select pt from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						if (text116 != "")
						{
							string[] array21 = text116.Split(';');
							Match match = regex73.Match(array21[1]);
							Match match2 = regex74.Match(array21[2]);
							s10 = ((!match.Success || !match2.Success) ? "N" : "Y");
						}
					}
					context.Response.Write(s10);
					break;
				}
				case "OPCUAC":
				case "Visual":
				case "DIACloud":
				case "OPCC":
				case "Modbus":
					val10 = DIAE_eqSQLRepository.GetObjectWithChByHidAndPgid(text13, Convert.ToInt32(text50));
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(val10));
					break;
				case "IRS_Num":
					pSql = "Select count(MD) as C from EQ where MD = 'ICS' and del='0' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable.Rows.Count <= 0)
					{
						break;
					}
					if (dataTable.Rows[0][0].ToString().Trim() == "0")
					{
						context.Response.Write("4");
						break;
					}
					pSql = "select count(MD) as C from EQ where substr(MD,1,3)='IRS' and del='0' and kid=" + Common._Addquotation(text121);
					dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable2.Rows.Count > 0)
					{
						if (dataTable2.Rows[0][0].ToString() == "0")
						{
							context.Response.Write("0");
						}
						else
						{
							context.Response.Write((Convert.ToInt16(dataTable2.Rows[0][0].ToString()) > 4) ? "4" : dataTable2.Rows[0][0].ToString());
						}
					}
					break;
				case "Page":
					if (!int.TryParse(text13, out result6))
					{
						throw new Exception("invalid parameter DID in Page");
					}
					pSql = "Select pgnm,hier_id,cm,pw,ph from DIAE_pg where pgid = " + result6 + " and tp='cfg' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "Fan":
				case "DIALink":
				case "EC":
				case "CO2":
				case "O2":
				case "PH":
				case "MeterSOCOMEC":
				case "DB":
				case "MeterSFR":
				case "DeltaCNC":
				case "Pa":
				case "MeterAPP":
				case "MeterACU":
				case "ServCNC":
				case "MeterYW":
				case "MeterWifi":
				case "Robot":
				case "MeterSND":
				case "Light":
				case "MeterACREL":
				case "Wind":
				case "Meter":
				case "Lux":
				case "MeterOth":
				case "Pressure":
				case "MeterARCH":
				case "Humidity":
				case "Distance":
				case "MeterPM3000":
				case "WaterEMS":
				case "Valve":
				case "Temperature":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eid,eqnm,pt,fc,md,(select hid from DIAE_ch where DIAE_ch.cid=DIAE_eq.cid and kid=" + Common._Addquotation(text121) + ") as ch,search,tl,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_Robot_name":
				{
					string text184 = "";
					text184 = "Data Source=" + text20 + ";Initial Catalog=" + text25 + ";Persist Security Info=True;User ID=" + text26 + ";Password=" + text27 + ";Provider=SQLOLEDB";
					pSql = "select d4RobotSN,d4RobotName from d4Robots";
					try
					{
						dataTable = ADODBInterface.OpenDataTable(text184, pSql, out pError2);
						context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
						break;
					}
					catch (Exception ex4)
					{
						context.Response.StatusCode = 500;
						context.Response.Write(ex4.Message);
						break;
					}
				}
				case "IFD":
				case "ZigBee":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "Select eid,eqnm,tp,pt,md,(select hid from DIAE_ch where DIAE_ch.cid=DIAE_eq.cid and kid=" + Common._Addquotation(text121) + ") as ch,cm from DIAE_eq where hid = " + Common._Addquotation(text13) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_wire_list":
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid parameter Page in LAN");
					}
					pSql = "select hid,chnm from DIAE_ch where tp = 'Wire' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				}
				break;
			case "get_device_md":
				if (!(text24 == "Meter"))
				{
					if (text24 == "MeterWifi" && text33 == "DELTA")
					{
						pSql = "SELECT DISTINCT md FROM DIAE_mt WHERE (fc = 'DELTA') AND (SUBSTRING(md, 1, 3) = 'DPM') AND meterType =1";
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					}
				}
				else if (text33 == "DELTA")
				{
					pSql = "SELECT DISTINCT md FROM DIAE_mt WHERE (fc = 'DELTA') AND (SUBSTRING(md, 1, 3) = 'DPM') AND meterType =0";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				}
				break;
			case "GetNodeTag":
				dataTable = ADODBInterface.OpenDataTable(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("select tag.tid as key,'<font color=#663300>'||tag.tagnm||'</font>&nbsp&nbsp<font color=#663300>(</font><font color=red>'||tag.un||'</font><font color=black>)</font>' as title,eq.eqnm as tooltip,tag.tagnm as tagnm,tag.un as tagun,tag.kid as skid,1>0 as \"isTag\" from tag,eq where tag.eid = eq.eid and eq.eid=" + Convert.ToInt32(text49) + " and tag.kid=" + Common._Addquotation(text112) + " and tag.del='0'") : ("select DIAE_tag.tid as 'key','<font color=#663300>'+DIAE_tag.tagnm+'</font>&nbsp&nbsp<font color=#663300>(</font><font color=red>'+DIAE_tag.un+'</font><font color=black>)</font>' as title,DIAE_eq.eqnm as tooltip,DIAE_tag.tagnm as tagnm,DIAE_tag.un as tagun,DIAE_tag.kid as skid,'true' as 'isTag' from DIAE_tag,DIAE_eq where DIAE_tag.eid = DIAE_eq.eid and DIAE_eq.eid=" + Convert.ToInt32(text49) + " and DIAE_tag.kid=" + Common._Addquotation(text112) + " and DIAE_tag.del='0'"), pConnStr: ConnectionStringConfig, pError: out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "get_un_name":
				pSql = "select unm from DIAE_un order by unm";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "get_DIALinkDev":
				pSql = "select SUBSTRING(pt, CHARINDEX(';', pt) + 1, LEN(pt)) AS did,hid,(select hid from DIAE_CH where DIAE_ch.cid=DIAE_eq.cid) as cid from DIAE_eq where rt = " + Convert.ToInt32(text49) + " and del = '0' and kid=" + Common._Addquotation(text121) + " order by eid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "CHK_iEN":
			{
				string text203 = "";
				pSql = "Select eqnm,cm,ct,cl,dc from DIAE_eq where md = 'IEN' and del='0' and kid=" + Common._Addquotation(text121) + " order by dc desc";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				int num4;
				if (dataTable.Rows.Count > 0)
				{
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("Page is invalid");
					}
					pSql = "Select count(md) from DIAE_eq where md = 'IEN' and del='0' and kid=" + Common._Addquotation(text121) + " and pgid=" + text50;
					text203 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					if (text203 == "0")
					{
						string text204 = "";
						string text205 = "";
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,cm,hid,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(dataTable.Rows[0]["eqnm"].ToString()) + ",'9999;0;0;9999','CHT','IEN','IEN',''," + Common._Addquotation(dataTable.Rows[0]["cm"].ToString()) + ",'IEN_1'," + Common._Addquotation(dataTable.Rows[0]["ct"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["cl"].ToString()) + ",'0','0'," + Common._Addquotation(dataTable.Rows[0]["dc"].ToString()) + ",'0'," + text50 + "," + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "Select eid from DIAE_eq where md = 'IEN' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text204 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "Insert into DIAE_ch (chnm,tp,pt,cm,hid,hr,ct,cl,tx,ty,leng,del,pgid,kid,ts) Values ('iEN_Link','ModBus-TCP','0','iEN Link','iENLink_1'," + Common._Addquotation(text204) + "," + Common._Addquotation((int.Parse(dataTable.Rows[0]["ct"].ToString()) + 60).ToString()) + "," + Common._Addquotation((int.Parse(dataTable.Rows[0]["cl"].ToString()) - 20).ToString()) + ",'0','0','80','0'," + text50 + "," + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "Select cid from DIAE_ch where hid = 'iENLink_1' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text205 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "Update DIAE_eq set rt=" + Common._Addquotation(text204) + ",cid=" + Common._Addquotation(text205) + " where hid='ICS_1' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
				}
				pSql = "Update DIAE_sts set eq='1'";
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			}
			case "Resize_Page":
			{
				if (!int.TryParse(text13, out result6))
				{
					throw new Exception("invalid parameter DID");
				}
				pSql = "Update DIAE_pg set pw=" + text14 + ",ph=" + text15 + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where pgid=" + result6 + " and del='0' and kid=" + Common._Addquotation(text121);
				int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				break;
			}
			case "GetEmsData_Detail_IFD_FEMS":
				if (!int.TryParse(text49, out result4))
				{
					throw new Exception("invalid parameter");
				}
				pSql = "Select eid,eqnm,md,tp,hid,tl from DIAE_eq where rt = " + Convert.ToInt32(text49) + " and del='0' and kid=" + Common._Addquotation(text121) + " order by eid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "GetPageEQ_List":
			{
				DataTable dataTable14 = new DataTable();
				dataTable14.Columns.Clear();
				dataTable14.Columns.Add("key", typeof(string));
				dataTable14.Columns.Add("title", typeof(string));
				dataTable14.Columns.Add("tp", typeof(string));
				dataTable14.Columns.Add("tooltip", typeof(string));
				dataTable14.Columns.Add("isFolder", typeof(bool));
				dataTable14.Columns.Add("isDevice", typeof(bool));
				dataTable14.Columns.Add("isLazy", typeof(bool));
				dataTable14.Columns.Add("icon", typeof(string));
				if (text50.Substring(0, text50.IndexOf('_')) == "page")
				{
					if (!int.TryParse(text50.Substring(5), out result6))
					{
						throw new Exception("invalid parameter Page");
					}
					string text157 = "select eid from DIAE_eq where pgid=" + Common._Addquotation(text50.Substring(5)) + " and (tp='ICS' or tp='Router' or (tp<>'DIALDev')) and del='0' and kid=" + Common._Addquotation(text121);
					pSql = "select eid,eqnm,tp,fc,md from DIAE_eq where pgid=" + Common._Addquotation(text50.Substring(5)) + " and (rt in (" + text157 + ") or tp='Visual') and del='0' and tp<>'ICS' and tp<>'Router' and tp<>'DIALDev' and kid=" + Common._Addquotation(text121) + " order by eqnm";
				}
				else
				{
					if (!int.TryParse(text50.Substring(3), out result6))
					{
						throw new Exception("invalid parameter Page");
					}
					pSql = "select eid,eqnm,tp,fc,md from DIAE_eq where rt=" + Common._Addquotation(text50.Substring(3)) + " and tp='DIALDev' and del='0' and kid=" + Common._Addquotation(text121) + " order by eqnm";
				}
				dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				if (dataTable3.Rows.Count > 0)
				{
					for (int num15 = 0; num15 <= dataTable3.Rows.Count - 1; num15++)
					{
						if (!(text17 == "new") || !(dataTable3.Rows[num15]["tp"].ToString() == "Visual"))
						{
							DataRow dataRow = dataTable14.NewRow();
							dataRow["key"] = "eq_" + dataTable3.Rows[num15]["eid"].ToString();
							if (dataTable3.Rows[num15]["tp"].ToString() == "Visual")
							{
								dataRow["title"] = "<font color='red'>" + dataTable3.Rows[num15]["eqnm"].ToString() + "</font>";
							}
							else
							{
								dataRow["title"] = dataTable3.Rows[num15]["eqnm"].ToString().Substring(dataTable3.Rows[num15]["eqnm"].ToString().IndexOf("/") + 1);
							}
							dataRow["tp"] = dataTable3.Rows[num15]["tp"].ToString();
							dataRow["tooltip"] = dataTable3.Rows[num15]["tp"].ToString() + " (" + dataTable3.Rows[num15]["eid"].ToString() + ")";
							dataRow["isFolder"] = dataTable3.Rows[num15]["tp"].ToString() == "DIALink";
							dataRow["isDevice"] = true;
							dataRow["isLazy"] = dataTable3.Rows[num15]["tp"].ToString() == "DIALink";
							dataRow["icon"] = "icon16k_arrow_e.png";
							dataTable14.Rows.Add(dataRow);
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable14, (Formatting)1));
				break;
			}
			case "addpage":
			{
				Dictionary<string, string> paraDic = new Dictionary<string, string>();
				if (text14 == "")
				{
					text14 = "1024";
				}
				if (text15 == "")
				{
					text15 = "768";
				}
				DIAE_pgMultiModel defaultConfigPageModel = DataHandlerCommon.getDefaultConfigPageModel();
				defaultConfigPageModel.pg.cm = text29;
				defaultConfigPageModel.pg.pgnm = text10;
				defaultConfigPageModel.pg.pw = Convert.ToInt32(text14);
				defaultConfigPageModel.pg.ph = Convert.ToInt32(text15);
				defaultConfigPageModel.pg.hier_id = Convert.ToInt16(text11);
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using SqlConnection sqlConnection3 = new SqlConnection(DaoConst.ConnString);
					if (sqlConnection3.State == ConnectionState.Open)
					{
						sqlConnection3.Close();
					}
					sqlConnection3.Open();
					SqlCommand sqlCommand = new SqlCommand("", sqlConnection3);
					SqlCommand sqlCommand2 = new SqlCommand("", sqlConnection3);
					SqlCommand sqlCommand3 = new SqlCommand("", sqlConnection3);
					string pattern = "Insert into DIAE_pg({0})Values({1}); select scope_identity();;";
					_GetDefaultQueryInfo_pg(pattern, out var queryString, out paraDic, defaultConfigPageModel.pg);
					sqlCommand = new SqlCommand(queryString, sqlConnection3);
					foreach (KeyValuePair<string, string> item2 in paraDic)
					{
						sqlCommand.Parameters.AddWithValue(item2.Key, item2.Value);
					}
					result6 = Convert.ToInt32(sqlCommand.ExecuteScalar());
					foreach (DIAE_eq item3 in defaultConfigPageModel.eq)
					{
						item3.pgid = result6;
						pattern = "Insert into DIAE_eq({0})Values({1});select scope_identity();";
						_GetDefaultQueryInfo_eq(pattern, out queryString, out paraDic, item3);
						sqlCommand2 = new SqlCommand(queryString, sqlConnection3);
						foreach (KeyValuePair<string, string> item4 in paraDic)
						{
							sqlCommand2.Parameters.AddWithValue(item4.Key, item4.Value);
						}
						int value3 = Convert.ToInt32(sqlCommand2.ExecuteScalar());
						pattern = "Insert into DIAE_ch({0})Values({1});select scope_identity();";
						foreach (DIAE_ch item5 in defaultConfigPageModel.ch)
						{
							item5.hr = value3;
							item5.pgid = result6;
							_GetDefaultQueryInfo_ch(pattern, out queryString, out paraDic, item5);
							sqlCommand3 = new SqlCommand(queryString, sqlConnection3);
							foreach (KeyValuePair<string, string> item6 in paraDic)
							{
								sqlCommand3.Parameters.AddWithValue(item6.Key, item6.Value);
							}
							Convert.ToInt32(sqlCommand3.ExecuteScalar());
						}
					}
					transactionScope.Complete();
				}
				context.Response.Write(result6);
				break;
			}
			case "TagCheck":
				if (num3 != 0 && num3 != -1)
				{
					s8 = "1";
					int num5 = DIAE_tagSQLRepository.TagCount();
					s8 = ((num5 <= num3 * 30) ? "0" : "1");
				}
				context.Response.Write(s8);
				break;
			case "get_table_col":
				if (!int.TryParse(text46, out result4))
				{
					throw new Exception("L1 is invalid");
				}
				val4 = DIAE_eqSQLRepository.GetObject(result4);
				if (val4 != null)
				{
					string[] array12 = val4.pt.ToString().Split(';');
					string[] array13 = val4.fc.ToString().Split(';');
					text120 = "Data Source=" + array13[1] + ((array13[2] == "") ? "" : ("," + array13[2])) + ";Initial Catalog=" + val4.md + ";Persist Security Info=True;User ID=" + array12[1] + ";Password=" + array12[2] + ";";
					pSql = "select column_name from information_schema.columns where table_name=@tablename";
					val3 = new DynamicParameters();
					val3.Add("tablename", (object)text47, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
					try
					{
						using SqlConnection sqlConnection2 = new SqlConnection(text120);
						IEnumerable<object> pValue3 = SqlMapper.Query((IDbConnection)sqlConnection2, pSql, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
						context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue3));
						break;
					}
					catch (Exception ex3)
					{
						context.Response.StatusCode = 500;
						context.Response.Write(ex3.Message);
						break;
					}
				}
				context.Response.StatusCode = 404;
				context.Response.Write("no data");
				break;
			case "Energy_Edit":
				if (text77 != "-")
				{
					if (!int.TryParse(text77, out result5))
					{
						throw new Exception("invalid parameter Epid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text78) + ",cm=N" + Common._Addquotation(text78) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text77) + " and kid=N" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set pe=" + Common._Addquotation(text80) + ",pv=" + Common._Addquotation(text81) + ",pc=N" + Common._Addquotation(text79) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text77) + " and kid=N" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text82 != "-")
				{
					if (!int.TryParse(text82, out result5))
					{
						throw new Exception("invalid parameter Eoid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text83) + ",cm=N" + Common._Addquotation(text83) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text82) + " and kid=N" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set oe=" + Common._Addquotation(text85) + ",ov=" + Common._Addquotation(text86) + ",oc=N" + Common._Addquotation(text84) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text82) + " and kid=N" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text87 != "-")
				{
					if (!int.TryParse(text87, out result5))
					{
						throw new Exception("invalid parameter Efid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text88) + ",cm=N" + Common._Addquotation(text88) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text87) + " and kid=N" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set fe=" + Common._Addquotation(text90) + ",fv=" + Common._Addquotation(text91) + ",fc=N" + Common._Addquotation(text89) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text87) + " and kid=N" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text92 != "-")
				{
					if (!int.TryParse(text92, out result5))
					{
						throw new Exception("invalid parameter Edid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text93) + ",cm=" + Common._Addquotation(text93) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text92) + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set de=" + Common._Addquotation(text95) + ",dv=" + Common._Addquotation(text96) + ",dc=" + Common._Addquotation(text94) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text92) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text97 != "-")
				{
					if (!int.TryParse(text97, out result5))
					{
						throw new Exception("invalid parameter Ewid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text98) + ",cm=" + Common._Addquotation(text98) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text97) + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set we=" + Common._Addquotation(text100) + ",wv=" + Common._Addquotation(text101) + ",wc=" + Common._Addquotation(text99) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text97) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text102 != "-")
				{
					if (!int.TryParse(text102, out result5))
					{
						throw new Exception("invalid parameter Emid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text103) + ",cm=" + Common._Addquotation(text103) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text102) + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set me=" + Common._Addquotation(text105) + ",mv=" + Common._Addquotation(text106) + ",mc=" + Common._Addquotation(text104) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text102) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (text107 != "-")
				{
					if (!int.TryParse(text107, out result5))
					{
						throw new Exception("invalid parameter Eyid");
					}
					pSql = "update DIAE_tag set tagnm=N" + Common._Addquotation(text108) + ",cm=" + Common._Addquotation(text108) + ",sts=3,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text107) + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_alm set ye=" + Common._Addquotation(text110) + ",yv=" + Common._Addquotation(text111) + ",yc=" + Common._Addquotation(text109) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text107) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				break;
			case "DEL_ELE":
			{
				string[] array22 = text16.Split('_');
				if (!(text16 != ""))
				{
					break;
				}
				int num4;
				if (!(array22[0] == "LAN") && !(array22[0] == "Series") && !(array22[0] == "QLink"))
				{
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid Page in DEL_ELE");
					}
					pSql = "select eid from DIAE_eq where hid = N" + Common._Addquotation(text16) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					string data2 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					if (data2 != "")
					{
						pSql = "select tid from DIAE_tag where eid = " + Common._Addquotation(data2) + " and del='0' and kid=" + Common._Addquotation(text121);
						DataTable dataTable16 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						for (int num40 = 0; num40 <= dataTable16.Rows.Count - 1; num40++)
						{
							string text182 = dataTable16.Rows[num40]["tid"].ToString();
							if (dataTable16.Rows[num40]["tid"].ToString() != "")
							{
								pSql = "update DIAE_tag set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tid=" + text182 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								pSql = "update DIAE_itnl set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tfid =" + Common._Addquotation(text182) + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								del_alm(Convert.ToInt32(text182), text121);
							}
						}
						pSql = "update DIAE_eq set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",del='1' where eid=" + Common._Addquotation(data2) + " and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_tcv set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",del='1' where eid=" + Common._Addquotation(data2) + "  and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
				}
				else
				{
					if (!int.TryParse(text50, out result6))
					{
						throw new Exception("invalid Page in DEL_ELE");
					}
					pSql = "select cid from DIAE_ch where hid = N" + Common._Addquotation(text16) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_ch set del='1' where hid = N" + Common._Addquotation(text16) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update  DIAE_eq set cid='0' where cid =" + Common._Addquotation(text116) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				pSql = "Update DIAE_sts set eq='1',ch='1',tag='1',itnl='1',gp='1',tcv='1' where del='0'";
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				break;
			}
			case "GetEQName":
				context.Response.Write(JsonConvert.SerializeObject((object)Common._GetEQName()));
				break;
			case "Energy_New":
			case "MP_EMS_New":
				if ("0" == t_chk())
				{
					if (!int.TryParse(text46, out result4))
					{
						throw new Exception("error");
					}
					_ = DataHandlerCommon.GetDBType() != "MSSQL";
					pSql = "select sc,un,rw,ae,su,re from DIAE_tag where tid=" + text76 + " and del='0' and kid=N" + Common._Addquotation(text121);
					dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (text78 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text78) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",N'PEAK'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + ",N" + Common._Addquotation(text78) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",N" + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=N" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + "," + Common._Addquotation(text80) + "," + Common._Addquotation(text81) + ",N" + Common._Addquotation(text79) + ",'0','0','','0','0','','0','0','','0','0','','0','0','','0','0','','0',N" + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text83 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text83) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",N'OFF-PEAK'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + ",N" + Common._Addquotation(text83) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",N" + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=N" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0',''," + Common._Addquotation(text85) + "," + Common._Addquotation(text86) + ",N" + Common._Addquotation(text84) + ",'0','0','','0','0','','0','0','','0','0','','0','0','','0',N" + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text88 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text88) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",N'FLAT'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + ",N" + Common._Addquotation(text88) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",N" + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=N" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0','','0','0',''," + Common._Addquotation(text90) + "," + Common._Addquotation(text91) + ",N" + Common._Addquotation(text89) + ",'0','0','','0','0','','0','0','','0','0','','0',N" + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text93 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0," + Common._Addquotation(text76) + ",N" + Common._Addquotation(text93) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",'DAY'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + "," + Common._Addquotation(text93) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + "," + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=N" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0','','0','0','','0','0',''," + Common._Addquotation(text95) + "," + Common._Addquotation(text96) + "," + Common._Addquotation(text94) + ",'0','0','','0','0','','0','0','','0'," + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text98 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text98) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",'WEEK'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + "," + Common._Addquotation(text98) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + "," + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0','','0','0','','0','0','','0','0',''," + Common._Addquotation(text100) + "," + Common._Addquotation(text101) + "," + Common._Addquotation(text99) + ",'0','0','','0','0','','0'," + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text103 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text103) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",'MONTH'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + "," + Common._Addquotation(text103) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",N" + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0','','0','0','','0','0','','0','0','','0','0',''," + Common._Addquotation(text105) + "," + Common._Addquotation(text106) + "," + Common._Addquotation(text104) + ",'0','0','','0'," + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text108 != "")
					{
						pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,ts,kid) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(text76) + ",N" + Common._Addquotation(text108) + ",N" + Common._Addquotation(dataTable2.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["sc"].ToString()) + ",'YEAR'," + Common._Addquotation(dataTable2.Rows[0]["rw"].ToString()) + ",'1'," + Common._Addquotation(dataTable2.Rows[0]["su"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["re"].ToString()) + "," + Common._Addquotation(dataTable2.Rows[0]["ae"].ToString()) + "," + Common._Addquotation(text108) + ",'1','1','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",N" + Common._Addquotation(text121) + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select top(1) tid from DIAE_tag where kid=" + Common._Addquotation(text121) + " order by tid desc";
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,pi,hpe,hpv,hpc,lpe,lpv,lpc,ee,eemd,ts,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','0','0','','0','0','','0',''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",'0','0','','0','0','','0','0','','0','0','','0','0','','0','0',''," + Common._Addquotation(text110) + "," + Common._Addquotation(text111) + "," + Common._Addquotation(text109) + ",'0'," + Common._Addquotation(text121) + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
				}
				break;
			case "GetEmsData_Detail_FEMS":
				dataTable = ADODBInterface.OpenDataTable(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("SELECT eq1.eid,eq1.eqnm,eq1.md,eq1.tp,eq1.hid,eq1.tl,eq1.pgid FROM eq eq1,eq eq2 WHERE eq1.rt = ltrim(to_char(eq2.eid,'999999'),' ') AND eq2.tp = 'ICS' AND eq1.del = '0' and eq1.kid=" + Common._Addquotation(text112) + "  and eq2.kid=" + Common._Addquotation(text112) + "order by eq1.eqnm") : ("SELECT eq1.eid,eq1.eqnm,eq1.md,eq1.tp,eq1.hid,eq1.tl,eq1.pgid FROM DIAE_eq eq1,DIAE_eq eq2 WHERE eq1.rt = ltrim(eq2.eid) AND eq2.tp = 'ICS' AND eq1.del = '0' and eq1.kid=" + Common._Addquotation(text112) + "  and eq2.kid=" + Common._Addquotation(text112) + "order by eq1.eqnm"), pConnStr: ConnectionStringConfig, pError: out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "MP_EMS_Edit":
			{
				pSql = "update DIAE_itnl set itadr=" + Common._Addquotation(text54.PadLeft(4, '0').ToUpper()) + ",cm=N" + Common._Addquotation(text55) + " ,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='3' where itid=" + text45 + " and kid=N" + Common._Addquotation(text121);
				int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				DataTable dataTable4 = new DataTable();
				dataTable4.Columns.Clear();
				dataTable4.Columns.Add("itid", typeof(string));
				dataTable4.Columns.Add("itadr", typeof(string));
				dataTable4.Columns.Add("cm", typeof(string));
				pSql = "select itid,tfid,itadr,cm from DIAE_itnl where itid=" + text45 + " and kid=N" + Common._Addquotation(text121);
				dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				if (dataTable2.Rows.Count > 0)
				{
					DataRow dataRow = dataTable4.NewRow();
					dataRow["itid"] = dataTable2.Rows[0]["itid"].ToString();
					dataRow["itadr"] = dataTable2.Rows[0]["itadr"].ToString();
					dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
					dataTable4.Rows.Add(dataRow);
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable4, (Formatting)1));
				break;
			}
			case "get_DIALinkData":
			{
				using HttpClient httpClient = new HttpClient();
				httpClient.BaseAddress = new Uri(text20);
				httpClient.DefaultRequestHeaders.Accept.Clear();
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				httpClient.Timeout = TimeSpan.FromMilliseconds(Convert.ToInt32(DaoConst.WebApiTimeOut));
				try
				{
					HttpResponseMessage result15 = httpClient.GetAsync(text18).Result;
					if (result15.IsSuccessStatusCode)
					{
						HttpContent content = result15.Content;
						string result16 = content.ReadAsStringAsync().Result;
						context.Response.Write(result16);
					}
					break;
				}
				catch (Exception ex2)
				{
					Console.WriteLine(ex2.Message);
					break;
				}
			}
			case "Hide_ELE":
			{
				DataTable dataTable12 = new DataTable();
				DataTable dataTable13 = new DataTable();
				DataTable dataTable17 = new DataTable();
				dataTable17.Columns.Add("hhid", typeof(string));
				dataTable17.Columns.Add("htop", typeof(string));
				dataTable17.Columns.Add("hleft", typeof(string));
				if (!(text16 != ""))
				{
					break;
				}
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("invalid Page in Hide_ELE");
				}
				pSql = "select cid from DIAE_ch where hid = " + Common._Addquotation(text16) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				pSql = "select eid,hid,ct,cl from DIAE_eq where cid = " + Common._Addquotation(text116) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				dataTable12 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				for (int num38 = 0; num38 <= dataTable12.Rows.Count - 1; num38++)
				{
					pSql = "select hr from DIAE_ch where hr = " + Common._Addquotation(dataTable12.Rows[num38]["eid"].ToString()) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					dataTable13 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable13.Rows.Count == 0)
					{
						DataRow dataRow = dataTable17.NewRow();
						dataRow["hhid"] = dataTable12.Rows[num38]["hid"].ToString();
						dataRow["htop"] = dataTable12.Rows[num38]["ct"].ToString();
						dataRow["hleft"] = dataTable12.Rows[num38]["cl"].ToString();
						dataTable17.Rows.Add(dataRow);
					}
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable17, (Formatting)1));
				break;
			}
			case "Modify_Move":
			{
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("invalid parameter Page");
				}
				string[] array14 = text.Split('_');
				DataTable dataTable11 = new DataTable();
				pSql = "";
				string[] array15 = new string[3] { "LAN/blue", "Series/orange", "QLink/blue" };
				for (int num9 = 0; num9 <= array15.Length - 1; num9++)
				{
					string[] array16 = array15[num9].Split('/');
					if (!(array14[0] == array16[0]))
					{
						continue;
					}
					if (text9 == "fold")
					{
						pSql = "select cid,ct,cl from DIAE_ch where hid = " + Common._Addquotation(text) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
						dataTable11 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						int num10 = Convert.ToInt32(text3) - Convert.ToInt32(dataTable11.Rows[0]["ct"]);
						int num11 = Convert.ToInt32(text4) - Convert.ToInt32(dataTable11.Rows[0]["cl"]);
						if (dataTable11.Rows.Count > 0)
						{
							pSql = "select eid,hid,ct,cl from DIAE_eq where cid = " + Common._Addquotation(dataTable11.Rows[0]["cid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							DataTable dataTable12 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							for (int num12 = 0; num12 <= dataTable12.Rows.Count - 1; num12++)
							{
								pSql = "select hr from DIAE_ch where hr = " + Common._Addquotation(dataTable12.Rows[0]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								DataTable dataTable13 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable13.Rows.Count == 0)
								{
									pSql = "Update DIAE_eq set ct=" + Common._Addquotation((Convert.ToInt32(dataTable12.Rows[num12]["ct"]) + num10).ToString()) + ",cl=" + Common._Addquotation((Convert.ToInt32(dataTable12.Rows[num12]["cl"]) + num11).ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(dataTable12.Rows[num12]["hid"].ToString()) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
									int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								}
							}
						}
					}
					pSql = "Update DIAE_ch set ct=" + Convert.ToInt32(text3) + ",cl=" + Convert.ToInt32(text4) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					break;
				}
				if (pSql == "")
				{
					pSql = "Update DIAE_eq set ct=" + Convert.ToInt32(text3) + ",cl=" + Convert.ToInt32(text4) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=N" + Common._Addquotation(text) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				}
				if (pSql != "")
				{
					ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				break;
			}
			case "MeterCheck":
				if (num3 != 0 && num3 != -1)
				{
					s8 = "1";
					int num7 = DIAE_eqSQLRepository.EquipmentCount();
					s8 = ((num7 <= num3) ? "0" : "1");
				}
				context.Response.Write(s8);
				break;
			case "GetEms_SecondDetail":
				pSql = "Select tbid,tnm from DIAE_tl where kid=" + Common._Addquotation(text121) + "order by tbid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "MP_Com_Edit":
			{
				result5 = 0;
				int result20 = 0;
				int result21 = 0;
				double result22 = 0.0;
				double result23 = 0.0;
				short result24 = 0;
				if (!int.TryParse(text48, out result5))
				{
					throw new Exception("tag Id in not invalid");
				}
				if (!int.TryParse(text58, out result20))
				{
					throw new Exception("decimal in not invalid");
				}
				if (!int.TryParse(text59, out result21))
				{
					throw new Exception("writeable in not invalid");
				}
				if (!double.TryParse(text67, out result22))
				{
					throw new Exception("scale in not invalid");
				}
				if (!double.TryParse(text68, out result23))
				{
					throw new Exception("offset in not invalid");
				}
				if (!short.TryParse(text70, out result24))
				{
					throw new Exception("enable AFDD in not invalid");
				}
				if ("Visual" == text56)
				{
					tp = "Visual";
					ae = "0";
				}
				val = new MessageModel();
				val.IsCompleted = true;
				val6 = new DIAE_shifttagMapModel();
				val6 = DIAE_tagSQLRepository.GetTagObject(result5, text121);
				if (text57 == "Y")
				{
					val6.reg = reg;
					val6.tagnm = tagnm;
					val6.un = un;
					val6.sc = result20;
					val6.tp = tp;
					val6.rw = result21;
					val6.search = search;
					val6.su = su;
					val6.re = re;
					val6.iuid = iuid;
					val6.ae = ae;
					val6.cm = text66;
					val6.scale = result22;
					val6.DIACloudTagId = dIACloudTagId;
					val6.abbreviation = text69;
					val6.offset = result23;
					val6.ts = DateTime.Now;
					val6.sts = 3;
					val6.AFDD = result24;
					val6.AFDDClassfication = text71;
					val6.AFDDAbnormal = text72;
					val6.AFDDSuggestion = text73;
				}
				else
				{
					val6.search = search;
					val6.re = re;
					val6.ae = ae;
					val6.cm = text66;
					val6.DIACloudTagId = dIACloudTagId;
					val6.abbreviation = text69;
					val6.ts = DateTime.Now;
					val6.sts = 3;
					val6.AFDD = result24;
					val6.AFDDClassfication = text71;
					val6.AFDDAbnormal = text72;
					val6.AFDDSuggestion = text73;
				}
				val = new MessageModel();
				val = DIAE_tagSQLRepository.ModifyTag(val6);
				if (val.IsCompleted)
				{
					float result25 = 0f;
					float result26 = 0f;
					float result27 = 0f;
					float result28 = 0f;
					float result29 = 0f;
					float result30 = 0f;
					float result31 = 0f;
					DIAE_alm val30 = DIAE_almSQLRepository.GetObject(result5, text121);
					if (val30 != null)
					{
						val30.hhe = hhe;
						val30.hhc = text60;
						float.TryParse(s, out result25);
						val30.hhv = result25;
						val30.he = he;
						val30.hc = text61;
						float.TryParse(s2, out result26);
						val30.hv = result26;
						val30.le = le;
						val30.lc = text62;
						float.TryParse(s3, out result28);
						val30.lv = result28;
						val30.lle = lle;
						val30.llc = text63;
						float.TryParse(s4, out result27);
						val30.llv = result27;
						val30.ee = ee;
						val30.eemd = eemd;
						float.TryParse(s5, out result29);
						val30.pi = result29;
						val30.hpe = hpe;
						float.TryParse(s6, out result30);
						val30.hpv = result30;
						val30.hpc = text64;
						val30.lpe = lpe;
						float.TryParse(s7, out result31);
						val30.lpv = result31;
						val30.lpc = text65;
						val30.ts = DateTime.Now;
						pValue = DIAE_almSQLRepository.Modify(val30);
					}
					else
					{
						val30 = new DIAE_alm();
						val30.tid = result5;
						val30.hhe = hhe;
						val30.hhc = text60;
						float.TryParse(s, out result25);
						val30.hhv = result25;
						val30.he = he;
						val30.hc = text61;
						float.TryParse(s2, out result26);
						val30.hv = result26;
						val30.le = le;
						val30.lc = text62;
						float.TryParse(s3, out result28);
						val30.lv = result28;
						val30.lle = lle;
						val30.llc = text63;
						float.TryParse(s4, out result27);
						val30.llv = result27;
						val30.ee = ee;
						val30.eemd = eemd;
						float.TryParse(s5, out result29);
						val30.pi = result29;
						val30.hpe = hpe;
						float.TryParse(s6, out result30);
						val30.hpv = result30;
						val30.hpc = text64;
						val30.lpe = lpe;
						float.TryParse(s7, out result31);
						val30.lpv = result31;
						val30.lpc = text65;
						val30.pe = "";
						val30.pv = 0f;
						val30.pc = "";
						val30.fe = "";
						val30.fv = 0f;
						val30.fc = "";
						val30.de = "";
						val30.dv = 0f;
						val30.dc = "";
						val30.we = "";
						val30.wv = 0f;
						val30.wc = "";
						val30.me = "";
						val30.mv = 0f;
						val30.mc = "";
						val30.ye = "";
						val30.yv = 0f;
						val30.yc = "";
						val30.oe = "";
						val30.ov = 0f;
						val30.oc = "";
						val30.del = "0";
						val30.ts = DateTime.Now;
						val30.kid = DaoConst.KidValue;
						pValue = DIAE_almSQLRepository.Create(val30);
					}
				}
				context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
				break;
			}
			case "GetEmsData_FEMS":
			{
				DataTable dataTable10 = new DataTable();
				dataTable10.Columns.Clear();
				dataTable10.Columns.Add("kid", typeof(string));
				dataTable10.Columns.Add("eid", typeof(string));
				dataTable10.Columns.Add("tp", typeof(string));
				dataTable10.Columns.Add("md", typeof(string));
				dataTable10.Columns.Add("eqnm", typeof(string));
				dataTable10.Columns.Add("hnm", typeof(string));
				pSql = "select kid,nm,tp from DIAE_hasp where del='0' order by sn";
				dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				for (int n = 0; n <= dataTable3.Rows.Count - 1; n++)
				{
					dataTable2 = ADODBInterface.OpenDataTable(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("select eid,tp,md,eqnm from eq where kid=" + Common._Addquotation(dataTable3.Rows[n]["kid"].ToString()) + " and md='ICS' and del='0' order by eid limit 1") : ("select top 1 eid,tp,md,eqnm from DIAE_eq where kid=" + Common._Addquotation(dataTable3.Rows[n]["kid"].ToString()) + " and md='ICS' and del='0' order by eid "), pConnStr: ConnectionStringConfig, pError: out pError2);
					if (dataTable2.Rows.Count > 0)
					{
						DataRow dataRow = dataTable10.NewRow();
						dataRow["kid"] = dataTable3.Rows[n]["kid"].ToString();
						dataRow["eid"] = dataTable2.Rows[0]["eid"].ToString();
						dataRow["tp"] = dataTable2.Rows[0]["tp"].ToString();
						dataRow["md"] = dataTable2.Rows[0]["md"].ToString();
						dataRow["eqnm"] = dataTable2.Rows[0]["eqnm"].ToString();
						dataRow["hnm"] = dataTable3.Rows[n]["nm"].ToString();
						dataTable10.Rows.Add(dataRow);
					}
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable10, (Formatting)1));
				break;
			}
			case "Modify_Resize":
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("invalid parameter Page");
				}
				pSql = "Update DIAE_ch set leng=" + Convert.ToInt32(text5) + ",cl=" + Convert.ToInt32(value) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				if (pSql != "")
				{
					ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				break;
			case "GetEQData":
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("Page is invalid");
				}
				pSql = "select eid,eqnm,tp,pt,md,rt,cid,hid,ct,cl,tl,cm from DIAE_eq where del='0' and kid=" + Common._Addquotation(text121) + " and pgid=" + text50 + " order by eid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "ESTBL_Conn":
			{
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("Page is invalid");
				}
				string[] array8 = text43.Split('_');
				string[] array9 = text42.Split('_');
				string text206 = "N";
				string text207 = "";
				string text129 = "9999";
				string text208 = "";
				DataTable dataTable18 = new DataTable();
				DataTable dataTable7 = new DataTable();
				DataTable dataTable19 = new DataTable();
				DataTable dataTable8 = new DataTable();
				DataTable dataTable20 = new DataTable();
				DataTable dataTable6 = new DataTable();
				if (!(text42 != "") || !(text43 != ""))
				{
					break;
				}
				pSql = "select tbid from DIAE_tl where tnm = 'DIAE_energy' and kid=" + Common._Addquotation(text121);
				text208 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				int num4;
				if (!(array8[0] == "LAN") && !(array8[0] == "Series") && !(array8[0] == "QLink"))
				{
					text129 = "9999";
					string text209 = "";
					string text210 = "";
					string text211 = "";
					pSql = "Select cid,hr,pt from DIAE_ch where hid = " + Common._Addquotation(text42) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					pSql = "Select md,pt,tp from DIAE_eq where eid = " + dataTable.Rows[0]["hr"].ToString() + " and kid=" + Common._Addquotation(text121);
					dataTable18 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					string text212 = "";
					if (dataTable18.Rows.Count > 0)
					{
						text212 = dataTable18.Rows[0]["tp"].ToString();
						text129 = dataTable18.Rows[0]["pt"].ToString().Substring(0, dataTable18.Rows[0]["pt"].ToString().IndexOf(";"));
						text210 = dataTable18.Rows[0]["pt"].ToString().Substring(dataTable18.Rows[0]["pt"].ToString().IndexOf(";") + 1, dataTable18.Rows[0]["pt"].ToString().LastIndexOf(";") - dataTable18.Rows[0]["pt"].ToString().IndexOf(";"));
						text206 = ((!(dataTable18.Rows[0]["md"].ToString() == "ICS")) ? "N" : "Y");
					}
					pSql = "select eid,pt from DIAE_eq where hid = N" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable20 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					text116 = dataTable20.Rows[0]["pt"].ToString();
					text207 = dataTable20.Rows[0]["eid"].ToString();
					if (dataTable.Rows.Count <= 0 || dataTable20.Rows.Count <= 0)
					{
						break;
					}
					if (!(array8[0] == "AH500") && !(array8[0] == "DVP") && !(array8[0] == "IFD") && !(array8[0] == "IRS") && !(array8[0] == "ZigBee") && !(array8[0] == "HMI"))
					{
						if (array8[0] == "ICS")
						{
							DIAE_eq objectByHidAndPgid = DIAE_eqSQLRepository.GetObjectByHidAndPgid(text43, Convert.ToInt32(text50));
							if (objectByHidAndPgid != null)
							{
								DIAE_ch channelObject = DIAE_chSQLRepository.GetChannelObject(text42, text50);
								channelObject.hr = objectByHidAndPgid.eid;
								channelObject.ts = DateTime.Now;
								MessageModel val33 = DIAE_chSQLRepository.Modify(channelObject);
								DIAE_ch val34 = DataHandlerCommon.ConvertToJsonObject<DIAE_ch>(val33.MessagesDesc);
								if (val34 != null)
								{
									DIAE_eqSQLRepository.ModifyRtByCidPage(objectByHidAndPgid.eid, val34.cid, text50);
									DIAE_EQQbeModel val35 = new DIAE_EQQbeModel();
									val35.cid = val34.cid;
									val35.pgid = Convert.ToInt32(val34.pgid);
									IEnumerable<DIAE_eq> collectionby3 = DIAE_eqSQLRepository.GetCollectionby(val35);
									if (collectionby3 != null)
									{
										foreach (DIAE_eq item7 in collectionby3)
										{
											DIAE_eqSQLRepository.ModifyPtByEid(array9[0] switch
											{
												"IFD" => "9506;" + item7.pt.Substring(item7.pt.IndexOf(";") + 1), 
												"LAN" => "1;" + item7.pt.Substring(item7.pt.IndexOf(";") + 1), 
												"Series" => "2;" + item7.pt.Substring(item7.pt.IndexOf(";") + 1), 
												_ => "9999;" + item7.pt.Substring(item7.pt.IndexOf(";") + 1), 
											}, item7.eid);
											if (!(array9[0] == "IFD"))
											{
												continue;
											}
											val35 = new DIAE_EQQbeModel();
											val35.rt = item7.eid;
											val35.pgid = Convert.ToInt32(item7.pgid);
											IEnumerable<DIAE_eq> collectionby4 = DIAE_eqSQLRepository.GetCollectionby(val35);
											foreach (DIAE_eq item8 in collectionby4)
											{
												text118 = "1;" + item7.tp.Substring(item7.tp.IndexOf(";") + 1, item7.tp.LastIndexOf(";") - item7.tp.IndexOf(";")) + item8.pt.Substring(item8.pt.LastIndexOf(";") + 1);
												DIAE_eqSQLRepository.ModifyPtByEid(text118, item8.eid);
											}
										}
									}
								}
							}
						}
						else if (dataTable.Rows[0]["cid"].ToString() != "" && dataTable.Rows[0]["pt"].ToString() != "" && dataTable.Rows[0]["hr"].ToString() != "")
						{
							if (array9[0] == "Series")
							{
								text118 = ((text206 == "Y") ? (dataTable.Rows[0]["PT"].ToString() + ";" + text116.Substring(text116.LastIndexOf(";") + 1)) : ((!(text129 == "9506")) ? ("9999;" + dataTable.Rows[0]["pt"].ToString().Substring(dataTable.Rows[0]["pt"].ToString().IndexOf(";") + 1) + ";" + text116.Substring(text116.LastIndexOf(";") + 1)) : ("1;" + text210 + text116.Substring(text116.LastIndexOf(";") + 1))));
								pSql = "Update DIAE_eq set pt=" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["CID"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",TS =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where HID = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
							else if (array9[0] == "LAN")
							{
								text118 = ((!(text206 == "Y")) ? ("9999;" + text116.Substring(text116.IndexOf(";") + 1)) : ((!(array8[0] == "DB")) ? ("1;" + text116.Substring(text116.IndexOf(";") + 1)) : ("7;" + text116.Substring(text116.IndexOf(";") + 1))));
								pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["cid"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
							else if (array9[0] == "QLink")
							{
								if (array8[0] == "DIALDev")
								{
									text118 = "8;" + text116.Substring(text116.IndexOf(";") + 1);
									pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["cid"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = N" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
									num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								}
							}
							else
							{
								text118 = "9999;" + text116.Substring(text116.IndexOf(";") + 1);
								pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["cid"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
							string text213 = "N";
							pSql = "select eid from DIAE_eq where md = 'ICS' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							string text214 = dataTable.Rows[0]["hr"].ToString();
							while (text213 == "N")
							{
								if (!(text116 == text214) && !(text214 == "0") && !(text214 == ""))
								{
									string text215 = "";
									string text216 = "";
									string text217 = "";
									if (text212 == "PLC" || text212 == "HMI")
									{
										pSql = "select tbid from DIAE_tl where tnm = 'DIAE_others' and kid=" + Common._Addquotation(text121);
										text217 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
										text215 = text217 + ";" + text208 + ";";
									}
									pSql = "Select distinct tl from DIAE_eq where rt = " + Common._Addquotation(text214) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
									dataTable8 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
									for (int num41 = 0; num41 <= dataTable8.Rows.Count - 1; num41++)
									{
										if (dataTable8.Rows[num41]["tl"].ToString() != "")
										{
											text215 = text215 + dataTable8.Rows[num41]["tl"].ToString() + ";";
										}
									}
									if (text215 != "")
									{
										text215 = text215.Substring(0, text215.LastIndexOf(";"));
										string[] source4 = Regex.Split(text215, ";");
										foreach (string item9 in source4.Distinct())
										{
											text216 = text216 + item9 + ";";
										}
										text216 = text216.Substring(0, text216.LastIndexOf(";"));
									}
									pSql = "Update DIAE_eq set tl =" + Common._Addquotation(text216) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(text214) + " and kid=" + Common._Addquotation(text121);
									num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
									pSql = "Select rt from DIAE_eq where eid = " + Common._Addquotation(text214) + " and kid=" + Common._Addquotation(text121);
									text214 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
								}
								else
								{
									text213 = "Y";
								}
							}
						}
					}
					else
					{
						if (array9[0] == "Series")
						{
							new MessageModel();
							if (text206 == "Y")
							{
								text118 = dataTable.Rows[0]["pt"].ToString() + ";" + text116.Substring(text116.LastIndexOf(";") + 1);
								DIAE_eqSQLRepository.ModifyPtCidRtDcByEid(text118, dataTable.Rows[0]["cid"].ToString(), dataTable.Rows[0]["hr"].ToString(), 0, Convert.ToInt32(dataTable20.Rows[0]["eid"].ToString()));
							}
							else if (text129 == "9506")
							{
								text118 = "1;" + text210 + text116.Substring(text116.LastIndexOf(";") + 1);
								DIAE_eqSQLRepository.ModifyPtCidRtDcByEid(text118, dataTable.Rows[0]["cid"].ToString(), dataTable.Rows[0]["hr"].ToString(), 0, Convert.ToInt32(dataTable20.Rows[0]["eid"].ToString()));
							}
							else
							{
								text118 = "9999;" + dataTable.Rows[0]["pt"].ToString().Substring(dataTable.Rows[0]["pt"].ToString().IndexOf(";") + 1) + ";" + text116.Substring(text116.LastIndexOf(";") + 1);
								DIAE_eqSQLRepository.ModifyPtCidRtDcByEid(text118, dataTable.Rows[0]["cid"].ToString(), dataTable.Rows[0]["hr"].ToString(), 1, Convert.ToInt32(dataTable20.Rows[0]["eid"].ToString()));
							}
						}
						else if (array9[0] == "LAN")
						{
							if (text206 == "Y")
							{
								if (array8[0] == "IFD")
								{
									text118 = "9506;" + text116.Substring(text116.IndexOf(";") + 1);
									if (text207 != "")
									{
										pSql = "select eid,pt from DIAE_eq where rt = " + Common._Addquotation(text207) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
										dataTable7 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
										text209 = "1;";
										text210 = text116.Substring(text116.IndexOf(";") + 1, text116.LastIndexOf(";") - text116.IndexOf(";"));
										for (int num42 = 0; num42 <= dataTable7.Rows.Count - 1; num42++)
										{
											text211 = dataTable7.Rows[num42]["pt"].ToString().Substring(dataTable7.Rows[num42]["pt"].ToString().LastIndexOf(";") + 1);
											string temp = text209 + text210 + text211;
											pSql = "Update DIAE_eq set pt=" + Common._Addquotation(temp) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(dataTable7.Rows[num42]["eid"].ToString()) + " and del='0' and kid=" + Common._Addquotation(text121);
											num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
										}
									}
								}
								else
								{
									text118 = "1;" + text116.Substring(text116.IndexOf(";") + 1);
								}
							}
							else
							{
								text118 = "9999;" + text116.Substring(text116.IndexOf(";") + 1);
							}
							pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["cid"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
						else
						{
							text118 = "9999;" + text116.Substring(text116.IndexOf(";") + 1);
							pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text118) + ",cid=" + Common._Addquotation(dataTable.Rows[0]["cid"].ToString()) + ",rt=" + Common._Addquotation(dataTable.Rows[0]["hr"].ToString()) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
						string text218 = "N";
						pSql = "select eid from DIAE_eq where md = 'ICS' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						string text219 = dataTable.Rows[0]["hr"].ToString();
						while (text218 == "N")
						{
							if (!(text116 == text219) && !(text219 == "0") && !(text219 == ""))
							{
								pSql = "Select distinct tl from DIAE_eq where rt = " + Common._Addquotation(text219) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								dataTable8 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								string text220 = "";
								string text221 = "";
								text220 = text208 + ";";
								for (int num43 = 0; num43 <= dataTable8.Rows.Count - 1; num43++)
								{
									if (dataTable8.Rows[num43]["TL"].ToString() != "")
									{
										text220 = text220 + dataTable8.Rows[num43]["TL"].ToString() + ";";
									}
								}
								if (text220 != "")
								{
									text220 = text220.Substring(0, text220.LastIndexOf(";"));
									string[] source5 = Regex.Split(text220, ";");
									foreach (string item10 in source5.Distinct())
									{
										text221 = text221 + item10 + ";";
									}
									text221 = text221.Substring(0, text221.LastIndexOf(";"));
								}
								pSql = "Update DIAE_eq set tl =" + Common._Addquotation(text221) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(text219) + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								pSql = "Select rt from DIAE_eq where eid = " + Common._Addquotation(text219) + " and kid=" + Common._Addquotation(text121);
								text219 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							}
							else
							{
								text218 = "Y";
							}
						}
					}
					pSql = "Update DIAE_sts set eq='1'";
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				pSql = "Select eid,pt,md,tp from DIAE_eq where hid =" + Common._Addquotation(text42) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
				dataTable6 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				string text222 = dataTable6.Rows[0]["eid"].ToString();
				string text223 = dataTable6.Rows[0]["tp"].ToString();
				text129 = dataTable6.Rows[0]["pt"].ToString().Substring(0, dataTable6.Rows[0]["pt"].ToString().IndexOf(";"));
				if (!(text222 != ""))
				{
					break;
				}
				pSql = "Update DIAE_ch set hr=" + Common._Addquotation(text222) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				pSql = "Select cid from DIAE_ch where hid =" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
				string data3 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				if (data3 != "")
				{
					pSql = "Update DIAE_eq set rt=" + Common._Addquotation(text222) + " where cid =" + Common._Addquotation(data3) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				if (dataTable6.Rows[0]["md"].ToString() == "ICS")
				{
					pSql = "select eid,pt,hid from DIAE_eq where cid = " + Common._Addquotation(data3) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable7 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable7.Rows.Count > 0)
					{
						for (int num44 = 0; num44 <= dataTable7.Rows.Count - 1; num44++)
						{
							if (dataTable7.Rows[num44]["hid"].ToString().Substring(0, dataTable7.Rows[num44]["hid"].ToString().IndexOf("_")) == "IFD")
							{
								text118 = "9506;" + dataTable7.Rows[num44]["pt"].ToString().Substring(dataTable7.Rows[num44]["pt"].ToString().IndexOf(";") + 1);
								pSql = "Update DIAE_eq set pt=" + Common._Addquotation(text118) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(dataTable7.Rows[num44]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								pSql = "select eid,pt from DIAE_eq where rt = " + Common._Addquotation(dataTable7.Rows[num44]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								dataTable19 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable19.Rows.Count > 0)
								{
									for (int num45 = 0; num45 <= dataTable19.Rows.Count - 1; num45++)
									{
										string text224 = "1;";
										string text225 = dataTable7.Rows[num44]["pt"].ToString().Substring(dataTable7.Rows[num44]["pt"].ToString().IndexOf(";") + 1, dataTable7.Rows[num44]["pt"].ToString().LastIndexOf(";") - dataTable7.Rows[num44]["pt"].ToString().IndexOf(";"));
										string text226 = dataTable19.Rows[num45]["pt"].ToString().Substring(dataTable19.Rows[num45]["pt"].ToString().LastIndexOf(";") + 1);
										string temp = text224 + text225 + text226;
										pSql = "Update DIAE_eq set pt=" + Common._Addquotation(temp) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(dataTable19.Rows[num45]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
										num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
									}
								}
							}
							else
							{
								text118 = ((array8[0] == "LAN") ? ("1;" + dataTable7.Rows[num44]["pt"].ToString().Substring(dataTable7.Rows[num44]["pt"].ToString().IndexOf(";") + 1)) : ((!(array8[0] == "Series")) ? ("9999;" + dataTable7.Rows[num44]["pt"].ToString().Substring(dataTable7.Rows[num44]["pt"].ToString().IndexOf(";") + 1)) : ("2;" + dataTable7.Rows[num44]["pt"].ToString().Substring(dataTable7.Rows[num44]["pt"].ToString().IndexOf(";") + 1))));
								pSql = "Update DIAE_eq set pt=" + Common._Addquotation(text118) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(dataTable7.Rows[num44]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
						}
					}
				}
				if (array9[0] == "IFD" && text129 == "9506")
				{
					pSql = "select eid,pt from DIAE_eq where rt = " + Common._Addquotation(dataTable6.Rows[0]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					dataTable19 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable19.Rows.Count > 0)
					{
						string text227 = "1;";
						string text228 = dataTable6.Rows[0]["pt"].ToString().Substring(dataTable6.Rows[0]["pt"].ToString().IndexOf(";") + 1, dataTable6.Rows[0]["pt"].ToString().LastIndexOf(";") - dataTable6.Rows[0]["pt"].ToString().IndexOf(";"));
						for (int num46 = 0; num46 <= dataTable19.Rows.Count - 1; num46++)
						{
							string text229 = dataTable19.Rows[num46]["pt"].ToString().Substring(dataTable19.Rows[num46]["pt"].ToString().LastIndexOf(";") + 1);
							string temp = text227 + text228 + text229;
							pSql = "Update DIAE_eq set pt=" + Common._Addquotation(temp) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(dataTable19.Rows[num46]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
					}
				}
				string text230 = "N";
				pSql = "select eid from DIAE_eq where md = 'ICS' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
				text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				string text231 = text222;
				while (text230 == "N")
				{
					if (!(text116 == text231) && !(text231 == "0") && !(text231 == ""))
					{
						pSql = "Select distinct tl from DIAE_eq where RT = " + Common._Addquotation(text231) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						dataTable8 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						string text232 = "";
						string text233 = "";
						string text234 = "";
						if (text223 == "PLC" || text223 == "HMI")
						{
							pSql = "select tbid from DIAE_tl where tnm = 'DIAE_others' and kid=" + Common._Addquotation(text121);
							text234 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							text232 = text234 + ";" + text208 + ";";
						}
						for (int num47 = 0; num47 <= dataTable8.Rows.Count - 1; num47++)
						{
							if (dataTable8.Rows[num47]["tl"].ToString() != "")
							{
								text232 = text232 + dataTable8.Rows[num47]["tl"].ToString() + ";";
							}
						}
						if (text232 != "")
						{
							text232 = text232.Substring(0, text232.LastIndexOf(";"));
							string[] source6 = Regex.Split(text232, ";");
							foreach (string item11 in source6.Distinct())
							{
								text233 = text233 + item11 + ";";
							}
							text233 = text233.Substring(0, text233.LastIndexOf(";"));
						}
						pSql = "Update DIAE_eq set tl =" + Common._Addquotation(text233) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(text231) + " and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "Select rt from DIAE_eq where eid = " + Common._Addquotation(text231) + " and kid=" + Common._Addquotation(text121);
						text231 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					}
					else
					{
						text230 = "Y";
					}
				}
				pSql = "Update DIAE_sts set eq='1'";
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				break;
			}
			case "GetPageSize":
			{
				int maxRequestLength = DataHandlerCommon.GetMaxRequestLength();
				if (text13 == "0")
				{
					pSql = "select pw,ph," + maxRequestLength + " as reqmaxlen from DIAE_pg where kid=" + Common._Addquotation(text121) + " and del='0' order by pgid";
				}
				else
				{
					if (!int.TryParse(text13, out result6))
					{
						throw new Exception("invalid parameter DID");
					}
					pSql = "select pw,ph," + maxRequestLength + " as reqmaxlen from DIAE_pg where pgid=" + result6 + " and del='0' and kid=" + Common._Addquotation(text121);
				}
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			}
			case "device_json":
			{
				int num16 = ((!(text50 == "")) ? Convert.ToInt16(text50) : 0);
				int num17 = 0;
				DataTable dataTable15 = new DataTable();
				dataTable15.Columns.Add("getpage", typeof(string));
				dataTable15.Columns.Add("getlist", typeof(string));
				result5 = 0;
				double result17;
				switch (text44)
				{
				case "mt_table":
					if (!string.IsNullOrEmpty(text46) && !int.TryParse(text46, out result4))
					{
						throw new Exception("invalid parameter L1");
					}
					pSql = "select mtid,tag,df,(select tid from DIAE_tag where DIAE_tag.rd=DIAE_mt.mapping_index and DIAE_tag.del<>'1' and DIAE_tag.eid=" + result4 + " and DIAE_tag.kid=N" + Common._Addquotation(text121) + ") as tid from DIAE_mt where upper(fc)=N" + Common._Addquotation(text33) + " and upper(md)=N" + Common._Addquotation(text34) + " order by mtid";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "get_ems_name":
					break;
				case "getlist_dev_val":
				{
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("dc", typeof(string));
					dataTable15.Columns.Add("ts", typeof(string));
					dataTable15.Columns.Add("tid", typeof(string));
					dataTable15.Columns.Add("rlt", typeof(string));
					num16 = Convert.ToInt16(text50);
					num17 = 0;
					string text167 = "";
					string text168 = "";
					string text179 = "";
					string text169 = "";
					string text170 = "";
					string text171 = "---";
					string text180 = "1";
					string text173 = "0";
					switch (text56)
					{
					case "ConnectionStatus":
						text173 = "4";
						break;
					case "Shift":
						text173 = "3";
						break;
					case "Energy":
					case "Visual":
						text173 = "1";
						break;
					}
					if (num16 >= 0)
					{
						int pTotal2 = 0;
						DIAE_TAGQbeModel val27 = new DIAE_TAGQbeModel();
						int result19 = 0;
						if (!int.TryParse(text46, out result19))
						{
							throw new Exception("the Equipment Id is invalid");
						}
						val27.Tag_Eqid = result19;
						val27.Tag_It = Convert.ToInt32(text173).ToString();
						((GenericQbeModel)val27).OrderBy = "tagnm";
						IEnumerable<DIAE_TAGMapModel> collectionby2 = DIAE_tagSQLRepository.GetCollectionby(val27, out pTotal2);
						if (collectionby2 != null)
						{
							if (collectionby2.Count() > 0)
							{
								val8 = DIAE_eqSQLRepository.GetEquipmentObject(result19);
								text180 = val8.dc;
								num17 = collectionby2.Count() / num2;
								if (collectionby2.Count() % num2 > 0)
								{
									num17++;
								}
								if (num16 > num17)
								{
									num16 = num17;
								}
								int num33 = (num16 - 1) * num2;
								int num34 = 0;
								num34 = ((num16 * num2 <= collectionby2.Count()) ? (num16 * num2) : collectionby2.Count());
								for (int num35 = num33; num35 < num34; num35++)
								{
									DIAE_TAGMapModel val28 = collectionby2.ElementAt(num35);
									text168 = ((!(text168 == "")) ? (text168 + "/" + val28.Tag_id) : val28.Tag_id.ToString());
									switch (text173)
									{
									case "0":
										pSql = ((!(val28.Tag_Tp == "STRING")) ? ("select  result,ts from  DIAE_rlt where tid=" + val28.Tag_id) : ("select  msg as result,ts from  DIAE_msg where tid=" + val28.Tag_id));
										break;
									case "1":
										if (val28.Tag_Tp == "Visual")
										{
											val28 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(val28.Tag_Reg), text121);
											string text181 = "";
											if (val28 != null)
											{
												text181 = val28.Tag_Tp;
												if (val28.Tag_Eqid != 0)
												{
													DIAE_EQMapModel val29 = DIAE_eqSQLRepository.GetObject(val28.Tag_Eqid);
													text180 = val29.Eq_Dc;
												}
												else
												{
													text180 = "0";
												}
											}
											switch (text181)
											{
											default:
												pSql = "select  result,ts from  DIAE_rlt where tid=" + val28.Tag_id;
												break;
											case "PEAK":
											case "OFF-PEAK":
											case "FLAT":
												pSql = "select  result,ts from  DIAE_rlt_m where tid=" + val28.Tag_id;
												break;
											}
										}
										else
										{
											pSql = "select  result,ts from  DIAE_rlt_m where tid=" + val28.Tag_id;
										}
										break;
									case "3":
										pSql = "select  result,ts from DIAE_rlt_h where tid =" + val28.Tag_id;
										break;
									case "4":
										pSql = "select  result,ts from DIAE_rlt where tid =" + val28.Tag_id;
										break;
									}
									dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
									if (dataTable3.Rows.Count > 0)
									{
										if (val28.Tag_Tp == "STRING")
										{
											text170 = dataTable3.Rows[0]["result"].ToString();
											text171 = dataTable3.Rows[0]["ts"].ToString();
										}
										else if (!double.TryParse(dataTable3.Rows[0]["result"].ToString(), out result17))
										{
											text170 = "---";
											text171 = "---";
										}
										else
										{
											text170 = result17.ToString();
											text171 = dataTable3.Rows[0]["ts"].ToString();
										}
									}
									else
									{
										text170 = "---";
									}
									text179 = ((!(text179 == "")) ? (text179 + "/" + text180) : text180);
									text167 = ((!(text167 == "")) ? (text167 + "||" + text170) : text170);
									text169 = ((!(text169 == "")) ? (text169 + ";" + text171) : text171);
								}
							}
							else
							{
								num17 = 0;
							}
						}
						DataRow dataRow = dataTable15.NewRow();
						dataRow["dc"] = text179;
						dataRow["ts"] = text169;
						dataRow["tid"] = text168;
						dataRow["rlt"] = text167;
						dataTable15.Rows.Add(dataRow);
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "modi_GetTagList":
					if (!string.IsNullOrEmpty(text49) && !int.TryParse(text49, out result4))
					{
						throw new Exception("invalid parameter EID");
					}
					pSql = "select tid as value,tagnm as text from DIAE_tag where del <>'1' " + ((text49 == "") ? "" : (" and eid =" + Convert.ToInt32(text49))) + " order by text ";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					dataTable.Dispose();
					break;
				case "getlist_dev_Filter":
				{
					num16 = Convert.ToInt16(text50);
					IEnumerable<deviceTagFilterResultMapModel> deviceTagFilter = DIAE_tagSQLRepository.getDeviceTagFilter(text51, text52, num16, num2);
					context.Response.ContentType = "application/json";
					context.Response.Charset = "utf-8";
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(deviceTagFilter));
					context.Response.End();
					break;
				}
				case "edit_pow":
					break;
				case "getid":
					break;
				case "getid_ems":
					break;
				case "mt_table_DIALink":
					if (!string.IsNullOrEmpty(text46) && !int.TryParse(text46, out result4))
					{
						throw new Exception("invalid parameter L1");
					}
					pSql = "select tagnm,tp from DIAE_tag where eid=" + result4 + " and del='0' and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "getlist_dev":
				{
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("getpage", typeof(string));
					dataTable15.Columns.Add("tid", typeof(string));
					dataTable15.Columns.Add("tagnm", typeof(string));
					dataTable15.Columns.Add("reg", typeof(string));
					dataTable15.Columns.Add("tp", typeof(string));
					dataTable15.Columns.Add("sc", typeof(string));
					dataTable15.Columns.Add("un", typeof(string));
					dataTable15.Columns.Add("rw", typeof(string));
					dataTable15.Columns.Add("ae", typeof(string));
					dataTable15.Columns.Add("cm", typeof(string));
					num16 = Convert.ToInt16(text50);
					num17 = 0;
					string text158 = "0";
					result17 = 0.0;
					if (num16 >= 0)
					{
						dataTable = ADODBInterface.OpenDataTable(pSql: (!("Visual" == text56)) ? ("select tid,eid,tagnm from DIAE_tag where eid = " + Convert.ToInt32(text46) + " and (del='0' or del='') and it='0' and kid=" + Common._Addquotation(text121) + " order by tagnm") : ("select tid,eid,reg,tagnm from DIAE_tag where eid = " + Convert.ToInt32(text46) + " and (del='0' or del='') and it='1' and tp='Visual' and kid=" + Common._Addquotation(text121) + " order by tagnm"), pConnStr: ConnectionStringConfig, pError: out pError2);
						if (dataTable.Rows.Count > 0)
						{
							text158 = "0";
							num17 = dataTable.Rows.Count / num2;
							if (dataTable.Rows.Count % num2 > 0)
							{
								num17++;
							}
							if (num16 > num17)
							{
								num16 = num17;
							}
							int num30 = (num16 - 1) * num2;
							int num31 = 0;
							num31 = ((num16 * num2 <= dataTable.Rows.Count) ? (num16 * num2) : dataTable.Rows.Count);
							for (int num32 = num30; num32 < num31; num32++)
							{
								dataTable2 = ADODBInterface.OpenDataTable(pSql: (!("Visual" == text56)) ? ("select tid,tagnm,reg,tp,sc,un,rw,ae,cm,ts from DIAE_tag where tid = " + dataTable.Rows[num32]["tid"].ToString() + " and kid=" + Common._Addquotation(text121)) : ("select tid,tagnm,reg,tp,sc,un,rw,ae,cm,ts from DIAE_tag where tid = " + dataTable.Rows[num32]["reg"].ToString() + " and kid=" + Common._Addquotation(text121)), pConnStr: ConnectionStringConfig, pError: out pError2);
								if (dataTable2.Rows.Count > 0)
								{
									DataRow dataRow = dataTable15.NewRow();
									dataRow["getpage"] = num17;
									dataRow["tid"] = dataTable.Rows[num32]["tid"].ToString();
									dataRow["tagnm"] = dataTable2.Rows[0]["tagnm"].ToString();
									dataRow["reg"] = dataTable2.Rows[0]["reg"].ToString();
									dataRow["tp"] = dataTable2.Rows[0]["tp"].ToString();
									dataRow["sc"] = dataTable2.Rows[0]["sc"].ToString();
									dataRow["un"] = dataTable2.Rows[0]["un"].ToString();
									dataRow["rw"] = dataTable2.Rows[0]["rw"].ToString();
									dataRow["ae"] = dataTable2.Rows[0]["ae"].ToString();
									dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
									dataTable15.Rows.Add(dataRow);
								}
							}
						}
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "getlist_dev_visual":
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("getpage", typeof(string));
					dataTable15.Columns.Add("source", typeof(string));
					dataTable15.Columns.Add("eqnm", typeof(string));
					dataTable15.Columns.Add("tid", typeof(string));
					dataTable15.Columns.Add("sname", typeof(string));
					dataTable15.Columns.Add("tagnm", typeof(string));
					dataTable15.Columns.Add("reg", typeof(string));
					dataTable15.Columns.Add("tp", typeof(string));
					dataTable15.Columns.Add("un", typeof(string));
					dataTable15.Columns.Add("rw", typeof(string));
					dataTable15.Columns.Add("ae", typeof(string));
					dataTable15.Columns.Add("cm", typeof(string));
					num16 = Convert.ToInt16(text50);
					num17 = 0;
					if (num16 >= 0)
					{
						pSql = "select tid,tagnm,reg,un,cm from DIAE_tag where eid = " + Convert.ToInt32(text46) + " and (del='0' or del='') and it='1' and tp='Visual' and kid=" + Common._Addquotation(text121) + " order by tagnm";
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable.Rows.Count > 0)
						{
							string text158 = "0";
							num17 = dataTable.Rows.Count / num2;
							if (dataTable.Rows.Count % num2 > 0)
							{
								num17++;
							}
							if (num16 > num17)
							{
								num16 = num17;
							}
							int num27 = (num16 - 1) * num2;
							int num28 = 0;
							num28 = ((num16 * num2 <= dataTable.Rows.Count) ? (num16 * num2) : dataTable.Rows.Count);
							for (int num29 = num27; num29 < num28; num29++)
							{
								string text177 = dataTable.Rows[num29]["un"].ToString().ToLower();
								string text178 = "";
								text178 = ((!("script" == text177)) ? ("(select eqnm from DIAE_eq where eid=stag.eid and del='0' and kid=" + Common._Addquotation(text121) + ")") : ("(select name from DIAE_hierarchy where hier_id=stag.hier_id and kid=" + Common._Addquotation(text121) + ")"));
								pSql = "select tid," + text178 + " as eqnm,tagnm,reg,tp,sc,un,rw,ae,cm,ts from DIAE_tag stag where tid = " + dataTable.Rows[num29]["reg"].ToString() + " and kid=" + Common._Addquotation(text121);
								dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable2.Rows.Count > 0)
								{
									DataRow dataRow = dataTable15.NewRow();
									dataRow["getpage"] = num17;
									dataRow["source"] = dataTable.Rows[num29]["un"].ToString().ToLower();
									dataRow["eqnm"] = dataTable2.Rows[0]["eqnm"].ToString();
									dataRow["tid"] = dataTable.Rows[num29]["tid"].ToString();
									dataRow["sname"] = dataTable2.Rows[0]["tagnm"].ToString();
									dataRow["tagnm"] = dataTable.Rows[num29]["tagnm"].ToString();
									dataRow["reg"] = dataTable2.Rows[0]["reg"].ToString();
									dataRow["tp"] = dataTable2.Rows[0]["tp"].ToString();
									dataRow["un"] = dataTable2.Rows[0]["un"].ToString();
									dataRow["rw"] = dataTable2.Rows[0]["rw"].ToString();
									dataRow["ae"] = dataTable2.Rows[0]["ae"].ToString();
									dataRow["cm"] = dataTable.Rows[num29]["cm"].ToString();
									dataTable15.Rows.Add(dataRow);
								}
							}
						}
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				case "mt_table_ROBOT":
					if (!string.IsNullOrEmpty(text46) && !int.TryParse(text46, out result4))
					{
						throw new Exception("invalid parameter L1");
					}
					pSql = "select mtid,tag,df,(select tid from DIAE_tag where DIAE_tag.rd=DIAE_mt.mapping_index and DIAE_tag.del<>'1' and DIAE_tag.eid=" + result4 + " and DIAE_tag.kid=N" + Common._Addquotation(text121) + ") as tid from DIAE_mt where upper(fc)=N" + Common._Addquotation(text33) + " and upper(md)=N'ROBOT' order by mtid";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "GetTagList":
					if (!string.IsNullOrEmpty(text49) && !int.TryParse(text49, out result4))
					{
						throw new Exception("invalid parameter EID");
					}
					pSql = "select tid as value,tagnm as text from DIAE_tag where del <>'1' and eid =" + Convert.ToInt32(text49) + " order by text ";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					dataTable.Dispose();
					break;
				case "getdev_fcmd":
				{
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("tp", typeof(string));
					dataTable15.Columns.Add("fc", typeof(string));
					dataTable15.Columns.Add("md", typeof(string));
					dataTable15.Columns.Add("qa", typeof(string));
					dataTable15.Columns.Add("toics", typeof(string));
					string text159 = "";
					string text160 = "";
					string text161 = "";
					string text162 = "";
					string value4 = "0";
					string text163 = "N";
					pSql = "select tp,fc,md,rt from DIAE_eq where eid = " + Convert.ToInt32(text46) + " and del='0' and kid=" + Common._Addquotation(text121);
					dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					text159 = dataTable3.Rows[0]["tp"].ToString().ToUpper();
					text160 = dataTable3.Rows[0]["fc"].ToString().ToUpper();
					text161 = dataTable3.Rows[0]["md"].ToString().ToUpper();
					if (text159 != "VISUAL")
					{
						text162 = dataTable3.Rows[0]["rt"].ToString();
						pSql = "select tp,rt from DIAE_eq where eid = " + text162 + " and del='0' and kid=" + Common._Addquotation(text121);
						dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable3.Rows.Count > 0)
						{
							if (dataTable3.Rows[0]["tp"].ToString() == "ICS")
							{
								text163 = "Y";
							}
							else if (dataTable3.Rows[0]["tp"].ToString() == "Router")
							{
								text162 = dataTable3.Rows[0]["rt"].ToString();
								pSql = "select tp from DIAE_eq where eid = " + text162 + " and del='0' and kid=" + Common._Addquotation(text121);
								dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								text163 = ((dataTable3.Rows.Count <= 0) ? "N" : ((!(dataTable3.Rows[0]["tp"].ToString() == "ICS")) ? "N" : "Y"));
							}
							else
							{
								text163 = "N";
							}
						}
						if (text159 == "METER" || text159 == "METERWIFI")
						{
							pSql = "select mtid from DIAE_mt where upper(fc)=" + Common._Addquotation(text160) + " and upper(md)=" + Common._Addquotation(text161);
							dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							value4 = ((dataTable2.Rows.Count <= 0 || !(text163 == "Y")) ? "0" : "1");
						}
						if (text159 == "ROBOT" || text159 == "DIALDEV")
						{
							value4 = "1";
						}
					}
					DataRow dataRow = dataTable15.NewRow();
					dataRow["tp"] = text159;
					dataRow["fc"] = text160;
					dataRow["md"] = text161;
					dataRow["qa"] = value4;
					dataRow["toics"] = text163;
					dataTable15.Rows.Add(dataRow);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "new_GetTagList":
					if (!string.IsNullOrEmpty(text49) && !int.TryParse(text49, out result4))
					{
						throw new Exception("invalid parameter EID");
					}
					pSql = "select tid as value,tagnm as text,(select del from itnl where to_number(itnl.tfid,'999999999D9')=tag.tid and kid=" + Common._Addquotation(text121) + " limit 1) as it_del from tag where del <>'1' and eid =" + Convert.ToInt32(text49) + " order by text ";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					dataTable.Dispose();
					break;
				case "edit_ems":
					if (!string.IsNullOrEmpty(text45) && !int.TryParse(text45, out result4))
					{
						throw new Exception("invalid parameter itid");
					}
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("itid", typeof(string));
					dataTable15.Columns.Add("src", typeof(string));
					dataTable15.Columns.Add("dev", typeof(string));
					dataTable15.Columns.Add("tagnm", typeof(string));
					dataTable15.Columns.Add("tfid", typeof(string));
					dataTable15.Columns.Add("itadr", typeof(string));
					dataTable15.Columns.Add("cm", typeof(string));
					pSql = "select itid,tfid,itadr,cm,(select tp from DIAE_tag where tid=itnl.tfid) as tp from DIAE_itnl itnl where itid=" + text45 + " and del='0' and kid=" + Common._Addquotation(text121);
					dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable2.Rows.Count > 0)
					{
						if (!(dataTable2.Rows[0]["tp"].ToString() == "SCRIPT") && !(dataTable2.Rows[0]["tp"].ToString().ToUpper() == "WEATHER") && !(dataTable2.Rows[0]["tp"].ToString().ToUpper() == "DEMAND"))
						{
							pSql = "select tagnm,(select eqnm from DIAE_eq eq where eq.eid=tag.eid and kid=" + Common._Addquotation(text121) + ") as eqnm from DIAE_tag tag where tid=" + Common._Addquotation(dataTable2.Rows[0]["tfid"].ToString()) + " and kid=" + Common._Addquotation(text121);
							dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							if (dataTable3.Rows.Count > 0)
							{
								DataRow dataRow = dataTable15.NewRow();
								dataRow["itid"] = dataTable2.Rows[0]["itid"].ToString();
								dataRow["src"] = "tag";
								dataRow["dev"] = dataTable3.Rows[0]["eqnm"].ToString();
								dataRow["tagnm"] = dataTable3.Rows[0]["tagnm"].ToString();
								dataRow["tfid"] = dataTable2.Rows[0]["tfid"].ToString();
								dataRow["itadr"] = dataTable2.Rows[0]["itadr"].ToString();
								dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
								dataTable15.Rows.Add(dataRow);
							}
						}
						else
						{
							pSql = "select tagnm,(select name from DIAE_hierarchy hier where hier.hier_id=tag.hier_id and kid=" + Common._Addquotation(text121) + ") as hier_name from DIAE_tag tag where tid=" + Common._Addquotation(dataTable2.Rows[0]["tfid"].ToString()) + " and del='0' and kid=" + Common._Addquotation(text121);
							dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							DataRow dataRow = dataTable15.NewRow();
							dataRow["itid"] = dataTable2.Rows[0]["itid"].ToString();
							dataRow["src"] = "script";
							dataRow["dev"] = dataTable3.Rows[0]["hier_name"].ToString();
							dataRow["tagnm"] = dataTable3.Rows[0]["tagnm"].ToString();
							dataRow["tfid"] = dataTable2.Rows[0]["tfid"].ToString();
							dataRow["itadr"] = dataTable2.Rows[0]["itadr"].ToString();
							dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
							dataTable15.Rows.Add(dataRow);
						}
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				case "getlist_dev_energy":
				{
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("getpage", typeof(string));
					dataTable15.Columns.Add("stid", typeof(string));
					dataTable15.Columns.Add("tid", typeof(string));
					dataTable15.Columns.Add("tagnm", typeof(string));
					dataTable15.Columns.Add("reg", typeof(string));
					dataTable15.Columns.Add("tp", typeof(string));
					dataTable15.Columns.Add("sc", typeof(string));
					dataTable15.Columns.Add("un", typeof(string));
					dataTable15.Columns.Add("rw", typeof(string));
					dataTable15.Columns.Add("ae", typeof(string));
					dataTable15.Columns.Add("cm", typeof(string));
					dataTable15.Columns.Add("ts", typeof(string));
					dataTable15.Columns.Add("dc", typeof(string));
					dataTable15.Columns.Add("rlt", typeof(string));
					num16 = Convert.ToInt16(text50);
					string text164 = "";
					string text165 = "";
					num17 = 0;
					if (num16 >= 0)
					{
						string tagType = DataHandlerCommon.GetTagType("ENERGY");
						string text166 = "";
						if (tagType != "")
						{
							text166 = $" and  tp in ({tagType})";
						}
						pSql = "select tid,eid,reg,tagnm from DIAE_tag where eid = " + Convert.ToInt32(text46) + " and (del='0' or del='') " + text166 + " and it='1' and kid=" + Common._Addquotation(text121) + " order by tagnm";
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable.Rows.Count > 0)
						{
							pSql = "select dc from DIAE_eq where eid = " + dataTable.Rows[0]["eid"].ToString() + " and kid=" + Common._Addquotation(text121);
							string text158 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2).ToString();
							num17 = dataTable.Rows.Count / num2;
							if (dataTable.Rows.Count % num2 > 0)
							{
								num17++;
							}
							if (num16 > num17)
							{
								num16 = num17;
							}
							int num18 = (num16 - 1) * num2;
							int num19 = 0;
							num19 = ((num16 * num2 <= dataTable.Rows.Count) ? (num16 * num2) : dataTable.Rows.Count);
							for (int num20 = num18; num20 < num19; num20++)
							{
								pSql = "select tid,tagnm,reg,tp,sc,un,rw,ae,cm,ts from DIAE_tag where tid = " + dataTable.Rows[num20]["tid"].ToString() + " and kid=" + Common._Addquotation(text121);
								dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								pSql = "select tagnm from DIAE_tag where tid= " + Common._Addquotation(dataTable2.Rows[0]["reg"].ToString()) + " and kid=" + Common._Addquotation(text121);
								text165 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2).ToString();
								text164 = dataTable2.Rows[0]["tp"].ToString().Substring(0, 1).ToLower() + "e";
								text116 = ADODBInterface.GetData(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("select " + text164 + " from  alm where tid= " + Common._Addquotation(dataTable2.Rows[0]["tid"].ToString()) + " and kid=" + Common._Addquotation(text121) + " limit 1") : ("select top 1 " + text164 + " from  DIAE_alm where tid= " + Common._Addquotation(dataTable2.Rows[0]["tid"].ToString()) + " and kid=" + Common._Addquotation(text121)), pConnStr: ConnectionStringConfig, pError: out pError2).ToString();
								if (dataTable2.Rows.Count > 0)
								{
									DataRow dataRow = dataTable15.NewRow();
									dataRow["getpage"] = num17;
									dataRow["tid"] = dataTable2.Rows[0]["tid"].ToString();
									dataRow["stid"] = text165;
									dataRow["tagnm"] = dataTable2.Rows[0]["tagnm"].ToString();
									dataRow["reg"] = dataTable2.Rows[0]["reg"].ToString();
									dataRow["tp"] = dataTable2.Rows[0]["tp"].ToString();
									dataRow["sc"] = dataTable2.Rows[0]["sc"].ToString();
									dataRow["un"] = dataTable2.Rows[0]["un"].ToString();
									dataRow["rw"] = dataTable2.Rows[0]["rw"].ToString();
									dataRow["ae"] = text116;
									dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
									dataRow["dc"] = text158;
									dataRow["rlt"] = "---";
									dataRow["ts"] = "---";
									dataTable15.Rows.Add(dataRow);
								}
							}
						}
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "getdata_ems":
					if (!int.TryParse(text45, out result6))
					{
						throw new Exception("invalid parameter itid");
					}
					pSql = "select itid,itadr,cm,(select tnm from DIAE_tl where DIAE_tl.tbid =(select tbid from DIAE_tag where to_char(DIAE_tag.tid,'FM999999')=DIAE_itnl.tfid and kid=" + Common._Addquotation(text121) + ") and kid=" + Common._Addquotation(text121) + ") as tnm ,(select tagnm from DIAE_tag where to_char(DIAE_tag.tid,'FM999999')=DIAE_itnl.tfid and kid=" + Common._Addquotation(text121) + ") as tagnm from DIAE_itnl where itid=" + text45 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "getlist_dev_shift":
				{
					cfgmodle cfgmodle = new cfgmodle();
					IList<cfgmodle> list2 = new List<cfgmodle>();
					num16 = Convert.ToInt16(text50);
					num17 = 0;
					if (num16 >= 0)
					{
						val7 = new DIAE_TAGQbeModel();
						val7.Tag_Eqid = Convert.ToInt16(text46);
						val7.Tag_It = "3";
						val7.Tag_Del = "0";
						val7.Tag_Kid = text121;
						((GenericQbeModel)val7).OrderBy = "tagnm";
						IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val7, out pTotal);
						if (collectionby != null)
						{
							DIAE_EQMapModel val25 = DIAE_eqSQLRepository.GetObject(Convert.ToInt16(text46));
							string text158 = val25.Eq_Dc;
							num17 = dataTable.Rows.Count / num2;
							if (pTotal % num2 > 0)
							{
								num17++;
							}
							if (num16 > num17)
							{
								num16 = num17;
							}
							string stid = "";
							foreach (DIAE_TAGMapModel item12 in collectionby)
							{
								cfgmodle = new cfgmodle();
								DIAE_TAGMapModel val26 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(item12.Tag_Reg), item12.Tag_Kid);
								if (val26 != null)
								{
									stid = val26.Tag_Name;
								}
								cfgmodle.ae = item12.Tag_Ae;
								cfgmodle.cm = item12.Tag_Desc;
								cfgmodle.dc = text158;
								cfgmodle.reg = item12.Tag_Reg;
								cfgmodle.rlt = "---";
								cfgmodle.ts = "---";
								cfgmodle.rw = item12.Tag_Rw;
								cfgmodle.sc = item12.Tag_Decimal;
								cfgmodle.tagnm = item12.Tag_Name;
								cfgmodle.tid = item12.Tag_id;
								cfgmodle.un = item12.Tag_Unit;
								cfgmodle.tp = item12.Tag_Tp;
								cfgmodle.getpage = num17;
								cfgmodle.tagnm = item12.Tag_Name;
								cfgmodle.stid = stid;
								list2.Add(cfgmodle);
							}
						}
					}
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(list2.AsEnumerable()));
					break;
				}
				case "GetTagEQList":
					pSql = " select eid as value,eqnm as text from DIAE_eq where eid in(select distinct eid from DIAE_tag where del<>'1' and kid=" + Common._Addquotation(text121) + ") and del<>'1' order by text";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					dataTable.Dispose();
					break;
				case "getdata":
					break;
				case "get_ems_from":
					break;
				case "getlist_ems":
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("getpage", typeof(string));
					dataTable15.Columns.Add("itid", typeof(string));
					dataTable15.Columns.Add("src", typeof(string));
					dataTable15.Columns.Add("dev", typeof(string));
					dataTable15.Columns.Add("tagnm", typeof(string));
					dataTable15.Columns.Add("itadr", typeof(string));
					dataTable15.Columns.Add("cm", typeof(string));
					num16 = Convert.ToInt32(text50);
					num17 = 0;
					pSql = "select itid from DIAE_itnl where del='0' and kid=" + Common._Addquotation(text121) + " order by itid";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable.Rows.Count > 0)
					{
						num17 = dataTable.Rows.Count / num2;
						if (dataTable.Rows.Count % num2 > 0)
						{
							num17++;
						}
						if (num16 > num17)
						{
							num16 = num17;
						}
						int num24 = (num16 - 1) * num2;
						int num25 = 0;
						num25 = ((num16 * num2 <= dataTable.Rows.Count) ? (num16 * num2) : dataTable.Rows.Count);
						for (int num26 = num24; num26 < num25; num26++)
						{
							pSql = "select itid,tfid,itadr,cm,(select tp from DIAE_tag where tid=itnl.tfid) as tp from DIAE_itnl itnl where itid=" + Common._Addquotation(dataTable.Rows[num26]["itid"].ToString()) + " and kid=" + Common._Addquotation(text121);
							dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							if (dataTable2.Rows.Count <= 0)
							{
								continue;
							}
							if (!(dataTable2.Rows[0]["tp"].ToString().ToUpper() == "SCRIPT") && !(dataTable2.Rows[0]["tp"].ToString().ToUpper() == "WEATHER") && !(dataTable2.Rows[0]["tp"].ToString().ToUpper() == "DEMAND"))
							{
								pSql = "select tagnm,(select eqnm from DIAE_eq where DIAE_eq.eid=DIAE_tag.eid and kid=" + Common._Addquotation(text121) + ") as eqnm from DIAE_tag where tid=" + Common._Addquotation(dataTable2.Rows[0]["tfid"].ToString()) + " and kid=" + Common._Addquotation(text121);
								dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable3.Rows.Count > 0)
								{
									DataRow dataRow = dataTable15.NewRow();
									dataRow["getpage"] = num17;
									dataRow["itid"] = dataTable2.Rows[0]["itid"].ToString();
									dataRow["src"] = "tag";
									dataRow["dev"] = dataTable3.Rows[0]["eqnm"].ToString();
									dataRow["tagnm"] = dataTable3.Rows[0]["tagnm"].ToString();
									dataRow["itadr"] = dataTable2.Rows[0]["itadr"].ToString();
									dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
									dataTable15.Rows.Add(dataRow);
								}
							}
							else
							{
								pSql = "select tagnm,(select name from DIAE_hierarchy hier where hier.hier_id=tag.hier_id and kid=" + Common._Addquotation(text121) + ") as hier_name from DIAE_tag tag where tid=" + Common._Addquotation(dataTable2.Rows[0]["tfid"].ToString()) + " and del='0' and kid=" + Common._Addquotation(text121);
								dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable3.Rows.Count > 0)
								{
									DataRow dataRow = dataTable15.NewRow();
									dataRow["getpage"] = num17;
									dataRow["itid"] = dataTable2.Rows[0]["itid"].ToString();
									dataRow["src"] = "script";
									dataRow["dev"] = dataTable3.Rows[0]["hier_name"].ToString();
									dataRow["tagnm"] = dataTable3.Rows[0]["tagnm"].ToString();
									dataRow["itadr"] = dataTable2.Rows[0]["itadr"].ToString();
									dataRow["cm"] = dataTable2.Rows[0]["cm"].ToString();
									dataTable15.Rows.Add(dataRow);
								}
							}
						}
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				case "getlist_Filter_val":
				{
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("dc", typeof(string));
					dataTable15.Columns.Add("ts", typeof(string));
					dataTable15.Columns.Add("tid", typeof(string));
					dataTable15.Columns.Add("rlt", typeof(string));
					num16 = Convert.ToInt16(text50);
					num17 = 0;
					string text167 = "";
					string text168 = "";
					string text169 = "";
					string text170 = "";
					string text171 = "---";
					string text172 = "";
					string text173 = "0";
					string text174 = "";
					if (text56 == "Energy" || text56 == "Visual")
					{
						text173 = "1";
					}
					if (text56 == "Shift")
					{
						text173 = "3";
					}
					if (num16 >= 0)
					{
						pSql = "select tid,tp,reg,sc,it,(select tp from DIAE_eq where DIAE_eq.eid=DIAE_tag.eid) as eqtp,(select dc from DIAE_eq where DIAE_eq.eid=DIAE_tag.eid) as dc from DIAE_tag where (del='0' or del='') and kid=" + Common._Addquotation(text121) + " and (tp not in ('SCRIPT', 'DEMAND', 'WEATHER')) and  (" + text51 + " LIKE '%" + text52 + "%') order by tagnm,tid";
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable.Rows.Count > 0)
						{
							num17 = dataTable.Rows.Count / num2;
							if (dataTable.Rows.Count % num2 > 0)
							{
								num17++;
							}
							if (num16 > num17)
							{
								num16 = num17;
							}
							int num21 = (num16 - 1) * num2;
							int num22 = 0;
							num22 = ((num16 * num2 <= dataTable.Rows.Count) ? (num16 * num2) : dataTable.Rows.Count);
							for (int num23 = num21; num23 < num22; num23++)
							{
								text173 = dataTable.Rows[num23]["it"].ToString();
								text174 = dataTable.Rows[num23]["eqtp"].ToString();
								text168 = ((!(text168 == "")) ? (text168 + "/" + dataTable.Rows[num23]["tid"].ToString()) : dataTable.Rows[num23]["tid"].ToString());
								string text175 = dataTable.Rows[num23]["dc"].ToString();
								switch (text173)
								{
								case "0":
									pSql = ((!(dataTable.Rows[num23]["eqtp"].ToString() == "DIALDev") || !(dataTable.Rows[num23]["tp"].ToString() == "STRING")) ? ("select  result,ts from  DIAE_rlt where tid=" + dataTable.Rows[num23]["tid"].ToString()) : ("select  msg as result,ts from  DIAE_msg where tid=" + dataTable.Rows[num23]["tid"].ToString()));
									break;
								case "1":
									if (dataTable.Rows[0]["tp"].ToString() == "Visual")
									{
										DIAE_TAGMapModel val20 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(dataTable.Rows[num23]["reg"].ToString()), text121);
										string text176 = "";
										if (val20 != null)
										{
											text176 = val20.Tag_Tp;
											DIAE_EQMapModel val21 = DIAE_eqSQLRepository.GetObject(val20.Tag_Eqid);
											text175 = val21.Eq_Dc;
										}
										switch (text176)
										{
										default:
											pSql = "select  result,ts from  DIAE_rlt where tid=" + val20.Tag_id;
											break;
										case "PEAK":
										case "OFF-PEAK":
										case "FLAT":
											pSql = "select  result,ts from  DIAE_rlt_m where tid=" + val20.Tag_id;
											break;
										}
									}
									else
									{
										pSql = "select  result,ts from  DIAE_rlt_m where tid=" + dataTable.Rows[num23]["tid"].ToString();
									}
									break;
								case "3":
									pSql = "select  result,ts from DIAE_rlt_h where tid =" + dataTable.Rows[num23]["tid"].ToString();
									break;
								default:
									pSql = "select  result,ts from DIAE_rlt where tid =" + dataTable.Rows[num23]["tid"].ToString();
									break;
								}
								text172 = ((!(text172 == "")) ? (text172 + "/" + text175) : text175);
								dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable3.Rows.Count > 0)
								{
									if (text174 == "DIALDev" && dataTable.Rows[num23]["tp"].ToString() == "STRING")
									{
										text170 = dataTable3.Rows[0]["result"].ToString();
										text171 = dataTable3.Rows[0]["ts"].ToString();
									}
									else if (!double.TryParse(dataTable3.Rows[0]["result"].ToString(), out result17))
									{
										text170 = "---";
										text171 = "---";
									}
									else
									{
										text170 = result17.ToString("N" + dataTable.Rows[num23]["sc"].ToString());
										text171 = dataTable3.Rows[0]["ts"].ToString();
									}
								}
								else
								{
									text170 = "---";
								}
								text167 = ((!(text167 == "")) ? (text167 + "||" + text170) : text170);
								text169 = ((!(text169 == "")) ? (text169 + ";" + text171) : text171);
							}
						}
						else
						{
							num17 = 0;
						}
						DataRow dataRow = dataTable15.NewRow();
						dataRow["dc"] = text172;
						dataRow["ts"] = text169;
						dataRow["tid"] = text168;
						dataRow["rlt"] = text167;
						dataTable15.Rows.Add(dataRow);
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "GetFBList":
					if (!string.IsNullOrEmpty(text49) && !int.TryParse(text49, out result4))
					{
						throw new Exception("invalid parameter EID");
					}
					pSql = "select tid as value,tagnm as text from DIAE_tag where del <>'1' and (tp='SCRIPT' or tp='DEMAND' or tp='WEATHER') and hier_id =" + Convert.ToInt32(text49) + " order by text ";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					dataTable.Dispose();
					break;
				case "edit_com":
				{
					if (!int.TryParse(text48, out result5))
					{
						throw new Exception("tag Id is not invalid");
					}
					dataTable15.Columns.Clear();
					dataTable15.Columns.Add("mTID", typeof(string));
					dataTable15.Columns.Add("mEID", typeof(string));
					dataTable15.Columns.Add("mTagNM", typeof(string));
					dataTable15.Columns.Add("mcom_addr", typeof(string));
					dataTable15.Columns.Add("mTP", typeof(string));
					dataTable15.Columns.Add("mSC", typeof(string));
					dataTable15.Columns.Add("mUN", typeof(string));
					dataTable15.Columns.Add("mRW", typeof(string));
					dataTable15.Columns.Add("mSH", typeof(string));
					dataTable15.Columns.Add("mSU", typeof(string));
					dataTable15.Columns.Add("mIUID", typeof(string));
					dataTable15.Columns.Add("mAE", typeof(string));
					dataTable15.Columns.Add("mRE", typeof(string));
					dataTable15.Columns.Add("mHHE", typeof(string));
					dataTable15.Columns.Add("mHHV", typeof(string));
					dataTable15.Columns.Add("mHHC", typeof(string));
					dataTable15.Columns.Add("mHE", typeof(string));
					dataTable15.Columns.Add("mHV", typeof(string));
					dataTable15.Columns.Add("mHC", typeof(string));
					dataTable15.Columns.Add("mLE", typeof(string));
					dataTable15.Columns.Add("mLV", typeof(string));
					dataTable15.Columns.Add("mLC", typeof(string));
					dataTable15.Columns.Add("mLLE", typeof(string));
					dataTable15.Columns.Add("mLLV", typeof(string));
					dataTable15.Columns.Add("mLLC", typeof(string));
					dataTable15.Columns.Add("mPI", typeof(string));
					dataTable15.Columns.Add("mHPV", typeof(string));
					dataTable15.Columns.Add("mHPVV", typeof(string));
					dataTable15.Columns.Add("mHPVC", typeof(string));
					dataTable15.Columns.Add("mLPV", typeof(string));
					dataTable15.Columns.Add("mLPVV", typeof(string));
					dataTable15.Columns.Add("mLPVC", typeof(string));
					dataTable15.Columns.Add("mEE", typeof(string));
					dataTable15.Columns.Add("mEEMD", typeof(string));
					dataTable15.Columns.Add("mCM", typeof(string));
					dataTable15.Columns.Add("mScale", typeof(string));
					dataTable15.Columns.Add("mOffset", typeof(string));
					dataTable15.Columns.Add("mPG", typeof(string));
					dataTable15.Columns.Add("tagtp", typeof(string));
					dataTable15.Columns.Add("hier_id", typeof(string));
					dataTable15.Columns.Add("DIACloudTagId", typeof(string));
					dataTable15.Columns.Add("abbreviation", typeof(string));
					dataTable15.Columns.Add("AFDD", typeof(string));
					dataTable15.Columns.Add("AFDDClassfication", typeof(string));
					dataTable15.Columns.Add("AFDDAbnormal", typeof(string));
					dataTable15.Columns.Add("AFDDSuggestion", typeof(string));
					dataTable15.Columns.Add("md", typeof(string));
					string value5 = "0";
					string value6 = "";
					val6 = DIAE_tagSQLRepository.GetObject(result5);
					if (val6 != null)
					{
						bool flag = false;
						if (val6.tp == "Visual")
						{
							flag = true;
							int result18 = 0;
							int.TryParse(val6.reg, out result18);
							value6 = val6.un;
							val6 = DIAE_tagSQLRepository.GetObject(result18);
							DIAE_EQMapModel val22 = DIAE_eqSQLRepository.GetObject(val6.eid);
							value5 = val22.Eq_Pgid.ToString();
						}
						DataRow dataRow = dataTable15.NewRow();
						dataRow["mTID"] = val6.tid;
						dataRow["mEID"] = val6.eid;
						dataRow["mTagNM"] = val6.tagnm;
						dataRow["mcom_addr"] = val6.reg;
						dataRow["mTP"] = val6.tp;
						dataRow["mSC"] = val6.sc;
						dataRow["mUN"] = val6.un;
						dataRow["mRW"] = val6.rw;
						dataRow["mSH"] = val6.search;
						dataRow["mSU"] = val6.su;
						dataRow["mIUID"] = val6.iuid;
						dataRow["mRE"] = val6.re;
						dataRow["mPG"] = value5;
						dataRow["mAE"] = val6.ae;
						dataRow["tagtp"] = value6;
						dataRow["hier_id"] = ((!val6.hier_id.HasValue) ? new short?(0) : val6.hier_id);
						dataRow["abbreviation"] = val6.abbreviation;
						dataRow["DIACloudTagId"] = val6.DIACloudTagId;
						dataRow["AFDD"] = val6.AFDD;
						dataRow["AFDDClassfication"] = ((val6.AFDDClassfication == null) ? "" : val6.AFDDClassfication.Replace("<br/>", "\n"));
						dataRow["AFDDAbnormal"] = ((val6.AFDDAbnormal == null) ? "" : val6.AFDDAbnormal.Replace("<br/>", "\n"));
						dataRow["AFDDSuggestion"] = ((val6.AFDDSuggestion == null) ? "" : val6.AFDDSuggestion.Replace("<br/>", "\n"));
						dataRow["mCM"] = val6.cm;
						DIAE_EQMapModel val23 = DIAE_eqSQLRepository.GetObject(val6.eid);
						dataRow["md"] = ((val23 != null) ? val23.md : "");
						DIAE_alm val24 = DIAE_almSQLRepository.GetObject(result5, text121);
						if (val24 != null)
						{
							dataRow["mHHE"] = val24.hhe;
							dataRow["mHHV"] = val24.hhv;
							dataRow["mHHC"] = val24.hhc;
							dataRow["mHE"] = val24.he;
							dataRow["mHV"] = val24.hv;
							dataRow["mHC"] = val24.hc;
							dataRow["mLE"] = val24.le;
							dataRow["mLV"] = val24.lv;
							dataRow["mLC"] = val24.lc;
							dataRow["mLLE"] = val24.lle;
							dataRow["mLLV"] = val24.llv;
							dataRow["mLLC"] = val24.llc;
							dataRow["mPI"] = val24.pi;
							dataRow["mHPV"] = val24.hpe;
							dataRow["mHPVV"] = val24.hpv;
							dataRow["mHPVC"] = val24.hpc;
							dataRow["mLPV"] = val24.lpe;
							dataRow["mLPVV"] = val24.lpv;
							dataRow["mLPVC"] = val24.lpc;
							dataRow["mEE"] = val24.ee;
							dataRow["mEEMD"] = val24.eemd;
						}
						else
						{
							dataRow["mHHE"] = "0";
							dataRow["mHHV"] = "";
							dataRow["mHHC"] = "";
							dataRow["mHE"] = "0";
							dataRow["mHV"] = "";
							dataRow["mHC"] = "";
							dataRow["mLE"] = "0";
							dataRow["mLV"] = "";
							dataRow["mLC"] = "";
							dataRow["mLLE"] = "0";
							dataRow["mLLV"] = "";
							dataRow["mLLC"] = "";
							dataRow["mPI"] = "";
							dataRow["mHPV"] = "0";
							dataRow["mHPVV"] = "";
							dataRow["mHPVC"] = "";
							dataRow["mLPV"] = "0";
							dataRow["mLPVV"] = "";
							dataRow["mLPVC"] = "";
							dataRow["mEE"] = "0";
							dataRow["mEEMD"] = "";
						}
						if (flag)
						{
							dataRow["mScale"] = "1";
						}
						else
						{
							dataRow["mScale"] = val6.scale.ToString("0.##########");
						}
						if (flag)
						{
							dataRow["mOffset"] = "0";
						}
						else
						{
							dataRow["mOffset"] = val6.offset;
						}
						dataTable15.Rows.Add(dataRow);
					}
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable15, (Formatting)1));
					break;
				}
				case "getlist_dev_connectionstatus":
				{
					list = new List<MappingListMapModel>();
					val2 = new MappingListMapModel();
					DIAE_TAGQbeModel val19 = new DIAE_TAGQbeModel();
					if (text46 == "")
					{
						context.Response.Write(DataHandlerCommon.ConvertToJsonString(list));
						break;
					}
					val19.Tag_It = "4";
					val19.Tag_Eqid = Convert.ToInt32(text46);
					((GenericQbeModel)val19).OrderBy = "tagnm";
					IEnumerable<DIAE_devicetagMapModel> deviceTagCollection = DIAE_tagSQLRepository.GetDeviceTagCollection(val19);
					if (deviceTagCollection != null)
					{
						string text158 = "0";
						num17 = deviceTagCollection.Count() / num2;
						if (deviceTagCollection.Count() % num2 > 0)
						{
							num17++;
						}
						if (num16 > num17)
						{
							num16 = num17;
						}
						if (num16 * num2 > dataTable.Rows.Count)
						{
							_ = dataTable.Rows.Count;
						}
						IEnumerable<DIAE_devicetagMapModel> enumerable = deviceTagCollection.Select((DIAE_devicetagMapModel a) => a).Skip((num16 - 1) * num2).Take(num2);
						foreach (DIAE_devicetagMapModel item13 in enumerable)
						{
							val2 = new MappingListMapModel();
							val2.getpage = num17.ToString();
							val2.tid = item13.tid.ToString();
							val2.tagnm = item13.tagnm;
							val2.reg = item13.reg;
							val2.tp = item13.tp;
							val2.sc = item13.sc.ToString();
							val2.un = item13.un.ToString();
							val2.rw = item13.rw.ToString();
							val2.ae = item13.ae.ToString();
							val2.cm = item13.cm.ToString();
							list.Add(val2);
						}
					}
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(list));
					break;
				}
				}
				break;
			}
			case "DEL_Conn":
			{
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("Page is invalid");
				}
				string[] array8 = text43.Split('_');
				string[] array9 = text42.Split('_');
				new DataTable();
				string text125 = "";
				string text126 = "";
				text125 = ((array8[0].ToString().Length < 5) ? array8[0].ToString() : ((!(array8[0].ToString().Substring(0, 5) == "Meter")) ? array8[0].ToString() : "Meter"));
				pSql = "Select tbid from DIAE_tl where tnm = 'DIAE_energy' and kid=" + Common._Addquotation(text121);
				text126 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				pSql = "select eid from DIAE_eq where md = 'ICS' and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
				text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
				if (!(text42 != "") || !(text43 != ""))
				{
					break;
				}
				switch (text125)
				{
				default:
				{
					pSql = "select pt,rt,md,eid,tp,tpt from DIAE_eq where hid =N" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					DataTable dataTable9 = new DataTable();
					dataTable9 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					string text135 = dataTable9.Rows[0]["pt"].ToString().Substring(dataTable9.Rows[0]["pt"].ToString().IndexOf(";") + 1);
					string text136 = dataTable9.Rows[0]["pt"].ToString().Substring(dataTable9.Rows[0]["pt"].ToString().LastIndexOf(";") + 1);
					string text137 = dataTable9.Rows[0]["rt"].ToString();
					string text138 = dataTable9.Rows[0]["tp"].ToString();
					switch (array9[0])
					{
					case "CHZigbee":
					case "LAN":
					{
						text118 = Common._Addquotation("9999;" + text135);
						pSql = "Update DIAE_eq set pt=" + text118 + ",cid=0,rt='' ,ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "Update DIAE_sts set eq='1'";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						context.Response.Write(dataTable9.Rows[0]["md"].ToString().Substring(0, 3));
						if (dataTable9.Rows[0]["md"].ToString().Substring(0, 3) == "IFD")
						{
							pSql = "Update DIAE_eq set pt='9999' + SUBSTRING(pt, CHARINDEX(';', pt), LEN(pt)),ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where rt =" + Common._Addquotation(dataTable9.Rows[0]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
						break;
					}
					case "Wire":
					case "Series":
					{
						switch (text125)
						{
						default:
							text118 = Common._Addquotation("9999;" + text135);
							break;
						case "DVP":
						case "HMI":
						case "AH500":
						case "VFD":
						case "APF":
						case "Modbus":
						case "OPCC":
						case "Visual":
							text118 = Common._Addquotation("9999;" + dataTable9.Rows[0]["tpt"].ToString() + ";" + text136);
							break;
						case "ZigBee":
						case "IFD":
							text118 = Common._Addquotation("9999;;;" + text136);
							break;
						case "Meter":
						case "O2":
						case "CO2":
						case "Temperature":
						case "Humidity":
						case "EC":
						case "PH":
						case "Wind":
						case "Lux":
						case "Pa":
						case "Pressure":
						case "Distance":
							text118 = Common._Addquotation("9999;" + text136);
							break;
						case "Light":
						case "Fan":
						case "Valve":
							text118 = "9999";
							break;
						}
						pSql = "Update DIAE_eq set cid=0,rt='',pt=" + text118 + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid =" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "Update DIAE_sts set eq='1'";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						break;
					}
					}
					string text139 = "N";
					string text140 = text137;
					while (text139 == "N")
					{
						if (!(text116 == text140) && !(text140 == "0") && !(text140 == ""))
						{
							pSql = "Select distinct tl from DIAE_eq where rt = " + Common._Addquotation(text140) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							DataTable dataTable8 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							pSql = "select tp from DIAE_eq where eid =(select hr from DIAE_ch where hid=" + Common._Addquotation(text42) + " and pgid=" + text50 + " and kid=" + Common._Addquotation(text121) + " and del='0') and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							text138 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
							string text141 = "";
							string text142 = "";
							string text143 = "";
							if (text138 == "PLC" || text138 == "HMI")
							{
								pSql = "select tbid from DIAE_tl where tnm = 'DIAE_others' and kid=" + Common._Addquotation(text121);
								text143 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
								text141 = text143 + ";" + text126 + ";";
							}
							for (int m = 0; m <= dataTable8.Rows.Count - 1; m++)
							{
								if (dataTable8.Rows[m]["TL"].ToString() != "")
								{
									text141 = text141 + dataTable8.Rows[m]["TL"].ToString() + ";";
								}
							}
							if (text141 != "")
							{
								text141 = text141.Substring(0, text141.LastIndexOf(";"));
								string[] source2 = Regex.Split(text141, ";");
								foreach (string item14 in source2.Distinct())
								{
									text142 = text142 + item14 + ";";
								}
								text142 = text142.Substring(0, text142.LastIndexOf(";"));
							}
							pSql = "Update DIAE_eq set tl =" + Common._Addquotation(text142) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid = " + Common._Addquotation(text140) + " and kid=" + Common._Addquotation(text121);
							int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							pSql = "Update DIAE_sts set eq='1'";
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							pSql = "Select rt from DIAE_eq where eid = " + Common._Addquotation(text140) + " and kid=" + Common._Addquotation(text121);
							text140 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						}
						else
						{
							text139 = "Y";
						}
					}
					break;
				}
				case "LAN":
				case "Series":
				case "CHZigbee":
				case "Wire":
				case "iENLink":
				{
					pSql = "Update DIAE_ch set hr=0 ,ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid = " + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Select cid from DIAE_ch where hid =" + Common._Addquotation(text43) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					string data = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					pSql = "Select eid,pt,md,tp from DIAE_eq where hid =" + Common._Addquotation(text42) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					DataTable dataTable6 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					string text127 = dataTable6.Rows[0]["eid"].ToString();
					string text128 = dataTable6.Rows[0]["tp"].ToString();
					string text129 = dataTable6.Rows[0]["pt"].ToString().Substring(0, dataTable6.Rows[0]["pt"].ToString().IndexOf(";"));
					if (dataTable6.Rows[0]["md"].ToString() == "ICS")
					{
						pSql = "select eid,pt from DIAE_eq where cid = " + Common._Addquotation(data) + " and substring(hid,1,3)='IFD'  and del='0' and kid=" + Common._Addquotation(text121);
						DataTable dataTable7 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable7.Rows.Count > 0)
						{
							for (int k = 0; k <= dataTable7.Rows.Count - 1; k++)
							{
								pSql = "Update DIAE_eq set pt='9999' + SUBSTRING(pt, CHARINDEX(';', pt), LEN(pt)),ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where rt =" + Common._Addquotation(dataTable7.Rows[k]["eid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
						}
					}
					pSql = "Update DIAE_eq set pt='9999' + SUBSTRING(pt, CHARINDEX(';', pt), LEN(pt)),rt='',ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where cid =" + Common._Addquotation(data) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_sts set eq='1'";
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					string text130 = "N";
					string text131 = text127;
					while (text130 == "N")
					{
						if (!(text116 == text131) && !(text131 == "0") && !(text131 == ""))
						{
							pSql = "Select distinct tl from DIAE_eq where rt = " + Common._Addquotation(text131) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							DataTable dataTable8 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							string text132 = "";
							string text133 = "";
							string text134 = "";
							if (text128 == "PLC" || text128 == "HMI")
							{
								pSql = "select tbid from DIAE_tl where tnm = 'DIAE_others' and kid=" + Common._Addquotation(text121);
								text134 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
								text132 = text134 + ";" + text126 + ";";
							}
							for (int l = 0; l <= dataTable8.Rows.Count - 1; l++)
							{
								if (dataTable8.Rows[l]["TL"].ToString() != "")
								{
									text132 = text132 + dataTable8.Rows[l]["TL"].ToString() + ";";
								}
							}
							if (text132 != "")
							{
								text132 = text132.Substring(0, text132.LastIndexOf(";"));
								string[] source = Regex.Split(text132, ";");
								foreach (string item15 in source.Distinct())
								{
									text133 = text133 + item15 + ";";
								}
								text133 = text133.Substring(0, text133.LastIndexOf(";"));
							}
							pSql = "Update DIAE_eq set tl =" + Common._Addquotation(text133) + ",TS =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where EID = " + Common._Addquotation(text131) + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							pSql = "Select rt from DIAE_eq where eid = " + Common._Addquotation(text131) + " and kid=" + Common._Addquotation(text121);
							text131 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						}
						else
						{
							text130 = "Y";
						}
					}
					break;
				}
				}
				break;
			}
			case "GetSelEQ_List":
			{
				if (!int.TryParse(text50, out result6))
				{
					throw new Exception("Page is invalid");
				}
				DataTable dataTable5 = new DataTable();
				dataTable5.Columns.Clear();
				dataTable5.Columns.Add("key", typeof(string));
				dataTable5.Columns.Add("title", typeof(string));
				dataTable5.Columns.Add("tp", typeof(string));
				dataTable5.Columns.Add("tooltip", typeof(string));
				dataTable5.Columns.Add("isFolder", typeof(bool));
				dataTable5.Columns.Add("isDevice", typeof(bool));
				dataTable5.Columns.Add("isLazy", typeof(bool));
				dataTable5.Columns.Add("icon", typeof(string));
				string text123 = "select eid from DIAE_eq where pgid=" + Common._Addquotation(text50) + " and (tp='ICS' or tp='Router') and del='0' and kid=" + Common._Addquotation(text121);
				pSql = "select eid,eqnm,tp,fc,md from DIAE_eq where pgid=" + Common._Addquotation(text50) + " and (rt in (" + text123 + ")) and del='0' and tp<>'ICS' and tp<>'Router' and tp<>'Visual' and kid=" + Common._Addquotation(text121);
				dataTable3 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				if (dataTable3.Rows.Count > 0)
				{
					for (int i = 0; i <= dataTable3.Rows.Count - 1; i++)
					{
						DataRow dataRow = dataTable5.NewRow();
						dataRow["key"] = "eq_" + dataTable3.Rows[i]["eid"].ToString();
						if (dataTable3.Rows[i]["tp"].ToString() == "Visual")
						{
							dataRow["title"] = "<font color='red'>" + dataTable3.Rows[i]["eqnm"].ToString() + "</font>";
						}
						else
						{
							dataRow["title"] = dataTable3.Rows[i]["eqnm"].ToString();
						}
						dataRow["tp"] = dataTable3.Rows[i]["tp"].ToString();
						dataRow["tooltip"] = dataTable3.Rows[i]["tp"].ToString();
						dataRow["isFolder"] = false;
						dataRow["isDevice"] = true;
						dataRow["isLazy"] = false;
						dataRow["icon"] = "icon16k_arrow_e.png";
						dataTable5.Rows.Add(dataRow);
					}
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable5, (Formatting)1));
				break;
			}
			case "GetCHName":
				context.Response.Write(JsonConvert.SerializeObject((object)Common._GetCHName()));
				break;
			case "get_db_table":
				if (!int.TryParse(text46, out result4))
				{
					context.Response.StatusCode = 404;
					context.Response.Write("L1 is invalid");
					context.Response.End();
				}
				val4 = DIAE_eqSQLRepository.GetObject(result4);
				if (val4 != null)
				{
					string[] array6 = val4.pt.ToString().Split(';');
					string[] array7 = val4.fc.ToString().Split(';');
					text120 = "Data Source=" + array7[1] + ((array7[2] == "") ? "" : ("," + array7[2])) + ";Initial Catalog=" + val4.md + ";Persist Security Info=True;User ID=" + array6[1] + ";Password=" + array6[2] + ";";
					pSql = "select table_name from information_schema.tables order by TABLE_NAME";
					try
					{
						using SqlConnection sqlConnection = new SqlConnection(text120);
						IEnumerable<object> pValue2 = SqlMapper.Query((IDbConnection)sqlConnection, pSql, (object)val3, (IDbTransaction)null, true, (int?)null, (CommandType?)null);
						context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue2));
						break;
					}
					catch (Exception ex)
					{
						context.Response.StatusCode = 500;
						context.Response.Write(ex.Message);
						break;
					}
				}
				context.Response.StatusCode = 404;
				context.Response.Write("no data");
				break;
			case "diaset_m":
			{
				string text236 = "";
				int num49 = 0;
				int num50 = 1;
				switch (text18)
				{
				case "diaset_HMI":
					if (m_chk() == "0")
					{
						string temp4 = "9999;" + text20 + ";" + text21 + ";" + text36;
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,tpt,fc,md,tp,rt,search,cm,hid,ct,cl,tx,ty,tl,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation(temp4) + ",N" + Common._Addquotation(text20 + ";" + text21) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N'HMI',''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + "," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'','0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_DIACloud":
				{
					DIAE_EQQbeModel val40 = new DIAE_EQQbeModel();
					val40.hid = text;
					val40.pgid = Convert.ToInt16(text50);
					IEnumerable<DIAE_eq> collectionby8 = DIAE_eqSQLRepository.GetCollectionby(val40);
					if (m_chk() == "0" && collectionby8.Count() == 0)
					{
						val9 = new DIACloudConfigMapModel();
						val9.Account = account;
						val9.Password = password;
						val9.port = text21;
						val9.url = text20;
						val9.Mode = mode;
						val9.DXDefault = dXDefault;
						val9.DXList = dXList;
						val9.timeDiff = 150;
						if (collectionby8.Count() == 0)
						{
							val5 = DIAE_chSQLRepository.GetObject(hid, text50);
							val8 = new DIAE_eq();
							val8.cid = ((val5 != null) ? val5.cid : 0);
							val8.eqnm = text19;
							val8.pt = "9999;" + text20 + ";" + text21;
							val8.fc = text33;
							val8.md = text34;
							val8.tp = text24;
							val8.rt = "";
							val8.search = "0";
							val8.cm = text29;
							val8.hid = text;
							val8.ct = Convert.ToInt32(text3);
							val8.cl = Convert.ToInt32(text4);
							val8.tx = Convert.ToInt32(text6);
							val8.ty = Convert.ToInt32(text7);
							val8.dc = "0";
							val8.del = "0";
							val8.pgid = Convert.ToInt32(text50);
							val8.kid = text121;
							val8.ts = DateTime.Now;
							val8.reserve1 = DataHandlerCommon.ConvertToJsonString(val9);
							val = DIAE_eqSQLRepository.Create(val8);
						}
					}
					break;
				}
				case "diaset_m_MeterWifi":
				{
					val5 = DIAE_chSQLRepository.GetObject(hid, text50);
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",cid=" + ((val5 != null) ? val5.cid : 0) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text36) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_Wire":
				{
					pSql = "Update DIAE_ch set chnm=N" + Common._Addquotation(text19) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "MP_Del":
					if (text38 == "DIAE_tag")
					{
						int num4;
						if (text40 == "0")
						{
							pSql = "Select tid from DIAE_tag where reg = " + Common._Addquotation(text37) + " and it='1' and del='0' and kid=" + Common._Addquotation(text121) + " order by tid";
							dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							for (int num55 = 0; num55 <= dataTable.Rows.Count - 1; num55++)
							{
								pSql = "update DIAE_tag set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tid=" + dataTable.Rows[num55]["tid"].ToString() + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								pSql = "update DIAE_itnl set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tfid =" + Common._Addquotation(dataTable.Rows[num55]["tid"].ToString()) + " and kid=" + Common._Addquotation(text121);
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								del_alm(Convert.ToInt32(dataTable.Rows[num55]["tid"].ToString()), text121);
							}
						}
						pSql = "update DIAE_tag set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where " + text39 + "=" + text37 + " and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_itnl set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tfid =" + Common._Addquotation(text37) + " and kid=" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						del_alm(Convert.ToInt32(text37), text121);
						pSql = ("update DIAE_tcv set del='1' where tid=" + text37 + " and kid=" + Common._Addquotation(text121)) ?? "";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_sts set tag='1',itnl='1',gp='1',tcv='1' where del='0'";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					if (text38 == "DIAE_itnl")
					{
						pSql = "update " + text38 + " set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where " + text39 + "=" + text37 + " and kid=" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_sts set itnl='1' where del='0'";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_m_DIACloud":
				{
					val5 = DIAE_chSQLRepository.GetObject(hid, text50);
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					val8 = DIAE_eqSQLRepository.GetObjectByHidAndPgid(text, Convert.ToInt32(text50));
					val9 = DataHandlerCommon.ConvertToJsonObject<DIACloudConfigMapModel>(val8.reserve1);
					if (val9 == null)
					{
						val9 = new DIACloudConfigMapModel();
					}
					val9.port = text21;
					val9.url = text20;
					val9.Account = account;
					val9.Password = password;
					val9.DXDefault = dXDefault;
					val9.DXList = dXList;
					val9.Mode = mode;
					val9.timeDiff = ((val9.timeDiff != 0) ? val9.timeDiff : 150);
					val8.eqnm = text19;
					val8.cid = ((val5 != null) ? val5.cid : 0);
					val8.pt = "9999;" + text20 + ";" + text21;
					val8.md = text34;
					val8.cm = text29;
					val8.search = text28;
					val8.reserve1 = DataHandlerCommon.ConvertToJsonString(val9);
					val8.ts = DateTime.Now;
					val = DIAE_eqSQLRepository.Modify(val8);
					break;
				}
				case "diaset_m_LAN":
				{
					pSql = "Update DIAE_ch set chnm=N" + Common._Addquotation(text19) + ",tp=N" + Common._Addquotation(text24) + ",pt=N" + Common._Addquotation("1;" + text20 + ";" + text21) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_LAN":
				{
					pSql = "Insert into DIAE_ch (chnm,tp,pt,cm,hid,hr,ct,cl,tx,ty,leng,del,pgid,kid,ts) Values (N" + Common._Addquotation(text19) + ",N" + Common._Addquotation(text24) + ",N" + Common._Addquotation("1;" + text20 + ";" + text21) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",0," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + "," + Common._Addquotation(text5) + ",'0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_DIALink":
				{
					DIAE_EQQbeModel val40 = new DIAE_EQQbeModel();
					val40.hid = text;
					val40.pgid = Convert.ToInt16(text50);
					IEnumerable<DIAE_eq> collectionby8 = DIAE_eqSQLRepository.GetCollectionby(val40);
					if (m_chk() == "0" && collectionby8.Count() == 0)
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20 + ";" + text21) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N" + Common._Addquotation(text24) + ",''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				}
				case "diaset_m_ICS":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_IFD":
				case "diaset_m_ZigBee":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text36) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_ICS":
				{
					pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,cm,hid,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N'9999;0;0;9999',N'DELTA',N'ICS',N'ICS','',N" + Common._Addquotation(text29) + "," + Common._Addquotation(text) + "," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_IFD":
				{
					pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";9999") + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N'Router','','1',N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + "," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_Distance":
				case "diaset_m_Lux":
				case "diaset_m_Wind":
				case "diaset_m_O2":
				case "diaset_m_Temperature":
				case "diaset_m_EC":
				case "diaset_m_Humidity":
				case "diaset_m_Pressure":
				case "diaset_m_PH":
				case "diaset_m_Pa":
				case "diaset_m_CO2":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation(text36) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "copy_Visual":
				case "copy_IFD":
				case "copy_ZigBee":
					num50 = 1;
					num49 = 0;
					text236 = "";
					text119 = text19;
					while (num50 == 1)
					{
						pSql = "select pgid,pgnm from DIAE_pg where hier_id=(select hier_id from DIAE_pg where pgid=" + Common._Addquotation(text50) + " and tp='cfg' and  kid=" + Common._Addquotation(text121) + ") and tp='cfg' and del='0' and  kid=" + Common._Addquotation(text121);
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						for (int num53 = 0; num53 <= dataTable.Rows.Count - 1; num53++)
						{
							if (!(text113 == "cut") || !(dataTable.Rows[num53]["pgid"].ToString() == text114))
							{
								pSql = "Select eqnm from DIAE_eq where eqnm = N" + Common._Addquotation(text119) + " and pgid = " + Common._Addquotation(dataTable.Rows[num53]["pgid"].ToString()) + " and del='0' and  kid=" + Common._Addquotation(text121);
								dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable2.Rows.Count > 0)
								{
									num49++;
									num50 = 1;
									break;
								}
								num50 = 0;
							}
						}
						if (num50 == 0)
						{
							pSql = "Select eid,eqnm,tp,pt,tpt,fc,md,ct,cl,tx,ty,cm from DIAE_eq where eqnm = N" + Common._Addquotation(text19) + " and pgid=" + Common._Addquotation(text114) + " and del='0' and kid=N" + Common._Addquotation(text121);
							dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							text236 = dataTable.Rows[0]["eid"].ToString();
							num50 = 0;
						}
						else
						{
							text119 = text19 + "-Copy" + num49;
						}
					}
					if (text113 == "cut")
					{
						pSql = "update DIAE_eq set eqnm=N" + Common._Addquotation(text119) + ",hid=N" + Common._Addquotation(text) + ",pgid=" + text50 + ",rt=0,cid=0,tl='',ct=" + Common._Addquotation(dataTable.Rows[0]["ct"].ToString()) + ",cl=" + Common._Addquotation(dataTable.Rows[0]["cl"].ToString()) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid=" + text236 + " and kid=N" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_ch set hr=0,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hr=" + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_eq set rt=0,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where rt=" + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					else
					{
						pSql = "insert into DIAE_eq (eqnm,tp,pt,tpt,fc,md,search,cm,hid,rt,cid,ct,cl,tx,ty,dc,del,pgid,kid,tl,ts) Values (N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(dataTable.Rows[0]["tp"].ToString()) + ",N'9999;;502;0','',N" + Common._Addquotation(dataTable.Rows[0]["fc"].ToString()) + ",N" + Common._Addquotation(dataTable.Rows[0]["md"].ToString()) + ",'1',N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(text) + ",'',0," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["ct"]) + 20).ToString()) + "," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["cl"]) + 20).ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["tx"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["ty"].ToString()) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + ",''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select max(eid) from DIAE_eq where del='0' and kid=N" + Common._Addquotation(text121);
						text236 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					}
					pSql = "Select eid,eqnm,ct,cl,hid from DIAE_eq where eid = " + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				case "diaset_DB":
					if (m_chk() == "0")
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text26 + ";" + text27) + ",N" + Common._Addquotation("MSSQL;" + text20 + ";" + text21) + ",N" + Common._Addquotation(text34) + ",N" + Common._Addquotation(text24) + ",''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_m_DB":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text26 + ";" + text27) + ",fc=N" + Common._Addquotation("MSSQL;" + text20 + ";" + text21) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_QLink":
				{
					DIAE_chQbeModel val36 = new DIAE_chQbeModel();
					val36.hid = text;
					val36.pgid = Convert.ToInt16(text50);
					IEnumerable<DIAE_chMapModel> collectionby5 = DIAE_chSQLRepository.GetCollectionby(val36);
					if (collectionby5.Count() == 0)
					{
						pSql = "Insert into DIAE_ch (chnm,tp,pt,cm,hid,hr,ct,cl,tx,ty,leng,del,pgid,kid,ts) Values (N" + Common._Addquotation(text19) + ",N" + Common._Addquotation(text24) + ",N" + Common._Addquotation("8;" + text20 + ";" + text21) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",0," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + "," + Common._Addquotation(text5) + ",'0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				}
				case "diaset_m_DIALink":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=N" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_ch set chnm=N" + Common._Addquotation(text19 + "_Link") + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=N" + Common._Addquotation("QLink_" + text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "copy_DIACloud":
				{
					text119 = text19;
					DIAE_EQQbeModel val38 = new DIAE_EQQbeModel();
					val38.pgid = Convert.ToInt32(text50);
					val38.eqnm = text119;
					IEnumerable<DIAE_eq> collectionby7 = DIAE_eqSQLRepository.GetCollectionby(val38);
					if (collectionby7 != null)
					{
						text119 = text119 + "_Copy" + (collectionby7.Count() + 1);
					}
					DIAE_eq objectByHidAndPgid2 = DIAE_eqSQLRepository.GetObjectByHidAndPgid(text2, Convert.ToInt32(text114));
					List<DIAE_eq> list4 = new List<DIAE_eq>();
					if (objectByHidAndPgid2 == null)
					{
						break;
					}
					if (text113 == "cut")
					{
						if (text50 != text114)
						{
							MessageModel val39 = DIAE_eqSQLRepository.ModifyCutByEid(Convert.ToInt32(text50), Convert.ToInt32(objectByHidAndPgid2.ct), Convert.ToInt32(objectByHidAndPgid2.cl), text119, objectByHidAndPgid2.eid);
							val39 = DIAE_chSQLRepository.ModifyHrbyHr(objectByHidAndPgid2.eid.ToString());
							val39 = DIAE_eqSQLRepository.ModifyRtByRtPage(objectByHidAndPgid2.eid, text50);
							if (val39.IsCompleted)
							{
								val8 = DIAE_eqSQLRepository.GetEquipmentObject(objectByHidAndPgid2.eid);
								list4.Add(val8);
								context.Response.Write(DataHandlerCommon.ConvertToJsonString(list4));
							}
						}
						break;
					}
					val38 = new DIAE_EQQbeModel();
					val38.pgid = Convert.ToInt32(text50);
					val38.tp = "DIACloud";
					((GenericQbeModel)val38).OrderBy = "hid";
					collectionby7 = DIAE_eqSQLRepository.GetCollectionby(val38);
					int num54 = 1;
					if (collectionby7 != null && collectionby7.Count() > 0)
					{
						num54 = Convert.ToInt32(collectionby7.ToList().FirstOrDefault().hid.Replace("DIACloud_", "")) + 1;
					}
					val8 = DIAE_eqSQLRepository.GetEquipmentObjectByHtmlId(text2, Convert.ToInt32(text114));
					val8.cid = 0;
					val8.eqnm = text119;
					val8.pt = "9999;https://api.diacloudsolutions.com;80";
					val8.rt = "";
					val8.hid = "DIACloud_" + num54;
					val8.dc = "0";
					val8.pgid = Convert.ToInt32(text50);
					val8.ts = DateTime.Now;
					val = DIAE_eqSQLRepository.Create(val8);
					list4.Add(DataHandlerCommon.ConvertToJsonObject<DIAE_eq>(val.MessagesDesc));
					if (val.IsCompleted)
					{
						context.Response.Write(DataHandlerCommon.ConvertToJsonString(list4));
					}
					break;
				}
				case "diaset_Robot":
					if (m_chk() == "0")
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text25 + ";" + text26 + ";" + text27) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N" + Common._Addquotation(text24) + ",''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_VFD":
					if (m_chk() == "0")
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,tpt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text36) + ",N" + Common._Addquotation(text20 + ";" + text21) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N'VFD',''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_m_Valve":
				case "diaset_m_Fan":
				case "diaset_m_Light":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N'9999',cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_DVP":
					if (m_chk() == "0")
					{
						string temp5 = "9999;" + text20 + ";" + text21 + ";" + text36;
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,tpt,fc,md,tp,rt,search,cm,hid,ct,cl,tx,ty,tl,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation(temp5) + ",N" + Common._Addquotation(text20 + ";" + text21) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34 + ";" + text35) + ",N'PLC',''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + "," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'','0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_m_HMI":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					string temp3 = "9999;" + text20 + ";" + text21 + ";" + text36;
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation(temp3) + ",tpt=N" + Common._Addquotation(text20 + ";" + text21) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_Series":
				{
					if (text24 == "ModBUS-RTU")
					{
						text117 = "RTU";
					}
					if (text24 == "ModBUS-ASCII")
					{
						text117 = "ASCII";
					}
					string text237 = "";
					string text238 = text23 + ";" + text22 + ";" + text30 + ";" + text31 + ";" + text32 + ";" + text117 + ";";
					pSql = "Select hid,pt from DIAE_eq where cid=(select cid from DIAE_ch where hid= " + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121) + ") and del='0' and kid=" + Common._Addquotation(text121);
					dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					int num4;
					for (int num52 = 0; num52 <= dataTable2.Rows.Count - 1; num52++)
					{
						string text239 = "";
						string text240 = "";
						text240 = dataTable2.Rows[num52]["pt"].ToString();
						text237 = text240.Substring(0, text240.IndexOf(";") + 1);
						if (text237 != "1;")
						{
							text239 = text240.Substring(text240.LastIndexOf(";") + 1);
							pSql = "Update DIAE_eq set pt=N" + Common._Addquotation(text237 + text238 + text239) + " where hid=" + Common._Addquotation(dataTable2.Rows[num52]["hid"].ToString()) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
					}
					text118 = "2;" + text23 + ";" + text22 + ";" + text30 + ";" + text31 + ";" + text32 + ";" + text117;
					pSql = "Update DIAE_ch set chnm=N" + Common._Addquotation(text19) + ",tp=N" + Common._Addquotation(text24) + ",pt=N" + Common._Addquotation(text118) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_DeltaCNC":
				case "diaset_ServCNC":
					if (m_chk() == "0")
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";0") + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N" + Common._Addquotation(text24) + ",''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "diaset_m_APF":
				case "diaset_m_VFD":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text36) + ",tpt=N" + Common._Addquotation(text20 + ";" + text21) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_DVP":
				case "diaset_m_AH500":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					string temp2 = "9999;" + text20 + ";" + text21 + ";" + text36;
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation(temp2) + ",tpt=N" + Common._Addquotation(text20 + ";" + text21) + ",md=N" + Common._Addquotation(text34 + ";" + text35) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_Robot":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";" + text25 + ";" + text26 + ";" + text27) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_MeterWifi":
				{
					DIAE_EQQbeModel val40 = new DIAE_EQQbeModel();
					val40.hid = text;
					val40.pgid = Convert.ToInt16(text50);
					IEnumerable<DIAE_eq> collectionby8 = DIAE_eqSQLRepository.GetCollectionby(val40);
					if (m_chk() == "0" && collectionby8.Count() == 0)
					{
						val5 = DIAE_chSQLRepository.GetObject(hid, text50);
						val8 = new DIAE_eq();
						val8.cid = ((val5 != null) ? val5.cid : 0);
						val8.eqnm = text19;
						val8.pt = "9999;" + text20 + ";" + text21 + ";" + text36;
						val8.fc = text33;
						val8.md = text34;
						val8.tp = text24;
						val8.rt = "";
						val8.search = text28;
						val8.cm = text29;
						val8.hid = text;
						val8.ct = Convert.ToInt32(text3);
						val8.cl = Convert.ToInt32(text4);
						val8.tx = Convert.ToInt32(text6);
						val8.ty = Convert.ToInt32(text7);
						val8.dc = "0";
						val8.del = "0";
						val8.pgid = Convert.ToInt32(text50);
						val8.kid = text121;
						val8.ts = DateTime.Now;
						val8.reserve1 = "";
						val = DIAE_eqSQLRepository.Create(val8);
					}
					break;
				}
				case "copy_Wire":
				case "copy_LAN":
				case "copy_CHZigbee":
				case "copy_Series":
				{
					num50 = 1;
					num49 = 0;
					string text241 = "";
					text119 = text19;
					while (num50 == 1)
					{
						pSql = "Select chnm from DIAE_ch where chnm = N" + Common._Addquotation(text119) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
						text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
						if (text116 == "")
						{
							pSql = "Select cid,chnm,tp,pt,ct,cl,tx,ty,leng,cm from DIAE_ch where chnm = N" + Common._Addquotation(text19) + " and pgid=" + Common._Addquotation(text114) + " and del='0' and kid=" + Common._Addquotation(text121);
							dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							text241 = dataTable.Rows[0]["cid"].ToString();
							num50 = 0;
						}
						else
						{
							num49++;
							text119 = text19 + "-Copy" + num49;
						}
					}
					if (text113 == "cut")
					{
						pSql = "update DIAE_ch set chnm=N" + Common._Addquotation(text119) + ",hid=N" + Common._Addquotation(text) + ",pgid=" + text50 + ",hr=0,ct=" + Common._Addquotation(dataTable.Rows[0]["ct"].ToString()) + ",cl=" + Common._Addquotation(dataTable.Rows[0]["cl"].ToString()) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where cid=" + text241 + " and kid=N" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					else
					{
						pSql = "insert into DIAE_ch (chnm,tp,pt,cm,hid,hr,ct,cl,tx,ty,leng,del,pgid,kid,ts) Values (N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(dataTable.Rows[0]["tp"].ToString()) + ",N" + Common._Addquotation(dataTable.Rows[0]["pt"].ToString()) + ",N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(text) + ",0," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["ct"]) + 20).ToString()) + "," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["cl"]) + 20).ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["tx"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["ty"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["leng"].ToString()) + ",'0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ");select scope_identity()";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "select max(cid) from DIAE_ch where del='0' and kid=" + Common._Addquotation(text121);
						text241 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					}
					pSql = "Select cid,chnm,ct,cl,leng,hid from DIAE_ch where cid = " + text241 + " and del='0' and kid=N" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				}
				case "diaset_DIALDev":
				{
					DIAE_EQQbeModel val37 = new DIAE_EQQbeModel();
					val37.hid = text;
					val37.pgid = Convert.ToInt16(text50);
					IEnumerable<DIAE_eq> collectionby6 = DIAE_eqSQLRepository.GetCollectionby(val37);
					if (m_chk() == "0" && collectionby6.Count() == 0)
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text20) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N" + Common._Addquotation(text24) + ",''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				}
				case "diaset_m_ServCNC":
				case "diaset_m_DeltaCNC":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text20 + ";" + text21 + ";0") + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_DIALDev_upnm":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",cm=N" + Common._Addquotation(text29) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_m_MeterOth":
				case "diaset_m_MeterACU":
				case "diaset_m_MeterSFR":
				case "diaset_m_Meter":
				case "diaset_m_MeterSND":
				case "diaset_m_MeterAPP":
				case "diaset_m_MeterPM3000":
				case "diaset_m_MeterACREL":
				case "diaset_m_MeterYW":
				case "diaset_m_WaterEMS":
				case "diaset_m_MeterSOCOMEC":
				case "diaset_m_MeterARCH":
				{
					pSql = "Update DIAE_sts set eq='1'";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "Update DIAE_eq set eqnm=N" + Common._Addquotation(text19) + ",pt=N" + Common._Addquotation("9999;" + text36) + ",md=N" + Common._Addquotation(text34) + ",cm=N" + Common._Addquotation(text29) + ",search=" + Common._Addquotation(text28) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hid=" + Common._Addquotation(text) + " and del='0' and pgid=" + text50 + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_Series":
				{
					if (text24 == "ModBUS-RTU")
					{
						text117 = "RTU";
					}
					if (text24 == "ModBUS-ASCII")
					{
						text117 = "ASCII";
					}
					text118 = "2;" + text23 + ";" + text22 + ";" + text30 + ";" + text31 + ";" + text32 + ";" + text117;
					pSql = "Insert into DIAE_ch (chnm,tp,pt,cm,hid,hr,ct,cl,tx,ty,leng,del,pgid,kid,ts) Values (N" + Common._Addquotation(text19) + ",N" + Common._Addquotation(text24) + ",N" + Common._Addquotation(text118) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",0," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + "," + Common._Addquotation(text5) + ",'0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					break;
				}
				case "diaset_MeterARCH":
				case "diaset_MeterYW":
				case "diaset_MeterSOCOMEC":
				case "diaset_MeterOth":
				case "diaset_MeterAPP":
				case "diaset_MeterSFR":
				case "diaset_MeterACU":
				case "diaset_MeterACREL":
				case "diaset_MeterPM3000":
				case "diaset_Meter":
				case "diaset_MeterSND":
					if (m_chk() == "0")
					{
						pSql = "Insert into DIAE_eq (cid,eqnm,pt,fc,md,tp,rt,search,cm,hid,tl,ct,cl,tx,ty,dc,del,pgid,kid,ts) Values (0,N" + Common._Addquotation(text19) + ",N" + Common._Addquotation("9999;" + text36) + ",N" + Common._Addquotation(text33) + ",N" + Common._Addquotation(text34) + ",N'Meter',''," + Common._Addquotation(text28) + ",N" + Common._Addquotation(text29) + ",N" + Common._Addquotation(text) + ",''," + Common._Addquotation(text3) + "," + Common._Addquotation(text4) + "," + Common._Addquotation(text6) + "," + Common._Addquotation(text7) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					break;
				case "copy_DVP":
				case "copy_DeltaCNC":
				case "copy_MeterYW":
				case "copy_MeterARCH":
				case "copy_ServCNC":
				case "copy_MeterSND":
				case "copy_Meter":
				case "copy_VFD":
				case "copy_Modbus":
				case "copy_MeterSFR":
				case "copy_HMI":
				case "copy_MeterPM3000":
				case "copy_DB":
				case "copy_MeterACREL":
				case "copy_OPCC":
				case "copy_MeterOth":
				case "copy_MeterAPP":
				case "copy_MeterWifi":
				case "copy_Robot":
				case "copy_MeterSOCOMEC":
				case "copy_APF":
				case "copy_WaterEMS":
				case "copy_MeterACU":
					if (!(m_chk() == "0") && !(text113 == "cut"))
					{
						break;
					}
					num50 = 1;
					num49 = 0;
					text236 = "";
					text119 = text19;
					while (num50 == 1)
					{
						pSql = "select pgid,pgnm from DIAE_pg where hier_id=(select hier_id from DIAE_pg where pgid=" + Convert.ToInt32(text50) + " and tp='cfg' and  kid=" + Common._Addquotation(text121) + ") and tp='cfg' and del='0' and  kid=" + Common._Addquotation(text121);
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						for (int num51 = 0; num51 <= dataTable.Rows.Count - 1; num51++)
						{
							if (!(text113 == "cut") || !(dataTable.Rows[num51]["pgid"].ToString() == text114))
							{
								pSql = "Select eqnm from DIAE_eq where eqnm = N" + Common._Addquotation(text119) + " and pgid = " + Common._Addquotation(dataTable.Rows[num51]["pgid"].ToString()) + " and del='0' and  kid=" + Common._Addquotation(text121);
								dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
								if (dataTable2.Rows.Count > 0)
								{
									num49++;
									num50 = 1;
									break;
								}
								num50 = 0;
							}
						}
						if (num50 == 0)
						{
							pSql = "Select eid,eqnm,tp,pt,tpt,fc,md,ct,cl,tx,ty,cm from DIAE_eq where eqnm = N" + Common._Addquotation(text19) + " and pgid=" + Common._Addquotation(text114) + " and del='0' and kid=N" + Common._Addquotation(text121);
							dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
							text236 = dataTable.Rows[0]["eid"].ToString();
							num50 = 0;
						}
						else
						{
							text119 = text19 + "-Copy" + num49;
						}
					}
					if (text113 == "cut")
					{
						pSql = "update DIAE_eq set eqnm=N" + Common._Addquotation(text119) + ",hid=N" + Common._Addquotation(text) + ",pgid=" + text50 + ",rt=0,cid=0,tl='',ct=" + Common._Addquotation(dataTable.Rows[0]["ct"].ToString()) + ",cl=" + Common._Addquotation(dataTable.Rows[0]["cl"].ToString()) + ",ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where eid=" + text236 + " and kid=N" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_ch set hr=0,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where hr=" + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						pSql = "update DIAE_eq set rt=0,ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where rt=" + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
					else
					{
						int num4 = ADODBInterface.ExcuteSQL(pSql: (text18 == "copy_Robot") ? ("insert into DIAE_eq (eqnm,tp,pt,tpt,fc,md,search,cm,hid,rt,cid,ct,cl,tx,ty,dc,del,pgid,kid,tl,ts) Values (N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(dataTable.Rows[0]["tp"].ToString()) + ",N'9999;;1433;;;','',N" + Common._Addquotation(dataTable.Rows[0]["fc"].ToString()) + ",'','1',N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(text) + ",'',0," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["ct"]) + 20).ToString()) + "," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["cl"]) + 20).ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["tx"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["ty"].ToString()) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + ",''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")") : ((!(text18 == "copy_DB")) ? ("insert into DIAE_eq (eqnm,tp,pt,tpt,fc,md,search,cm,hid,rt,cid,ct,cl,tx,ty,dc,del,pgid,kid,tl,ts) Values (N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(dataTable.Rows[0]["tp"].ToString()) + ",N'9999;;502;0','',N" + Common._Addquotation(dataTable.Rows[0]["fc"].ToString()) + ",N" + Common._Addquotation(dataTable.Rows[0]["md"].ToString()) + ",'1',N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(text) + ",'',0," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["ct"]) + 20).ToString()) + "," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["cl"]) + 20).ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["tx"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["ty"].ToString()) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + ",''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")") : ("insert into DIAE_eq (eqnm,tp,pt,tpt,fc,md,search,cm,hid,rt,cid,ct,cl,tx,ty,dc,del,pgid,kid,tl,ts) Values (N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(dataTable.Rows[0]["tp"].ToString()) + ",N'9999;;','',N'MSSQL;;','','1',N" + Common._Addquotation(text119) + ",N" + Common._Addquotation(text) + ",'',0," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["ct"]) + 20).ToString()) + "," + Common._Addquotation((Convert.ToInt32(dataTable.Rows[0]["cl"]) + 20).ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["tx"].ToString()) + "," + Common._Addquotation(dataTable.Rows[0]["ty"].ToString()) + ",'0','0'," + text50 + ",N" + Common._Addquotation(text121) + ",''," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")")), pConnStr: ConnectionStringConfig, pError: out pError2);
						pSql = "select max(eid) from DIAE_eq where del='0' and kid=N" + Common._Addquotation(text121);
						text236 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
					}
					pSql = "Select eid,eqnm,ct,cl,hid from DIAE_eq where eid = " + text236 + " and del='0' and kid=N" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
					break;
				}
				break;
			}
			case "ROBOT_Q_Add":
			{
				DataTable dataTable21 = new DataTable();
				DataTable dataTable22 = new DataTable();
				using StreamReader streamReader4 = new StreamReader(context.Request.InputStream);
				empty = streamReader4.ReadToEnd();
				if (string.IsNullOrEmpty(empty))
				{
					break;
				}
				string[] array23 = Regex.Split(empty, ",", RegexOptions.IgnoreCase);
				array3 = array23;
				num = 0;
				while (true)
				{
					if (num >= array3.Length)
					{
						return;
					}
					string text235 = array3[num];
					if ("1" == t_chk())
					{
						return;
					}
					pSql = "Select tag,reg,tp,sc,un,mapping_index from DIAE_mt where mtid = " + text235.ToString().Replace("\"", "").ToString()
						.Replace("[", "")
						.ToString()
						.Replace("]", "");
					dataTable21 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					if (dataTable21.Rows.Count > 0)
					{
						if (!int.TryParse(text46, out result4))
						{
							break;
						}
						pSql = "Select tagnm,eid from DIAE_tag where tp = N" + Common._Addquotation(dataTable21.Rows[0]["tp"].ToString()) + " and eid=" + Common._Addquotation(text46) + " and del='0' and kid=N" + Common._Addquotation(text121);
						dataTable22 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable22.Rows.Count == 0)
						{
							pSql = "insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,rd,ae,cm,sts,it,del,kid,ts) Values (" + Common._Addquotation(text46) + ",0,N" + Common._Addquotation(dataTable21.Rows[0]["reg"].ToString()) + ",N" + Common._Addquotation(dataTable21.Rows[0]["tag"].ToString()) + ",N" + Common._Addquotation(dataTable21.Rows[0]["un"].ToString()) + "," + Common._Addquotation(dataTable21.Rows[0]["sc"].ToString()) + ",N" + Common._Addquotation(dataTable21.Rows[0]["tp"].ToString()) + ",'0','1','1','1'," + Common._Addquotation(dataTable21.Rows[0]["mapping_index"].ToString()) + ",'0',N" + Common._Addquotation(text66) + ",'1','0','0',N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
							int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							if (num4 == 1)
							{
								pSql = "select top(1) tid from DIAE_tag where kid=N" + Common._Addquotation(text121) + " and del='0' order by tid desc";
								text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2);
								pSql = "select count(tid) from DIAE_alm where tid=" + Common._Addquotation(text116) + " and kid=N" + Common._Addquotation(text121);
								int num48 = Convert.ToInt32(ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2));
								if (num48 > 0)
								{
									pSql = "update DIAE_alm set del='1',ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text116) + " and kid=" + Common._Addquotation(text121);
									num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
								}
								pSql = "insert into DIAE_alm (tid,hhe,hhv,hhc,he,hv,hc,le,lv,lc,lle,llv,llc,ee,eemd,pi,hpe,hpv,hpc,lpe,lpv,lpc,pe,pv,pc,oe,ov,oc,fe,fv,fc,de,dv,dc,we,wv,wc,me,mv,mc,ye,yv,yc,del,kid,ts) Values (" + Common._Addquotation(text116) + ",'0','0','','0','0','','0','0','','0','0','','0','','0','0','0','','0','0','','0','0','','0','0','','0','0','','0','0','','0','0','','0','0','','0','0','','0',N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
								num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							}
						}
					}
					num++;
				}
				throw new Exception("invalid parameter L1");
			}
			case "GetEms_Second":
				pSql = "select tl from DIAE_eq where hid=" + Common._Addquotation(text) + " and del='0' and kid=" + Common._Addquotation(text121);
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "GetEmsData":
				dataTable = ADODBInterface.OpenDataTable(pSql: (!(DataHandlerCommon.GetDBType() == "MSSQL")) ? ("select eid,tp,md,eqnm from eq where md='ICS' and del='0' and kid=" + Common._Addquotation(text121) + " order by eid limit 1") : ("select top 1 eid,tp,md,eqnm from DIAE_eq where md='ICS' and del='0' and kid=" + Common._Addquotation(text121) + " order by eid "), pConnStr: ConnectionStringConfig, pError: out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "get_tag_name":
				if (!int.TryParse(text49, out result4))
				{
					throw new Exception("EID is invalid in get_tag_name");
				}
				pSql = "select DIAE_tag.tid as tid,DIAE_tag.tagnm as tagnm from DIAE_tag,DIAE_un where DIAE_tag.un = DIAE_un.unm and DIAE_tag.eid = " + result4 + " and DIAE_tag.it = '0' and DIAE_tag.del = '0' and DIAE_un.en = '1' and DIAE_tag.kid=" + Common._Addquotation(text121) + " order by DIAE_tag.tid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "DeletePage":
			{
				DataTable dataTable16 = new DataTable();
				string text182 = "";
				string text183 = "";
				if (!int.TryParse(text13, out result6))
				{
					throw new Exception("invalid parameter DID");
				}
				pSql = "delete from DIAE_pg where pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				pSql = "update DIAE_ch set del='1' where pgid = " + result6 + " and del='0' and kid=" + Common._Addquotation(text121);
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				pSql = "select eid from DIAE_eq where del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				for (int num36 = 0; num36 <= dataTable.Rows.Count - 1; num36++)
				{
					text183 = dataTable.Rows[num36]["eid"].ToString();
					pSql = "select tid from DIAE_tag where eid = " + Convert.ToInt32(text183) + " and del='0' and kid=" + Common._Addquotation(text121);
					dataTable16 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					for (int num37 = 0; num37 <= dataTable16.Rows.Count - 1; num37++)
					{
						text182 = dataTable16.Rows[num37]["tid"].ToString();
						if (dataTable16.Rows[num37]["tid"].ToString() != "")
						{
							pSql = "update DIAE_tag set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tid=" + text182 + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							pSql = "update DIAE_itnl set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",sts='2',del='1' where tfid =" + Common._Addquotation(text182) + " and kid=" + Common._Addquotation(text121);
							num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
							del_alm(Convert.ToInt32(text182), text121);
						}
					}
					pSql = "update DIAE_eq set ts=" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ",del='1' where eid=" + Common._Addquotation(text183) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					pSql = "update DIAE_tcv set del='1' where eid=" + Common._Addquotation(text183) + " and kid=" + Common._Addquotation(text121);
					num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				pSql = "Update DIAE_sts set eq='1',ch='1',tag='1',itnl='1',gp='1',tcv='1',pg='1' where del='0'";
				num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				pSql = "select pgid from DIAE_pg where tp='cfg' and kid=" + Common._Addquotation(text121) + " and del='0' order by pgid";
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				if (dataTable.Rows.Count != 0)
				{
					context.Response.Write("o/" + dataTable.Rows[0]["pgid"].ToString());
				}
				break;
			}
			case "get_energy_en_list":
				pSql = "select DIAE_tag.tid,DIAE_tag.tagnm,DIAE_tag.eid,DIAE_tag.reg,DIAE_tag.tp,DIAE_alm.pe,DIAE_alm.pv,DIAE_alm.pc,DIAE_alm.ov,DIAE_alm.oc,DIAE_alm.fv,DIAE_alm.fc,DIAE_alm.de,DIAE_alm.dv,DIAE_alm.dc,DIAE_alm.we,DIAE_alm.wv,DIAE_alm.wc,DIAE_alm.me,DIAE_alm.mv,DIAE_alm.mc,DIAE_alm.oe,DIAE_alm.fe,DIAE_alm.ye,DIAE_alm.yv,DIAE_alm.yc from DIAE_tag,DIAE_alm where DIAE_tag.tid = DIAE_alm.tid and DIAE_tag.it = '1' and DIAE_tag.del = '0' and DIAE_tag.tid = '" + result5 + "' and DIAE_tag.kid=" + Common._Addquotation(text121) + " and DIAE_alm.del = '0' and DIAE_alm.kid=" + Common._Addquotation(text121);
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "Visual_Q_Add":
			{
				new DataTable();
				string text153 = "";
				MessageModel val14 = new MessageModel();
				val14.IsCompleted = false;
				using (StreamReader streamReader2 = new StreamReader(context.Request.InputStream))
				{
					empty = streamReader2.ReadToEnd();
					if (!string.IsNullOrEmpty(empty))
					{
						string[] array17 = Regex.Split(empty, ",", RegexOptions.IgnoreCase);
						array3 = array17;
						foreach (string text154 in array3)
						{
							int num13 = 1;
							int num14 = 0;
							string text155 = "";
							text153 = text154.ToString().Replace("\"", "").ToString()
								.Replace("[", "")
								.ToString()
								.Replace("]", "");
							if (!(text153 != "") || !int.TryParse(text153, out result5))
							{
								continue;
							}
							DIAE_shifttagMapModel val15 = DIAE_tagSQLRepository.GetObject(result5);
							if (val15 == null)
							{
								continue;
							}
							text155 = val15.tagnm;
							while (num13 == 1)
							{
								DIAE_shifttagMapModel tagInfoByEidAndTagnm = DIAE_tagSQLRepository.GetTagInfoByEidAndTagnm(Convert.ToInt32(text46), text155);
								if (tagInfoByEidAndTagnm != null)
								{
									if (tagInfoByEidAndTagnm.tagnm.Trim() == "")
									{
										num13 = 0;
										continue;
									}
									num14++;
									text155 = text155 + "_" + num14;
								}
								else
								{
									num13 = 0;
								}
							}
							DIAE_shifttagMapModel val16 = new DIAE_shifttagMapModel();
							val16.eid = Convert.ToInt32(text46);
							val16.tbid = 0;
							val16.reg = text153;
							val16.tagnm = text155;
							val16.un = text53;
							val16.sc = val15.sc;
							val16.tp = "Visual";
							val16.rw = val15.rw;
							val16.search = val15.search;
							val16.su = val15.su;
							val16.re = val15.re;
							val16.ae = "0";
							val16.cm = text66;
							val16.sts = 1;
							val16.it = "1";
							val16.del = "0";
							val16.kid = text121;
							val16.ts = DateTime.Now;
							val16.abbreviation = val15.abbreviation;
							val14 = DIAE_tagSQLRepository.CreateDeviceTag(val16);
						}
					}
				}
				context.Response.Write(val14.IsCompleted ? "Success" : "Fail");
				break;
			}
			case "GetPageData":
				pSql = "select count(pgid) from DIAE_pg where tp='cfg' and del='0' and kid=" + Common._Addquotation(text121);
				text116 = ADODBInterface.GetData(ConnectionStringConfig, pSql, out pError2).ToString();
				if (text116 == "0")
				{
					pSql = "Insert into DIAE_pg (pgnm,pw,ph,tp,cm,del,kid,ts) Values ('Main','1024','768','cfg','','0',N" + Common._Addquotation(text121) + "," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					if (num4 == 1)
					{
						pSql = "select pgid,pgnm,pw,ph from DIAE_pg where tp='cfg' and del='0' and kid=" + Common._Addquotation(text121) + " order by pgid";
						dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						pSql = "Insert into DIAE_eq (kid,eqnm,pt,tp,fc,md,rt,cid,hid,ct,cl,tx,ty,pgid,tl,cm,dc,del,ts) Values (N" + Common._Addquotation(text121) + ",'DIAEnergie','9999;0;0;9999','ICS','Delta','ICS','','0','ICS_1','85','505','0','0'," + dataTable.Rows[0]["pgid"].ToString() + ",'','','0','0'," + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + ")";
						num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
				}
				else
				{
					pSql = "select pgid,pgnm,pw,ph from DIAE_pg where tp='cfg' and del='0' and kid=" + Common._Addquotation(text121) + " order by pgid";
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
				}
				context.Response.Write(JsonConvert.SerializeObject((object)dataTable, (Formatting)1));
				break;
			case "DIALDev_Q_Add":
			{
				using StreamReader streamReader = new StreamReader(context.Request.InputStream);
				empty = streamReader.ReadToEnd();
				if (string.IsNullOrEmpty(empty))
				{
					break;
				}
				string[] array10 = Regex.Split(empty, ",", RegexOptions.IgnoreCase);
				string text144 = "";
				int num8 = 0;
				array3 = array10;
				foreach (string text145 in array3)
				{
					if ("1" == t_chk())
					{
						break;
					}
					string[] array11 = text145.Replace("\"", "").Replace("[", "").Replace("]", "")
						.ToString()
						.Split('/');
					string text146 = array11[0].ToString();
					string text147 = array11[1].ToString();
					string text148 = array11[2].ToString();
					string text149 = array11[3].ToString();
					string text150 = array11[4].ToString();
					string text151 = array11[5].ToString();
					string text152 = array11[6].ToString();
					if (text152 == "none")
					{
						text152 = "none";
					}
					else
					{
						pSql = "Select unm from DIAE_un where upper(unm)=N" + Common._Addquotation(text152.ToUpper());
						dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						text152 = ((dataTable2.Rows.Count <= 0) ? "none" : dataTable2.Rows[0]["unm"].ToString());
					}
					if (num8 > 0)
					{
						text144 += ",";
					}
					text144 += $"({text46},{0},N'{text146}',N'{text146}',N'{text152}',{text148},N'{text151}','{text149}','{1}','{text147}','{text150}','{0}','{text66}','{1}',N'{0}','{0}','{text121}','{$"{DateTime.Now:yyyy/MM/dd HH:mm:ss}"}',N'{text146}')";
					num8++;
				}
				pSql = $"insert into DIAE_tag (eid,tbid,reg,tagnm,un,sc,tp,rw,search,su,re,ae,cm,sts,it,del,kid,ts,abbreviation) Values {text144} ";
				int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				break;
			}
			case "editpage":
			{
				int num6 = 0;
				if (!int.TryParse(text13, out result6))
				{
					throw new Exception("error");
				}
				if (!int.TryParse(text11, out result5))
				{
					throw new Exception("error");
				}
				if (text11 == text12)
				{
					pSql = "Update DIAE_pg set pgnm=N" + Common._Addquotation(text10) + ",cm=N" + Common._Addquotation(text29) + ",pw=" + Convert.ToInt32(text14) + ",ph=" + Convert.ToInt32(text15) + ",hier_id=" + Convert.ToInt32(text11) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where pgid=" + result6 + " and  kid=" + Common._Addquotation(text121);
					int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
				}
				else
				{
					pSql = "select eqnm from DIAE_eq where (tp!='ICS' and tp!='DIALDev') and del='0' and pgid=" + result6 + " and kid=" + Common._Addquotation(text121);
					dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
					string text124 = "select pgid from DIAE_pg where hier_id=" + Convert.ToInt32(text11) + " and tp='cfg' and del='0' and  kid=" + Common._Addquotation(text121);
					for (int j = 0; j <= dataTable.Rows.Count - 1; j++)
					{
						pSql = "Select eqnm from DIAE_eq where eqnm = " + Common._Addquotation(dataTable.Rows[j]["eqnm"].ToString()) + " and pgid in (" + text124 + ") and del='0' and  kid=" + Common._Addquotation(text121);
						dataTable2 = ADODBInterface.OpenDataTable(ConnectionStringConfig, pSql, out pError2);
						if (dataTable2.Rows.Count > 0)
						{
							num6++;
						}
					}
					if (num6 == 0)
					{
						pSql = "Update DIAE_pg set pgnm=N" + Common._Addquotation(text10) + ",cm=N" + Common._Addquotation(text29) + ",pw=" + Convert.ToInt32(text14) + ",ph=" + Convert.ToInt32(text15) + ",hier_id=" + Convert.ToInt32(text11) + ",ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where pgid=" + result6 + " and  kid=" + Common._Addquotation(text121);
						int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
					}
				}
				context.Response.Write(num6.ToString());
				break;
			}
			case "MP_Com_New":
			{
				if (!("0" == t_chk()) && !("Visual" == text56))
				{
					break;
				}
				string it = "0";
				if ("Visual" == text56)
				{
					tp = "Visual";
					ae = "0";
					it = "1";
				}
				val6 = new DIAE_shifttagMapModel();
				val6.eid = Convert.ToInt32(text46);
				val6.tbid = 0;
				val6.reg = reg;
				val6.tagnm = tagnm;
				val6.un = un;
				val6.sc = Convert.ToInt32(text58);
				val6.tp = tp;
				val6.rw = Convert.ToInt32(text59);
				val6.search = search;
				val6.su = su;
				val6.re = re;
				val6.iuid = iuid;
				val6.ae = ae;
				val6.cm = text66;
				val6.scale = Convert.ToDouble(text67);
				val6.offset = Convert.ToDouble(text68);
				val6.sts = 1;
				val6.it = it;
				val6.del = "0";
				val6.kid = text121;
				val6.ts = DateTime.Now;
				val6.DIACloudTagId = dIACloudTagId;
				val6.abbreviation = text69;
				val6.AFDD = Convert.ToInt16(text70);
				val6.AFDDClassfication = text71;
				val6.AFDDAbnormal = text72;
				val6.AFDDSuggestion = text73;
				MessageModel val11 = DIAE_tagSQLRepository.CreateDeviceTag(val6);
				if (val11.IsCompleted)
				{
					pValue = new MessageModel();
					pValue.IsCompleted = true;
					if ("Visual" != text56)
					{
						text116 = val11.MessagesDesc;
						DIAE_alm val12 = DIAE_almSQLRepository.GetObject(Convert.ToInt32(text116), text121);
						if (val12 != null)
						{
							pSql = "update DIAE_alm set del='1',ts =" + Common._Addquotation($"{DateTime.Now:yyyy/MM/dd HH:mm:ss}") + " where tid=" + Common._Addquotation(text116) + " and kid=N" + Common._Addquotation(DaoConst.KidValue);
							int num4 = ADODBInterface.ExcuteSQL(ConnectionStringConfig, pSql, out pError2);
						}
						DIAE_alm val13 = new DIAE_alm();
						float result8 = 0f;
						float result9 = 0f;
						float result10 = 0f;
						float result11 = 0f;
						float result12 = 0f;
						float result13 = 0f;
						float result14 = 0f;
						val13.tid = Convert.ToInt32(text116);
						val13.hhe = hhe;
						val13.hhc = text60;
						float.TryParse(s, out result8);
						val13.hhv = result8;
						val13.he = he;
						val13.hc = text61;
						float.TryParse(s2, out result9);
						val13.hv = result9;
						val13.le = le;
						val13.lc = text62;
						float.TryParse(s3, out result11);
						val13.lv = result11;
						val13.lle = lle;
						val13.llc = text63;
						float.TryParse(s4, out result10);
						val13.llv = result10;
						val13.ee = ee;
						val13.eemd = eemd;
						float.TryParse(s5, out result12);
						val13.pi = result12;
						val13.hpe = hpe;
						float.TryParse(s6, out result13);
						val13.hpv = result13;
						val13.hpc = text64;
						val13.lpe = lpe;
						float.TryParse(s7, out result14);
						val13.lpv = result14;
						val13.lpc = text65;
						val13.pe = "";
						val13.pv = 0f;
						val13.pc = "";
						val13.fe = "";
						val13.fv = 0f;
						val13.fc = "";
						val13.de = "";
						val13.dv = 0f;
						val13.dc = "";
						val13.we = "";
						val13.wv = 0f;
						val13.wc = "";
						val13.me = "";
						val13.mv = 0f;
						val13.mc = "";
						val13.ye = "";
						val13.yv = 0f;
						val13.yc = "";
						val13.del = "0";
						val13.oe = "";
						val13.ov = 0f;
						val13.oc = "";
						val13.del = "0";
						val13.ts = DateTime.Now;
						val13.kid = DaoConst.KidValue;
						pValue = DIAE_almSQLRepository.Create(val13);
					}
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
				}
				else
				{
					context.Response.Write(DataHandlerCommon.ConvertToJsonString(val11));
				}
				break;
			}
			}
			return;
		}
		throw new Exception("invalid character:" + text75);
	}

	public static int FindChildNode(string NodeID, string sid, string gid)
	{
		DataTable dataTable = new DataTable();
		string text = "";
		string[] array = NodeID.Split(';');
		int result = 0;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!(text2 == sid))
			{
				string pError = "";
				text = "select sgpid from DIAE_gp where gpid=" + Common._Addquotation(text2);
				dataTable = ADODBInterface.OpenDataTable(ConnectionStringConfig, text, out pError);
				if (dataTable.Rows[0]["sgpid"].ToString() == "")
				{
					result = 0;
				}
				else if (FindChildNode(dataTable.Rows[0]["sgpid"].ToString(), sid, gid) == 1)
				{
					result = 1;
					break;
				}
				continue;
			}
			result = 1;
			break;
		}
		return result;
	}

	public static int del_alm(int tid, string kid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		int result = 0;
		DynamicParameters val = new DynamicParameters();
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString);
			string text = "update DIAE_alm set ts=getdate() ,del='1' where tid =@tid and kid=@kid ";
			val.Add("tid", (object)tid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			val.Add("kid", (object)kid, (DbType?)null, (ParameterDirection?)null, (int?)null, (byte?)null, (byte?)null);
			result = SqlMapper.Execute((IDbConnection)sqlConnection, text, (object)val, (IDbTransaction)null, (int?)null, (CommandType?)null);
		}
		catch (Exception)
		{
			result = -999;
		}
		return result;
	}

	public static string m_chk()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		API val = new API();
		string result = "1";
		int num = DIAE_eqSQLRepository.EquipmentCount();
		DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
		if (val2 != null)
		{
			string text = DataHandlerCommon.aesEncryptBase64("CheckAuth", val2.vl);
			string text2 = "-1";
			try
			{
				text2 = val.CommandDCS(text).ToString();
				if (text2 != "0" && text2 != "-1")
				{
					result = ((num <= Convert.ToInt32(text2)) ? "0" : "1");
				}
				else if (text2 == "0")
				{
					result = "0";
				}
				else if (text2 == "-1")
				{
					result = "1";
				}
			}
			catch (Exception)
			{
				result = "1";
			}
		}
		return result;
	}

	public static string t_chk()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		API val = new API();
		int num = DIAE_tagSQLRepository.TagCount();
		string result = "1";
		string text = "-1";
		DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
		if (val2 != null)
		{
			string text2 = DataHandlerCommon.aesEncryptBase64("CheckAuth", val2.vl);
			try
			{
				text = val.CommandDCS(text2).ToString();
				if (text != "0" && text != "-1")
				{
					result = ((num <= Convert.ToInt32(text) * 30) ? "0" : "1");
				}
				else if (text == "0")
				{
					result = "0";
				}
				else if (text == "-1")
				{
					result = "1";
				}
			}
			catch (Exception)
			{
				result = "1";
			}
		}
		return result;
	}

	public static int column_chk(string tabname)
	{
		string text = "";
		string pError = "";
		text = "select count(*) from information_schema.columns where table_name=" + Common._Addquotation(tabname.ToLower());
		if (int.Parse(ADODBInterface.GetData(ConnectionStringConfig, text, out pError)) >= 995)
		{
			return 0;
		}
		return 1;
	}

	public static void _GetDefaultQueryInfo_pg(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_pg instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_pg).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "pgid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "DIAE_uspgmap", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "DIAE_pgplay", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "DIAE_hierarchy", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "DIAE_ud", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static void _GetDefaultQueryInfo_eq(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_eq instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_eq).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "eid", ignoreCase: true) == 0 || string.Compare(propertyInfo.Name, "img", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}

	public static void _GetDefaultQueryInfo_ch(string pattern, out string queryString, out Dictionary<string, string> paraDic, DIAE_ch instance)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		paraDic = new Dictionary<string, string>();
		PropertyInfo[] properties = typeof(DIAE_ch).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string value;
			if (string.Compare(propertyInfo.Name, "ts", ignoreCase: true) == 0)
			{
				value = $"{((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null):yyyy/MM/dd HH:mm:ss}";
			}
			else
			{
				if (string.Compare(propertyInfo.Name, "cid", ignoreCase: true) == 0)
				{
					continue;
				}
				value = ((string.Compare(propertyInfo.Name, "kid", ignoreCase: true) != 0) ? Convert.ToString(((object)instance).GetType().GetProperty(propertyInfo.Name).GetValue(instance, null)) : DaoConst.KidValue);
			}
			paraDic.Add($"@{propertyInfo.Name}", value);
			text += $"{propertyInfo.Name},";
			text2 += $"@{propertyInfo.Name},";
		}
		text = text.Remove(text.LastIndexOf(","));
		text2 = text2.Remove(text2.LastIndexOf(","));
		queryString = string.Format(pattern, text, text2);
	}
}
