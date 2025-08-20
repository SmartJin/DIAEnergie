using System.Collections.Generic;
using System.Linq;
using Lib.Domain.MapModels;

public class ApiBasicAuthenticationFilter : BasicAuthenticationFilter
{
	public ApiBasicAuthenticationFilter()
	{
	}

	public ApiBasicAuthenticationFilter(int ModuleKey, int ActionType)
		: base(ModuleKey, ActionType)
	{
	}

	protected override bool OnAuthorizeUser(int ModuleKey, int ActionType, int userId)
	{
		bool result = false;
		IEnumerable<DIAE_privfuncmapMapModel> multiObject_FuncByUser = DIAE_privgrpSQLRepository.GetMultiObject_FuncByUser(userId);
		if (multiObject_FuncByUser != null && multiObject_FuncByUser.Where((DIAE_privfuncmapMapModel a) => a.func_id == ModuleKey && a.lev_id <= ActionType).FirstOrDefault() != null)
		{
			result = true;
		}
		return result;
	}
}
