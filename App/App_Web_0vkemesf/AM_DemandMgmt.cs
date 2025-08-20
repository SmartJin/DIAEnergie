using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Profile;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using ASP;
using DiaConst;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using Lib.Domain.MapModels;
using Newtonsoft.Json;

public class AM_DemandMgmt : DiaPageBase, IRequiresSessionState
{
	[Serializable]
	internal class Record
	{
		private string _machine;

		private string _mvalue;

		private string _kind;

		private string _kvalue;

		private string _name;

		private string _nvalue;

		private string _tag;

		private string _tvalue;

		public string Machine => _machine;

		public string Mval => _mvalue;

		public string Kind => _kind;

		public string Kval => _kvalue;

		public string Name => _name;

		public string Nval => _nvalue;

		public string Tag => _tag;

		public string Tval => _tvalue;

		public Record(List<string> list)
		{
			_machine = list[0];
			_mvalue = list[1];
			_kind = list[2];
			_kvalue = list[3];
			_name = list[4];
			_nvalue = list[5];
			_tag = list[6];
			_tvalue = list[7];
		}
	}

	protected HtmlHead Head1;

	protected System.Web.UI.WebControls.Image imgTitle;

	protected Label lblTitle;

	protected Panel PanTitle;

	protected ToolkitScriptManager scrMgr;

	protected Label lblDmd;

	protected DropDownList ddlKid;

	protected HtmlInputText txtHier;

	protected UpdatePanel updpHier;

	protected DropDownList ddlDtag;

	protected Button btnGetDmdTag;

	protected UpdatePanel updpTag;

	protected Table tblCond;

	protected Table tblDmd;

	protected Label lblData;

	protected Label lblPrd;

	protected RadioButtonList rblPrd;

	protected Table tblData;

	protected Table tblPart1;

	protected Button btnQry;

	protected Button btnExpCht;

	protected Button btnExpExcel;

	protected UpdatePanel updpQry;

	protected Table tblBtns;

	protected Timer timerT;

	protected Label lblPred;

	protected Label lblPval;

	protected Label lblCont;

	protected Label lblCval;

	protected Table tblPred;

	protected Label lblCritV1;

	protected LinkButton lbtWarnV1;

	protected LinkButton lbtSafeV1;

	protected Panel pCrit1;

	protected GridView grvCrit;

	protected Panel pCrit2;

	protected View vwCrit;

	protected LinkButton lbtCritV2;

	protected Label lblWarnV2;

	protected LinkButton lbtSafeV2;

	protected Panel pWarn1;

	protected GridView grvWarn;

	protected Panel pWarn2;

	protected View vwWarn;

	protected LinkButton lbtCritV3;

	protected LinkButton lbtWarnV3;

	protected Label lblSafeV3;

	protected Panel pSafe1;

	protected GridView grvSafe;

	protected Panel pSafe2;

	protected View vwSafe;

	protected MultiView mvMain;

	protected Panel panelInfo;

	protected UpdatePanel updpMulti;

	protected Literal ltChart;

	protected UpdatePanel updpCht;

	protected Panel PanCont;

	protected HiddenField window_width;

	protected HiddenField window_height;

	protected HiddenField HidTagList;

	protected HiddenField hidContract;

	protected HiddenField hidTitle;

	protected HiddenField hidDemand;

	protected HiddenField hidUnloadMsg;

	protected HiddenField hidLoadMsg;

	protected HiddenField hidGenChart;

	protected HiddenField hidKid;

	protected HtmlForm form1;

	private List<Record> _rdlist;

	private static double _last_ = 0.0;

