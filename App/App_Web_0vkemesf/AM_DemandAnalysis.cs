using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Helpers;
using System.Web.Profile;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using ASP;
using DotNet.Highcharts;
using DotNet.Highcharts.Enums;
using DotNet.Highcharts.Helpers;
using DotNet.Highcharts.Options;
using Newtonsoft.Json;

public class AM_DemandAnalysis : DiaPageBase, IRequiresSessionState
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

	protected Label lblOpen;

	protected Panel PanTitle;

	protected ToolkitScriptManager scrMgr;

	protected Label lblDmd;

	protected Label lblKid;

	protected Label lblFlt;

	protected Label lblDTag;

	protected DropDownList ddlKid;

	protected HtmlInputText txtHier;

	protected UpdatePanel updpHier;

	protected DropDownList ddlDtag;

	protected Button btnGetDmdTag;

	protected UpdatePanel updpTag;

	protected Table tblCond;

	protected Table tblDmd;

	protected Label lblTime;

	protected Label lblFmt;

	protected RadioButtonList rblPrd;

	protected Label lblSt;

	protected TextBox txtSt;

	protected CalendarExtender calextSt;

	protected Label lblEnd;

	protected TextBox txtEnd;

	protected CalendarExtender calextEnd;

	protected Table tblPeriod;

	protected Table tblPart1;

	protected Button btnQry;

	protected Button btnExpCht;

	protected Button btnExpExcel;

	protected UpdatePanel updpQry;

	protected Table tblBtns;

	protected Literal ltChart;

	protected Panel PanCont;

	protected HiddenField window_width;

	protected HiddenField window_height;

	protected HiddenField HidTagList;

	protected HiddenField hidErrMsg1;

	protected HiddenField hidTitle;

	protected HiddenField hidDemand;

	protected HiddenField hidContract;

	protected HiddenField hidSubTitle1;

	protected HiddenField hidSubTitle2;

	protected HiddenField csrftoken;

	protected HtmlForm form1;

	private const string AntiXsrfTokenKey = "__AntiXsrfToken";

	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";

	private string _antiXsrfTokenValue;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Init(object sender, EventArgs e)
	{
		HttpCookie httpCookie = base.Request.Cookies["__AntiXsrfToken"];
		if (httpCookie != null && Guid.TryParse(httpCookie.Value, out var _))
		{
			_antiXsrfTokenValue = httpCookie.Value;
			Page.ViewStateUserKey = _antiXsrfTokenValue;
		}
		else
		{
			_antiXsrfTokenValue = Guid.NewGuid().ToString("N");
			Page.ViewStateUserKey = _antiXsrfTokenValue;
			HttpCookie httpCookie2 = new HttpCookie("__AntiXsrfToken")
			{
				HttpOnly = true,
				Value = _antiXsrfTokenValue
			};
			if (FormsAuthentication.RequireSSL && base.Request.IsSecureConnection)
			{
				httpCookie2.Secure = true;
			}
			base.Response.Cookies.Set(httpCookie2);
		}
		Page.PreLoad += master_Page_PreLoad;
	}

	protected void master_Page_PreLoad(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			ViewState["__AntiXsrfToken"] = Page.ViewStateUserKey;
			ViewState["__AntiXsrfUserName"] = Context.User.Identity.Name ?? string.Empty;
		}
		else if ((string)ViewState["__AntiXsrfToken"] != _antiXsrfTokenValue || (string)ViewState["__AntiXsrfUserName"] != (Context.User.Identity.Name ?? string.Empty))
		{
			throw new InvalidOperationException("Validation of Anti - XSRF token failed.");
		}
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static string getAntiForgeryToken()
	{
		string text = default(string);
		string text2 = default(string);
		AntiForgery.GetTokens((string)null, ref text, ref text2);
		return text + ":" + text2;
	}

	protected override void InitPage()
	{
		InitKidWidget(ddlKid);
		string script = string.Format("GenerateTree('{0}',{1});", base.Kid, "ENUM_TYPES.DEMAND");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		txtSt.Attributes.Add("ReadOnly", "ReadOnly");
		DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
		txtSt.Text = currentTime.AddDays(-1.0).ToString("yyyy-MM-dd");
		txtEnd.Attributes.Add("ReadOnly", "ReadOnly");
		txtEnd.Text = currentTime.ToString("yyyy-MM-dd");
	}

	protected override void HandlePostBack()
	{
		string script = string.Format("GenerateTree('{0}',{1});", base.Kid, "ENUM_TYPES.DEMAND");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();", addScriptTags: true);
	}

	protected override void Page_Load(object sender, EventArgs e)
	{
		csrftoken.Value = base.Request.Cookies["__AntiXsrfToken"].Value.ToString();
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected O, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected O, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected O, but got Unknown
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Expected O, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected O, but got Unknown
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Expected O, but got Unknown
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Expected O, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Expected O, but got Unknown
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected O, but got Unknown
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ltChart.Visible = false;
			ltChart.Text = "";
			DateTime t = Convert.ToDateTime(txtSt.Text);
			DateTime t2 = Convert.ToDateTime(txtEnd.Text);
			if (DateTime.Compare(t, t2) > 0)
			{
				ShowAlert(hidErrMsg1.Value);
				return;
			}
			DiaAM diaAM = new DiaAM();
			string subtitle = "";
			int contract_value = 0;
			string demandAnalysisByCondition = diaAM.GetDemandAnalysisByCondition(txtSt.Text, txtEnd.Text, rblPrd.SelectedValue, base.Kid, ddlDtag.SelectedValue, ref subtitle, ref contract_value);
			if (!IsValidQryStr(demandAnalysisByCondition))
			{
				return;
			}
			DiaChartPtyList diaChartPtyList = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(demandAnalysisByCondition);
			if (DiaDbgUtil.ASRT_RETURN(diaChartPtyList.ChartInfo.Count >= 1))
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (DiaChartPtyObj item in diaChartPtyList.ChartInfo)
			{
				if (-1 == list.IndexOf(item.Un))
				{
					list.Add(item.Un);
				}
			}
			Highcharts val = new Highcharts("Chart");
			Chart val2 = new Chart();
			val2.DefaultSeriesType = (ChartTypes)2;
			int num = int.Parse(window_width.Value);
			if (num >= 800)
			{
				num = 800;
			}
			val2.Width = Number.op_Implicit(num);
			Number? width = val2.Width;
			val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
			val2.ZoomType = (ZoomTypes)2;
			val2.Animation = new Animation(true);
			val.InitChart(val2);
			if (contract_value != 0)
			{
				val2.PlotBackgroundColor = new BackColorOrGradient(ColorTranslator.FromHtml("#FF6666"));
			}
			val.InitChart(val2);
			Title val3 = new Title();
			val3.Text = hidTitle.Value;
			val.SetTitle(val3);
			if (!string.IsNullOrEmpty(subtitle) && subtitle.IndexOf(',') != -1)
			{
				Subtitle val4 = new Subtitle();
				string[] array = subtitle.Split(',');
				DiaDbgUtil.ASRT(2 == array.Length);
				if (2 == array.Length)
				{
					double num2 = Math.Round(double.Parse(array[0]), 3);
					val4.Text = $"{hidSubTitle1.Value} {num2} kw {hidSubTitle2.Value} {array[1]}";
				}
				val4.VerticalAlign = (VerticalAligns)2;
				val4.Y = Number.op_Implicit(13);
				val.SetSubtitle(val4);
			}
			Tooltip val5 = new Tooltip();
			val5.Crosshairs = new Crosshairs(true);
			val5.ValueSuffix = " kW";
			val.SetTooltip(val5);
			Legend val6 = new Legend();
			val6.Enabled = false;
			val.SetLegend(val6);
			Exporting val7 = new Exporting();
			val7.Url = "HighchartsExport.axd";
			val7.Filename = "DIAE_DemandMgmt_Chart";
			val7.Width = val2.Width;
			val7.Enabled = false;
			val.SetExporting(val7);
			XAxis val8 = new XAxis();
			val8.Type = (AxisTypes)2;
			val.SetXAxis(val8);
			List<YAxis> list2 = new List<YAxis>();
			YAxisTitle val9 = new YAxisTitle();
			val9.Text = list[0];
			YAxis val10 = new YAxis();
			val10.Title = val9;
			list2.Add(val10);
			if (contract_value != 0)
			{
				YAxisPlotBands[] array2 = (YAxisPlotBands[])(object)new YAxisPlotBands[3]
				{
					new YAxisPlotBands(),
					default(YAxisPlotBands),
					default(YAxisPlotBands)
				};
				array2[0].Color = ColorTranslator.FromHtml("#FFFFFF");
				array2[0].From = Number.op_Implicit(0);
				array2[0].To = Number.op_Implicit((double)contract_value * 0.5);
				array2[1] = new YAxisPlotBands();
				array2[1].Color = ColorTranslator.FromHtml("#FFEEEE");
				array2[1].From = Number.op_Implicit((double)contract_value * 0.5);
				array2[1].To = Number.op_Implicit((double)contract_value * 0.75);
				array2[2] = new YAxisPlotBands();
				array2[2].Color = ColorTranslator.FromHtml("#FFCCCC");
				array2[2].From = Number.op_Implicit((double)contract_value * 0.75);
				array2[2].To = Number.op_Implicit(contract_value);
				val10.PlotBands = array2;
			}
			val.SetYAxis(list2.ToArray());
			List<Series> list3 = new List<Series>();
			foreach (DiaChartPtyObj item2 in diaChartPtyList.ChartInfo)
			{
				List<object> list4 = new List<object>();
				string[] data = item2.Data;
				foreach (string input in data)
				{
					string[] array3 = new Regex(",").Split(input);
					if (!DiaDbgUtil.ASRT_CONTINUE(2 == array3.Length))
					{
						double?[] array4 = new double?[2]
						{
							Convert.ToDouble(array3[0]),
							null
						};
						if (array3[1].Trim().Length > 0 && array3[1].Trim() != "null")
						{
							array4[1] = Convert.ToDouble(array3[1]);
						}
						list4.Add(array4);
					}
				}
				Series val11 = new Series();
				val11.Name = item2.Name;
				val11.Data = new Data(list4.ToArray());
				val11.PlotOptionsLine = new PlotOptionsLine();
				val11.PlotOptionsLine.Marker = new PlotOptionsLineMarker();
				if (!string.IsNullOrEmpty(item2.Color))
				{
					val11.PlotOptionsLine.Color = ColorTranslator.FromHtml(item2.Color);
				}
				if (item2.Name.Equals("Demand"))
				{
					val11.PlotOptionsLine.DashStyle = (DashStyles)0;
					val11.Type = (ChartTypes)1;
					val11.Name = hidDemand.Value;
				}
				else
				{
					val11.PlotOptionsLine.DashStyle = (DashStyles)6;
					val11.Type = (ChartTypes)1;
					val11.Name = hidContract.Value;
				}
				val11.PlotOptionsLine.Threshold = Number.op_Implicit(item2.Threshold);
				if (!string.IsNullOrEmpty(item2.NegativeColor))
				{
					val11.PlotOptionsLine.NegativeColor = ColorTranslator.FromHtml(item2.NegativeColor);
				}
				if (!string.IsNullOrEmpty(item2.Marker) && item2.Marker.Equals("disable"))
				{
					val11.PlotOptionsLine.Marker.Enabled = false;
				}
				list3.Add(val11);
			}
			val.SetSeries(list3.ToArray());
			ltChart.Text = val.ToHtmlString();
			ltChart.Visible = true;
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
					dataRow[1] = array3[1];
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

	protected void scrMgr_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
		((ScriptManager)(object)scrMgr).AsyncPostBackErrorMessage = e.Exception.Message;
	}
}
