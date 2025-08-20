using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_eqHandler : DiaHttpHandlerBase
{
	public override void DoPost(HttpContext context)
	{
	}

	public override void DoGet(HttpContext context)
	{
		string text = (context.Request.QueryString["ttype"] ?? "").ToUpper();
		if (!(text == "GETEQLIST"))
		{
			if (text == "GETOBJECT")
			{
				_GetDeviceObject(context);
			}
		}
		else
		{
			GETEQLIST(context);
		}
	}

	public override void DoPut(HttpContext context)
	{
	}

	public override void DoDelete(HttpContext context)
	{
	}

	private void GETEQLIST(HttpContext pContext)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		string pError = "";
		string text = pContext.Request.QueryString["pKid"] ?? string.Empty;
		string value = pContext.Request.QueryString["pHier"] ?? string.Empty;
		string value2 = pContext.Request.QueryString["pAg"] ?? string.Empty;
		IEnumerable<ComboItemModel<int, string>> eQDDL = DIAE_eqSQLRepository.GetEQDDL(new DIAE_EQQbeModel
		{
			EQ_Kid = ((text == "") ? DaoConst.KidValue : text),
			EQ_Hier = Convert.ToInt16(value),
			EQ_Ag = Convert.ToInt16(value2)
		}, out pError);
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(eQDDL));
		pContext.Response.End();
	}

	private void _GetDeviceObject(HttpContext pContext)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		string s = pContext.Request.QueryString["eid"] ?? "0";
		DIAE_EQQbeModel pQbe = new DIAE_EQQbeModel
		{
			EQ_Kid = currentKid,
			EQ_Id = int.Parse(s),
			EQ_Del = "0"
		};
		string response = string.Empty;
		string pError = "";
		try
		{
			IEnumerable<DIAE_EQMapModel> eQCollectionBy = DIAE_eqSQLRepository.GetEQCollectionBy(pQbe, out pError);
			response = ((pError.Trim().Length != 0) ? DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = pError
			}) : DataHandlerCommon.ConvertToJsonString(eQCollectionBy.ToList()));
		}
		catch (Exception ex)
		{
			HandleErrorResponse(ex, ref response);
		}
		finally
		{
			WrapResponse(pContext, response);
		}
	}
}
