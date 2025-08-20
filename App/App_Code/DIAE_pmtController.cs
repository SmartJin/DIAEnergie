using System.Net.Http;
using System.Web.Http;
using DiaConst;
using Lib.Domain.MapModels;

public class DIAE_pmtController : DiaApiBase
{
	private string errMsgTemplate = "[DiaDIAE_pmt - {0}] Invalid Json String";

	[HttpPost]
	public HttpResponseMessage NeverShowExpiredMessage([FromUri] int value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_pmtSQLRepository.Modify(new DIAE_pmtMapModel
		{
			kid = DaoConst.KidValue,
			pnm = "NeverShowExpiredMessage",
			vl = value.ToString()
		}));
		return convertSuccessJson(jsonFormat);
	}
}
