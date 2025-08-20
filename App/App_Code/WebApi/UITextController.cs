using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DiaService;
using Lib.Domain.ChartModels;
using Lib.Domain.ComboModels;

namespace WebApi;

public class UITextController : DiaApiBase
{
	private readonly UITextService _UITextService;

	public UITextController()
	{
		_UITextService = new UITextService();
	}

	[HttpPost]
	public HttpResponseMessage Post([FromBody] UITextParameter pPara)
	{
		try
		{
			ChartTimeModel timebyTid = _UITextService.GetTimebyTid(pPara.datatype, pPara.conti, pPara.tid, pPara.itv);
			return GetSucceHttpResponseMessage<ChartTimeModel>(timebyTid);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage Get(int tid, string kid, string carbons)
	{
		try
		{
			ChartModel rLTWithCorVal = _UITextService.GetRLTWithCorVal(tid, kid, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(rLTWithCorVal);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage GetRTLCond(int tid, string kid, string cond, string carbons)
	{
		try
		{
			ChartModel rLTWithCorValCond = _UITextService.GetRLTWithCorValCond(tid, kid, cond, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(rLTWithCorValCond);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage Get(int tid, string kid, string itvtp, int itv, string carbons)
	{
		try
		{
			ChartModel hisWithCorVal = _UITextService.GetHisWithCorVal(tid, kid, itvtp, itv, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(hisWithCorVal);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage GetHisCond(int tid, string kid, string itvtp, int itv, string cond, string carbons)
	{
		try
		{
			ChartModel hisWithCorValWithCond = _UITextService.GetHisWithCorValWithCond(tid, kid, itvtp, itv, cond, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(hisWithCorValWithCond);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage Get(short hierid, string kid, short egyid, string egdis, int ecc, string carbons)
	{
		try
		{
			ChartModel loopRLT = _UITextService.GetLoopRLT(hierid, kid, egyid, egdis, ecc, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(loopRLT);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage GetLoopRTLWithCond(short hierid, string kid, short egyid, string egdis, int ecc, string cond, string carbons)
	{
		try
		{
			ChartModel loopRLTWithCond = _UITextService.GetLoopRLTWithCond(hierid, kid, egyid, egdis, ecc, cond, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(loopRLTWithCond);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage Get(short hierid, string kid, short egyid, string egdis, int ecc, string itvtp, int itv, string carbons)
	{
		try
		{
			ChartModel loopHistory = _UITextService.GetLoopHistory(hierid, kid, egyid, egdis, ecc, itvtp, itv, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(loopHistory);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage GetLoopHisWithCond(short hierid, string kid, short egyid, string egdis, int ecc, string itvtp, int itv, string cond, string carbons)
	{
		try
		{
			ChartModel loopHistoryWithCond = _UITextService.GetLoopHistoryWithCond(hierid, kid, egyid, egdis, ecc, itvtp, itv, cond, carbons);
			return GetSucceHttpResponseMessage<ChartModel>(loopHistoryWithCond);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}

	public HttpResponseMessage GetCorValue(int tid, string kid, string val)
	{
		try
		{
			ComboItemModel<string, string> corVal = _UITextService.GetCorVal(tid, kid, val);
			return GetSucceHttpResponseMessage<ComboItemModel<string, string>>(corVal);
		}
		catch (Exception ex)
		{
			DiaExcUtil.LogException(ex);
			return GetFailHttpResponseMessage(HttpStatusCode.InternalServerError, "UI RLT Error");
		}
	}
}
