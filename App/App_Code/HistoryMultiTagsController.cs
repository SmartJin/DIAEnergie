using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.MapModels;

public class HistoryMultiTagsController : DiaApiBase
{
	[HttpGet]
	[ApiBasicAuthenticationFilter(37, 2)]
	public HttpResponseMessage GET_LOOP_MAIN_UNIT(short hier_id, short egy_id)
	{
		if (hier_id != 0 && egy_id != 0)
		{
			string kidValue = DaoConst.KidValue;
			string jsonFormat = "{ \"unit\": \"\" }";
			try
			{
				List<DIAE_loopmapMapModel> list = new List<DIAE_loopmapMapModel>();
				DIAE_loopmapMapModel val = DIAE_loopmapSQLRepository.GetObject(hier_id, egy_id, kidValue, pIsLoop: true);
				if (val.tid != 0)
				{
					list.Add(val);
				}
				val = DIAE_loopmapSQLRepository.GetObject(hier_id, egy_id, kidValue, pIsLoop: false);
				if (val.tid != 0)
				{
					list.Add(val);
				}
				if (list.Count != 0)
				{
					DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(list[0].tid, kidValue);
					jsonFormat = "{ \"unit\": \"" + val2.Tag_Unit + "\" }";
				}
			}
			catch (Exception ex)
			{
				return convertFailJson("fail" + ex.Message.ToString());
			}
			return convertSuccessJson(jsonFormat);
		}
		return convertFailJson("fail");
	}

	[HttpGet]
	public HttpResponseMessage _GetEnergyTypeObjectByID(short egy_id)
	{
		if (egy_id == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_energytypeSQLRepository.GetObject(egy_id, DaoConst.KidValue));
		return convertSuccessJson(jsonFormat);
	}

	public string Get(int id)
	{
		return "value";
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	public void Delete(int id)
	{
	}
}
