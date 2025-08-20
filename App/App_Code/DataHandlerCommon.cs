using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Xml;
using DiaConst;
using Jose;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Newtonsoft.Json;

public class DataHandlerCommon
{
	public static string GetGuid()
	{
		return Guid.NewGuid().ToString("N");
	}

	public static string readFile(string file, string path)
	{
		return File.ReadAllText(HttpRuntime.AppDomainAppPath + path + file);
	}

	public static string getAlmDisplay(string almType)
	{
		string result = "";
		switch (almType)
		{
		case "lpe":
			result = "pLo";
			break;
		case "lle":
			result = "LoLo";
			break;
		case "pe":
			result = "Peak";
			break;
		case "le":
			result = "Lo";
			break;
		case "ee":
			result = "Event";
			break;
		case "fe":
			result = "Flat";
			break;
		case "he":
			result = "Hi";
			break;
		case "hhe":
			result = "HiHi";
			break;
		case "hpe":
			result = "pHi";
			break;
		case "oe":
			result = "OffPeak";
			break;
		}
		return result;
	}

	public static void CreateRSAKey()
	{
		string path = "d:\\\\PublicKey.xml";
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		string contents = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: true);
		string contents2 = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: false);
		File.WriteAllText("d:\\\\PrivateKey.xml", contents);
		File.WriteAllText(path, contents2);
	}

	public static string RSAEncrypt(string data)
	{
		string xmlString = File.ReadAllText("C:\\inetpub\\wwwroot\\DIAEnergie\\js\\jss\\XML\\\\PublicKey.xml");
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.FromXmlString(xmlString);
		return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(Encoding.UTF8.GetBytes(data), fOAEP: false));
	}

	public static string RSAEncryption(string express, string KeyContainerName = null)
	{
		using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(new CspParameters
		{
			KeyContainerName = (KeyContainerName ?? "testaa")
		});
		byte[] bytes = Encoding.Default.GetBytes(express);
		return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(bytes, fOAEP: false));
	}

	public static string aesEncryptBase64(string SourceStr, string CryptoKey)
	{
		string result = "";
		try
		{
			AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] key = new SHA256CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(CryptoKey));
			byte[] iV = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(CryptoKey));
			aesCryptoServiceProvider.Key = key;
			aesCryptoServiceProvider.IV = iV;
			byte[] bytes = Encoding.UTF8.GetBytes(SourceStr);
			using MemoryStream memoryStream = new MemoryStream();
			using CryptoStream cryptoStream = new CryptoStream(memoryStream, aesCryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			result = Convert.ToBase64String(memoryStream.ToArray());
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message.ToString());
		}
		return result;
	}

	public static string aesDecryptBase64(string SourceStr, string CryptoKey)
	{
		string result = "";
		try
		{
			AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] key = new SHA256CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(CryptoKey));
			byte[] iV = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(CryptoKey));
			aesCryptoServiceProvider.Key = key;
			aesCryptoServiceProvider.IV = iV;
			byte[] array = Convert.FromBase64String(SourceStr);
			using MemoryStream memoryStream = new MemoryStream();
			using CryptoStream cryptoStream = new CryptoStream(memoryStream, aesCryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			result = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message.ToString());
		}
		return result;
	}

	public static string tokenToUser(string token)
	{
		string stringKey = DaoConst.stringKey;
		string result = "";
		if (token != "undefined")
		{
			try
			{
				Dictionary<string, object> dictionary = JWT.Decode<Dictionary<string, object>>(token.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null);
				if (IsTokenExpired(dictionary["Exp"].ToString()))
				{
					result = "";
					throw new Exception("Token Expired");
				}
				if (dictionary["Account"] != null)
				{
					result = dictionary["Account"].ToString();
				}
			}
			catch (Exception)
			{
				result = "";
				throw new Exception(DaoConst.noAuthority);
			}
		}
		return result;
	}

	public static bool IsTokenExpiredForHeartBeat(string dateTime)
	{
		return Convert.ToDateTime(dateTime) < DateTime.Now.ToUniversalTime().AddMinutes(-1.0);
	}

	public static bool IsTokenExpired(string dateTime)
	{
		return Convert.ToDateTime(dateTime) < DateTime.Now.ToUniversalTime();
	}

	public static string GetNullStr(string pDBType)
	{
		string[] array = new string[2] { "MSSQL", "ORACLE" };
		return (new string[2] { "ISNULL", "NVL" })[Array.IndexOf(array, pDBType)];
	}

	public static string descriptForm(string pIn)
	{
		return FormsAuthentication.Decrypt(pIn).Name;
	}

	public static int TransStringToInt(string i)
	{
		return Convert.ToInt32(i);
	}

	public static short TransToShort(string i)
	{
		return Convert.ToInt16(i);
	}

	public static int TransToInt(short i)
	{
		return i;
	}

	public static bool checkTokenWithTokenValue(string token, int ModuleKey, int ActionType)
	{
		bool flag = true;
		string stringKey = DaoConst.stringKey;
		if (IsTokenExpired(JWT.Decode<Dictionary<string, object>>(token.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null)["Exp"].ToString()))
		{
			flag = false;
		}
		DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(tokenToUser(token.Replace("Bearer ", "")));
		if (val == null)
		{
			return false;
		}
		return DIAE_privgrpSQLRepository.CheckModuleAuth(ModuleKey, ActionType, val.uid);
	}

	public static bool checkTokenWithAuth(HttpContext context, int ModuleKey, int ActionType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		string text = context.Request.Headers["Authorization"] ?? string.Empty;
		new MessageModel();
		if (text.StartsWith("Bearer") && !(text == ""))
		{
			string stringKey = DaoConst.stringKey;
			if (IsTokenExpired(JWT.Decode<Dictionary<string, object>>(text.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null)["Exp"].ToString()))
			{
				flag = false;
			}
			DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(tokenToUser(text.Replace("Bearer ", "")));
			if (val == null)
			{
				return false;
			}
			return DIAE_privgrpSQLRepository.CheckModuleAuth(ModuleKey, ActionType, val.uid);
		}
		return false;
	}

	public static bool checkTokenTimeOut(string token)
	{
		bool result = true;
		try
		{
			string stringKey = DaoConst.stringKey;
			if (IsTokenExpired(JWT.Decode<Dictionary<string, object>>(token, (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null)["Exp"].ToString()))
			{
				result = false;
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public static bool checkToken(HttpContext context)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		string text = context.Request.Headers["Authorization"] ?? string.Empty;
		new MessageModel();
		if (text.StartsWith("Bearer") && !(text == ""))
		{
			string stringKey = DaoConst.stringKey;
			try
			{
				if (IsTokenExpired(JWT.Decode<Dictionary<string, object>>(text.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null)["Exp"].ToString()))
				{
					result = false;
				}
			}
			catch (Exception)
			{
				throw new Exception(DaoConst.noAuthority);
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public static string GetMainAPIni(string cofigname)
	{
		string pError = "";
		string result = "";
		string path = GetWebConfigSetting("APPath", out pError) + "MainAP.ini";
		if (File.Exists(path))
		{
			using StreamReader streamReader = new StreamReader(path, Encoding.UTF8);
			while (streamReader.Peek() >= 0)
			{
				string[] array = streamReader.ReadLine().Split('=');
				if (array.Length >= 2)
				{
					string text = array[0].Trim();
					string text2 = array[1].Trim();
					if (!string.IsNullOrEmpty(text2) && text == cofigname)
					{
						result = text2;
						break;
					}
				}
			}
		}
		return result;
	}

	public static string GetDBType()
	{
		string pError = "";
		return GetWebConfigSetting("DBProvider", out pError);
	}

	public static string GetWebApiTimeOut()
	{
		string pError = "";
		string text = "6000";
		try
		{
			text = GetWebConfigSetting("WebApiTimeOut", out pError);
			if (pError != "")
			{
				text = "6000";
			}
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			text = "6000";
		}
		return text;
	}

	public static int GetMaxRequestLength()
	{
		int result = 4194304;
		if (WebConfigurationManager.GetSection("system.web/httpRuntime") is HttpRuntimeSection httpRuntimeSection)
		{
			result = httpRuntimeSection.MaxRequestLength * 1024;
		}
		return result;
	}

	public static string GetTokenTimeOut()
	{
		string result = "";
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\common.json"))
		{
			try
			{
				IList<ScriptTypeMapModel> list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
				if (list != null)
				{
					result = (from a in list
						where a.tp == "TokenTimeOut"
						select a.tpid).FirstOrDefault();
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static string GetWeekStartDay()
	{
		string result = "";
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\common.json"))
		{
			try
			{
				IList<ScriptTypeMapModel> list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
				if (list != null)
				{
					result = (from a in list
						where a.tp == "WeekStartDay"
						select a.tpid).FirstOrDefault();
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static string GetTagType(string ptype)
	{
		string result = "";
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\tagtype.json"))
		{
			try
			{
				IList<ScriptTypeMapModel> list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
				if (list != null)
				{
					IEnumerable<string> enumerable = from a in list
						where a.tp == ptype
						select a.tpid;
					if (enumerable.Count() > 0)
					{
						result = string.Join(",", enumerable);
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static ChartExportModel GetExportProperty()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ChartExportModel val = new ChartExportModel();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\chartProperty.json"))
		{
			try
			{
				val = JsonConvert.DeserializeObject<ChartExportModel>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				val = new ChartExportModel();
				val.HeightInPoints = 350;
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return val;
	}

	public static string GetScriptType()
	{
		string result = "'SCRIPT','DEMAND'";
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\scripttype.json"))
		{
			try
			{
				IList<ScriptTypeMapModel> list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
				if (list != null)
				{
					IEnumerable<string> enumerable = list.Select((ScriptTypeMapModel a) => a.tpid);
					if (enumerable.Count() > 0)
					{
						result = string.Join(",", enumerable);
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static string GetPCManage(string pType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IList<ScriptTypeMapModel> source = new List<ScriptTypeMapModel>();
		new ScriptTypeMapModel();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\pcmanage.json"))
		{
			try
			{
				source = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return (from a in source
			where a.tp == pType
			select a.tpid).FirstOrDefault();
	}

	public static IList<ScriptTypeMapModel> GetDisablePCManageClearHtmlId()
	{
		IList<ScriptTypeMapModel> result = new List<ScriptTypeMapModel>();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\pcmanagedisable.json"))
		{
			try
			{
				result = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static ScriptTypeMapModel GetStopService(string Type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		ScriptTypeMapModel result = new ScriptTypeMapModel();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\stopService.json"))
		{
			try
			{
				result = (from a in JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd())
					where a.tp == Type
					select a).FirstOrDefault();
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static IList<ScriptTypeMapModel> GetDisableMappingSheet()
	{
		IList<ScriptTypeMapModel> result = new List<ScriptTypeMapModel>();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\mappingdisable.json"))
		{
			try
			{
				result = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static IList<ScriptTypeMapModel> GetDisableICO()
	{
		IList<ScriptTypeMapModel> result = new List<ScriptTypeMapModel>();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\icodisable.json"))
		{
			try
			{
				result = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static List<ScriptTypeMapModel> GetMainPageDisable()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		List<ScriptTypeMapModel> result = new List<ScriptTypeMapModel>();
		new ScriptTypeMapModel();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\MainPageDisabled.json"))
		{
			try
			{
				result = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return result;
	}

	public static string GetEnable(string pType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IList<ScriptTypeMapModel> source = new List<ScriptTypeMapModel>();
		new ScriptTypeMapModel();
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\eccenable.json"))
		{
			try
			{
				source = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return (from a in source
			where a.tp == pType
			select a.tpid).FirstOrDefault();
	}

	public static IList<ScriptTypeMapModel> GetUNType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		IList<ScriptTypeMapModel> list = new List<ScriptTypeMapModel>();
		ScriptTypeMapModel val = new ScriptTypeMapModel();
		val.tp = "0";
		val.tpid = "avg";
		list.Add(val);
		val.tp = "1";
		val.tpid = "sum";
		list.Add(val);
		val.tp = "2";
		val.tpid = "sum";
		list.Add(val);
		val.tp = "3";
		val.tpid = "sum";
		list.Add(val);
		val.tp = "4";
		val.tpid = "sum";
		list.Add(val);
		val.tp = "5";
		val.tpid = "sum";
		list.Add(val);
		val.tp = "6";
		val.tpid = "max";
		list.Add(val);
		val.tp = "7";
		val.tpid = "min";
		list.Add(val);
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\untype.json"))
		{
			try
			{
				list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return list;
	}

	private static List<string> getKeypairs(string temp, string split)
	{
		List<string> list = new List<string>();
		int num = temp.IndexOf(split);
		list.Add(temp.Substring(0, num));
		list.Add(temp.Substring(num + 1));
		return list;
	}

	public static string GetConnStr(string pDBType, string pClass = "1")
	{
		string result = "";
		string[] array = new string[0];
		List<string> list = new List<string>();
		string connectionString = WebConfigurationManager.ConnectionStrings["Constr" + pClass].ConnectionString;
		new List<string>();
		if (!(pDBType == "MSSQL"))
		{
			if (pDBType == "PostgreSQL")
			{
				result = connectionString;
			}
		}
		else
		{
			result = connectionString.Replace("Server", "Data Source").Replace("Database", "Initial Catalog").Replace("Encoding=UNICODE;", "")
				.Replace("Port=5432;", "");
			string[] array2 = result.Split(';');
			foreach (string text in array2)
			{
				if (!(text != ""))
				{
					continue;
				}
				array = getKeypairs(text, "=").ToArray();
				if (array[0].Trim().ToUpper() != "")
				{
					if (array[0].Trim().ToUpper() == "USER ID")
					{
						string text2 = aesDecryptBase64(array[1].Trim(), DaoConst.encodeString);
						list.Add("User ID = " + ((text2 == "") ? array[1].Trim() : text2));
					}
					else if (array[0].Trim().ToUpper() == "PASSWORD")
					{
						string text3 = aesDecryptBase64(array[1].Trim(), DaoConst.encodeString);
						list.Add("Password = " + ((text3 == "") ? array[1].Trim() : text3));
					}
					else
					{
						list.Add(text);
					}
				}
			}
			result = string.Join(";", list);
		}
		return result;
	}

	public static void ClearCookie()
	{
		int count = HttpContext.Current.Request.Cookies.Count;
		for (int i = 0; i < count; i++)
		{
			string name = HttpContext.Current.Request.Cookies[i].Name;
			if (HttpContext.Current.Request.Cookies[name] != null)
			{
				HttpCookie httpCookie = new HttpCookie(name);
				HttpContext.Current.Response.Cookies.Remove(name);
				httpCookie.Expires = DateTime.Now.AddYears(-1);
				HttpContext.Current.Response.Cookies.Add(httpCookie);
				HttpContext.Current.Response.Cookies[name].Expires = DateTime.Now.AddYears(-1);
			}
		}
	}

	public static string GetIP4Address()
	{
		string text = string.Empty;
		IPAddress[] hostAddresses = Dns.GetHostAddresses(HttpContext.Current.Request.UserHostAddress);
		foreach (IPAddress iPAddress in hostAddresses)
		{
			if (iPAddress.AddressFamily.ToString() == "InterNetwork")
			{
				text = iPAddress.ToString();
				break;
			}
		}
		if (text != string.Empty)
		{
			return text;
		}
		hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
		foreach (IPAddress iPAddress2 in hostAddresses)
		{
			if (iPAddress2.AddressFamily.ToString() == "InterNetwork")
			{
				text = iPAddress2.ToString();
				break;
			}
		}
		return text;
	}

	public static string _getQueryString(string _QueryString, string _Variable)
	{
		try
		{
			string result = "";
			if (_QueryString != null)
			{
				string[] array = Encoding.Default.GetString(Convert.FromBase64String(_QueryString.Replace("+", " "))).Split('&');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('=');
					if (array2[0] == _Variable)
					{
						result = array2[1];
						break;
					}
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			Common.writeLog("DataHandlerCommon.cs", _QueryString + "  " + ex.Message);
			return "";
		}
	}

	public static string _EncodeQueryString(string _Parameters)
	{
		try
		{
			string result = "";
			if (_Parameters != null)
			{
				result = Convert.ToBase64String(Encoding.UTF8.GetBytes(_Parameters));
			}
			return result;
		}
		catch (Exception ex)
		{
			Common.writeLog("DataHandlerCommon.cs", _Parameters + " " + ex.Message);
			return "";
		}
	}

	public static string GetWebConfigSetting(string pType, out string pError)
	{
		string result = "";
		pError = "";
		try
		{
			result = WebConfigurationManager.AppSettings[pType].ToString().Trim();
		}
		catch (Exception ex)
		{
			pError = pType + "--" + ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
		return result;
	}

	public static void SetCulture(string pName, out string pError)
	{
		pError = "";
		try
		{
			CultureInfo cultureInfo = new CultureInfo(pName);
			if (cultureInfo.NumberFormat.NumberDecimalSeparator != ".")
			{
				cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
			}
			Thread.CurrentThread.CurrentCulture = cultureInfo;
			Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;
		}
		catch (Exception ex)
		{
			pError = pName + "--" + ex.Message;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, pError);
		}
	}

	public static string GetCulture()
	{
		return Thread.CurrentThread.CurrentCulture.Name;
	}

	public static Array ReDim(Array origArray, int desiredSize)
	{
		Array array = Array.CreateInstance(origArray.GetType().GetElementType(), desiredSize);
		Array.Copy(origArray, 0, array, 0, Math.Min(origArray.Length, desiredSize));
		return array;
	}

	public static string Base64Encode(string plainText)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
	}

	public static string Base64Decode(string base64EncodedData)
	{
		byte[] bytes = Convert.FromBase64String(base64EncodedData);
		return Encoding.UTF8.GetString(bytes);
	}

	public static bool checkFileName_Special(string filename)
	{
		bool result = false;
		if (filename.IndexOfAny(Path.GetInvalidFileNameChars()) > -1)
		{
			result = true;
		}
		return result;
	}

	public static TEntity ConvertToJsonObject<TEntity>(string pJsonString) where TEntity : class
	{
		try
		{
			return JsonConvert.DeserializeObject<TEntity>(pJsonString);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static string ConvertToJsonString(object pValue)
	{
		return JsonConvert.SerializeObject(pValue);
	}

	public static void _SetXMLNode(string pFile, string pNode, string pLang, string pValue)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = HttpRuntime.AppDomainAppPath + "\\js\\jss\\XML\\" + pFile;
		if (!File.Exists(text))
		{
			return;
		}
		xmlDocument.Load(text);
		try
		{
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("List/" + pLang).ChildNodes)
			{
				if (childNode.LocalName == pNode)
				{
					childNode.InnerText = pValue;
					break;
				}
			}
			xmlDocument.Save(text);
		}
		catch (Exception ex)
		{
			Common.writeLog("_SetXMLNode", pFile + ":" + pNode + ":" + pLang + ex.StackTrace.ToString());
		}
	}

	public static IList<string> _GetCtrlCmps(string pFile)
	{
		IList<string> list = new List<string>();
		string text = "";
		XmlDocument xmlDocument = new XmlDocument();
		string text2 = HttpRuntime.AppDomainAppPath + "\\js\\jss\\XML\\" + pFile;
		if (File.Exists(text2))
		{
			xmlDocument.Load(text2);
			try
			{
				foreach (XmlElement childNode in xmlDocument.SelectSingleNode("List").ChildNodes)
				{
					text = childNode.Name;
					list.Add(text);
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("_GetCtrlCmps", pFile + ex.StackTrace.ToString());
			}
		}
		return list;
	}

	public static IList<string> _GetXMLList(string pFile, string pLang)
	{
		IList<string> list = new List<string>();
		XmlDocument xmlDocument = new XmlDocument();
		string text = HttpRuntime.AppDomainAppPath + "\\js\\jss\\XML\\" + pFile;
		if (File.Exists(text))
		{
			xmlDocument.Load(text);
			try
			{
				foreach (XmlElement childNode in xmlDocument.SelectSingleNode("List/" + pLang).ChildNodes)
				{
					list.Add(childNode.LocalName + ";" + childNode.InnerText);
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("_GetXMLList", pFile + ":" + pLang + ex.StackTrace.ToString());
			}
		}
		return list;
	}

	public static string _GetNode(string pFile, string parentNode, string pNode, string pLang)
	{
		string result = "";
		XmlDocument xmlDocument = new XmlDocument();
		string text = HttpRuntime.AppDomainAppPath + "\\js\\jss\\XML\\" + pFile;
		if (File.Exists(text))
		{
			try
			{
				xmlDocument.Load(text);
				foreach (XmlElement childNode in xmlDocument.SelectSingleNode(parentNode + "/" + pLang).ChildNodes)
				{
					if (childNode.LocalName == pNode)
					{
						result = childNode.InnerText;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("_GetXMLNode", pFile + ":" + pNode + ":" + pLang + ex.StackTrace.ToString());
			}
		}
		return result;
	}

	public static string _GetXMLNode(string pFile, string pNode, string pLang)
	{
		string result = "";
		XmlDocument xmlDocument = new XmlDocument();
		string text = HttpRuntime.AppDomainAppPath + "\\js\\jss\\XML\\" + pFile;
		if (File.Exists(text))
		{
			try
			{
				xmlDocument.Load(text);
				foreach (XmlElement childNode in xmlDocument.SelectSingleNode("List/" + pLang).ChildNodes)
				{
					if (childNode.LocalName == pNode)
					{
						result = childNode.InnerText;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("_GetXMLNode", pFile + ":" + pNode + ":" + pLang + ex.StackTrace.ToString());
			}
		}
		return result;
	}

	public static DataTable LinqQueryToDataTable<T>(IEnumerable<T> query)
	{
		DataTable dataTable = new DataTable();
		PropertyInfo[] array = null;
		foreach (T item in query)
		{
			PropertyInfo[] array2;
			if (array == null)
			{
				array = item.GetType().GetProperties();
				array2 = array;
				foreach (PropertyInfo propertyInfo in array2)
				{
					Type type = propertyInfo.PropertyType;
					if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						type = type.GetGenericArguments()[0];
					}
					dataTable.Columns.Add(propertyInfo.Name, type);
				}
			}
			DataRow dataRow = dataTable.NewRow();
			array2 = array;
			foreach (PropertyInfo propertyInfo2 in array2)
			{
				dataRow[propertyInfo2.Name] = propertyInfo2.GetValue(item, null) ?? DBNull.Value;
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public static IEnumerable<DIAE_hdMapModel> _ReturnHoliday(int pYear, string pType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		DateTime dateTime = Convert.ToDateTime(pYear + "-01-01 00:00:00");
		DateTime dateTime2 = Convert.ToDateTime(pYear + "-12-31 00:00:00");
		IList<DIAE_hdMapModel> list = new List<DIAE_hdMapModel>();
		DIAE_hdMapModel val = new DIAE_hdMapModel();
		while (dateTime < dateTime2)
		{
			val = new DIAE_hdMapModel();
			if (pType == "2")
			{
				if (dateTime.DayOfWeek == DayOfWeek.Sunday || dateTime.DayOfWeek == DayOfWeek.Saturday)
				{
					val.ts = dateTime;
					val.cm = ((dateTime.DayOfWeek == DayOfWeek.Sunday) ? "SunDay" : "Saturday");
					val.cty = ((dateTime.DayOfWeek == DayOfWeek.Sunday) ? "Sun" : "Sat");
					list.Add(val);
				}
			}
			else if (pType == "1" && dateTime.DayOfWeek == DayOfWeek.Sunday)
			{
				val.ts = dateTime;
				val.cm = "SunDay";
				val.cty = "Sun";
				list.Add(val);
			}
			dateTime = dateTime.AddDays(1.0);
		}
		return list.AsEnumerable();
	}

	public static ChartTimeModel GetDaysOfSeason(int pYear, decimal pMonth)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		decimal num = 3m;
		ChartTimeModel val = new ChartTimeModel();
		decimal num2 = pMonth / num;
		if (num2 <= 1m)
		{
			val.ChartStartTime = pYear + "-01-01 00:00:00";
			val.ChartEndTime = pYear + "-03-31 23:59:59";
		}
		else if (num2 > 1m && num2 <= 2m)
		{
			val.ChartStartTime = pYear + "-04-01 00:00:00";
			val.ChartEndTime = pYear + "-06-30 23:59:59";
		}
		else if (num2 > 2m && num2 <= 3m)
		{
			val.ChartStartTime = pYear + "-07-01 00:00:00";
			val.ChartEndTime = pYear + "-09-30 23:59:59";
		}
		else if (num2 > 3m && num2 <= 4m)
		{
			val.ChartStartTime = pYear + "-10-01 00:00:00";
			val.ChartEndTime = pYear + "-12-31 23:59:59";
		}
		return val;
	}

	public static ChartTimeModel GetDaysOfWeeks(int pYear, int pIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChartTimeModel val = new ChartTimeModel();
		DateTime minValue = DateTime.MinValue;
		DateTime minValue2 = DateTime.MinValue;
		if (pYear >= 1700 && pYear <= 9999)
		{
			if (pIndex >= 1 && pIndex <= 53)
			{
				DateTime dateTime = new DateTime(pYear, 1, 1);
				DateTime dateTime2 = new DateTime(pYear + 1, 1, 1).AddMilliseconds(-1.0);
				int num = 0;
				if (Convert.ToInt32(dateTime.DayOfWeek.ToString("d")) > 0)
				{
					num = Convert.ToInt32(dateTime.DayOfWeek.ToString("d"));
				}
				if (num == 7)
				{
					num = 0;
				}
				if (pIndex == 1)
				{
					minValue = dateTime;
					minValue2 = ((num != 6) ? dateTime.AddDays(6 - num) : minValue);
				}
				else
				{
					minValue = dateTime.AddDays(7 - num + (pIndex - 2) * 7);
					minValue2 = minValue.AddDays(6.0);
					if (minValue2 > dateTime2)
					{
						minValue2 = dateTime2;
					}
				}
				if (minValue > dateTime2)
				{
					return val;
				}
				val.ChartStartTime = minValue.ToString("yyyy-MM-dd 00:00:00");
				val.ChartEndTime = minValue2.ToString("yyyy-MM-dd 00:00:00");
				return val;
			}
			return val;
		}
		return val;
	}

	public static DIAE_pgMultiModel getDefaultConfigPageModel()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DIAE_pgMultiModel val = new DIAE_pgMultiModel();
		string kidValue = DaoConst.KidValue;
		DateTime now = DateTime.Now;
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\configurationPage.json"))
		{
			try
			{
				val = JsonConvert.DeserializeObject<DIAE_pgMultiModel>(streamReader.ReadToEnd());
				val.pg.kid = kidValue;
				val.pg.ts = now;
				foreach (DIAE_eq item in val.eq)
				{
					item.kid = kidValue;
					item.ts = now;
				}
				foreach (DIAE_ch item2 in val.ch)
				{
					item2.kid = kidValue;
					item2.ts = now;
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return val;
	}

	public static string GetPLCModel(string Category, string Type)
	{
		string[] pValue = new string[0];
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\plcModel.json"))
		{
			try
			{
				IList<PLCModelType> list = JsonConvert.DeserializeObject<List<PLCModelType>>(streamReader.ReadToEnd());
				if (list != null)
				{
					IEnumerable<List<string>> source = from a in list
						where a.modelCategory == Category && a.modelType == Type
						select a.modelList;
					if (source.Count() > 0)
					{
						pValue = source.FirstOrDefault().ToArray();
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return ConvertToJsonString(pValue);
	}

	public static MessageModel StopService(string type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = true;
		try
		{
			new Process();
			Process process = new Process();
			process.StartInfo.Verb = "runas";
			process.StartInfo.FileName = HttpRuntime.AppDomainAppPath + "\\killCEBC.bat";
			process.Start();
			process.WaitForExit();
			process.Close();
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message.ToString();
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
		}
		return val;
	}

	public static string GetConfigurationComponentList()
	{
		string[] pValue = new string[0];
		using (StreamReader streamReader = new StreamReader(HttpRuntime.AppDomainAppPath + "\\js\\jss\\json\\configurationComponent.json"))
		{
			try
			{
				IList<ScriptTypeMapModel> list = JsonConvert.DeserializeObject<List<ScriptTypeMapModel>>(streamReader.ReadToEnd());
				if (list != null)
				{
					IEnumerable<string> source = list.Select((ScriptTypeMapModel a) => a.tpid);
					if (source.Count() > 0)
					{
						pValue = source.ToArray();
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			}
		}
		return ConvertToJsonString(pValue);
	}
}
