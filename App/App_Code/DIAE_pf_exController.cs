using System.Net.Http;
using System.Web.Http;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_pf_exController : DiaApiBase
{
	[HttpPost]
	[ApiBasicAuthenticationFilter(42, 1)]
	public HttpResponseMessage Post([FromBody] DIAE_pf_exMapModel model)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		if (model == null)
		{
			return convertFailJson("fail");
		}
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string[] array = model.date.Split(',');
		string[] array2 = model.data.Split(',');
		string[] array3 = model.reg_ind_id.Split(',');
		string[] array4 = model.data_cal.Split(',');
		if (array.Length == array2.Length && array2.Length == array3.Length && array3.Length == array4.Length)
		{
			if (DIAE_pf_exSQLRepository.Delete(model.pfid).IsCompleted)
			{
				DIAE_pf_exMapModel val2 = new DIAE_pf_exMapModel();
				for (int i = 0; i < array.Length; i++)
				{
					val2.pfid = model.pfid;
					val2.del = model.del;
					val2.date = array[i];
					val2.data = array2[i];
					val2.reg_ind_id = array3[i];
					val2.data_cal = array4[i];
					val2.sn = model.sn;
					val = ((model.sn != 0) ? DIAE_pf_exSQLRepository.Modify(val2) : DIAE_pf_exSQLRepository.Create(val2));
				}
			}
			string jsonFormat = DataHandlerCommon.ConvertToJsonString(val);
			return convertSuccessJson(jsonFormat);
		}
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	public string Get(int id)
	{
		return "value";
	}

	public void Put(int id, [FromBody] string value)
	{
	}

	[HttpGet]
	public HttpResponseMessage GetListById(int pfid, int reg_ind_id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pf_exSQLRepository.GetCollecgtionBy(new DIAE_pf_exQbeModel
		{
			pfid = pfid,
			reg_ind_id = reg_ind_id
		}));
		return convertSuccessJson(jsonFormat);
	}

	[HttpDelete]
	public HttpResponseMessage Delete([FromUri] int pfid)
	{
		if (pfid == 0)
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pf_exSQLRepository.Delete(pfid));
		return convertSuccessJson(jsonFormat);
	}
}
