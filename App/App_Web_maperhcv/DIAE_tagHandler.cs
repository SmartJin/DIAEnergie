using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Web;
using API;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels;
using Lib.Domain.ViewModels.QbeModels;

public class DIAE_tagHandler : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		new MessageModel();
		if (!DataHandlerCommon.checkToken(context))
		{
			throw new Exception("No Authorization");
		}
		switch (context.Request.HttpMethod)
		{
		case "DELETE":
			_Delete(context);
			break;
		case "PUT":
		{
			string strA = context.Request.Form["api"];
			if (!string.IsNullOrEmpty(strA) && string.Compare(strA, "UpdateStatus", ignoreCase: true) == 0)
			{
				_UpdateCalculatedTagStatus(context);
			}
			else if (!string.IsNullOrEmpty(strA) && string.Compare(strA, "Recalcuate", ignoreCase: true) == 0)
			{
				_Recalculate(context);
			}
			else
			{
				_Update(context);
			}
			break;
		}
		case "POST":
			_Create(context);
			break;
		case "GET":
			switch (context.Request.QueryString["ttype"] ?? string.Empty)
			{
			case "GETTAGLIST":
				GETTAGLIST(context);
				break;
			case "GETTAGFORWEATHER":
				GETTAGFORWEATHER(context);
				break;
			case "GetShiftTagList":
				GETSHIFTTAGLIST(context);
				break;
			default:
			{
				string strA = context.Request.QueryString["api"];
				if (string.Compare(strA, "GetByScid", ignoreCase: true) == 0)
				{
					_GetByScid(context);
				}
				else if (string.Compare(strA, "GetCalcTags", ignoreCase: true) == 0)
				{
					_GetCalcTags(context);
				}
				else if (string.Compare(strA, "GetCalcTagsByHiers", ignoreCase: true) == 0)
				{
					_GetCalcTagsByHiers(context);
				}
				else if (string.Compare(strA, "GetEqList", ignoreCase: true) == 0)
				{
					_GetEqList(context);
				}
				else if (string.Compare(strA, "GetTagByEq", ignoreCase: true) == 0)
				{
					_GetTagByEq(context);
				}
				else if (string.Compare(strA, "GetEGJson", ignoreCase: true) == 0)
				{
					_GetEGJson(context);
				}
				else if (string.Compare(strA, "GetCalcTagsByKeys", ignoreCase: true) == 0)
				{
					_GetCalcTagsByKeys(context);
				}
				else if (string.Compare(strA, "GetObject", ignoreCase: true) == 0)
				{
					_GetObject(context);
				}
				else if (string.Compare(strA, "GetMultiObject", ignoreCase: true) == 0)
				{
					_GetMultiObject(context);
				}
				else if (string.Compare(strA, "GetCalcTagsByPage", ignoreCase: true) == 0)
				{
					_GetCalcTagsByPage(context);
				}
				else if (string.Compare(strA, "GetPageCount", ignoreCase: true) == 0)
				{
					_GetPageCount(context);
				}
				else if (string.Compare(strA, "GetByFilter", ignoreCase: true) == 0)
				{
					_GetByFilter(context);
				}
				else if (string.Compare(strA, "GetCalTagCount", ignoreCase: true) == 0)
				{
					_GetCalTagCount(context);
				}
				else if (string.Compare(strA, "CreateShiftTag", ignoreCase: true) == 0)
				{
					_CreateShiftTag(context);
				}
				else if (string.Compare(strA, "UpdateShiftTag", ignoreCase: true) == 0)
				{
					_UpdateShiftTag(context);
				}
				else if (string.Compare(strA, "UpdateTag", ignoreCase: true) == 0)
				{
					_UpdateTag(context);
				}
				else if (string.Compare(strA, "GETTAGALL", ignoreCase: true) == 0)
				{
					GETTAGALL(context);
				}
				else if (string.Compare(strA, "GetTagById", ignoreCase: true) == 0)
				{
					_GetTagById(context);
				}
				else if (string.Compare(strA, "GetControlTagbyEid", ignoreCase: true) == 0)
				{
					GetControlTagbyEid(context);
				}
				break;
			}
			}
			break;
		}
	}

	private void GetControlTagbyEid(HttpContext context)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		string value = context.Request.QueryString["eid"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			_ContextReponse(context, "Parameters Needed.");
			return;
		}
		string msg = string.Empty;
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
		val.Tag_Rw = "1,2";
		val.Tag_Eqid = Convert.ToInt32(value);
		int pTotal = 0;
		try
		{
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetCollectionby(val, out pTotal));
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _Recalculate(HttpContext context)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		string text = context.Request.Form["tid"];
		string text2 = context.Request.Form["start"];
		string text3 = context.Request.Form["end"];
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
		{
			DateTime result = DateTime.Now;
			DateTime result2 = DateTime.Now;
			if (!DateTime.TryParse(text2, out result))
			{
				context.Response.StatusCode = 400;
				_ContextReponse(context, "Parameters start Invalid.");
				return;
			}
			if (!DateTime.TryParse(text3, out result2))
			{
				context.Response.StatusCode = 400;
				_ContextReponse(context, "Parameters end Invalid.");
				return;
			}
			text.Split(',').Select(int.Parse).ToArray();
			API val = new API();
			List<string> values = new List<string> { "RecalculateScript", text2, text3, text };
			string sourceStr = string.Join("~", values);
			DIAE_pmtMapModel val2 = DIAE_pmtSQLRepository.GetObject("PK", DaoConst.KidValue);
			if (val2 != null)
			{
				string text4 = DataHandlerCommon.aesEncryptBase64(sourceStr, val2.vl);
				try
				{
					val.CommandDCS(text4);
					return;
				}
				catch (Exception ex)
				{
					context.Response.StatusCode = 500;
					Common.writeLog(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().Name + ":" + ex.Message);
					return;
				}
				finally
				{
					_ContextReponse(context, "");
				}
			}
			context.Response.StatusCode = 400;
			_ContextReponse(context, "error.");
		}
		else
		{
			context.Response.StatusCode = 400;
			_ContextReponse(context, "Parameters Needed.");
		}
	}

	private void _GetCalTagCount(HttpContext context)
	{
		string msg = string.Empty;
		try
		{
			int calculatedTagCount = DIAE_tagSQLRepository.GetCalculatedTagCount(isOnlySaved: false);
			int calculatedTagCount2 = DIAE_tagSQLRepository.GetCalculatedTagCount(isOnlySaved: true);
			msg = DataHandlerCommon.ConvertToJsonString(new Dictionary<string, int>
			{
				{ "total", calculatedTagCount },
				{ "saveonly", calculatedTagCount2 }
			});
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			msg = ex.Message;
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetByFilter(HttpContext context)
	{
		string text = context.Request.QueryString["filter"];
		string keyword = context.Request.QueryString["keyword"];
		if (string.IsNullOrEmpty(text))
		{
			context.Response.StatusCode = 400;
			_ContextReponse(context, "Parameters Needed.");
			return;
		}
		string msg = string.Empty;
		string text2 = "t.";
		string text3 = "ref.";
		string text4 = "eq.";
		string text5 = "para.";
		text = ((string.Compare(text, "paraname", ignoreCase: true) == 0) ? (text5 + "name") : ((string.Compare(text, "reftagname", ignoreCase: true) == 0) ? (text3 + "tagnm") : ((string.Compare(text, "reftagcm", ignoreCase: true) == 0) ? (text3 + "cm") : ((string.Compare(text, "refeqname", ignoreCase: true) == 0) ? (text4 + "eqnm") : ((string.Compare(text, "refeqcm", ignoreCase: true) != 0) ? (text2 + text) : (text4 + "cm"))))));
		try
		{
			int currentPage = (string.IsNullOrEmpty(context.Request.QueryString["page"]) ? 1 : Convert.ToInt32(context.Request.QueryString["page"]));
			int total = 0;
			IEnumerable<DIAE_TAGMapModel> collectionByFilter = DIAE_tagSQLRepository.GetCollectionByFilter(text, keyword, out total, isCalculatedTags: true, currentPage);
			if (collectionByFilter != null)
			{
				msg = DataHandlerCommon.ConvertToJsonString(new Dictionary<string, object>
				{
					{ "total", total },
					{ "data", collectionByFilter }
				});
			}
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			msg = ex.Message;
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetPageCount(HttpContext context)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		NameValueCollection queryString = context.Request.QueryString;
		string text = queryString["hier"];
		if (string.IsNullOrEmpty(text))
		{
			context.Response.StatusCode = 400;
			_ContextReponse(context, "Hier Key Not Found.");
			return;
		}
		string text2 = queryString["limit"];
		text2 = (string.IsNullOrEmpty(text2) ? "15" : text2);
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string msg = string.Empty;
		try
		{
			string deviceID = DataHandlerDBCommon.GetDeviceID();
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetPageTotalNum(new DIAE_TAGQbeModel
			{
				Tag_Kid = deviceID,
				Tag_Tp = "'SCRIPT', 'DEMAND','WEATHER'",
				Tag_HierId = short.Parse(text),
				PageSize = Convert.ToInt32(text2)
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.MessagesDesc = ex.Message;
			msg = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetCalcTags(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string msg = string.Empty;
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		try
		{
			DIAE_TAGQbeModel val2 = new DIAE_TAGQbeModel();
			string[] value = new string[3] { "SCRIPT", "DEMAND", "WEATHER" };
			val2.Tag_Tp = string.Join(",", value);
			val2.Tag_Kid = deviceID;
			val2.Tag_Del = "0";
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetItlTagCollectionBy(val2));
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			msg = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetCalcTagsByHiers(HttpContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string msg = string.Empty;
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string value = context.Request.QueryString["hier_id"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			return;
		}
		string empty = string.Empty;
		HierEnergyTree hierEnergyTree = new HierEnergyTree();
		try
		{
			hierEnergyTree.NodeId = Convert.ToInt32(value);
			empty = GetEQByArr(hierEnergyTree);
			DIAE_TAGQbeModel val2 = new DIAE_TAGQbeModel();
			string[] value2 = new string[3] { "'SCRIPT'", "'DEMAND'", "'WEATHER'" };
			val2.Tag_Tp = string.Join(",", value2);
			val2.Tag_Kid = deviceID;
			val2.Tag_Del = "0";
			val2.Tag_Hiers = empty.Split(',').ToList().ConvertAll<short>(DataHandlerCommon.TransToShort);
			msg = DataHandlerCommon.ConvertToJsonString(from a in DIAE_tagSQLRepository.GetItlTagCollectionBy(val2)
				select new
				{
					value = a.Tag_id,
					text = a.Tag_Name
				});
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			msg = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetByScid(HttpContext context)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		string scid = context.Request.QueryString["scid"];
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string msg = string.Empty;
		if (string.IsNullOrEmpty(scid))
		{
			_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
			return;
		}
		try
		{
			DIAE_TAGQbeModel val2 = new DIAE_TAGQbeModel();
			string[] value = new string[1] { "'SCRIPT'" };
			val2.Tag_Tp = string.Join(",", value);
			val2.Tag_Kid = deviceID;
			val2.Tag_Del = "0";
			msg = DataHandlerCommon.ConvertToJsonString(from row in DIAE_tagSQLRepository.GetItlTagCollectionBy(val2)
				where string.Compare(row.Tag_Reg.Split(';')[0], scid, ignoreCase: true) == 0
				select row);
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			msg = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _UpdateCalculatedTagStatus(HttpContext context)
	{
		string text = context.Request.Form["tid"];
		string text2 = context.Request.Form["status"];
		string msg = string.Empty;
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			try
			{
				DIAE_tagSQLRepository.UpdateTagStatus(text, text2);
				return;
			}
			catch (Exception ex)
			{
				context.Response.StatusCode = 500;
				msg = ex.Message;
				return;
			}
			finally
			{
				_ContextReponse(context, msg);
			}
		}
		context.Response.StatusCode = 400;
		_ContextReponse(context, msg);
	}

	private void _Update(HttpContext context)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		string text = context.Request.Form["data"];
		string text2 = context.Request.Form["tid"];
		string text3 = context.Request.Form["alarm"];
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			string text4 = context.Request.Form["isDeleteAlm"];
			bool isDeleteAlarm = false;
			if (!string.IsNullOrEmpty(text4) && string.Compare(text4, "true", StringComparison.CurrentCulture) == 0)
			{
				isDeleteAlarm = true;
			}
			try
			{
				DIAE_calcTagMapModel instance = DataHandlerCommon.ConvertToJsonObject<DIAE_calcTagMapModel>(text);
				DIAE_alm almInstance = null;
				if (text3 != null)
				{
					almInstance = DataHandlerCommon.ConvertToJsonObject<DIAE_alm>(text3);
				}
				int result = 0;
				int.TryParse(text2, out result);
				if (result != 0)
				{
					val = DIAE_tagSQLRepository.UpdateWithAlarm(text2, instance, almInstance, isDeleteAlarm);
				}
				return;
			}
			catch (Exception ex)
			{
				val.IsCompleted = false;
				val.MessagesDesc = ex.Message;
				return;
			}
			finally
			{
				_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
			}
		}
		_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
	}

	private void _ContextReponse(HttpContext context, string msg)
	{
		context.Response.ContentType = "application/json";
		context.Response.Charset = "utf-8";
		context.Response.Write(msg);
		context.Response.End();
	}

	private void _Delete(HttpContext context)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		string text = context.Request.Form["tid"];
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		if (string.IsNullOrEmpty(text))
		{
			_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
			return;
		}
		try
		{
			IEnumerator<DIAE_paralistmap> enumerator = DIAE_paralistmapSQLRepository.GetCollectionsBy(new DIAE_paralistmapQbeModel
			{
				index = -1,
				tid = Convert.ToInt32(text),
				sn = -1,
				target = -1,
				type = -1
			}).GetEnumerator();
			bool flag = true;
			while (enumerator.MoveNext())
			{
				DIAE_paralistmap current = enumerator.Current;
				if (current.target != current.tid)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				throw new Exception("in use");
			}
			val = DIAE_tagSQLRepository.Delete(text);
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			if (ex.Message == "in use")
			{
				context.Response.StatusCode = 409;
			}
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message;
		}
		finally
		{
			_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
		}
	}

	private void _Create(HttpContext context)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		string text = context.Request.Form["data"];
		string text2 = context.Request.Form["alarm"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		try
		{
			DIAE_calcTagMapModel val2 = DataHandlerCommon.ConvertToJsonObject<DIAE_calcTagMapModel>(text);
			DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel
			{
				Tag_Name = val2.tagnm,
				Tag_Hiers = new List<short> { val2.hier_id },
				OrderBy = "tagnm"
			}, out var pTotal);
			if (pTotal > 0)
			{
				throw new ArgumentException();
			}
			DIAE_alm alarmInstance = null;
			if (text2 != null)
			{
				alarmInstance = DataHandlerCommon.ConvertToJsonObject<DIAE_alm>(text2);
			}
			val = DIAE_tagSQLRepository.CreateWithAlarm(val2, alarmInstance);
		}
		catch (ArgumentException ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.MessagesDesc = "Duplicated tag name.";
			context.Response.StatusCode = 409;
		}
		catch (Exception ex2)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex2.Message);
			val.MessagesDesc = ex2.Message;
			context.Response.StatusCode = 500;
		}
		finally
		{
			_ContextReponse(context, DataHandlerCommon.ConvertToJsonString(val));
		}
	}

	private void GETTAGALL(HttpContext pContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		int pTotal = 0;
		IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel(), out pTotal);
		IEnumerable<DIAE_tagViewModel> enumerable = null;
		enumerable = collectionby.Where((DIAE_TAGMapModel a) => a.Tag_Eqid != 0).Select((Func<DIAE_TAGMapModel, DIAE_tagViewModel>)((DIAE_TAGMapModel a) => new DIAE_tagViewModel
		{
			Tag_id = a.Tag_id,
			Tag_Name = a.Tag_Name,
			Tag_Eqid = a.Tag_Eqid
		}));
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(enumerable));
		pContext.Response.End();
	}

	private void GETTAGLIST(HttpContext pContext)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		string pError = "";
		string text = pContext.Request.QueryString["pEid"] ?? string.Empty;
		string text2 = pContext.Request.QueryString["pKid"] ?? string.Empty;
		string text3 = pContext.Request.QueryString["pAgid"] ?? string.Empty;
		IEnumerable<ComboItemModel<int, string>> tagDDL = DIAE_tagSQLRepository.GetTagDDL(new DIAE_TAGQbeModel
		{
			Tag_Kid = ((text2 == "") ? DaoConst.KidValue : text2),
			Tag_Eqid = ((!(text == string.Empty)) ? Convert.ToInt16(text) : 0),
			Tag_Agid = ((!(text3 == string.Empty)) ? Convert.ToInt16(text3) : 0)
		}, out pError);
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(tagDDL));
		pContext.Response.End();
	}

	private void _GetEqList(HttpContext context)
	{
		string value = context.Request.QueryString["hier_id"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			return;
		}
		string msg = "[]";
		string empty = string.Empty;
		HierEnergyTree hierEnergyTree = new HierEnergyTree();
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		try
		{
			hierEnergyTree.NodeId = Convert.ToInt32(value);
			empty = GetEQByArr(hierEnergyTree);
			if (!string.IsNullOrEmpty(empty))
			{
				msg = new HICT_Eqp("", deviceID)._GetDdlLst(empty.Split(','));
			}
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			msg = ex.Message;
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	public string GetEQByArr(HierEnergyTree T)
	{
		string text = "";
		string text2 = "";
		new List<HierEnergyTree>();
		if (T.IsHaveChild_H())
		{
			IList<HierEnergyTree> child_H = T.GetChild_H();
			text += T.NodeId;
			foreach (HierEnergyTree item in child_H)
			{
				text2 = "";
				text2 = GetEQByArr(item);
				if (text2 != "")
				{
					text = text + "," + text2;
				}
			}
		}
		else
		{
			text += T.NodeId;
		}
		return text;
	}

	private void _GetTagByEq(HttpContext context)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		string value = context.Request.QueryString["eid"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			return;
		}
		string msg = "";
		try
		{
			DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
			{
				Tag_Eqid = Convert.ToInt32(value),
				OrderBy = "tagnm",
				Tag_Search = "1"
			};
			int pTotal = 0;
			IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val, out pTotal);
			if (collectionby == null || collectionby.Count() <= 0)
			{
				return;
			}
			List<DIAE_TAGMapModel> list = collectionby.ToList();
			foreach (DIAE_TAGMapModel item in list)
			{
				if (!("VISUAL" != item.Tag_Tp.ToUpper()))
				{
					DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(int.Parse(item.Tag_Reg), item.Tag_Kid);
					item.Tag_Unit = val2.Tag_Unit;
				}
			}
			msg = DataHandlerCommon.ConvertToJsonString(list);
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			msg = ex.Message;
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetEGJson(HttpContext context)
	{
		string text = "[";
		try
		{
			List<HierEnergyTree> list = (from row in DIAE_energytypeSQLRepository.GetRoots()
				select new HierEnergyTree
				{
					NodeId = row.egy_id,
					ParentId = row.parent,
					NodeName = row.name
				}).ToList();
			foreach (HierEnergyTree item in list)
			{
				text = ((item == list[list.Count - 1]) ? (text + _GetEgJsonByModel(item)) : (text + _GetEgJsonByModel(item) + ","));
			}
			text += "]";
			text = text.Replace("'", "\"");
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			text = ex.Message;
		}
		_ContextReponse(context, text);
	}

	private string _GetEgJsonByModel(HierEnergyTree t)
	{
		string text = "";
		bool flag = t.IsHaveChild();
		text = "{'key':'" + t.NodeId + "','title':'" + t.NodeName + "','icon':false,'isFolder':" + flag.ToString().ToLower();
		if (!flag)
		{
			return text + "}";
		}
		text += ",'children':[";
		IList<HierEnergyTree> child = t.GetChild();
		foreach (HierEnergyTree item in child)
		{
			text = ((item == child[child.Count - 1]) ? (text + _GetEgJsonByModel(item)) : (text + _GetEgJsonByModel(item) + ","));
		}
		return text + "]}";
	}

	private void _GetCalcTagsByPage(HttpContext context)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		NameValueCollection queryString = context.Request.QueryString;
		string text = queryString["hier"];
		if (string.IsNullOrEmpty(text))
		{
			context.Response.StatusCode = 400;
			_ContextReponse(context, "Hier Key Not Found.");
			return;
		}
		string text2 = queryString["page"];
		string text3 = queryString["limit"];
		text2 = (string.IsNullOrEmpty(text2) ? "1" : text2);
		text3 = (string.IsNullOrEmpty(text3) ? "15" : text3);
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		string msg = string.Empty;
		try
		{
			string deviceID = DataHandlerDBCommon.GetDeviceID();
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetCollectionWithPage(new DIAE_TAGQbeModel
			{
				Tag_Kid = deviceID,
				Tag_Tp = "'SCRIPT', 'DEMAND', 'WEATHER'",
				Tag_HierId = short.Parse(text),
				CurrentPage = Convert.ToInt32(text2),
				PageSize = Convert.ToInt32(text3)
			}));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			val.MessagesDesc = ex.Message;
			msg = DataHandlerCommon.ConvertToJsonString(val);
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetCalcTagsByKeys(HttpContext context)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string s = context.Request.QueryString["hier_id"] ?? "0";
		string text = context.Request.QueryString["hierkeys"] ?? "";
		string tag_Tp = context.Request.QueryString["type"];
		string msg = string.Empty;
		try
		{
			DIAE_TAGQbeModel val = new DIAE_TAGQbeModel();
			val.Tag_Kid = deviceID;
			val.Tag_Tp = tag_Tp;
			val.Tag_It = "1";
			val.Tag_HierId = short.Parse(s);
			if (!string.IsNullOrEmpty(text))
			{
				val.Tag_Hiers = text.Split(',').Select(short.Parse).ToList();
			}
			IEnumerable<DIAE_TAGMapModel> itlTagCollectionBy = DIAE_tagSQLRepository.GetItlTagCollectionBy(val);
			msg = ((itlTagCollectionBy == null) ? "[]" : DataHandlerCommon.ConvertToJsonString(itlTagCollectionBy));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			msg = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _GetObject(HttpContext context)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string s = context.Request.QueryString["tid"];
		string msg = string.Empty;
		try
		{
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetObject(int.Parse(s), deviceID));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			msg = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void GETTAGFORWEATHER(HttpContext pContext)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		int pTotal = 0;
		string tag_Kid = pContext.Request.QueryString["pKid"] ?? string.Empty;
		string obj = pContext.Request.QueryString["pHiers"] ?? string.Empty;
		string tag_Tp = pContext.Request.QueryString["pTp"] ?? string.Empty;
		List<short> tag_Hiers = obj.Split(',').ToList().ConvertAll<short>(TransToInt);
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
		{
			Tag_Tp = tag_Tp,
			Tag_Hiers = tag_Hiers,
			OrderBy = "tagnm",
			Tag_Kid = tag_Kid
		};
		IEnumerable<ComboItemModel<int, string>> pValue = new List<ComboItemModel<int, string>>().AsEnumerable();
		IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(val, out pTotal);
		if (collectionby != null)
		{
			pValue = collectionby.Select((DIAE_TAGMapModel a) => new ComboItemModel<int, string>
			{
				Value = a.Tag_id,
				Text = a.Tag_Name
			});
		}
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
		pContext.Response.End();
	}

	private void GETSHIFTTAGLIST(HttpContext pContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		string value = pContext.Request.QueryString["eid"] ?? string.Empty;
		int pTotal = 0;
		IEnumerable<ComboItemModel<int, string>> pValue = from a in DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel
			{
				Tag_Eqid = Convert.ToInt16(value),
				Tag_It = "0",
				Tag_Del = "0",
				OrderBy = "tagnm"
			}, out pTotal)
			select new ComboItemModel<int, string>
			{
				Value = a.Tag_id,
				Text = a.Tag_Name
			};
		pContext.Response.ContentType = "application/json";
		pContext.Response.Charset = "utf-8";
		pContext.Response.Write(DataHandlerCommon.ConvertToJsonString(pValue));
		pContext.Response.End();
	}

	private void _GetMultiObject(HttpContext context)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		string s = context.Request.QueryString["tid"];
		string msg = string.Empty;
		try
		{
			msg = DataHandlerCommon.ConvertToJsonString(DIAE_tagSQLRepository.GetTagMultiObject(int.Parse(s), deviceID));
		}
		catch (Exception ex)
		{
			Common.writeLog(MethodBase.GetCurrentMethod().Name, ex.Message);
			msg = DataHandlerCommon.ConvertToJsonString((object)new MessageModel
			{
				IsCompleted = false,
				MessagesDesc = ex.Message
			});
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private void _CreateShiftTag(HttpContext pContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		string pJsonString = pContext.Request.QueryString["jsonstr"] ?? string.Empty;
		DIAE_tag_MultiModel val = new DIAE_tag_MultiModel();
		val = DataHandlerCommon.ConvertToJsonObject<DIAE_tag_MultiModel>(pJsonString);
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		if (val.DIAE_shifttagMap.tbid != 0)
		{
			DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(Convert.ToInt16(val.DIAE_shifttagMap.reg), deviceID);
			tagObject.it = "3";
			tagObject.tbid = val.DIAE_shifttagMap.tbid;
			tagObject.reg = val.DIAE_shifttagMap.reg;
			tagObject.sc = val.DIAE_shifttagMap.sc;
			tagObject.search = val.DIAE_shifttagMap.search;
			tagObject.tagnm = val.DIAE_shifttagMap.tagnm;
			tagObject.cm = val.DIAE_shifttagMap.cm;
			tagObject.su = val.DIAE_shifttagMap.su;
			tagObject.tp = val.DIAE_shifttagMap.tp;
			tagObject.re = val.DIAE_shifttagMap.re;
			tagObject.ae = val.DIAE_shifttagMap.ae;
			DIAE_tag_MultiModel val2 = new DIAE_tag_MultiModel
			{
				DIAE_shifttagMap = tagObject
			};
			val.DIAE_almMap.kid = deviceID;
			val2.DIAE_almMap = val.DIAE_almMap;
			DIAE_tagSQLRepository.CreateTagWithAlm(val2);
		}
	}

	private void _UpdateTag(HttpContext pContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		string pJsonString = pContext.Request.QueryString["jsonstr"] ?? string.Empty;
		DIAE_tag_MultiModel val = new DIAE_tag_MultiModel();
		val = DataHandlerCommon.ConvertToJsonObject<DIAE_tag_MultiModel>(pJsonString);
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		if (val.DIAE_shifttagMap.tid != 0)
		{
			DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(val.DIAE_shifttagMap.tid, deviceID);
			tagObject.it = val.DIAE_shifttagMap.it;
			tagObject.tbid = val.DIAE_shifttagMap.tbid;
			tagObject.reg = val.DIAE_shifttagMap.reg;
			tagObject.sc = val.DIAE_shifttagMap.sc;
			tagObject.search = val.DIAE_shifttagMap.search;
			tagObject.tagnm = val.DIAE_shifttagMap.tagnm;
			tagObject.cm = val.DIAE_shifttagMap.cm;
			tagObject.tid = val.DIAE_shifttagMap.tid;
			tagObject.su = val.DIAE_shifttagMap.su;
			tagObject.tp = val.DIAE_shifttagMap.tp;
			tagObject.re = val.DIAE_shifttagMap.re;
			tagObject.ae = val.DIAE_shifttagMap.ae;
			tagObject.un = val.DIAE_shifttagMap.un;
			tagObject.scale = val.DIAE_shifttagMap.scale;
			tagObject.offset = val.DIAE_shifttagMap.offset;
			DIAE_tag_MultiModel val2 = new DIAE_tag_MultiModel
			{
				DIAE_shifttagMap = tagObject,
				DIAE_almMap = val.DIAE_almMap
			};
			val2.DIAE_almMap.kid = deviceID;
			val2.DIAE_tcvMaps = val.DIAE_tcvMaps;
			DIAE_tagSQLRepository.ModifyTagWithAlm(val2);
		}
	}

	private void _UpdateShiftTag(HttpContext pContext)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		string pJsonString = pContext.Request.QueryString["jsonstr"] ?? string.Empty;
		DIAE_tag_MultiModel val = new DIAE_tag_MultiModel();
		val = DataHandlerCommon.ConvertToJsonObject<DIAE_tag_MultiModel>(pJsonString);
		string deviceID = DataHandlerDBCommon.GetDeviceID();
		if (val.DIAE_shifttagMap.tid != 0)
		{
			DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(val.DIAE_shifttagMap.tid, deviceID);
			tagObject.it = "3";
			tagObject.tbid = val.DIAE_shifttagMap.tbid;
			tagObject.reg = val.DIAE_shifttagMap.reg;
			tagObject.sc = val.DIAE_shifttagMap.sc;
			tagObject.search = val.DIAE_shifttagMap.search;
			tagObject.tagnm = val.DIAE_shifttagMap.tagnm;
			tagObject.cm = val.DIAE_shifttagMap.cm;
			tagObject.tid = val.DIAE_shifttagMap.tid;
			tagObject.su = val.DIAE_shifttagMap.su;
			tagObject.tp = val.DIAE_shifttagMap.tp;
			tagObject.re = val.DIAE_shifttagMap.re;
			tagObject.ae = val.DIAE_shifttagMap.ae;
			DIAE_tag_MultiModel val2 = new DIAE_tag_MultiModel
			{
				DIAE_shifttagMap = tagObject,
				DIAE_almMap = val.DIAE_almMap
			};
			val2.DIAE_almMap.kid = deviceID;
			val2.DIAE_tcvMaps = val.DIAE_tcvMaps;
			DIAE_tagSQLRepository.ModifyTagWithAlm(val2);
		}
	}

	private void _GetTagById(HttpContext context)
	{
		string value = context.Request.QueryString["tid"];
		if (string.IsNullOrEmpty(value))
		{
			context.Response.StatusCode = 400;
			return;
		}
		string msg = "";
		try
		{
			DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(value), DaoConst.KidValue);
			if (val != null)
			{
				msg = DataHandlerCommon.ConvertToJsonString(val);
			}
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			msg = ex.Message;
		}
		finally
		{
			_ContextReponse(context, msg);
		}
	}

	private static short TransToInt(string i)
	{
		return short.Parse(i);
	}
}
