using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class DIAE_pfController : DiaApiBase
{
	[HttpPost]
	[ApiBasicAuthenticationFilter(42, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_pfMapModel model)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (model == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		val = ((model.sn != 0) ? DIAE_pfSQLRepository.Modify(model) : DIAE_pfSQLRepository.Create(model));
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetRegIndById(int reg_id)
	{
		if (reg_id == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAEs_reg_indSQLRepository.GetCollectionby(reg_id));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetPFChart(int pf_id)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		string text = "";
		if (pf_id == 0)
		{
			return convertFailJson("fail");
		}
		DIAE_pfMapModel val = DIAE_pfSQLRepository.GetObject(pf_id);
		if (val.sn == 0)
		{
			return convertFailJson("fail");
		}
		IEnumerable<DIAE_regMapModel> listBySn = DIAE_regSQLRepository.GetListBySn(val.reg_id);
		if (listBySn == null)
		{
			return convertFailJson("fail");
		}
		if (listBySn.Count() == 0)
		{
			return convertFailJson("fail");
		}
		JObject val2 = new JObject();
		((JContainer)val2).Add((object)new JProperty("reg_id", (object)val.reg_id));
		((JContainer)val2).Add((object)new JProperty("datetp", (object)listBySn.FirstOrDefault().datetp));
		((JContainer)val2).Add((object)new JProperty("sdate", (object)Convert.ToDateTime(listBySn.FirstOrDefault().sdate).ToString("yyyy-MM-dd")));
		((JContainer)val2).Add((object)new JProperty("edate", (object)Convert.ToDateTime(listBySn.FirstOrDefault().edate).ToString("yyyy-MM-dd")));
		string data = ((JToken)val2).ToString((Formatting)0, Array.Empty<JsonConverter>());
		string model = listBySn.FirstOrDefault().model;
		string kidValue = DaoConst.KidValue;
		IREG_WAPI iREG_WAPI = ((!(model == "COP")) ? new REG_LINEAR(data, kidValue) : new REG_COP(data, kidValue));
		DataTable EnergySave = new DataTable();
		text = iREG_WAPI.GetPerFmce(pf_id, out EnergySave);
		return convertSuccessJson(text);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetAll()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pfSQLRepository.GetAll());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetRegList()
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetList());
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetObject(int sn)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (sn == 0)
		{
			return convertFailJson("fail");
		}
		new DIAE_pfMapModel();
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pfSQLRepository.GetObject(sn));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 2)]
	public HttpResponseMessage GetRegListBySn(int sn)
	{
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_regSQLRepository.GetListBySn(sn));
		return convertSuccessJson(jsonFormat);
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	[HttpDelete]
	[HttpGet]
	[ApiBasicAuthenticationFilter(42, 1)]
	public HttpResponseMessage Delete(int sn)
	{
		if (sn == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pfSQLRepository.Delete(sn));
		return convertSuccessJson(jsonFormat);
	}
}
