using System.Net.Http;
using System.Web.Http;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_wlController : DiaApiBase
{
	private string errMsgTemplate = "[DiaDIAE_wl - {0}] Invalid Json String";

	[HttpGet]
	public HttpResponseMessage GetCountries([FromUri] string lang)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (lang == "")
		{
			return convertFailJson("fail");
		}
		DIAE_cty_langQbeModel val = new DIAE_cty_langQbeModel
		{
			lang = lang,
			OrderBy = "code"
		};
		int pTotal = 0;
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_cty_langSQLRepository.GetCollectionby(val, out pTotal));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetCities([FromUri] string lang, string country)
	{
		if (string.IsNullOrEmpty(country))
		{
			return convertFailJson("fail");
		}
		if (string.IsNullOrEmpty(lang))
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_wlSQLRepository.GetCollectionby(country, lang));
		return convertSuccessJson(jsonFormat);
	}

	[HttpGet]
	[ApiBasicAuthenticationFilter(47, 2)]
	public HttpResponseMessage GetCountry([FromUri] string city)
	{
		if (string.IsNullOrEmpty(city))
		{
			return convertFailJson("fail");
		}
		string jsonFormat = DataHandlerCommon.ConvertToJsonString(DIAE_wlSQLRepository.GetObject(city));
		return convertSuccessJson(jsonFormat);
	}
}
