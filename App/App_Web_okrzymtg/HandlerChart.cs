using System;
using System.Collections.Generic;
using System.Web;
using DiaConst;
using Lib.Domain.ChartModels;

public class HandlerChart : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if (!DataHandlerCommon.checkTokenWithAuth(context, 3, 2) && !DataHandlerCommon.checkTokenWithAuth(context, 2, 2))
		{
			throw new Exception(DaoConst.noAuthority);
		}
		string text = context.Request.QueryString["KID"] ?? string.Empty;
		string text2 = context.Request.QueryString["HID"] ?? string.Empty;
		string text3 = context.Request.QueryString["ttype"] ?? string.Empty;
		string text4 = context.Request.QueryString["PageTableNum"] ?? string.Empty;
		int result = 0;
		if (!int.TryParse(text4, out result))
		{
			throw new Exception("PageTableNum is invalid");
		}
		if (text != "" && text != DaoConst.KidValue)
		{
			throw new Exception("KID is invalid");
		}
		if (text2 != "")
		{
			string[] array = text2.Split('_');
			int result2 = 0;
			if (array.Length != 2)
			{
				throw new Exception("HID is invalid");
			}
			if (array[0].ToLower() != "resize")
			{
				throw new Exception("HID is invalid");
			}
			if (!int.TryParse(array[1], out result2))
			{
				throw new Exception("HID is invalid");
			}
		}
		new ChartParameterModel();
		switch (text3)
		{
		case "OPT_GetChartACHG":
			context.Response.Write(Dia_AchieveGoal._GetACHGData(text, text4, text2));
			break;
		case "OPT_GetChartUR":
			context.Response.Write(Dia_UtilRate._GetURData(text, text4, text2));
			break;
		case "OPT_GetChartItemTime":
			context.Response.Write(MultiItemTime.OPT_GetJArrayItemTime(text, text4, text2));
			break;
		}
		List<string> list = new List<string>(new string[5] { "OPT_GetChartAvgPC", "OPT_GetComparables", "OPT_GetChartBUM", "OPT_GetChartLUM", "OPT_GetChartUM" });
		if (-1 != list.IndexOf(text3))
		{
			DiaUiComponentBase diaUiComponentBase = null;
			switch (text3)
			{
			case "OPT_GetChartBUM":
			case "OPT_GetChartLUM":
			case "OPT_GetChartUM":
				diaUiComponentBase = new DiaUsrManComponent();
				break;
			case "OPT_GetComparables":
				diaUiComponentBase = new DiaComparablesComponent();
				break;
			case "OPT_GetChartAvgPC":
				diaUiComponentBase = new DiaAvgPcComponent();
				break;
			}
			context.Response.Write(diaUiComponentBase.GetChartInfo(text, text4, text2));
		}
	}
}
