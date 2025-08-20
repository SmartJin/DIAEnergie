using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Profile;
using System.Web.Script.Serialization;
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
using Lib.Domain;
using Lib.Domain.MapModels;

public class AM_EBillAnalysis : DiaPageBase, IRequiresSessionState
{
	private enum _TP_
	{
		KID,
		TYPE,
		HIER,
		EQ,
		TAG
	}

	protected HtmlHead Head1;

	protected System.Web.UI.WebControls.Image imgTitle;

	protected Label lblTitle;

	protected Label lblOpen;

	protected Panel PanTitle;

	protected ToolkitScriptManager scrMgr;

	protected Button btnGetPriv;

	protected Label lblCond;

	protected RadioButtonList rblSrc;

	protected Label lblKid;

	protected Label lblTagType;

	protected Label lblHier;

	protected Label lblMeter;

	protected Label lblKwh;

	protected DropDownList ddlKid;

	protected DropDownList ddlType;

	protected HtmlInputText txtHier;

	protected DropDownList ddlEq;

	protected Button btnGetEq;

	protected DropDownList ddlKwh;

	protected Button btnGetCtag;

	protected Table tblCond;

	protected Label lblPf;

	protected Label lblHierDmd;

	protected TableCell tblcelDemand3;

	protected Label lblDmdTag;

	protected TableCell tblcelDemand4;

	protected RadioButtonList rblPf;

	protected DropDownList ddlPf;

	protected TextBox txtPf;

	protected HtmlInputText txtHierDemand;

	protected TableCell tblcelDemand1;

	protected DropDownList ddlDemand;

	protected Button btnGetDmdTag;

	protected TableCell tblcelDemand2;

	protected Table tblMeter;

	protected TextBox txtFav;

	protected Button btnFav;

	protected Button btnUpdFav;

	protected Table tblKeyin;

	protected DropDownList ddlFav;

	protected Button btnDel;

	protected GridView grvFav;

	protected Table tblFav;

	protected UpdatePanel updpTitle;

	protected Label lblBill;

	protected Label lblEbType;

	protected Label lblVolType;

	protected DropDownList ddlEbType;

	protected DropDownList ddlVolType;

	protected Table tblType;

	protected Label lblTime;

	protected Label lblType;

	protected RadioButtonList rblPrd;

	protected Label lblSt;

	protected TextBox txtSt;

	protected CalendarExtender calextSt;

	protected DropDownList ddlStH;

	protected Label lblStt;

	protected DropDownList ddlStM;

	protected Label lblEnd;

	protected TextBox txtEnd;

	protected CalendarExtender calextEnd;

	protected DropDownList ddlEndH;

	protected Label lblEt;

	protected DropDownList ddlEndM;

	protected Table tblPeriod;

	protected UpdatePanel updPrd;

	protected Button btnQry;

	protected Button btnExpCht;

	protected Button btnExpExcel;

	protected UpdatePanel updpQry;

	protected Table tblBtns;

	protected Literal ltChart;

	protected UpdatePanel updpCht;

	protected Panel PanCont;

	protected HiddenField window_width;

	protected HiddenField window_height;

	protected HiddenField hidJsonValue;

	protected HiddenField HidList;

	protected HiddenField HidTagList;

	protected HiddenField hidDlgTitle;

	protected HiddenField hidCate1;

	protected HiddenField hidMeter;

	protected HiddenField HidPrivLevel;

	protected HiddenField hidType1_0;

	protected HiddenField hidType1_0_0;

	protected HiddenField hidType1_1;

	protected HiddenField hidType1_1_0;

	protected HiddenField hidType1_1_1;

	protected HiddenField hidType1_1_2;

	protected HiddenField hidType1_1_3;

	protected HiddenField hidType1_2;

	protected HiddenField hidType1_2_0;

	protected HiddenField hidType1_2_1;

	protected HiddenField hidType1_2_2;

	protected HiddenField hidType1_2_3;

	protected HiddenField hidType1_3;

	protected HiddenField hidCate2;

	protected HiddenField hidType2_0;

	protected HiddenField hidType2_1;

	protected HiddenField hidType2_2;

	protected HiddenField hidType2_3;

	protected HiddenField hidType2_4;

	protected HiddenField hidType2_5;

	protected HiddenField hidType2_6;

	protected HiddenField hidType2_7;

	protected HiddenField hidChart3;

	protected HiddenField hidType3_0;

	protected HiddenField hidType3_1;

	protected HiddenField hidType3_2;

	protected HiddenField hidType3_3;

	protected HiddenField hidType3_4;