	private static int _saveInterval = 900;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		int result = 900;
		DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("RCI", DaoConst.KidValue);
		if (val != null)
		{
			int.TryParse(val.vl, out result);
		}
		_saveInterval = result;
		InitKidWidget(ddlKid);
		string script = string.Format("GenerateTree('{0}',{1});", base.Kid, "ENUM_TYPES.DEMAND");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		hidKid.Value = base.Kid;
		timerT.Interval = result * 1000;
		_rdlist = new List<Record>();
		ViewState["_DMGMTMP_"] = _rdlist;
	}

	protected override void HandlePostBack()
	{
		string script = string.Format("GenerateTree('{0}',{1});", base.Kid, "ENUM_TYPES.DEMAND");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();", addScriptTags: true);
		if (ViewState["_DMGMTMP_"] is List<Record> rdlist)
		{
			_rdlist = rdlist;
		}
	}

	protected void ddlKid_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKid"))
			{
				if (dropDownList.SelectedItem.Text.Trim().Length == 0)
				{
					ddlDtag.Items.Clear();
				}
				else
				{
					_CheckBtnStatus();
				}
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlDtag_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlDtag"))
			{
				_CheckBtnStatus();
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnGetDmdTag_Click(object sender, EventArgs e)
	{
		try
		{
			SetBtnStatus(btnQry, bEnable: false);
			ddlDtag.Items.Clear();
			if (HidTagList.Value.Trim().Length == 0)
			{
				ddlDtag.Items.Clear();
				ddlDtag.Items.Insert(0, new ListItem());
				_CheckBtnStatus();
				return;
			}
			string[] array = HidTagList.Value.Split(';');
			DataTable dataTable = new DataTable
			{
				Columns = 
				{
					{
						"tid",
						typeof(int)
					},
					{
						"tagnm",
						typeof(string)
					}
				}
			};
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (!DiaDbgUtil.ASRT_CONTINUE(2 == array3.Length))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = int.Parse(array3[0]);
					dataRow[1] = HttpUtility.HtmlEncode(array3[1]);
					dataTable.Rows.Add(dataRow);
				}
			}
			ddlDtag.DataSource = dataTable;
			ddlDtag.DataBind();
			ddlDtag.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _CheckBtnStatus()
	{
		try
		{
			bool bEnable = base.Kid.Trim().Length > 0 && txtHier.Value.Trim().Length > 0 && ddlDtag.Text.Trim().Length > 0;
			SetBtnStatus(btnQry, bEnable);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Expected O, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected O, but got Unknown
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected O, but got Unknown
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Expected O, but got Unknown
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Expected O, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ltChart.Visible = false;
			ltChart.Text = "";
			panelInfo.Visible = true;
			_RefreshPanel();
			string demandData = new DiaAM().GetDemandData(rblPrd.SelectedValue, ddlKid.SelectedValue, ddlDtag.SelectedValue);
			if (!IsValidQryStr(demandData))
			{
				return;
			}
			DiaChartPtyList diaChartPtyList = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(demandData);
			List<DiaChartPtyObj> chartInfo = diaChartPtyList.ChartInfo;
			if (DiaDbgUtil.ASRT_RETURN(1 == chartInfo.Count))
			{
				return;
			}
			DiaChartPtyObj diaChartPtyObj = diaChartPtyList.ChartInfo[0];
			Highcharts val = new Highcharts("Chart");
			Chart val2 = new Chart();
			val2.DefaultSeriesType = (ChartTypes)1;
			int num = int.Parse(window_width.Value);
			if (num >= 800)
			{
				num = 800;
			}
			val2.Width = Number.op_Implicit(num);
			Number? width = val2.Width;
			val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
			val2.ZoomType = (ZoomTypes)2;
			val2.Events = new ChartEvents
			{
				Load = "ChartEventsLoad"
			};
			val2.Animation = new Animation(true);
			val.InitChart(val2);
			val.AddJavascripFunction("ChartEventsLoad", "var series = this.series[0];\r\n                setInterval(function () {\r\n                var ret = dmdMgmt.genLatestDmdNode();\r\n                var spl = ret.split(',');\r\n                var x = parseFloat(spl[0]);\r\n                var y = ('null'==spl[1]) ? null : parseFloat(spl[1]);\r\n                series.addPoint([x, y], true, true);\r\n                }, " + _saveInterval * 1000 + ");", new string[1] { "" });
			Title val3 = new Title();
			val3.Text = hidTitle.Value;
			val.SetTitle(val3);
			Tooltip val4 = new Tooltip();
			val4.Crosshairs = new Crosshairs(true);
			val4.ValueSuffix = " kW";
			val.SetTooltip(val4);
			Legend val5 = new Legend();
			val5.Enabled = false;
			val.SetLegend(val5);
			Exporting val6 = new Exporting();
			val6.Url = "HighchartsExport.axd";
			val6.Filename = "DIAE_DemandSetting_Chart";
			val6.Width = val2.Width;
			val6.Enabled = false;
			val.SetExporting(val6);
			XAxis val7 = new XAxis();
			val7.Type = (AxisTypes)2;
			val.SetXAxis(val7);
			YAxisTitle val8 = new YAxisTitle();
			val8.Text = diaChartPtyObj.Un;
			YAxis val9 = new YAxis();
			val9.Title = val8;
			val9.Min = Number.op_Implicit(0.0);
			double num2 = diaChartPtyObj.Threshold;
			if ((double)diaChartPtyObj.Threshold != 0.0)
			{
				string htmlColor = "#FF6666";
				val2.PlotBackgroundColor = new BackColorOrGradient(ColorTranslator.FromHtml(htmlColor));
				YAxisPlotBands[] array = (YAxisPlotBands[])(object)new YAxisPlotBands[3]
				{
					new YAxisPlotBands(),
					default(YAxisPlotBands),
					default(YAxisPlotBands)
				};
				array[0].Color = ColorTranslator.FromHtml("#FFFFFF");
				array[0].From = Number.op_Implicit(0);
				array[0].To = Number.op_Implicit(num2 * 0.5);
				array[1] = new YAxisPlotBands();
				array[1].Color = ColorTranslator.FromHtml("#FFEEEE");
				array[1].From = Number.op_Implicit(num2 * 0.5);
				array[1].To = Number.op_Implicit(num2 * 0.75);
				array[2] = new YAxisPlotBands();
				array[2].Color = ColorTranslator.FromHtml("#FFCCCC");
				array[2].From = Number.op_Implicit(num2 * 0.75);
				array[2].To = Number.op_Implicit(num2);
				val9.PlotBands = array;
			}
			List<YAxisPlotLines> list = new List<YAxisPlotLines>();
			YAxisPlotLines val10 = new YAxisPlotLines();
			val10.Value = Number.op_Implicit(num2);
			val10.Color = ColorTranslator.FromHtml("#FF0000");
			val10.Width = Number.op_Implicit(3);
			val10.DashStyle = (DashStyles)6;
			val10.ZIndex = Number.op_Implicit(10);
			YAxisPlotLinesLabel val11 = new YAxisPlotLinesLabel();
			val11.Text = hidContract.Value;
			val10.Label = val11;
			list.Add(val10);
			val9.PlotLines = list.ToArray();
			val.SetYAxis(val9);
			List<Series> list2 = new List<Series>();
			List<object> list3 = new List<object>();
			string[] data = diaChartPtyObj.Data;
			foreach (string text in data)
			{
				if (DiaDbgUtil.ASRT_CONTINUE(text != null))
				{
					continue;
				}
				string[] array2 = new Regex(",").Split(text);
				if (!DiaDbgUtil.ASRT_CONTINUE(2 == array2.Length))
				{
					double?[] array3 = new double?[2]
					{
						Convert.ToDouble(array2[0]),
						null
					};
					if (array2[1].Trim().Length > 0 && array2[1].Trim() != "null")
					{
						array3[1] = Convert.ToDouble(array2[1]);
					}
					list3.Add(array3);
				}
			}
			Series val12 = new Series();
			val12.Name = hidDemand.Value;
			val12.Data = new Data(list3.ToArray());
			val12.PlotOptionsLine = new PlotOptionsLine();
			val12.PlotOptionsLine.Threshold = Number.op_Implicit(diaChartPtyObj.Threshold);
			val12.PlotOptionsLine.Color = ColorTranslator.FromHtml(diaChartPtyObj.Color);
			val12.PlotOptionsLine.NegativeColor = ColorTranslator.FromHtml(diaChartPtyObj.NegativeColor);
			val12.PlotOptionsLine.DashStyle = (DashStyles)0;
			val12.Type = (ChartTypes)1;
			list2.Add(val12);
			val.SetSeries(list2.ToArray());
			ltChart.Text = val.ToHtmlString();
			ltChart.Visible = true;
			timerT.Enabled = true;
			SetBtnStatus(btnExpCht, bEnable: true);
			SetBtnStatus(btnExpExcel, bEnable: true);
		}
		catch (Exception ex)
		{
			if (ex is JsonSerializationException)
			{
				DiaExcUtil.LogException(ex, "btnQry_Click()");
				DiaExcUtil.NotifySystemOps(ex);
			}
			HandleGenericError(ex);
		}
	}

	[WebMethod]
	[ScriptMethod]
	public static string GetLatestDemandNode(int tid, string kid)
	{
		kid = DaoConst.KidValue;
		string text = "";
		try
		{
			DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
			currentTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, currentTime.Hour, currentTime.Minute, 0);
			DateTime value = new DateTime(1970, 1, 1, 0, 0, 0);
			DataTable latestDmddByTime = new DiaAM().GetLatestDmddByTime(tid.ToString(), kid, currentTime.AddMinutes(-(_saveInterval / 60) * 2));
			if (latestDmddByTime != null && 1 == latestDmddByTime.Rows.Count)
			{
				string arg = Convert.ToDateTime(latestDmddByTime.Rows[0]["ts"].ToString()).Subtract(value).TotalMilliseconds.ToString();
				string arg2 = latestDmddByTime.Rows[0]["result"].ToString();
				return $"{arg},{arg2}";
			}
			string arg3 = currentTime.Subtract(value).TotalMilliseconds.ToString();
			string arg4 = "null";
			return $"{arg3},{arg4}";
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	protected void timerT_Tick(object sender, EventArgs e)
	{
		_RefreshPanel();
	}

	private void _RefreshPanel()
	{
		try
		{
			DiaAM diaAM = new DiaAM();
			DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
			currentTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, currentTime.Hour, currentTime.Minute, 0);
			new DateTime(1970, 1, 1, 0, 0, 0);
			string currentKid = diaAM.GetCurrentKid();
			int result = 0;
			int.TryParse(ddlDtag.SelectedValue, out result);
			DataTable predictDmddByTime = diaAM.GetPredictDmddByTime(result, currentKid, currentTime.AddMinutes(-(_saveInterval / 60) * 2));
			double num = 0.0;
			if (predictDmddByTime != null && 1 == predictDmddByTime.Rows.Count)
			{
				string text = predictDmddByTime.Rows[0]["result"].ToString();
				if (text != "null")
				{
					num = double.Parse(text);
				}
			}
			string text2 = "";
			string text3 = "";
			if (0.0 != _last_ && num != _last_)
			{
				if (num < _last_)
				{
					text2 = "&darr;";
					text3 = "#008000";
				}
				else
				{
					text2 = "&uarr;";
					text3 = "#FF0000";
				}
			}
			else
			{
				text2 = "--";
				text3 = "#FFA500";
			}
			string arg = ((0.0 == _last_ || num == _last_) ? "" : Math.Round(Math.Abs(num - _last_), 3).ToString());
			lblPval.Text = $"{Math.Round(num, 3)} ({text2} {arg})";
			lblPval.ForeColor = ColorTranslator.FromHtml(text3);
			lblCval.Text = diaAM.GetDemandContractByTid(ddlDtag.SelectedValue, currentKid);
			_last_ = num;
			short hierIdByTid = diaAM.GetHierIdByTid(ddlDtag.SelectedValue, currentKid);
			DataTable dmdMappingByAction = diaAM.GetDmdMappingByAction(0, currentKid, hierIdByTid);
			DataTable dmdMappingByAction2 = diaAM.GetDmdMappingByAction(1, currentKid, hierIdByTid);
			if (dmdMappingByAction != null && dmdMappingByAction.Rows.Count > 0)
			{
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				List<DataTable> list = new List<DataTable>();
				list.Add(dataTable);
				list.Add(dataTable2);
				list.Add(dataTable3);
				foreach (DataTable item in list)
				{
					item.Columns.Add("eqnm", typeof(string));
					item.Columns.Add("action1", typeof(string));
					item.Columns.Add("action2", typeof(string));
					item.Columns.Add("status", typeof(string));
				}
				foreach (DataRow row in dmdMappingByAction.Rows)
				{
					if (row["kid"].ToString() != currentKid)
					{
						continue;
					}
					int num2 = -1;
					double num3 = double.Parse(row["alarm_value"].ToString());
					num2 = ((!(num >= num3)) ? ((num < num3 && num > 0.9 * num3) ? 1 : 2) : 0);
					DataRow dataRow2 = list[num2].NewRow();
					dataRow2[0] = row["eqnm"].ToString();
					string format = "> {0} kW, {1}";
					dataRow2[1] = string.Format(format, row["alarm_value"].ToString(), hidUnloadMsg.Value);
					format = "< {0} kW, {1}";
					dataRow2[2] = "";
					if (dmdMappingByAction2 != null && dmdMappingByAction2.Rows.Count > 0)
					{
						DataRow[] array = dmdMappingByAction2.Select($"eqnm='{dataRow2[0]}'");
						if (array.Length != 1)
						{
							DiaDbgUtil.ASRT(condition: false);
						}
						if (1 == array.Length)
						{
							dataRow2[2] = string.Format(format, array[0]["alarm_value"].ToString(), hidLoadMsg.Value);
						}
					}
					dataRow2[3] = "";
					list[num2].Rows.Add(dataRow2);
				}
				grvCrit.DataSource = dataTable;
				grvCrit.DataBind();
				grvWarn.DataSource = dataTable2;
				grvWarn.DataBind();
				grvSafe.DataSource = dataTable3;
				grvSafe.DataBind();
				if (dataTable.Rows.Count > 0)
				{
					mvMain.SetActiveView(vwCrit);
				}
				else if (dataTable2.Rows.Count > 0)
				{
					mvMain.SetActiveView(vwWarn);
				}
				else
				{
					mvMain.SetActiveView(vwSafe);
				}
			}
			if ("N" == hidGenChart.Value)
			{
				hidGenChart.Value = "Y";
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void scrMgr_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
		((ScriptManager)(object)scrMgr).AsyncPostBackErrorMessage = e.Exception.Message;
	}
}
