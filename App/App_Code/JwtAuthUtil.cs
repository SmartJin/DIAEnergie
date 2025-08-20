using System;
using System.Collections.Generic;
using System.Text;
using DiaConst;
using Jose;

public class JwtAuthUtil
{
	public string GenerateToken(string account, int days)
	{
		string stringKey = DaoConst.stringKey;
		return JWT.Encode((object)new Dictionary<string, object>
		{
			{ "Account", account },
			{
				"Exp",
				DateTime.Now.AddDays(days).ToUniversalTime()
			},
			{
				"JTI",
				Guid.NewGuid()
			}
		}, (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (IDictionary<string, object>)null, (JwtSettings)null);
	}

	public string GenerateTokenForRealLogin(string account, int minutes)
	{
		string stringKey = DaoConst.stringKey;
		return JWT.Encode((object)new Dictionary<string, object>
		{
			{ "Account", account },
			{
				"Exp",
				DateTime.Now.AddMinutes(minutes).ToUniversalTime()
			},
			{
				"JTI",
				Guid.NewGuid()
			}
		}, (object)Encoding.UTF8.GetBytes(stringKey), (JwsAlgorithm)3, (IDictionary<string, object>)null, (JwtSettings)null);
	}
}
