using System.Net.Http;
using System.Web.Http;
using Lib.Domain.ViewModels.WebApi;

namespace WebApi;

public class LoginController : DiaApiBase
{
	[HttpGet]
	public HttpResponseMessage IdelDetect([FromUri] string token)
	{
		bool flag = DataHandlerCommon.checkTokenTimeOut(token);
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(flag));
	}

	[HttpPost]
	public HttpResponseMessage Post([FromBody] LoginViewModel loginRequest)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TokenViewModel val = new TokenViewModel();
		if (DIAE_usSQLRepository.CheckAuth(loginRequest))
		{
			string token = new JwtAuthUtil().GenerateToken(loginRequest.account, 60);
			val.status = true;
			val.token = token;
		}
		else
		{
			val.status = false;
			val.token = "Account Or Password Error";
		}
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}

	[HttpGet]
	public HttpResponseMessage Get([FromUri] LoginViewModel loginRequest)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TokenViewModel val = new TokenViewModel();
		if (DIAE_usSQLRepository.CheckAuth(loginRequest))
		{
			string token = new JwtAuthUtil().GenerateToken(loginRequest.account, 60);
			val.status = true;
			val.token = token;
		}
		else
		{
			val.status = false;
			val.token = "Account Or Password Error";
		}
		return convertSuccessJson(DataHandlerCommon.ConvertToJsonString(val));
	}
}
