using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using DiaConst;
using Jose;

public class JwtAuthFilter : ActionFilterAttribute
{
	public override void OnActionExecuting(HttpActionContext actionContext)
	{
		string stringKey = DaoConst.stringKey;
		HttpRequestMessage request = actionContext.Request;
		if (!WithoutVerifyToken(request.RequestUri.ToString()))
		{
			if (request.Headers.Authorization == null || request.Headers.Authorization.Scheme != "Bearer")
			{
				throw new Exception("Lost Token");
			}
			Dictionary<string, object> dictionary = JWT.Decode<Dictionary<string, object>>(request.Headers.Authorization.Parameter, (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null);
			if (IsTokenExpired(dictionary["Exp"].ToString()))
			{
				throw new Exception("Token Expired");
			}
		}
		((ActionFilterAttribute)this).OnActionExecuting(actionContext);
	}

	public bool WithoutVerifyToken(string requestUri)
	{
		if (requestUri.EndsWith("/Login"))
		{
			return true;
		}
		if (requestUri.Contains("/Login?"))
		{
			return true;
		}
		if (requestUri.EndsWith("/PostEquip"))
		{
			return true;
		}
		if (requestUri.EndsWith("/PostOPCUACEquip"))
		{
			return true;
		}
		if (requestUri.EndsWith("/PostImageByEquipId"))
		{
			return true;
		}
		if (requestUri.Contains("/setLanguage?"))
		{
			return true;
		}
		return false;
	}

	public bool IsTokenExpired(string dateTime)
	{
		return Convert.ToDateTime(dateTime) < DateTime.Now.ToUniversalTime();
	}
}