	protected HiddenField hidType3_5;

	protected HiddenField hidType3_6;

	protected HiddenField hidErrMsg1;

	protected HiddenField hidInfoMsg10;

	protected HiddenField hidInfoMsg11;

	protected HiddenField hidInfoMsg12;

	protected HiddenField hidInfoMsg13;

	protected HiddenField hidInfoMsg14;

	protected HiddenField hidInfoMsg15;

	protected HtmlForm form1;

	private readonly string[] _COLORS_ = new string[3] { "#7cb5ec", "#434348", "#C68E17" };

	private const string _HIERKEYTYPE_ = "ENUM_TYPES.EQ";

	private const string _HIERDEMANDKEYTYPE_ = "ENUM_TYPES.DEMANDTAG";

	private const string _HIERFBKEYTYPE = "ENUM_TYPES.FB";

	private readonly AuthService _AuthService = new AuthService();

	private static string license = "";

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		NameValueCollection queryString = base.Request.QueryString;
		bool flag = true;
		foreach (string key in queryString.Keys)
		{
			if (key != "user" && key != "usermode" && key != "exeuser")
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			throw new Exception("invalid parameter");
		}
		license = _AuthService.GetEnable("");
		InitKidWidget(ddlKid);
		InitFavWidget(ddlFav, "AM_EBillAnalysis");
		string script = string.Format("GenerateTree('{0}',{1});billAna.hideDemand();", base.Kid, "ENUM_TYPES.EQ");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		script = string.Format("GenerateTree1('{0}',{1});billAna.hideDemand();", base.Kid, "ENUM_TYPES.DEMANDTAG");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree1", script, addScriptTags: true);
		for (int i = 0; i < 24; i++)
		{
			string text2 = ((i <= 9) ? $"0{i}" : i.ToString());
			ddlStH.Items.Add(new ListItem(text2, text2));
			ddlEndH.Items.Add(new ListItem(text2, text2));
		}
		for (int j = 0; j < 60; j++)
		{
			string text3 = ((j <= 9) ? $"0{j}" : j.ToString());
			ddlStM.Items.Add(new ListItem(text3, text3));
			ddlEndM.Items.Add(new ListItem(text3, text3));
		}
		txtSt.Attributes.Add("ReadOnly", "ReadOnly");
		DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
		txtSt.Text = currentTime.AddDays(-1.0).ToString("yyyy-MM-dd");
		txtEnd.Attributes.Add("ReadOnly", "ReadOnly");
		txtEnd.Text = currentTime.ToString("yyyy-MM-dd");
	}

	protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlType"))
			{
				string text = ddlKid.Text.Trim();
				if (text.Length == 0)
				{
					return;
				}
				txtHier.Value = "";
				ddlKwh.Items.Clear();
				foreach (TableRow row in tblCond.Rows)
				{
					row.Cells[3].Visible = dropDownList.Text.Equals("TAG");
					row.Cells[4].Visible = !dropDownList.Text.Equals("HIER");
				}
				if (dropDownList.Text.Equals("TAG"))
				{
					ddlEq.Items.Clear();
				}
				else
				{
					ddlKwh.Items.Clear();
				}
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

	protected override void HandlePostBack()
	{
		List<string> list = new List<string>(_HIERTYPES_);
		string script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex]});";
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		script = string.Format("GenerateTree1('{0}',{1});billAna.hideDemand();", base.Kid, "ENUM_TYPES.DEMANDTAG");
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree1", script, addScriptTags: true);
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();billAna.hideDemand();", addScriptTags: true);
		ScriptManager.RegisterStartupScript(this, GetType(), "CheckButton", "billAna.CheckBtnStatus();billAna.hideDemand();", addScriptTags: true);
	}

	protected void btnGetPriv_Click(object sender, EventArgs e)
	{
		try
		{
			btnFav.Visible = rblSrc.SelectedIndex == 0 && "1" == HidPrivLevel.Value.Trim();
			btnDel.Visible = "1" == HidPrivLevel.Value.Trim();
		}
		catch (Exception ex)
		{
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
					ddlEq.Items.Clear();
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

	protected void ddlEq_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlEq"))
			{
				string text = ddlKid.Text;
				string text2 = ddlEq.Text;
				DiaAM diaAM = new DiaAM();
				ddlKwh.DataSource = diaAM.GetUnitsCollByCategory(text, text2);
				ddlKwh.DataBind();
				if (dropDownList.Text.Trim().Length > 0)
				{
					ddlKwh.Items.Insert(0, new ListItem());
				}
				ddlPf.DataSource = diaAM.GetTagListByCondition(text, text2, bUnit: true, "pf");
				ddlPf.DataBind();
				if (dropDownList.Text.Trim().Length > 0)
				{
					ddlPf.Items.Insert(0, new ListItem());
				}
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

	protected void ddlKwh_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_CheckBtnStatus();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlPf_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_CheckBtnStatus();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlDemand_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_CheckBtnStatus();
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
			double result = 0.0;
			bool flag = (flag = ((!(ddlType.SelectedValue == "TAG")) ? (ddlKid.Text.Trim().Length > 0) : (ddlKid.Text.Trim().Length > 0 && ddlEq.Text.Trim().Length > 0))) && ddlKwh.Text.Trim().Length > 0 && ((rblPf.SelectedValue == "System") ? (ddlPf.Text.Trim().Length > 0) : (txtPf.Text.Trim().Length > 0));
			if (license != "1")
			{
				flag = flag && ddlDemand.Text.Trim().Length > 0;
			}
			flag = flag && (!(rblPf.SelectedValue == "Custom") || double.TryParse(txtPf.Text, out result));
			SetBtnStatus(btnQry, flag);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void rblPeriod_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			bool visible = "H" == rblPrd.SelectedItem.Value;
			ddlStH.Visible = visible;
			lblStt.Visible = visible;
			ddlStM.Visible = visible;
			ddlEndH.Visible = visible;
			lblEt.Visible = visible;
			ddlEndM.Visible = visible;
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void rblSrc_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_SwitchView();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void rblPf_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_SwitchPfView();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _SwitchPfView()
	{
		double result = 0.0;
		bool flag = rblPf.SelectedIndex == 0;
		ddlPf.Visible = flag;
		txtPf.Visible = !flag;
		bool flag2 = (flag2 = ddlKid.Text.Trim().Length > 0 && ddlEq.Text.Trim().Length > 0) && ddlKwh.Text.Trim().Length > 0 && ((rblPf.SelectedValue == "System") ? (ddlPf.Text.Trim().Length > 0) : (txtPf.Text.Trim().Length > 0));
		if (license != "1")
		{
			flag2 = flag2 && ddlDemand.Text.Trim().Length > 0;
		}
		flag2 = flag2 && (!(rblPf.SelectedValue == "Custom") || double.TryParse(txtPf.Text, out result));
		if (btnQry.Enabled != flag2)
		{
			SetBtnStatus(btnQry, flag2);
		}
	}

	private void _SwitchView()
	{
		double result = 0.0;
		bool flag = rblSrc.SelectedIndex == 0;
		tblCond.Visible = flag;
		tblMeter.Visible = flag;
		bool flag2 = "1" == HidPrivLevel.Value.Trim();
		txtFav.Visible = flag;
		string text = "langBtnFav";
		if (!flag || !flag2)
		{
			text += " invisible";
		}
		btnFav.CssClass = text;
		tblFav.Visible = !flag;
		grvFav.Visible = !flag && ddlFav.SelectedValue.Trim().Length > 0;
		if (flag)
		{
			bool flag3 = (flag3 = ddlKid.Text.Trim().Length > 0 && ddlEq.Text.Trim().Length > 0) && ddlKwh.Text.Trim().Length > 0 && ((rblPf.SelectedValue == "System") ? (ddlPf.Text.Trim().Length > 0) : (txtPf.Text.Trim().Length > 0));
			if (license != "1")
			{
				flag3 = flag3 && ddlDemand.Text.Trim().Length > 0;
			}
			flag3 = flag3 && (!(rblPf.SelectedValue == "Custom") || double.TryParse(txtPf.Text, out result));
			if (btnQry.Enabled != flag3)
			{
				SetBtnStatus(btnQry, flag3);
			}
		}
		else
		{
			bool flag4 = ddlFav.SelectedIndex > 0;
			if (btnQry.Enabled != flag4)
			{
				SetBtnStatus(btnQry, flag4);
			}
		}
	}

	protected void txtPf_TextChanged(object sender, EventArgs e)
	{
		double result = 0.0;
		bool flag = (flag = ddlKid.Text.Trim().Length > 0 && ddlEq.Text.Trim().Length > 0) && ddlKwh.Text.Trim().Length > 0 && ((rblPf.SelectedValue == "System") ? (ddlPf.Text.Trim().Length > 0) : (txtPf.Text.Trim().Length > 0));
		if (license != "1")
		{
			flag = flag && ddlDemand.Text.Length > 0;
		}
		if (double.TryParse(txtPf.Text, out result))
		{
			if (result > 1.0)
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		SetBtnStatus(btnQry, flag);
	}

	protected void ddlFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlFav"))
			{
				string text = dropDownList.SelectedValue.Trim();
				SetBtnStatus(btnDel, text.Length > 0);
				SetBtnStatus(btnQry, text.Trim().Length > 0);
				if (text.Length == 0)
				{
					grvFav.Visible = false;
					return;
				}
				DiaAM diaAM = new DiaAM();
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_EBillAnalysis", text);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					grvFav.Visible = false;
					return;
				}
				string[] obj = new string[9] { "kind", "name", "tag", "pf", "machine", "hierarchy", "dmdtag", "custpf", "pftp" };
				List<string> list = new List<string>();
				string[] array = obj;
				foreach (string item in array)
				{
					list.Add(item);
				}
				string[] favs = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				DataTable dataSource = diaAM.GenFavView(list, favs);
				grvFav.DataSource = dataSource;
				grvFav.DataBind();
				grvFav.Visible = true;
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

	protected void btnDel_Click(object sender, EventArgs e)
	{
		try
		{
			new DiaAM().DeleteFav(int.Parse(ddlFav.SelectedValue));
			InitFavWidget(ddlFav, "AM_EBillAnalysis");
			SetBtnStatus(btnDel, bEnable: false);
			SetBtnStatus(btnQry, bEnable: false);
			grvFav.Visible = false;
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnFav_Click(object sender, EventArgs e)
	{
		try
		{
			if (rblPf.SelectedValue == "Custom")
			{
				if (txtPf.Text.Trim() == "")
				{
					ShowAlert(hidInfoMsg14.Value);
					return;
				}
			}
			else if (ddlDemand.SelectedValue == "")
			{
				ShowAlert(hidInfoMsg14.Value);
				return;
			}
			if (txtFav.Text.Trim().Length == 0)
			{
				ShowAlert(hidInfoMsg13.Value);
				return;
			}
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_EBillAnalysis");
			if (-1 == diaAM.GetFavId(list))
			{
				StringBuilder stringBuilder = new StringBuilder();
				string kid = base.Kid;
				string selectedValue = ddlEq.SelectedValue;
				string selectedValue2 = ddlKwh.SelectedValue;
				string selectedValue3 = ddlPf.SelectedValue;
				string selectedValue4 = ddlDemand.SelectedValue;
				string text = txtPf.Text;
				string selectedValue5 = rblPf.SelectedValue;
				string selectedValue6 = ddlType.SelectedValue;
				stringBuilder.AppendFormat("{7}:{0}:{1}:{2}:{3}:{4}:{5}:{6}", selectedValue, selectedValue2, selectedValue3, kid, selectedValue4, text, selectedValue5, selectedValue6);
				list.Insert(2, stringBuilder.ToString());
				diaAM.InsertFav(list);
				InitFavWidget(ddlFav, "AM_EBillAnalysis");
				SetBtnStatus(btnDel, bEnable: false);
				grvFav.Visible = false;
			}
			else
			{
				string note = $"{hidInfoMsg12.Value}: [{txtFav.Text}]?";
				ShowConfirm("btnUpdFav", note);
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnUpdFav_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			string selectedValue = ddlEq.SelectedValue;
			string selectedValue2 = ddlKwh.SelectedValue;
			string selectedValue3 = ddlPf.SelectedValue;
			string selectedValue4 = ddlDemand.SelectedValue;
			string text = txtPf.Text;
			string selectedValue5 = rblPf.SelectedValue;
			string selectedValue6 = ddlType.SelectedValue;
			stringBuilder.AppendFormat("{7}:{0}:{1}:{2}:{3}:{4}:{5}:{6}", selectedValue, selectedValue2, selectedValue3, base.Kid, selectedValue4, text, selectedValue5, selectedValue6);
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_EBillAnalysis");
			diaAM.UpdateFav(diaAM.GetFavId(list), stringBuilder.ToString(), txtFav.Text);
			InitFavWidget(ddlFav, "AM_EBillAnalysis");
			SetBtnStatus(btnDel, bEnable: false);
			grvFav.Visible = false;
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnGetCtag_Click(object sender, EventArgs e)
	{
		try
		{
			SetBtnStatus(btnQry, bEnable: false);
			ddlKwh.Items.Clear();
			if (HidList.Value.Trim().Length == 0)
			{
				ddlKwh.Items.Insert(0, new ListItem());
				return;
			}
			string[] array = HidList.Value.Split(';');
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
				if (DiaDbgUtil.ASRT_CONTINUE(2 == array3.Length))
				{
					continue;
				}
				DataRow dataRow = dataTable.NewRow();
				foreach (string item in new OverallStdRules().GetPwrConsRelUnitColl())
				{
					if (array3[1].Substring(array3[1].IndexOf('(') + 1).ToLower().StartsWith(item.ToLower()))
					{
						dataRow[0] = int.Parse(array3[0]);
						dataRow[1] = HttpUtility.HtmlEncode(array3[1]);
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			ddlKwh.DataSource = dataTable;
			ddlKwh.DataBind();
			ddlKwh.Items.Insert(0, new ListItem());
			DiaAM diaAM = new DiaAM();
			ddlPf.DataSource = diaAM.GetTagListByCondition(ddlKid.Text, "0", bUnit: true, "pf");
			ddlPf.DataBind();
			ddlPf.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnGetEq_Click(object sender, EventArgs e)
	{
		try
		{
			SetBtnStatus(btnQry, bEnable: false);
			ddlEq.Items.Clear();
			if (HidList.Value.Trim().Length == 0)
			{
				ddlEq.Items.Clear();
				ddlEq.Items.Insert(0, new ListItem());
				return;
			}
			string[] array = HidList.Value.Split(';');
			DataTable dataTable = new DataTable
			{
				Columns = 
				{
					{
						"eid",
						typeof(int)
					},
					{
						"eqnm",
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
			ddlEq.DataSource = dataTable;
			ddlEq.DataBind();
			ddlEq.Items.Insert(0, new ListItem());
			ddlKwh.Items.Clear();
			ddlPf.Items.Clear();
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
			ddlDemand.Items.Clear();
			if (HidTagList.Value.Trim().Length == 0)
			{
				ddlDemand.Items.Clear();
				ddlDemand.Items.Insert(0, new ListItem());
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
			ddlDemand.DataSource = dataTable;
			ddlDemand.DataBind();
			ddlDemand.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Expected O, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Expected O, but got Unknown
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Expected O, but got Unknown
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Expected O, but got Unknown
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Expected O, but got Unknown
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Expected O, but got Unknown
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Expected O, but got Unknown
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Expected O, but got Unknown
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Expected O, but got Unknown
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Expected O, but got Unknown
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Expected O, but got Unknown
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Expected O, but got Unknown
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Expected O, but got Unknown
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Expected O, but got Unknown
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Expected O, but got Unknown
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Expected O, but got Unknown
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Expected O, but got Unknown
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Expected O, but got Unknown
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3e: Expected O, but got Unknown
		//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8e: Expected O, but got Unknown
		//IL_0f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7d: Expected O, but got Unknown
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Expected O, but got Unknown
		//IL_0f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Expected O, but got Unknown
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da8: Expected O, but got Unknown
		//IL_0dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df8: Expected O, but got Unknown
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Expected O, but got Unknown
		//IL_0ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Expected O, but got Unknown
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Expected O, but got Unknown
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Expected O, but got Unknown
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Expected O, but got Unknown
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Expected O, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Expected O, but got Unknown
		//IL_1004: Unknown result type (might be due to invalid IL or missing references)
		//IL_100b: Expected O, but got Unknown
		//IL_1014: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Expected O, but got Unknown
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_103c: Expected O, but got Unknown
		//IL_1060: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Expected O, but got Unknown
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		ltChart.Visible = false;
		ltChart.Text = "";
		bool num;
		if (!(ddlType.SelectedValue == "TAG"))
		{
			num = ddlKid.Text.Trim().Length > 0;
		}
		else
		{
			if (ddlKid.Text.Trim().Length <= 0)
			{
				goto IL_0082;
			}
			num = ddlEq.Text.Trim().Length > 0;
		}
		if (!num)
		{
			goto IL_0082;
		}
		int condition = 1;
		goto IL_0093;
		IL_0093:
		if (DiaDbgUtil.ASRT_RETURN((byte)condition != 0))
		{
			return;
		}
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		DiaAM diaAM = new DiaAM();
		string[] array2;
		if (rblSrc.SelectedIndex == 0)
		{
			text = base.Kid;
			text2 = "TAG";
			text3 = ddlEq.Text;
			text4 = ddlKwh.SelectedValue;
			text5 = ((ddlEq.SelectedItem == null) ? "" : ddlEq.SelectedItem.Text);
			text6 = ddlPf.SelectedValue;
			text7 = ddlDemand.SelectedValue;
			text8 = txtPf.Text;
			text9 = rblPf.SelectedValue;
		}
		else
		{
			DataTable favListbyId = diaAM.GetFavListbyId(ddlFav.SelectedValue);
			if (DiaDbgUtil.ASRT_RETURN(1 == favListbyId.Rows.Count))
			{
				return;
			}
			string[] array = favListbyId.Rows[0]["ftl"].ToString().Split(';');
			int num2 = 0;
			array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(':');
				if (DiaDbgUtil.ASRT_CONTINUE(5 <= array3.Length))
				{
					num2++;
					continue;
				}
				string arg = ((array.Length - 1 == num2) ? "" : ";");
				text += $"{array3[4]}{arg}";
				text2 += $"{array3[0]}{arg}";
				text3 += string.Format("{0}{1}", (array3[1] == "") ? "0" : array3[1], arg);
				text4 += $"{array3[2]}{arg}";
				string nameByInfo = diaAM.GetNameByInfo(array3[0], array3[3], array3[1], array3[2]);
				text5 += $"{nameByInfo}{arg}";
				text6 += $"{array3[3]}{arg}";
				text7 += string.Format("{0}{1}", (5 < array3.Length) ? array3[5] : "", arg);
				text8 += string.Format("{0}{1}", (6 < array3.Length) ? array3[6] : "", arg);
				text9 += string.Format("{0}{1}", (7 < array3.Length) ? array3[7] : "", arg);
				num2++;
			}
		}
		List<string> list = new List<string>();
		list.Add(text);
		list.Add(text2);
		list.Add(text3);
		list.Add(text4);
		list.Add(text5);
		list.Add(text6);
		list.Add(text7);
		list.Add(text8);
		list.Add(text9);
		string arg2 = (ddlStH.Visible ? ddlStH.SelectedValue : "00");
		string arg3 = (ddlStM.Visible ? ddlStM.SelectedValue : "00");
		string arg4 = (ddlEndH.Visible ? ddlEndH.SelectedValue : "23");
		string arg5 = (ddlEndM.Visible ? ddlEndM.SelectedValue : "59");
		string text10 = $"{txtSt.Text} {arg2}:{arg3}:00";
		string text11 = $"{txtEnd.Text} {arg4}:{arg5}:59";
		string selectedValue = rblPrd.SelectedValue;
		int ctype = int.Parse(ddlEbType.SelectedValue);
		int subtype = int.Parse(ddlVolType.SelectedValue);
		DateTime t = Convert.ToDateTime(text10);
		DateTime t2 = Convert.ToDateTime(text11);
		if (DateTime.Compare(t, t2) > 0)
		{
			ShowAlert(hidErrMsg1.Value);
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Reset();
		stopwatch.Start();
		string eBillInfoByCondition = diaAM.GetEBillInfoByCondition(list, text10, text11, ctype, subtype, selectedValue);
		stopwatch.Stop();
		Common.writeLog("bill_time_cost", stopwatch.ElapsedMilliseconds.ToString());
		if (!IsValidQryStr(eBillInfoByCondition))
		{
			return;
		}
		DiaChartPtyList diaChartPtyList = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(eBillInfoByCondition);
		List<DiaChartPtyObj> chartInfo = diaChartPtyList.ChartInfo;
		if (DiaDbgUtil.ASRT_RETURN(1 == chartInfo.Count))
		{
			return;
		}
		List<string> list2 = new List<string>();
		DiaChartPtyObj diaChartPtyObj = diaChartPtyList.ChartInfo[0];
		list2.Add(diaChartPtyObj.Un);
		list2.Add(diaChartPtyObj.Currency);
		Highcharts val = new Highcharts("Chart");
		Chart val2 = new Chart();
		val2.DefaultSeriesType = (ChartTypes)4;
		int num3 = int.Parse(window_width.Value);
		if (num3 >= 800)
		{
			num3 = 800;
		}
		val2.Width = Number.op_Implicit(num3);
		Number? width = val2.Width;
		val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
		val2.ZoomType = (ZoomTypes)2;
		val2.Events = new ChartEvents
		{
			Load = "billAna.OnLoad"
		};
		val2.Animation = new Animation(true);
		val.InitChart(val2);
		Title val3 = new Title();
		val3.Text = ((rblSrc.SelectedIndex == 0) ? hidChart3.Value : ddlFav.SelectedItem.Text);
		val.SetTitle(val3);
		Subtitle val4 = new Subtitle();
		val4.Text = ((rblSrc.SelectedIndex == 0) ? $"({diaChartPtyObj.Name})" : "");
		val.SetSubtitle(val4);
		Legend legend = new Legend();
		val.SetLegend(legend);
		Exporting val5 = new Exporting();
		val5.Url = "HighchartsExport.axd";
		val5.Filename = "DIAE_EBill_Chart";
		val5.Width = val2.Width;
		val5.Enabled = false;
		val.SetExporting(val5);
		XAxis val6 = new XAxis();
		val6.Type = (AxisTypes)2;
		val.SetXAxis(val6);
		List<YAxis> list3 = new List<YAxis>();
		if (selectedValue != "M")
		{
			YAxisTitle val7 = new YAxisTitle();
			string style = $"color: '{_COLORS_[0]}'";
			val7.Text = list2[0];
			val7.Style = style;
			YAxisLabels val8 = new YAxisLabels();
			val8.Format = "{value} " + list2[0];
			val8.Style = style;
			YAxis val9 = new YAxis();
			val9.Title = val7;
			val9.Labels = val8;
			val9.Min = Number.op_Implicit(0.0);
			list3.Add(val9);
		}
		YAxisTitle val10 = new YAxisTitle();
		string style2 = $"color: '{_COLORS_[1]}'";
		val10.Text = list2[1];
		val10.Style = style2;
		YAxisLabels val11 = new YAxisLabels();
		val11.Format = "{value} " + list2[1];
		val11.Style = style2;
		YAxis val12 = new YAxis();
		val12.Title = val10;
		val12.Labels = val11;
		val12.Opposite = true;
		val12.Min = Number.op_Implicit(0.0);
		list3.Add(val12);
		val.SetYAxis(list3.ToArray());
		Tooltip val13 = new Tooltip();
		val13.Shared = true;
		val.SetTooltip(val13);
		List<Series> list4 = new List<Series>();
		List<Point> list5 = new List<Point>();
		List<Point> list6 = new List<Point>();
		List<Point> list7 = new List<Point>();
		List<Point> list8 = new List<Point>();
		List<Point> list9 = new List<Point>();
		List<object> list10 = new List<object>();
		array2 = diaChartPtyObj.Data;
		foreach (string text12 in array2)
		{
			if (text12 == null)
			{
				continue;
			}
			string[] array4 = new Regex(",").Split(text12);
			bool flag = false;
			if (DiaDbgUtil.ASRT_CONTINUE(selectedValue switch
			{
				"M" => (array4.Length != 4) ? 1 : 0, 
				"BD" => (array4.Length != 3) ? 1 : 0, 
				"H" => (array4.Length != 4) ? 1 : 0, 
				_ => 1, 
			} == 0))
			{
				continue;
			}
			Point val14 = new Point();
			Point val15 = new Point();
			val14.X = Number.op_Implicit(Convert.ToDouble(array4[0]));
			if (array4[1].Trim().Length > 0 && array4[1].Trim() != "null")
			{
				val14.Y = Number.op_Implicit(Convert.ToDouble(array4[1]));
			}
			if ("M" == selectedValue)
			{
				val15.X = Number.op_Implicit(Convert.ToDouble(array4[0]));
				if (array4[2].Trim().Length > 0 && array4[2].Trim() != "null")
				{
					val15.Y = Number.op_Implicit(Convert.ToDouble(array4[2]));
				}
			}
			TimeSpan value = TimeSpan.FromMilliseconds(long.Parse(array4[0]));
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0);
			switch (selectedValue)
			{
			case "M":
				val14.Name = dateTime.Add(value).ToString("yyyy-MM");
				val15.Name = dateTime.Add(value).ToString("yyyy-MM");
				list5.Add(val14);
				list6.Add(val15);
				break;
			case "BD":
				val14.Name = dateTime.Add(value).ToString("yyyy-MM-dd");
				list5.Add(val14);
				break;
			case "H":
			{
				string arg6 = dateTime.Add(value).ToString("yyyy-MM-dd HH:mm");
				string arg7 = dateTime.Add(value).AddMinutes(30.0).ToString("HH:mm");
				val14.Name = $"{arg6} ~ {arg7}";
				if ("#008000" == array4[3])
				{
					list9.Add(val14);
				}
				else if ("#FFA500" == array4[3])
				{
					list8.Add(val14);
				}
				else if ("#FF0000" == array4[3])
				{
					list7.Add(val14);
				}
				break;
			}
			}
			double?[] array5 = new double?[2]
			{
				Convert.ToDouble(array4[0]),
				null
			};
			int num4 = (("M" == selectedValue) ? 3 : 2);
			if (array4[num4].Trim().Length > 0 && array4[num4].Trim() != "null")
			{
				array5[1] = Convert.ToDouble(array4[num4]);
			}
			list10.Add(array5);
		}
		PlotOptionsColumn val16 = new PlotOptionsColumn();
		PlotOptionsColumnTooltip val17 = new PlotOptionsColumnTooltip();
		val17.ValueSuffix = string.Format(" {0}", ("M" == selectedValue) ? diaChartPtyObj.Currency : diaChartPtyObj.Un);
		val16.Tooltip = val17;
		if ("H" == selectedValue)
		{
			val16.PointWidth = Number.op_Implicit(8);
			if (list7.Count > 0)
			{
				Series val18 = new Series();
				val18.Name = hidType3_0.Value;
				val18.Color = ColorTranslator.FromHtml("#FF0000");
				val18.PlotOptionsColumn = val16;
				val18.YAxis = "0";
				val18.Data = new Data(list7.ToArray());
				list4.Add(val18);
			}
			if (list8.Count > 0)
			{
				Series val19 = new Series();
				val19.Name = hidType3_1.Value;
				val19.Color = ColorTranslator.FromHtml("#FFA500");
				val19.PlotOptionsColumn = val16;
				val19.YAxis = "0";
				val19.Data = new Data(list8.ToArray());
				list4.Add(val19);
			}
			if (list9.Count > 0)
			{
				Series val20 = new Series();
				val20.Name = hidType3_2.Value;
				val20.Color = ColorTranslator.FromHtml("#008000");
				val20.PlotOptionsColumn = val16;
				val20.YAxis = "0";
				val20.Data = new Data(list9.ToArray());
				list4.Add(val20);
			}
		}
		if (!("H" == selectedValue) && !("BD" == selectedValue))
		{
			if (list5.Count > 0)
			{
				Series val21 = new Series();
				val21.Name = hidType3_4.Value;
				val21.PlotOptionsColumn = val16;
				val21.Data = new Data(list5.ToArray());
				list4.Add(val21);
			}
			if (list6.Count > 0)
			{
				Series val22 = new Series();
				val22.Name = hidType3_5.Value;
				val22.PlotOptionsColumn = val16;
				val22.Data = new Data(list6.ToArray());
				list4.Add(val22);
			}
		}
		else if (list5.Count > 0)
		{
			Series val23 = new Series();
			val23.Name = hidType3_3.Value;
			val23.PlotOptionsColumn = val16;
			val23.YAxis = "0";
			val23.Data = new Data(list5.ToArray());
			list4.Add(val23);
		}
		Series val24 = new Series();
		val24.Name = (("M" == selectedValue) ? hidType3_6.Value : hidType3_5.Value);
		val24.Type = (ChartTypes)1;
		int num5 = ((!("M" == selectedValue)) ? 1 : 2);
		val24.Color = ColorTranslator.FromHtml(_COLORS_[num5]);
		PlotOptionsSeriesTooltip val25 = new PlotOptionsSeriesTooltip();
		val25.ValueSuffix = $" {diaChartPtyObj.Currency}";
		PlotOptionsSeries val26 = new PlotOptionsSeries();
		val26.Tooltip = val25;
		PlotOptionsSeriesPointEvents val27 = new PlotOptionsSeriesPointEvents();
		if ("M" == selectedValue)
		{
			val27.Click = "billAna.OnClickPoint";
		}
		PlotOptionsSeriesPoint val28 = new PlotOptionsSeriesPoint();
		val28.Events = val27;
		val26.Point = val28;
		val24.PlotOptionsSeries = val26;
		val24.Data = new Data(list10.ToArray());
		if ("M" != selectedValue)
		{
			val24.YAxis = "1";
		}
		list4.Add(val24);
		val.SetSeries(list4.ToArray());
		ltChart.Text = val.ToHtmlString();
		ltChart.Visible = true;
		StringBuilder stringBuilder = new StringBuilder();
		array2 = diaChartPtyObj.Detail;
		foreach (string arg8 in array2)
		{
			stringBuilder.AppendFormat("{0},", arg8);
		}
		eBillInfoByCondition = stringBuilder.ToString();
		if (eBillInfoByCondition.Length > 0)
		{
			eBillInfoByCondition = eBillInfoByCondition.Remove(eBillInfoByCondition.Length - 1);
		}
		hidJsonValue.Value = $"[{eBillInfoByCondition}]";
		SetBtnStatus(btnExpCht, bEnable: true);
		SetBtnStatus(btnExpExcel, bEnable: true);
		return;
		IL_0082:
		condition = ((ddlFav.SelectedIndex > 0) ? 1 : 0);
		goto IL_0093;
	}

	protected void scrMgr_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
		((ScriptManager)(object)scrMgr).AsyncPostBackErrorMessage = e.Exception.Message;
	}
}
