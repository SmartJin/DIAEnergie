using System;
using System.Web;
using DiaConst;
using Lib.Domain.MessageModels;
using Newtonsoft.Json.Linq;

public class HandlerCFGFieldValidate : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		string httpMethod = context.Request.HttpMethod;
		switch (httpMethod)
		{
		default:
			_ = httpMethod == "DELETE";
			break;
		case "GET":
		{
			string token = context.Request.Headers["Authorization"] ?? string.Empty;
			string strA = context.Request.QueryString["api"];
			string fV = context.Request.QueryString["fieldValue"] ?? string.Empty;
			string fID = context.Request.QueryString["fieldId"] ?? string.Empty;
			string fEID = context.Request.QueryString["fieldeqId"] ?? string.Empty;
			string fTID = context.Request.QueryString["fieldtagId"] ?? string.Empty;
			string fLANG = context.Request.QueryString["fieldLang"] ?? string.Empty;
			string fAD = context.Request.QueryString["fieldadr1"] ?? string.Empty;
			string fENGID = context.Request.QueryString["fieldengId"] ?? string.Empty;
			string text = "";
			if (DataHandlerCommon.tokenToUser(token) == "")
			{
				throw new Exception(DaoConst.noAuthority);
			}
			if (string.Compare(strA, "ajaxmEQNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckEquipName(fTID, fEID, fID, fV, fLANG, "Edit");
			}
			else if (string.Compare(strA, "ajaxmCHNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckCHName(fTID, fEID, fID, fV, fLANG, "Edit");
			}
			else if (string.Compare(strA, "ajaxEQNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckEquipName(fTID, fEID, fID, fV, fLANG, "Add");
			}
			else if (string.Compare(strA, "ajaxCHNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckCHName(fTID, fEID, fID, fV, fLANG, "Add");
			}
			else if (string.Compare(strA, "ajaxTagNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagName(fTID, fEID, fID, fV, fLANG, "Add");
			}
			else if (string.Compare(strA, "ajaxmTagNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagName(fTID, fEID, fID, fV, fLANG, "Edit");
			}
			else if (string.Compare(strA, "ajaxTagRegCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagRegName(fTID, fEID, fID, fV, fLANG, fAD, "Add");
			}
			else if (string.Compare(strA, "ajaxmTagRegCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagRegName(fTID, fEID, fID, fV, fLANG, fAD, "Edit");
			}
			else if (string.Compare(strA, "ajaxEngNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagEngName(fENGID, fEID, fID, fV, fLANG, "Add");
			}
			else if (string.Compare(strA, "ajaxmEngNameCallAsp", ignoreCase: true) == 0)
			{
				text = CheckTagEngName(fENGID, fEID, fID, fV, fLANG, "Edit");
			}
			else if (string.Compare(strA, "ajaxitadrCallAsp", ignoreCase: true) == 0)
			{
				text = CheckItadr(fTID, fID, fV, fLANG, "Add");
			}
			else if (string.Compare(strA, "ajaxmitadrCallAsp", ignoreCase: true) == 0)
			{
				text = CheckItadr(fTID, fID, fV, fLANG, "Edit");
			}
			context.Response.Write(JArray.Parse(text));
			context.Response.End();
			break;
		}
		case "POST":
			break;
		case "PUT":
			break;
		}
	}

	private string CheckEquipName(string FTID, string FEID, string FID, string FV, string FLANG, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		new MessageModel();
		int result = 0;
		if (!int.TryParse(FTID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "Missing token"
			});
		}
		return DIAE_eqSQLRepository.CheckEquipName(FV, result, FID, editType, FLANG, FEID);
	}

	private string CheckCHName(string FTID, string FEID, string FID, string FV, string FLANG, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		new MessageModel();
		int result = 0;
		int result2 = 0;
		if (!int.TryParse(FTID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		if (editType == "Edit" && !int.TryParse(FEID, out result2))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		return DIAE_chSQLRepository.CheckChName(FV, result2, result, FID, editType, FLANG);
	}

	private string CheckTagName(string FTID, string FEID, string FID, string FV, string FLANG, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		new MessageModel();
		int result = 0;
		int result2 = 0;
		if (!int.TryParse(FEID, out result2))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		if (editType == "Edit" && !int.TryParse(FTID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		return DIAE_tagSQLRepository.CheckTagName(FV, result, FID, result2, editType, FLANG);
	}

	private string CheckTagRegName(string FTID, string FEID, string FID, string FV, string FLANG, string FAD1, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		new MessageModel();
		int result = 0;
		int result2 = 0;
		string text = "";
		if (!int.TryParse(FEID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		if (editType == "Edit" && !int.TryParse(FTID, out result2))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		switch (FAD1)
		{
		default:
			text = FAD1 + int.Parse(FV).ToString().PadLeft(5, '0');
			break;
		case "Y":
			text = FAD1 + int.Parse(FV);
			break;
		case "M":
			text = FAD1 + int.Parse(FV);
			break;
		case "X":
			text = FAD1 + int.Parse(FV);
			break;
		case "D":
			text = FAD1 + int.Parse(FV);
			break;
		case "hex":
			text = FV.PadLeft(4, '0').ToUpper();
			break;
		case "dec":
			text = Convert.ToInt32(FV).ToHex();
			text = text.PadLeft(4, '0').ToUpper();
			break;
		}
		return DIAE_tagSQLRepository.CheckTagRegName(text, result, result2, FID, editType, FLANG);
	}

	private string CheckTagEngName(string FENGID, string FEID, string FID, string FV, string FLANG, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		new MessageModel();
		int result = 0;
		int result2 = 0;
		if (!int.TryParse(FEID, out result2))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		if (editType == "Edit" && !int.TryParse(FENGID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		return DIAE_tagSQLRepository.CheckTagEngName(FV, result2, result, FID, editType, FLANG);
	}

	private string CheckItadr(string FTID, string FID, string FV, string FLANG, string editType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		new MessageModel();
		FV.PadLeft(4, '0').ToUpper();
		int result = 0;
		if (editType == "Edit" && !int.TryParse(FTID, out result))
		{
			return DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = "invalid parameter"
			});
		}
		return DIAE_tagSQLRepository.CheckItadr(FV, result, FID, editType, FLANG);
	}
}
