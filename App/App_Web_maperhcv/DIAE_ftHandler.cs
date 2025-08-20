using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lib.Domain;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_ftHandler : DiaHttpHandlerBase
{
	public override void DoPost(HttpContext context)
	{
		string text = (context.Request.Form["api"] ?? "").ToUpper();
		if (text == "UPD_FT_BY_ID")
		{
			_UpdateFtByID(context);
		}
	}

	public override void DoGet(HttpContext context)
	{
		string text = (context.Request.QueryString["api"] ?? "").ToUpper();
		if (text == "GET_FT_BY_UNM")
		{
			_GetFtByUnm(context);
		}
	}

	public override void DoPut(HttpContext context)
	{
		string text = (context.Request.Form["api"] ?? "").ToUpper();
		if (text == "ADD_FT_BY_UNM")
		{
			_AddFtByName(context);
		}
	}

	public override void DoDelete(HttpContext context)
	{
		string text = (context.Request.Form["api"] ?? "").ToUpper();
		if (text == "DELETE_FT_BY_ID")
		{
			_DeleteFtByID(context);
		}
	}

	private void _GetFtByUnm(HttpContext context)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		string text = context.Request.QueryString["kid"] ?? "";
		if (text.Trim().Length == 0)
		{
			text = currentKid;
		}
		string pgid = context.Request.QueryString["pgid"] ?? "";
		string s = context.Request.QueryString["ftid"] ?? "0";
		DIAE_ftv2QbeModel qbeObj = new DIAE_ftv2QbeModel
		{
			ftid = int.Parse(s),
			kid = text,
			unm = currentUserName,
			pgid = pgid,
			OrderBy = "fnm",
			del = "0"
		};
		string response = string.Empty;
		try
		{
			response = DataHandlerCommon.ConvertToJsonString(new DIAE_ftSQLRepository().GetCollectionBy((GenericQbeModel)(object)qbeObj).ToList());
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(context, response);
		}
	}

	private void _DeleteFtByID(HttpContext context)
	{
		string text = context.Request.Form["kid"] ?? "";
		if (text.Trim().Length == 0)
		{
			text = currentKid;
		}
		string s = context.Request.Form["ft_id"] ?? "0";
		string response = string.Empty;
		try
		{
			new DIAE_ftSQLRepository().UpdateFavObject(text, short.Parse(s));
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(context, response);
		}
	}

	private void _UpdateFtByID(HttpContext context)
	{
		string text = context.Request.Form["kid"] ?? "";
		if (text.Trim().Length == 0)
		{
			text = currentKid;
		}
		string s = context.Request.Form["ft_id"] ?? "0";
		string fnm = context.Request.Form["ftl"] ?? "";
		string response = string.Empty;
		try
		{
			new DIAE_ftSQLRepository().UpdateFavObject(text, short.Parse(s), fnm);
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(context, response);
		}
	}

	private void _AddFtByName(HttpContext context)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		string text = context.Request.Form["kid"] ?? "";
		if (text.Trim().Length == 0)
		{
			text = currentKid;
		}
		string response = string.Empty;
		try
		{
			string[] array = context.Request.Form["ftl"].Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] += text;
			}
			DIAE_ft obj = new DIAE_ft
			{
				kid = text,
				unm = currentUserName,
				ftl = string.Join(";", new List<string>(array).ToArray()),
				fnm = context.Request.Form["fnm"],
				pgid = context.Request.Form["pgid"]
			};
			new DIAE_ftSQLRepository().InsertFavObject(obj);
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(context, response);
		}
	}
}
