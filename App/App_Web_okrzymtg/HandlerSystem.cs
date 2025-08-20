using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using API;
using clComputerBasic;
using DiaConst;
using Lib.Domain.MapModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sys;

public class HandlerSystem : IHttpHandler, IRequiresSessionState
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected O, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected O, but got Unknown
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		if (DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value) == "")
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["ttype"] ?? string.Empty;
		string text2 = context.Request.QueryString["HDid"] ?? string.Empty;
		double num = 0.0;
		switch (text)
		{
		case "HDList":
		{
			objComputerBasic val5 = new objComputerBasic();
			context.Response.Write(JsonConvert.SerializeObject((object)Common.ConvertToDataTable(val5.getDiskCollection(), "HDList"), (Formatting)1));
			break;
		}
		case "GetWebVerion":
			try
			{
				context.Response.Write(DiaAppConfMgr.DIAEnergieVersion);
				break;
			}
			catch (Exception ex)
			{
				context.Response.StatusCode = 500;
				context.Response.Write(ex.Message);
				break;
			}
		case "GetCPUPerformanceNum":
		{
			string value = "";
			API val6 = new API();
			DIAE_pmtMapModel val7 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
			if (val7 != null)
			{
				string text6 = DataHandlerCommon.aesEncryptBase64("CPUCounter", val7.vl);
				value = val6.CommandDCS(text6).ToString();
			}
			num = Convert.ToDouble(value);
			context.Response.Write(num);
			break;
		}
		case "GetMemoryNum":
			num = Convert.ToDouble(SystemSetting.getMemory());
			context.Response.Write(num);
			break;
		case "getLang":
			context.Response.Write(DaoConst.Lang);
			break;
		case "GetHDSpace":
		{
			JArray val = new JArray();
			JArray val2 = new JArray();
			JObject val3 = new JObject();
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string pLang = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
			text3 = DataHandlerCommon._GetXMLNode("pcstate.aspx.xml", "lblUsed", pLang);
			text4 = DataHandlerCommon._GetXMLNode("pcstate.aspx.xml", "lblUnUsed", pLang);
			objComputerBasic val4 = new objComputerBasic();
			val2 = new JArray();
			val2.Add((JToken)new JValue(text3));
			val2.Add((JToken)new JValue(val4.getDiskSize(text2) - val4.getDiskFreeSpace(text2)));
			val.Add((JToken)(object)val2);
			val2 = new JArray();
			val2.Add((JToken)new JValue(text4));
			val2.Add((JToken)new JValue(val4.getDiskFreeSpace(text2)));
			val.Add((JToken)(object)val2);
			((JContainer)val3).Add((object)new JProperty("name", (object)text5));
			((JContainer)val3).Add((object)new JProperty("data", (object)val));
			context.Response.Write(JArray.Parse("[" + ((object)val3).ToString() + "]"));
			break;
		}
		case "getDisableMappingSheet":
		{
			IList<ScriptTypeMapModel> disableMappingSheet = DataHandlerCommon.GetDisableMappingSheet();
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(disableMappingSheet));
			break;
		}
		case "getDisableICO":
		{
			IList<ScriptTypeMapModel> disableICO = DataHandlerCommon.GetDisableICO();
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(disableICO));
			break;
		}
		case "AuthCheck":
			_ResponsAuthCheck(context);
			break;
		}
	}

	private void _ResponsAuthCheck(HttpContext context)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string> { { "status", "false" } };
		try
		{
			DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("LicenseType", DaoConst.KidValue);
			string value = "Device";
			string value2 = "";
			int result = 0;
			DateTime dateTime = new DateTime(1970, 1, 1);
			if (val != null)
			{
				switch (val.vl)
				{
				case "2":
				{
					value = "Software";
					DIAE_pmtMapModel val3 = DIAE_pmtSQLRepository.GetObject("DateLimit", DaoConst.KidValue);
					if (val3 != null)
					{
						value2 = ((!(val3.vl == "9999/12/31")) ? val3.vl : "");
					}
					break;
				}
				case "1":
				{
					value = "Time";
					DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("TimeLicenseExpiredDate", DaoConst.KidValue);
					if (val2 != null)
					{
						int.TryParse(val2.vl, out result);
						value2 = dateTime.AddSeconds(result).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
					}
					break;
				}
				case "0":
					value = "Device";
					break;
				case "-1":
					value = "None";
					break;
				}
			}
			int num = Convert.ToInt32(DataHandlerDBCommon._GetPMTValue("EQLimit", DaoConst.KidValue));
			string text = DataHandlerDBCommon._GetPMTValue("DateLimit", DaoConst.KidValue);
			int num2 = num * 30;
			int usedCount = DIAE_tagSQLRepository.GetUsedCount();
			int usedCount2 = DIAE_eqSQLRepository.GetUsedCount();
			dictionary.Add("eqlimit", num.ToString());
			dictionary.Add("taglimit", num2.ToString());
			dictionary.Add("eqused", usedCount2.ToString());
			dictionary.Add("tagused", usedCount.ToString());
			dictionary.Add("duedate", text.ToString());
			dictionary.Add("licensetypeid", (val != null) ? val.vl : "-1");
			dictionary.Add("licensetype", value);
			dictionary.Add("timelicenseexpireddate", value2);
			if (num != -1)
			{
				dictionary["status"] = "true";
			}
		}
		catch (FormatException ex)
		{
			dictionary["status"] = ex.Message;
		}
		catch (Exception ex2)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex2.Message);
			dictionary["status"] = ex2.Message;
		}
		finally
		{
			context.Response.Write(DataHandlerCommon.ConvertToJsonString(dictionary));
		}
	}
}
