using System;
using System.Runtime.Remoting.Messaging;
using System.Web;
using DiaConst;

namespace AuthorizeR;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public sealed class AuthRMethodAttribute : Attribute
{
	public bool _isauth;

	public string _user = "";

	public AuthRMethodAttribute()
	{
	}

	public AuthRMethodAttribute(string page, short action)
	{
		if (HttpContext.Current.Request.Cookies.Get("token") == null)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string value = HttpContext.Current.Request.Cookies.Get("token").Value;
		_user = DataHandlerCommon.tokenToUser(value);
		string value2 = HttpContext.Current.Request.Cookies["_lang"].Value;
		string kidValue = DaoConst.KidValue;
		if (DIAE_privusergrpSQLRepository.IsAuthorityPage(_user, page, kidValue, (value2 == null) ? "zh-tw" : value2).lev_id <= action)
		{
			_isauth = true;
		}
	}

	public IMessageSink GetObjectSink(MarshalByRefObject obj, IMessageSink next)
	{
		return new AuthorizeRHandler(next);
	}
}
