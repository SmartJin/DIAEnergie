using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using DiaConst;
using Jose;
using Lib.Domain.MapModels;

public class BasicAuthenticationFilter : AuthorizationFilterAttribute
{
	private int _ModuleKey;

	private int _ActionType = 3;

	public BasicAuthenticationFilter()
	{
	}

	public BasicAuthenticationFilter(int ModuleKey, int ActionType)
	{
		_ModuleKey = ModuleKey;
		_ActionType = ActionType;
	}

	public override void OnAuthorization(HttpActionContext actionContext)
	{
		if (WithoutVerifyToken(actionContext.Request.RequestUri.ToString()))
		{
			return;
		}
		int num = ParseAuthorizationHeader(actionContext);
		if (num == 0)
		{
			Challenge(actionContext);
		}
		else if (_ModuleKey != 0)
		{
			if (!OnAuthorizeUser(_ModuleKey, _ActionType, num))
			{
				Challenge(actionContext);
			}
			else
			{
				((AuthorizationFilterAttribute)this).OnAuthorization(actionContext);
			}
		}
	}

	private bool IsTokenExpired(string dateTime)
	{
		return Convert.ToDateTime(dateTime) < DateTime.Now.ToUniversalTime();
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

	protected virtual bool OnAuthorizeUser(int ModuleKey, int ActionType, int userId)
	{
		bool result = false;
		if (userId == 0)
		{
			return false;
		}
		IEnumerable<DIAE_privfuncmapMapModel> multiObject_FuncByUser = DIAE_privgrpSQLRepository.GetMultiObject_FuncByUser(userId);
		if (multiObject_FuncByUser != null && multiObject_FuncByUser.Where((DIAE_privfuncmapMapModel a) => a.func_id == ModuleKey && a.lev_id <= ActionType).FirstOrDefault() != null)
		{
			result = true;
		}
		return result;
	}

	protected virtual int ParseAuthorizationHeader(HttpActionContext actionContext)
	{
		string text = null;
		AuthenticationHeaderValue authorization = actionContext.Request.Headers.Authorization;
		if (authorization != null && authorization.Scheme == "Bearer")
		{
			text = authorization.Parameter;
		}
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		string text2 = text;
		string stringKey = DaoConst.stringKey;
		string text3 = "";
		int result = 0;
		if (text2 != "undefined")
		{
			Dictionary<string, object> dictionary = JWT.Decode<Dictionary<string, object>>(text2.Replace("Bearer ", ""), (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (JwtSettings)null);
			if (IsTokenExpired(dictionary["Exp"].ToString()))
			{
				throw new Exception("Token Expired");
			}
			if (dictionary["Account"] != null)
			{
				text3 = dictionary["Account"].ToString();
			}
		}
		if (text3 != "")
		{
			DIAE_usMapModel val = DIAE_usSQLRepository.GetObject(text3);
			if (val != null)
			{
				result = val.uid;
			}
		}
		return result;
	}

	private void Challenge(HttpActionContext actionContext)
	{
		throw new Exception(DaoConst.noAuthority);
	}
}
