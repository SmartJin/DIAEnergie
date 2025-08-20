using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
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
using Newtonsoft.Json;

public class AM_MultipleDataAnalysis : DiaPageBase, IRequiresSessionState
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

		private string _hrvalue;

		public string Machine => _machine;

		public string Mval => _mvalue;

		public string Kind => _kind;

		public string Kval => _kvalue;

		public string Name => _name;

		public string Nval => _nvalue;

		public string Tag => _tag;

		public string Tval => _tvalue;

		public string Hierarchy => _hrvalue;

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
			_hrvalue = list[8];
		}
	}

	[Serializable]
	private class FavRecord
	{
		public string Machine { get; set; }

		public string Mval { get; set; }

		public string Kind { get; set; }

		public string Kval { get; set; }

		public string Name { get; set; }

		public string Nval { get; set; }

		public string Tag { get; set; }

		public string Tval { get; set; }

		public string Hierarchy { get; set; }
	}

	private enum _TP_
	{
		KID,
		TYPE,
		HIER,
		EQ,
		TAG,
		ENG
	}

	private enum _GRVREC_
	{
		DEL,
		KID,
		TYPE,
		HIER,
		EQ,
		TAG
	}

	private enum _GRVFAV_
	{
		TYPE,
		EQ,
		TAG,
		KID,
		HIER
	}

	protected HtmlHead Head1;

	protected Image imgTitle;

	protected Label lblTitle;

	protected Panel PanTitle;

	protected ToolkitScriptManager scrMgr;

	protected Label lblPart1;

	protected Label lblSrc;

	protected Label lblSed;

	protected Button btnPopup;

	protected Label lblSel;

	protected Table tblSrc;

	protected Table tblTitle;

	protected Label lblPart2;

	protected Label lblType;

	protected RadioButtonList rblPrd;

	protected Label lblTcnt;

	protected DropDownList ddlTcnt;

	protected Table tblDtp;

	protected UpdatePanel updPart2;

	protected Label lblTime1;

	protected TextBox txtDate1;

	protected CalendarExtender calExt1;

	protected Panel pnlD1;

	protected DropDownList ddlWY1;

	protected DropDownList ddlWW1;

	protected Panel pnlW1;

	protected UpdatePanel updW1;

	protected DropDownList ddlMY1;

	protected DropDownList ddlMM1;

	protected Panel pnlM1;

	protected DropDownList ddlQY1;

	protected DropDownList ddlQQ1;

	protected Panel pnlQ1;

	protected DropDownList ddlYY1;

	protected Panel pnlY1;

	protected Label lblTime2;

	protected TextBox txtDate2;

	protected CalendarExtender calExt2;

	protected Panel pnlD2;

	protected DropDownList ddlWY2;

	protected DropDownList ddlWW2;

	protected Panel pnlW2;

	protected UpdatePanel updW2;

	protected DropDownList ddlMY2;

	protected DropDownList ddlMM2;

	protected Panel pnlM2;

	protected DropDownList ddlQY2;

	protected DropDownList ddlQQ2;

	protected Panel pnlQ2;

	protected DropDownList ddlYY2;

	protected Panel pnlY2;

	protected Label lblTime3;

	protected TextBox txtDate3;

	protected CalendarExtender calExt3;

	protected Panel pnlD3;

	protected DropDownList ddlWY3;

	protected DropDownList ddlWW3;

	protected Panel pnlW3;

	protected UpdatePanel updW3;

	protected DropDownList ddlMY3;

	protected DropDownList ddlMM3;

	protected Panel pnlM3;

	protected DropDownList ddlQY3;

	protected DropDownList ddlQQ3;

	protected Panel pnlQ3;

	protected DropDownList ddlYY3;

	protected Panel pnlY3;

	protected Label lblTime4;

	protected TextBox txtDate4;

	protected CalendarExtender calExt4;

	protected Panel pnlD4;

	protected DropDownList ddlWY4;

	protected DropDownList ddlWW4;

	protected Panel pnlW4;

	protected UpdatePanel updW4;

	protected DropDownList ddlMY4;

	protected DropDownList ddlMM4;

	protected Panel pnlM4;

	protected DropDownList ddlQY4;

	protected DropDownList ddlQQ4;

	protected Panel pnlQ4;

	protected DropDownList ddlYY4;

	protected Panel pnlY4;

	protected Label lblTime5;

	protected TextBox txtDate5;

	protected CalendarExtender calExt5;

	protected Panel pnlD5;

	protected DropDownList ddlWY5;

	protected DropDownList ddlWW5;

	protected Panel pnlW5;

	protected UpdatePanel updW5;

	protected DropDownList ddlMY5;

	protected DropDownList ddlMM5;

	protected Panel pnlM5;

	protected DropDownList ddlQY5;

	protected DropDownList ddlQQ5;

	protected Panel pnlQ5;

	protected DropDownList ddlYY5;

	protected Panel pnlY5;

	protected Label lblTime6;

	protected TextBox txtDate6;

	protected CalendarExtender calExt6;

	protected Panel pnlD6;

	protected DropDownList ddlWY6;

	protected DropDownList ddlWW6;

	protected Panel pnlW6;

	protected UpdatePanel updW6;

	protected DropDownList ddlMY6;

	protected DropDownList ddlMM6;

	protected Panel pnlM6;

	protected DropDownList ddlQY6;

	protected DropDownList ddlQQ6;

	protected Panel pnlQ6;

	protected DropDownList ddlYY6;

	protected Panel pnlY6;

	protected Label lblTime7;

	protected TextBox txtDate7;

	protected CalendarExtender calExt7;

	protected Panel pnlD7;

	protected DropDownList ddlWY7;

	protected DropDownList ddlWW7;

	protected Panel pnlW7;

	protected UpdatePanel updW7;

	protected DropDownList ddlMY7;

	protected DropDownList ddlMM7;

	protected Panel pnlM7;

	protected DropDownList ddlQY7;

	protected DropDownList ddlQQ7;

	protected Panel pnlQ7;

	protected DropDownList ddlYY7;

	protected Panel pnlY7;

	protected Table tblTimes;

	protected Table tblPart2;

	protected Label lblPart3;

	protected RadioButtonList rblChart;

	protected Table tblPart3;

	protected Button btnQry;

	protected Button btnExpCht;

	protected Button btnExpExcel;

	protected UpdatePanel updpQry;

	protected Table tblBtns;

	protected Literal ltChart;

	protected Panel PanCont;

	protected Button btnClose;

	protected Label Legend;

	protected RadioButtonList rblSrc;

	protected DropDownList ddlKid;

	protected DropDownList ddlType;

	protected HtmlInputText txtHier;

	protected HtmlInputHidden parent_key;

	protected DropDownList ddlEq;

	protected Button btnGetEq;

	protected DropDownList ddlFb;

	protected DropDownList ddlGrp;

	protected DropDownList ddlTag;

	protected Button btnGetCtag;

	protected Button btnRefresh;

	protected HtmlInputText txtEgHier;

	protected HtmlInputHidden parent_eg_key;

	protected Button btnAdd;

	protected Table tblCond;

	protected DropDownList ddlFav;

	protected Button btnDel;

	protected Table tblFav;

	protected DropDownList ddlKidFav;

	protected DropDownList ddlTypeFav;

	protected HtmlInputText txtHierFav;

	protected HtmlInputHidden parent_keyFav;

	protected DropDownList ddlEqFav;

	protected Button btnGetEqFav;

	protected DropDownList ddlFbFav;

	protected DropDownList ddlTagFav;

	protected Button btnGetCtagFav;

	protected Button btnRefreshFav;

	protected HtmlInputText txtEgHierFav;

	protected HtmlInputHidden parent_eg_keyFav;

	protected Button btnAddFav;

	protected Table tblFavCond;

	protected GridView grvRecord;

	protected GridView grvFav;

	protected TextBox txtFav;

	protected Button btnFav;

	protected Button btnUpdFav;

	protected Button btnMpeShow;

	protected Button btnMpeHide;

	protected Button btnOK;

	protected Button btnCancel;

	protected HiddenField hidFavId;

	protected TextBox txtFavEdit;

	protected Button btnEditFav;

	protected Panel panDialog;

	protected ModalPopupExtender mpeDlg;

	protected HiddenField window_width;

	protected HiddenField window_height;

	protected HiddenField hidSrc;

	protected HiddenField hidEditing;

	protected HiddenField HidList;

	protected HiddenField HidPrivLevel;

	protected HiddenField hidT;

	protected HiddenField hidWD1;

	protected HiddenField hidWD2;

	protected HiddenField hidWD3;

	protected HiddenField hidWD4;

	protected HiddenField hidWD5;

	protected HiddenField hidWD6;

	protected HiddenField hidWD7;

	protected HiddenField hidQM1;

	protected HiddenField hidQM2;

	protected HiddenField hidQM3;

	protected HiddenField hidMsg1;

	protected HiddenField hidInfoMsg10;

	protected HiddenField hidInfoMsg11;

	protected HiddenField hidInfoMsg12;

	protected HiddenField hidInfoMsg13;

	protected HiddenField hidInfoMsg14;

	protected HiddenField hidCalTAG;

	protected HiddenField hidEquTAG;

	protected HiddenField hidEquTAGFav;

	protected HiddenField hidCalTAGFav;

	protected HiddenField hidHIERFav;

	protected HiddenField HidListFav;

	protected HiddenField hidHIER;

	protected HiddenField hidNoTag;

	protected HtmlForm form1;

	private int _selidx;

	private const double _LBD_ = 2.0;

	private const double _UBD_ = 7.0;

	private const int _YEAR_ = 2010;

	private List<Record> _rdlist;

	private List<Record> _tmplist;

	private List<FavRecord> _rdlistFav;

	private List<FavRecord> _tmplistFav;

	private const int _HOURS_ = 24;

	private const int _WDAYS_ = 7;

	private const int _MDAYS_ = 31;

	private const int _QMNS_ = 3;

	private const int _YMNS_ = 12;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		InitKidWidget(ddlKid);
		InitKidWidget(ddlKidFav);
		InitFavWidget(ddlFav, "AM_MultipleDataAnalysis");
		for (int i = 2; (double)i <= 7.0; i++)
		{
			ddlTcnt.Items.Add(new ListItem(i.ToString(), i.ToString()));
		}
		_InitGUI();
		_RefreshUI();
		for (int j = (int)Math.Ceiling(1.0); j < (int)Math.Ceiling(3.5); j++)
		{
			tblTimes.Rows[j].Visible = false;
		}
		_rdlist = new List<Record>();
		_tmplist = new List<Record>();
		grvRecord.DataSource = _rdlist;
		ViewState["_MDACFM_"] = _rdlist;
		ViewState["_MDATMP_"] = _tmplist;
		_rdlistFav = new List<FavRecord>();
		_tmplistFav = new List<FavRecord>();
		grvFav.DataSource = _rdlistFav;
		ViewState["_MDACFMFAV_"] = _rdlistFav;
		ViewState["_MDATMPFAV_"] = _tmplistFav;
	}

	protected override void HandlePostBack()
	{
		List<string> list = new List<string>(_HIERTYPES_);
		string script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex]});";
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		script = $"GenerateTreeFav('{base.Kid}',{list[ddlTypeFav.SelectedIndex]});";
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTreeFav", script, addScriptTags: true);
		if ("HIER" == ddlType.SelectedValue)
		{
			script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex + 1]});";
			ScriptManager.RegisterStartupScript(this, GetType(), "GenerateEgyTree", script, addScriptTags: true);
		}
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();", addScriptTags: true);
		string value = hidSrc.Value;
		_selidx = ((value.Trim().Length != 0) ? int.Parse(value) : 0);
		btnFav.Visible = rblSrc.SelectedIndex == 0 && "1" == HidPrivLevel.Value.Trim();
		txtFavEdit.Visible = 1 == rblSrc.SelectedIndex && "1" == HidPrivLevel.Value.Trim();
		if (ViewState["_MDACFM_"] is List<Record> rdlist)
		{
			_rdlist = rdlist;
		}
		List<Record> list2 = ViewState["_MDATMP_"] as List<Record>;
		if (list2 != null)
		{
			_tmplist = list2;
		}
		grvRecord.DataSource = (("0" == hidEditing.Value) ? _rdlist : _tmplist);
		if (ViewState["_MDACFMFAV_"] is List<FavRecord> rdlistFav)
		{
			_rdlistFav = rdlistFav;
		}
		List<FavRecord> tmplistFav = ViewState["_MDATMPFAV_"] as List<FavRecord>;
		if (list2 != null)
		{
			_tmplistFav = tmplistFav;
		}
		grvFav.DataSource = (("0" == hidEditing.Value) ? _rdlistFav : _tmplistFav);
	}

	private void _InitGUI()
	{
		try
		{
			DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
			switch (rblPrd.SelectedValue)
			{
			case "Y":
			{
				for (int j = 1; (double)j <= 7.0; j++)
				{
					Control control2 = FindControl($"ddlYY{j}");
					if (DiaDbgUtil.ASRT_CONTINUE(control2 != null))
					{
						continue;
					}
					DropDownList dropDownList = control2 as DropDownList;
					if (dropDownList.Items.Count <= 0)
					{
						for (int k = 2010; k <= currentTime.Year; k++)
						{
							dropDownList.Items.Add(new ListItem(k.ToString(), k.ToString()));
						}
						dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
					}
				}
				break;
			}
			case "Q":
			{
				for (int num = 1; (double)num <= 7.0; num++)
				{
					Control control5 = FindControl($"ddlQY{num}");
					if (DiaDbgUtil.ASRT_CONTINUE(control5 != null))
					{
						continue;
					}
					Control control6 = FindControl($"ddlQQ{num}");
					if (DiaDbgUtil.ASRT_CONTINUE(control6 != null))
					{
						continue;
					}
					DropDownList dropDownList3 = control5 as DropDownList;
					if (dropDownList3.Items.Count > 0)
					{
						continue;
					}
					for (int num2 = 2010; num2 <= currentTime.Year; num2++)
					{
						dropDownList3.Items.Add(new ListItem(num2.ToString(), num2.ToString()));
					}
					dropDownList3.SelectedIndex = dropDownList3.Items.Count - 1;
					dropDownList3 = control6 as DropDownList;
					if (dropDownList3.Items.Count <= 0)
					{
						for (int num3 = 1; num3 <= 4; num3++)
						{
							dropDownList3.Items.Add(new ListItem(num3.ToString(), num3.ToString()));
						}
					}
				}
				break;
			}
			case "M":
			{
				for (int num4 = 1; (double)num4 <= 7.0; num4++)
				{
					Control control7 = FindControl($"ddlMY{num4}");
					if (DiaDbgUtil.ASRT_CONTINUE(control7 != null))
					{
						continue;
					}
					Control control8 = FindControl($"ddlMM{num4}");
					if (DiaDbgUtil.ASRT_CONTINUE(control8 != null))
					{
						continue;
					}
					DropDownList dropDownList4 = control7 as DropDownList;
					if (dropDownList4.Items.Count > 0)
					{
						continue;
					}
					for (int num5 = 2010; num5 <= currentTime.Year; num5++)
					{
						dropDownList4.Items.Add(new ListItem(num5.ToString(), num5.ToString()));
					}
					dropDownList4.SelectedIndex = dropDownList4.Items.Count - 1;
					dropDownList4 = control8 as DropDownList;
					if (dropDownList4.Items.Count <= 0)
					{
						for (int num6 = 1; num6 <= 12; num6++)
						{
							dropDownList4.Items.Add(new ListItem(num6.ToString(), num6.ToString()));
						}
					}
				}
				break;
			}
			case "W":
			{
				for (int l = 1; (double)l <= 7.0; l++)
				{
					Control control3 = FindControl($"ddlWY{l}");
					if (DiaDbgUtil.ASRT_CONTINUE(control3 != null))
					{
						continue;
					}
					Control control4 = FindControl($"ddlWW{l}");
					if (DiaDbgUtil.ASRT_CONTINUE(control4 != null))
					{
						continue;
					}
					DropDownList dropDownList2 = control3 as DropDownList;
					if (dropDownList2.Items.Count > 0)
					{
						continue;
					}
					for (int m = 2010; m <= currentTime.Year; m++)
					{
						dropDownList2.Items.Add(new ListItem(m.ToString(), m.ToString()));
					}
					dropDownList2.SelectedIndex = dropDownList2.Items.Count - 1;
					dropDownList2 = control4 as DropDownList;
					if (dropDownList2.Items.Count <= 0)
					{
						int weeksBtwnDate = DiaCommUtil.GetWeeksBtwnDate(new DateTime(2010, 1, 1), new DateTime(2010, 12, 31));
						for (int n = 1; n <= weeksBtwnDate; n++)
						{
							dropDownList2.Items.Add(new ListItem(n.ToString(), n.ToString()));
						}
					}
				}
				break;
			}
			case "D":
			{
				for (int i = 1; (double)i <= 7.0; i++)
				{
					Control control = FindControl($"txtDate{i}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control != null))
					{
						TextBox obj = control as TextBox;
						obj.Text = DateTime.Now.ToString("yyyy-MM-dd");
						obj.Attributes.Add("ReadOnly", "ReadOnly");
					}
				}
				break;
			}
			}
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
				ddlEq.Visible = false;
				ddlFb.Visible = false;
				ddlGrp.Visible = false;
				if (ddlType.Text.Equals("TAG"))
				{
					ddlEq.Visible = true;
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

	protected void ddlKidFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKid"))
			{
				ddlEqFav.Visible = false;
				if (ddlTypeFav.Text.Equals("TAG"))
				{
					ddlEqFav.Visible = true;
				}
				_CheckBtnStatusFav();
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
				txtEgHier.Value = "";
				ddlTag.Items.Clear();
				foreach (TableRow row in tblCond.Rows)
				{
					row.Cells[3].Visible = dropDownList.Text.Equals("TAG");
					row.Cells[4].Visible = !dropDownList.Text.Equals("HIER");
					row.Cells[5].Visible = dropDownList.Text.Equals("HIER");
				}
				if (dropDownList.Text.Equals("TAG"))
				{
					ddlEq.Items.Clear();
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

	protected void ddlTypeFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlTypeFav"))
			{
				string text = ddlKidFav.Text.Trim();
				if (text.Length == 0)
				{
					return;
				}
				txtHierFav.Value = "";
				txtEgHierFav.Value = "";
				ddlTagFav.Items.Clear();
				foreach (TableRow row in tblFavCond.Rows)
				{
					row.Cells[3].Visible = dropDownList.Text.Equals("TAG");
					row.Cells[4].Visible = !dropDownList.Text.Equals("HIER");
					row.Cells[5].Visible = dropDownList.Text.Equals("HIER");
				}
				if (dropDownList.Text.Equals("TAG"))
				{
					ddlEqFav.Items.Clear();
				}
				_CheckBtnStatusFav();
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
				string text = string.Empty;
				if (ddlTag.SelectedIndex != -1)
				{
					text = ddlTag.SelectedItem.Text;
				}
				ddlTag.DataSource = new DiaAM().GetTagListByCondition(ddlKid.Text.Trim(), dropDownList.Text.Trim(), bUnit: true);
				ddlTag.DataBind();
				if (dropDownList.Text.Trim().Length > 0)
				{
					ddlTag.Items.Insert(0, new ListItem());
				}
				if (text.Trim().Length > 0 && ddlTag.Items.FindByText(text) != null)
				{
					ddlTag.Items.FindByText(text).Selected = true;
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

	protected void ddlEqFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlEqFav"))
			{
				string text = string.Empty;
				if (ddlTagFav.SelectedIndex != -1)
				{
					text = ddlTagFav.SelectedItem.Text;
				}
				ddlTagFav.DataSource = new DiaAM().GetTagListByCondition(ddlKidFav.Text.Trim(), dropDownList.Text.Trim(), bUnit: true);
				ddlTagFav.DataBind();
				if (dropDownList.Text.Trim().Length > 0)
				{
					ddlTagFav.Items.Insert(0, new ListItem());
				}
				if (text.Trim().Length > 0 && ddlTagFav.Items.FindByText(text) != null)
				{
					ddlTagFav.Items.FindByText(text).Selected = true;
				}
				_CheckBtnStatusFav();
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

	protected void ddlOthers_SelectedIndexChanged(object sender, EventArgs e)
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

	protected void ddlOthersFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_CheckBtnStatusFav();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		grvFav.Visible = !(ddlFav.SelectedValue == "");
		tblFavCond.Visible = ((!(ddlFav.SelectedValue == "") && !(HidPrivLevel.Value != "1")) ? true : false);
		txtFavEdit.Visible = ((!(ddlFav.SelectedValue == "") && !(HidPrivLevel.Value != "1")) ? true : false);
		btnEditFav.Visible = ((!(ddlFav.SelectedValue == "") && !(HidPrivLevel.Value != "1")) ? true : false);
		btnDel.Visible = ((!(ddlFav.SelectedValue == "") && !(HidPrivLevel.Value != "1")) ? true : false);
		if (ddlFav.SelectedValue == "")
		{
			return;
		}
		if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlFav"))
		{
			string text = dropDownList.SelectedValue.Trim();
			SetBtnStatus(btnDel, text.Length > 0);
			if (text.Length == 0)
			{
				grvFav.Visible = false;
				return;
			}
			DiaAM diaAM = new DiaAM();
			IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_MultipleDataAnalysis", text);
			if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
			{
				grvFav.Visible = false;
				return;
			}
			string[] obj = new string[5] { "kind", "name", "tag", "machine", "hierarchy" };
			List<string> list = new List<string>();
			string[] array = obj;
			foreach (string item in array)
			{
				list.Add(item);
			}
			string[] array2 = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
			DataTable dataTable = diaAM.GenFavView(list, array2);
			string[] favConfig = ((array2 != null) ? array2[0].Split(':') : null);
			foreach (DataRow row in dataTable.Rows)
			{
				string text2 = row["kind"].ToString();
				string empty = string.Empty;
				if ("tag" == text2)
				{
					empty = hidEquTAG.Value;
				}
				else if ("fb" == text2)
				{
					empty = hidCalTAG.Value;
				}
				else
				{
					if (!("hier" == text2))
					{
						continue;
					}
					empty = hidHIER.Value;
				}
				row["kind"] = empty;
			}
			EnumerableRowCollection<FavRecord> source = from a in dataTable.AsEnumerable()
				select new FavRecord
				{
					Machine = a.Field<string>("machine"),
					Mval = ((favConfig != null) ? favConfig[3] : ""),
					Kind = a.Field<string>("kind"),
					Kval = ((favConfig != null) ? favConfig[0] : ""),
					Name = a.Field<string>("name"),
					Nval = ((favConfig != null) ? favConfig[1] : "0"),
					Tag = a.Field<string>("tag"),
					Tval = ((favConfig != null) ? favConfig[2] : "0"),
					Hierarchy = a.Field<string>("hierarchy")
				};
			_tmplistFav = source.ToList();
			_rdlistFav = source.ToList();
			ViewState["_MDACFMFAV_"] = _rdlistFav;
			ViewState["_MDATMPFAV_"] = _tmplistFav;
			grvFav.DataSource = dataTable;
			grvFav.DataBind();
			grvFav.Visible = true;
			txtFavEdit.Text = ddlFav.SelectedItem.Text;
			foreach (GridViewRow row2 in grvFav.Rows)
			{
				int rowIndex = row2.RowIndex;
				row2.Cells[1].ToolTip = _tmplistFav[rowIndex].Mval;
				row2.Cells[2].ToolTip = _tmplistFav[rowIndex].Kval;
				row2.Cells[4].ToolTip = _tmplistFav[rowIndex].Nval;
				row2.Cells[5].ToolTip = _tmplistFav[rowIndex].Tval;
			}
			hidFavId.Value = ddlFav.SelectedValue;
		}
		else
		{
			DiaDbgUtil.ASRT(condition: false);
		}
	}

	protected void ddlTcnt_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlTcnt"))
			{
				double num = double.Parse(ddlTcnt.SelectedValue);
				for (int i = (int)Math.Ceiling(1.0); i < (int)Math.Ceiling(3.5); i++)
				{
					bool visible = i < (int)Math.Ceiling(num / 2.0);
					tblTimes.Rows[i].Visible = visible;
				}
				string arg = (new string[5] { "D", "W", "M", "Q", "Y" })[rblPrd.SelectedIndex];
				for (int j = 1; (double)j <= 7.0; j++)
				{
					Control control = FindControl($"lblTime{j}");
					Control control2 = FindControl($"pnl{arg}{j}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control != null && control2 != null))
					{
						Label obj = control as Label;
						obj.Visible = (double)j <= num;
						obj.Text = hidT.Value + j;
						(control2 as Panel).Visible = (double)j <= num;
					}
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

	protected void ddlWY_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.StartsWith("ddlWY"))
			{
				int year = int.Parse(dropDownList.SelectedValue);
				Control control = FindControl($"ddlWW{dropDownList.ID.Substring(dropDownList.ID.Length - 1)}");
				if (!DiaDbgUtil.ASRT_CONTINUE(control != null))
				{
					DropDownList dropDownList2 = control as DropDownList;
					dropDownList2.Items.Clear();
					DateTime start = new DateTime(year, 1, 1);
					DateTime end = new DateTime(year, 12, 31);
					for (int i = 1; i <= DiaCommUtil.GetWeeksBtwnDate(start, end); i++)
					{
						dropDownList2.Items.Add(new ListItem(i.ToString(), i.ToString()));
					}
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

	private void _CheckBtnStatus()
	{
		try
		{
			bool flag = ddlKid.Text.Trim().Length > 0;
			string text = ddlType.Text.Trim();
			if (flag)
			{
				if ("TAG" == text)
				{
					flag = ddlEq.Text.Trim().Length > 0 && ddlTag.Text.Trim().Length > 0;
				}
				else if ("FB" == text)
				{
					flag = ddlTag.Text.Trim().Length > 0;
				}
				else if ("HIER" == text)
				{
					flag = txtHier.Value.Trim().Length > 0 && txtEgHier.Value.Trim().Length > 0;
				}
			}
			flag = flag && grvRecord.Rows.Count == 0;
			SetBtnStatus(btnAdd, flag);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _CheckBtnStatusFav()
	{
		try
		{
			bool flag = ddlKidFav.Text.Trim().Length > 0;
			string text = ddlTypeFav.Text.Trim();
			if (flag)
			{
				if ("TAG" == text)
				{
					flag = ddlEqFav.Text.Trim().Length > 0 && ddlTagFav.Text.Trim().Length > 0;
				}
				else if ("FB" == text)
				{
					flag = ddlTagFav.Text.Trim().Length > 0;
				}
				else if ("HIER" == text)
				{
					flag = txtHierFav.Value.Trim().Length > 0 && txtEgHierFav.Value.Trim().Length > 0;
				}
			}
			flag = flag && grvFav.Rows.Count == 0;
			SetBtnStatus(btnAddFav, flag);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			string item = "";
			string item2 = "";
			string text = "";
			string item3 = "";
			string text2 = "";
			string item4 = "";
			string text3 = ddlType.Text.Trim();
			if ("TAG" == text3)
			{
				text2 = txtHier.Value;
				item = ddlEq.SelectedItem.Text.Trim();
				item2 = ddlEq.Text;
				text = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidEquTAG.Value;
			}
			else if ("FB" == text3)
			{
				text2 = txtHier.Value;
				item = "";
				item2 = "0";
				text = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidCalTAG.Value;
			}
			else if ("HIER" == text3)
			{
				text2 = txtHier.Value;
				item = "";
				item2 = parent_eg_key.Value;
				text = txtEgHier.Value;
				item3 = parent_key.Value;
				if ("\\" == text.Substring(text.Length - 1))
				{
					text = text.Remove(text.Length - 1);
				}
				item4 = hidHIER.Value;
			}
			List<string> list = new List<string>();
			list.Add(ddlKid.SelectedItem.Text);
			list.Add(ddlKid.Text);
			list.Add(item4);
			list.Add(ddlType.Text);
			list.Add(item);
			list.Add(item2);
			list.Add(text);
			list.Add(item3);
			if ("\\" == text2.Substring(text2.Length - 1))
			{
				text2 = text2.Remove(text2.Length - 1);
			}
			list.Add(text2);
			if (DiaDbgUtil.ASRT_RETURN(9 == list.Count))
			{
				return;
			}
			_tmplist.Add(new Record(list));
			if (DiaDbgUtil.ASRT_RETURN(_tmplist.Count >= 1))
			{
				return;
			}
			if (grvRecord.DataSource != _tmplist)
			{
				grvRecord.DataSource = _tmplist;
			}
			grvRecord.DataBind();
			foreach (GridViewRow row in grvRecord.Rows)
			{
				int rowIndex = row.RowIndex;
				row.Cells[1].ToolTip = _tmplist[rowIndex].Mval;
				row.Cells[2].ToolTip = _tmplist[rowIndex].Kval;
				row.Cells[4].ToolTip = _tmplist[rowIndex].Nval;
				row.Cells[5].ToolTip = _tmplist[rowIndex].Tval;
			}
			SetBtnStatus(btnAdd, bEnable: false);
			if ("0" == hidEditing.Value)
			{
				SetHiddenField("hidEditing", "1");
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnAddFav_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = ddlType.Text.Trim();
			if ("TAG" == text7)
			{
				text5 = txtHierFav.Value;
				text = ddlEqFav.SelectedItem.Text.Trim();
				text2 = ddlEqFav.Text;
				text3 = ddlTagFav.SelectedItem.Text.Trim();
				text4 = ddlTagFav.Text;
				text6 = hidEquTAGFav.Value;
			}
			else if ("FB" == text7)
			{
				text5 = txtHierFav.Value;
				text = "";
				text2 = "0";
				text3 = ddlTagFav.SelectedItem.Text.Trim();
				text4 = ddlTagFav.Text;
				text6 = hidCalTAGFav.Value;
			}
			else if ("HIER" == text7)
			{
				text5 = txtHierFav.Value;
				text = "";
				text2 = parent_eg_keyFav.Value;
				text3 = txtEgHierFav.Value;
				text4 = parent_keyFav.Value;
				if ("\\" == text3.Substring(text3.Length - 1))
				{
					text3 = text3.Remove(text3.Length - 1);
				}
				text6 = hidHIERFav.Value;
			}
			List<string> list = new List<string>();
			list.Add(ddlKidFav.SelectedItem.Text);
			list.Add(ddlKidFav.Text);
			list.Add(text6);
			list.Add(ddlTypeFav.Text);
			list.Add(text);
			list.Add(text2);
			list.Add(text3);
			list.Add(text4);
			if ("\\" == text5.Substring(text5.Length - 1))
			{
				text5 = text5.Remove(text5.Length - 1);
			}
			list.Add(text5);
			if (DiaDbgUtil.ASRT_RETURN(9 == list.Count))
			{
				return;
			}
			_tmplistFav.Add(new FavRecord
			{
				Machine = ddlKidFav.SelectedItem.Text,
				Mval = ddlKidFav.SelectedItem.Value,
				Kind = text6,
				Kval = ddlTypeFav.SelectedItem.Text,
				Name = text,
				Nval = text2,
				Tag = text3,
				Tval = text4,
				Hierarchy = text5
			});
			if (DiaDbgUtil.ASRT_RETURN(_tmplistFav.Count >= 1))
			{
				return;
			}
			if (grvFav.DataSource != _tmplistFav)
			{
				grvFav.DataSource = _tmplistFav;
			}
			grvFav.DataBind();
			foreach (GridViewRow row in grvFav.Rows)
			{
				int rowIndex = row.RowIndex;
				row.Cells[1].ToolTip = _tmplistFav[rowIndex].Mval;
				row.Cells[2].ToolTip = _tmplistFav[rowIndex].Kval;
				row.Cells[4].ToolTip = _tmplistFav[rowIndex].Nval;
				row.Cells[5].ToolTip = _tmplistFav[rowIndex].Tval;
			}
			SetBtnStatus(btnAddFav, bEnable: false);
			if ("0" == hidEditing.Value)
			{
				SetHiddenField("hidEditing", "1");
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			_selidx = rblSrc.SelectedIndex;
			if (rblSrc.SelectedIndex == 0)
			{
				List<Record> list = (("1" == hidEditing.Value) ? _tmplist : _rdlist);
				ViewState["_MDACFM_"] = list;
				List<string> list2 = new List<string>();
				foreach (Record item in list)
				{
					if ("TAG" == item.Kval)
					{
						string[] array = item.Tag.Split(' ');
						DiaDbgUtil.ASRT(2 == array.Length);
						List<string> list3 = new List<string>();
						for (int i = 0; i < array.Length - 1; i++)
						{
							list3.Add(array[i]);
						}
						string arg = string.Join(" ", list3.ToArray());
						list2.Add($"{item.Name}({arg})");
					}
					else if ("FB" == item.Kval)
					{
						list2.Add(item.Tag);
					}
					else if ("HIER" == item.Kval)
					{
						string arg2 = item.Hierarchy.Replace('\\', '|');
						string arg3 = item.Tag.Replace('\\', '|');
						list2.Add($"([{arg2}]+[{arg3}])");
					}
				}
				string text = string.Join(";", list2.ToArray());
				if (text.Length > 50)
				{
					lblSel.Text = text.Substring(0, 49) + " ...";
				}
				else if (list2.Count > 3)
				{
					string text2 = string.Empty;
					for (int j = 0; j < 3; j++)
					{
						text2 += $"{list2[j]};";
					}
					text2 += " ...";
					lblSel.Text = text2;
				}
				else
				{
					lblSel.Text = text;
				}
			}
			else
			{
				lblSel.Text = ddlFav.SelectedItem.Text;
				lblSel.ToolTip = ddlFav.SelectedItem.Text;
			}
			SetBtnStatus(btnQry, lblSel.Text.Trim().Length > 0);
			mpeDlg.Hide();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			if ("1" == hidEditing.Value)
			{
				grvRecord.DataSource = _rdlist;
				ViewState["_MDATMP_"] = _rdlist;
			}
			grvRecord.DataBind();
			foreach (GridViewRow row in grvRecord.Rows)
			{
				int rowIndex = row.RowIndex;
				row.Cells[1].ToolTip = _rdlist[rowIndex].Mval;
				row.Cells[2].ToolTip = _rdlist[rowIndex].Kval;
				row.Cells[4].ToolTip = _rdlist[rowIndex].Nval;
				row.Cells[5].ToolTip = _rdlist[rowIndex].Tval;
			}
			rblSrc.SelectedIndex = _selidx;
			_SwitchView();
			SetBtnStatus(btnAdd, grvRecord.Rows.Count == 0);
			mpeDlg.Hide();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Expected O, but got Unknown
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Expected O, but got Unknown
		//IL_0e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Expected O, but got Unknown
		//IL_0f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f07: Expected O, but got Unknown
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f49: Expected O, but got Unknown
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Expected O, but got Unknown
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Expected O, but got Unknown
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Expected O, but got Unknown
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Expected O, but got Unknown
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Expected O, but got Unknown
		//IL_1027: Unknown result type (might be due to invalid IL or missing references)
		//IL_102e: Expected O, but got Unknown
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_105d: Invalid comparison between I4 and Unknown
		try
		{
			ltChart.Visible = false;
			ltChart.Text = "";
			if (DiaDbgUtil.ASRT_RETURN(grvRecord.Rows.Count > 0 || ddlFav.SelectedIndex > 0))
			{
				return;
			}
			int num = int.Parse(ddlTcnt.SelectedValue);
			string[] array = new string[num];
			DiaQryCondObj diaQryCondObj = new DiaQryCondObj();
			DiaAM diaAM = new DiaAM();
			if (rblSrc.SelectedIndex == 0)
			{
				DiaDbgUtil.ASRT(grvRecord.Rows.Count > 0);
				foreach (GridViewRow row in grvRecord.Rows)
				{
					string toolTip = row.Cells[2].ToolTip;
					string name = "";
					if (toolTip == "HIER")
					{
						string text = row.Cells[3].Text;
						text = text.Replace("\\", "|");
						string text2 = row.Cells[5].Text;
						text2 = text2.Replace("\\", "|");
						name = $"[{text}]+[{text2}]";
					}
					diaQryCondObj.AddKid(row.Cells[1].ToolTip);
					diaQryCondObj.AddType(row.Cells[2].ToolTip);
					diaQryCondObj.AddEq(row.Cells[4].ToolTip);
					diaQryCondObj.AddTag(row.Cells[5].ToolTip);
					diaQryCondObj.AddName(name);
					int sht = 0;
					if (toolTip == "FB")
					{
						sht = Convert.ToInt32(DIAE_tagSQLRepository.GetObject(int.Parse(row.Cells[5].ToolTip), row.Cells[1].ToolTip).Tag_It);
					}
					diaQryCondObj.AddShift(sht);
				}
			}
			else
			{
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_MultipleDataAnalysis", ddlFav.SelectedValue);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					return;
				}
				string[] array2 = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				int num2 = 0;
				string[] array3 = array2;
				for (int i = 0; i < array3.Length; i++)
				{
					string[] array4 = array3[i].Split(':');
					if (DiaDbgUtil.ASRT_CONTINUE(4 == array4.Length))
					{
						num2++;
						continue;
					}
					string text3 = array4[0];
					string name2 = "";
					string text4 = "0";
					if ("HIER" == text3)
					{
						string hierTxtById = diaAM.GetHierTxtById(array4[2]);
						hierTxtById = hierTxtById.Replace("\\", "|");
						string egyTxtById = diaAM.GetEgyTxtById(array4[1]);
						egyTxtById = egyTxtById.Replace("\\", "|");
						name2 = $"[{hierTxtById}]+[{egyTxtById}]";
					}
					int sht2 = 0;
					if ("TAG" == text3 || "FB" == text3)
					{
						DIAE_TAGMapModel obj = DIAE_tagSQLRepository.GetObject(int.Parse(array4[2]), array4[3]);
						text4 = obj.Tag_Del;
						sht2 = Convert.ToInt32(obj.Tag_It);
					}
					if (!("1" == text4))
					{
						diaQryCondObj.AddKid(array4[3]);
						diaQryCondObj.AddType(array4[0]);
						diaQryCondObj.AddEq(array4[1]);
						diaQryCondObj.AddTag(array4[2]);
						diaQryCondObj.AddName(name2);
						diaQryCondObj.AddShift(sht2);
						num2++;
					}
				}
				if (diaQryCondObj.TagList.Count == 0)
				{
					ShowAlert(hidNoTag.Value);
					return;
				}
			}
			string selectedValue = rblPrd.SelectedValue;
			string[] array5 = null;
			switch (selectedValue)
			{
			default:
				DiaDbgUtil.ASRT(condition: false);
				break;
			case "Y":
			{
				for (int l = 0; l < num; l++)
				{
					Control control2 = FindControl($"ddlYY{l + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control2 != null))
					{
						DropDownList dropDownList = control2 as DropDownList;
						DateTime start = DateTime.Parse($"{dropDownList.Text}-01-01");
						DateTime end = start.AddMonths(12).AddSeconds(-1.0);
						diaQryCondObj.SetTime(start, end);
						diaQryCondObj.SetDataType("M");
						array[l] = diaAM.GetHisByCondition(diaQryCondObj);
					}
				}
				array5 = new string[13]
				{
					"", null, null, null, null, null, null, null, null, null,
					null, null, null
				};
				for (int m = 1; m < 13; m++)
				{
					array5[m] = m.ToString();
				}
				break;
			}
			case "Q":
			{
				for (int num8 = 0; num8 < num; num8++)
				{
					Control control8 = FindControl($"ddlQY{num8 + 1}");
					Control control9 = FindControl($"ddlQQ{num8 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control8 != null && control9 != null))
					{
						DropDownList dropDownList5 = control8 as DropDownList;
						DropDownList dropDownList6 = control9 as DropDownList;
						string[] array6 = new string[4] { "01", "04", "07", "10" };
						int num9 = int.Parse(dropDownList6.Text);
						DateTime start = DateTime.Parse($"{dropDownList5.Text}-{array6[num9 - 1]}-01");
						DateTime end = start.AddMonths(3).AddSeconds(-1.0);
						diaQryCondObj.SetTime(start, end);
						diaQryCondObj.SetDataType("M");
						array[num8] = diaAM.GetHisByCondition(diaQryCondObj);
					}
				}
				array5 = new string[4] { "", null, null, null };
				for (int num10 = 1; num10 < 4; num10++)
				{
					Control control10 = FindControl($"hidQM{num10}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control10 != null))
					{
						HiddenField hiddenField2 = control10 as HiddenField;
						array5[num10] = hiddenField2.Value;
					}
				}
				break;
			}
			case "M":
			{
				for (int n = 0; n < num; n++)
				{
					Control control3 = FindControl($"ddlMY{n + 1}");
					Control control4 = FindControl($"ddlMM{n + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control3 != null && control4 != null))
					{
						DropDownList dropDownList2 = control3 as DropDownList;
						DropDownList dropDownList3 = control4 as DropDownList;
						DateTime start = DateTime.Parse($"{dropDownList2.Text}-{dropDownList3.Text}-01");
						DateTime end = start.AddMonths(1).AddSeconds(-1.0);
						diaQryCondObj.SetTime(start, end);
						diaQryCondObj.SetDataType("D");
						array[n] = diaAM.GetHisByCondition(diaQryCondObj);
					}
				}
				array5 = new string[32];
				array5[0] = "";
				for (int num3 = 1; num3 < 32; num3++)
				{
					string text6 = ((num3 < 10) ? ("0" + num3) : num3.ToString());
					array5[num3] = text6;
				}
				break;
			}
			case "W":
			{
				for (int num4 = 0; num4 < num; num4++)
				{
					Control control5 = FindControl($"ddlWY{num4 + 1}");
					Control control6 = FindControl($"ddlWW{num4 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control5 != null && control6 != null))
					{
						DropDownList dropDownList4 = control5 as DropDownList;
						DropDownList obj2 = control6 as DropDownList;
						DateTime start = DateTime.Parse($"{dropDownList4.Text}-01-01");
						int num5 = (int)(7 - start.DayOfWeek);
						int num6 = int.Parse(obj2.Text);
						DateTime end;
						if (1 == num6)
						{
							end = start.AddDays(num5).AddSeconds(-1.0);
						}
						else
						{
							start = start.AddDays(num5 + 7 * (num6 - 2));
							end = start.AddDays(7.0).AddSeconds(-1.0);
						}
						diaQryCondObj.SetTime(start, end);
						diaQryCondObj.SetDataType("D");
						array[num4] = diaAM.GetHisByCondition(diaQryCondObj);
					}
				}
				array5 = new string[8] { "", null, null, null, null, null, null, null };
				for (int num7 = 1; num7 < 8; num7++)
				{
					Control control7 = FindControl($"hidWD{num7}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control7 != null))
					{
						HiddenField hiddenField = control7 as HiddenField;
						array5[num7] = hiddenField.Value;
					}
				}
				break;
			}
			case "D":
			{
				for (int j = 0; j < num; j++)
				{
					Control control = FindControl($"txtDate{j + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control != null))
					{
						DateTime start = DateTime.Parse((control as TextBox).Text);
						DateTime end = start.AddDays(1.0).AddSeconds(-1.0);
						diaQryCondObj.SetTime(start, end);
						diaQryCondObj.SetDataType("Hr");
						array[j] = diaAM.GetHisByCondition(diaQryCondObj);
					}
				}
				array5 = new string[24];
				for (int k = 0; k < 24; k++)
				{
					string text5 = k.ToString();
					if (1 == text5.Length)
					{
						text5 = "0" + text5;
					}
					array5[k] = text5;
				}
				break;
			}
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			DiaChartPtyList[] array7 = new DiaChartPtyList[num];
			string arg = "";
			for (int num11 = 0; num11 < num; num11++)
			{
				if (!IsValidQryStr(array[num11]))
				{
					continue;
				}
				array7[num11] = javaScriptSerializer.Deserialize<DiaChartPtyList>(array[num11]);
				if (DiaDbgUtil.ASRT_RETURN(array7[num11].ChartInfo.Count >= 1))
				{
					continue;
				}
				if (num11 == 0)
				{
					arg = array7[num11].ChartInfo[0].Name;
				}
				switch (selectedValue)
				{
				case "Y":
				{
					Control control18 = FindControl($"ddlYY{num11 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control18 != null))
					{
						DropDownList dropDownList13 = control18 as DropDownList;
						array7[num11].ChartInfo[0].Name = dropDownList13.SelectedValue;
					}
					break;
				}
				case "Q":
				{
					Control control16 = FindControl($"ddlQY{num11 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control16 != null))
					{
						Control control17 = FindControl($"ddlQQ{num11 + 1}");
						if (!DiaDbgUtil.ASRT_CONTINUE(control17 != null))
						{
							DropDownList dropDownList11 = control16 as DropDownList;
							DropDownList dropDownList12 = control17 as DropDownList;
							array7[num11].ChartInfo[0].Name = $"{dropDownList11.SelectedValue}-Q{dropDownList12.SelectedValue}";
						}
					}
					break;
				}
				case "M":
				{
					Control control12 = FindControl($"ddlMY{num11 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control12 != null))
					{
						Control control13 = FindControl($"ddlMM{num11 + 1}");
						if (!DiaDbgUtil.ASRT_CONTINUE(control13 != null))
						{
							DropDownList dropDownList7 = control12 as DropDownList;
							DropDownList dropDownList8 = control13 as DropDownList;
							array7[num11].ChartInfo[0].Name = $"{dropDownList7.SelectedValue}-{dropDownList8.SelectedValue}";
						}
					}
					break;
				}
				case "W":
				{
					Control control14 = FindControl($"ddlWY{num11 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control14 != null))
					{
						Control control15 = FindControl($"ddlWW{num11 + 1}");
						if (!DiaDbgUtil.ASRT_CONTINUE(control15 != null))
						{
							DropDownList dropDownList9 = control14 as DropDownList;
							DropDownList dropDownList10 = control15 as DropDownList;
							array7[num11].ChartInfo[0].Name = $"{dropDownList9.SelectedValue}-W{dropDownList10.SelectedValue}";
						}
					}
					break;
				}
				case "D":
				{
					Control control11 = FindControl($"txtDate{num11 + 1}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control11 != null))
					{
						TextBox textBox = control11 as TextBox;
						array7[num11].ChartInfo[0].Name = textBox.Text;
					}
					break;
				}
				}
			}
			List<string> list = new List<string>();
			new List<double>();
			new List<double>();
			new List<double>();
			DiaChartPtyObj diaChartPtyObj = array7[0].ChartInfo[0];
			list.Add(diaChartPtyObj.Un);
			Highcharts val = new Highcharts("Chart");
			Chart val2 = new Chart();
			ChartTypes[] array8 = new ChartTypes[4];
			RuntimeHelpers.InitializeArray(array8, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			ChartTypes[] array9 = (ChartTypes[])(object)array8;
			int selectedIndex = rblChart.SelectedIndex;
			if (!DiaDbgUtil.ASRT_RETURN(selectedIndex <= array9.Length))
			{
				val2.DefaultSeriesType = array9[selectedIndex];
				int num12 = int.Parse(window_width.Value);
				if (num12 >= 800)
				{
					num12 = 800;
				}
				val2.Width = Number.op_Implicit(num12);
				Number? width = val2.Width;
				val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
				val2.ZoomType = (ZoomTypes)2;
				val2.Animation = new Animation(true);
				val.InitChart(val2);
				Title val3 = new Title();
				val3.Text = ((rblSrc.SelectedIndex == 0) ? hidMsg1.Value : ddlFav.SelectedItem.Text);
				val.SetTitle(val3);
				Subtitle val4 = new Subtitle();
				val4.Text = $"({arg})";
				val.SetSubtitle(val4);
				Legend legend = new Legend();
				val.SetLegend(legend);
				Exporting val5 = new Exporting();
				val5.Url = "HighchartsExport.axd";
				val5.Filename = "DIAE_MultiDataAna_Chart";
				val5.Width = val2.Width;
				val5.Enabled = false;
				val.SetExporting(val5);
				XAxis val6 = new XAxis();
				val6.Type = (AxisTypes)3;
				val6.Categories = array5;
				val.SetXAxis(val6);
				List<YAxis> list2 = new List<YAxis>();
				YAxisTitle val7 = new YAxisTitle();
				val7.Text = list[0];
				YAxis val8 = new YAxis();
				val8.Title = val7;
				list2.Add(val8);
				val.SetYAxis(list2.ToArray());
				Tooltip val9 = new Tooltip();
				val9.Shared = true;
				val.SetTooltip(val9);
				List<Series> list3 = new List<Series>();
				if (6 == (int?)val2.DefaultSeriesType)
				{
					_HandlePieChart(array7, list3);
				}
				else
				{
					_HandleNonPieChart(array7, list3);
				}
				val.SetSeries(list3.ToArray());
				ltChart.Text = val.ToHtmlString();
				ltChart.Visible = true;
				SetBtnStatus(btnExpCht, bEnable: true);
				SetBtnStatus(btnExpExcel, bEnable: true);
			}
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

	private void _HandlePieChart(DiaChartPtyList[] clst, List<Series> all)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		try
		{
			List<SeriesData> list = new List<SeriesData>();
			Series val = new Series();
			for (int i = 0; i < clst.Length; i++)
			{
				DiaChartPtyObj diaChartPtyObj = clst[i].ChartInfo[0];
				SeriesData val2 = new SeriesData();
				val2.Name = diaChartPtyObj.Name;
				val2.Y = Number.op_Implicit(diaChartPtyObj.Total);
				list.Add(val2);
			}
			PlotOptionsPie val3 = new PlotOptionsPie();
			PlotOptionsPieDataLabels val4 = new PlotOptionsPieDataLabels();
			val4.Enabled = true;
			val4.Format = "{point.percentage:.1f} %";
			val4.Distance = Number.op_Implicit(-50);
			val4.Style = "color: 'white', font: 'bold 8px Verdana'";
			val3.DataLabels = val4;
			val3.ShowInLegend = true;
			PlotOptionsPieTooltip val5 = new PlotOptionsPieTooltip();
			val5.HeaderFormat = "<p style=\"color: {point.point.color}\">{point.key}</p>: ";
			val5.PointFormat = "<b>{point.y}</b>";
			val5.ValueSuffix = $" {clst[0].ChartInfo[0].Un}";
			val3.Tooltip = val5;
			val.PlotOptionsPie = val3;
			object[] array = list.ToArray();
			val.Data = new Data(array);
			all.Add(val);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _HandleNonPieChart(DiaChartPtyList[] clst, List<Series> all)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		try
		{
			for (int i = 0; i < clst.Length; i++)
			{
				DiaChartPtyObj diaChartPtyObj = clst[i].ChartInfo[0];
				List<object> list = new List<object>();
				int num = ((rblPrd.SelectedIndex != 0) ? 1 : 0);
				string[] data = diaChartPtyObj.Data;
				foreach (string text in data)
				{
					if (text == null)
					{
						continue;
					}
					string[] array = new Regex(",").Split(text);
					if (!DiaDbgUtil.ASRT_CONTINUE(2 == array.Length))
					{
						double?[] array2 = new double?[2]
						{
							num++,
							null
						};
						if (array[1].Trim().Length > 0 && array[1].Trim() != "null")
						{
							array2[1] = Convert.ToDouble(array[1]);
						}
						list.Add(array2);
					}
				}
				Series val = new Series();
				val.Name = diaChartPtyObj.Name;
				if (3 == rblChart.SelectedIndex)
				{
					PlotOptionsColumn val2 = new PlotOptionsColumn();
					val2.Stacking = (Stackings)0;
					val.PlotOptionsColumn = val2;
				}
				PlotOptionsSeriesTooltip val3 = new PlotOptionsSeriesTooltip();
				val3.ValueSuffix = $" {diaChartPtyObj.Un}";
				switch (rblPrd.SelectedItem.Value)
				{
				case "M":
				case "Y":
					val3.HeaderFormat = "{series.name}-{point.key}<br>";
					break;
				case "D":
					val3.HeaderFormat = "{point.key}:00<br>";
					break;
				}
				PlotOptionsSeries val4 = new PlotOptionsSeries();
				val4.Tooltip = val3;
				val.PlotOptionsSeries = val4;
				val.Data = new Data(list.ToArray());
				all.Add(val);
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void grvRecord_RowDeleting(object sender, GridViewDeleteEventArgs e)
	{
		try
		{
			if (DiaDbgUtil.ASRT_RETURN(((List<Record>)grvRecord.DataSource).Count > 0))
			{
				return;
			}
			if (grvRecord.DataSource != _tmplist)
			{
				grvRecord.DataSource = _tmplist;
			}
			_tmplist.RemoveAt(e.RowIndex);
			grvRecord.DataBind();
			foreach (GridViewRow row in grvRecord.Rows)
			{
				int rowIndex = row.RowIndex;
				row.Cells[1].ToolTip = _tmplist[rowIndex].Mval;
				row.Cells[2].ToolTip = _tmplist[rowIndex].Kval;
				row.Cells[4].ToolTip = _tmplist[rowIndex].Nval;
				row.Cells[5].ToolTip = _tmplist[rowIndex].Tval;
			}
			SetBtnStatus(btnAdd, bEnable: true);
			if ("0" == hidEditing.Value)
			{
				SetHiddenField("hidEditing", "1");
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void grvFav_RowDeleting(object sender, GridViewDeleteEventArgs e)
	{
		try
		{
			if (DiaDbgUtil.ASRT_RETURN(((List<FavRecord>)grvFav.DataSource).Count > 0))
			{
				return;
			}
			if (grvFav.DataSource != _tmplistFav)
			{
				grvFav.DataSource = _tmplistFav;
			}
			_tmplistFav.RemoveAt(e.RowIndex);
			grvFav.DataBind();
			foreach (GridViewRow row in grvFav.Rows)
			{
				int rowIndex = row.RowIndex;
				row.Cells[1].ToolTip = _tmplistFav[rowIndex].Mval;
				row.Cells[2].ToolTip = _tmplistFav[rowIndex].Kval;
				row.Cells[4].ToolTip = _tmplistFav[rowIndex].Nval;
				row.Cells[5].ToolTip = _tmplistFav[rowIndex].Tval;
			}
			SetBtnStatus(btnAddFav, bEnable: true);
			if ("0" == hidEditing.Value)
			{
				SetHiddenField("hidEditing", "1");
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

	protected void rblPrd_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			_InitGUI();
			_RefreshUI();
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _RefreshUI()
	{
		try
		{
			for (int i = 1; (double)i <= 7.0; i++)
			{
				Control control = FindControl($"lblTime{i}");
				if (!DiaDbgUtil.ASRT_CONTINUE(control != null))
				{
					Label label = control as Label;
					if (!DiaDbgUtil.ASRT_CONTINUE(control != null))
					{
						label.Text = $"{hidT.Value}{i}";
					}
				}
			}
			int num = int.Parse(ddlTcnt.SelectedValue);
			string[] array = new string[5] { "D", "W", "M", "Q", "Y" };
			string text = array[rblPrd.SelectedIndex];
			for (int j = 1; (double)j <= 7.0; j++)
			{
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					Control control2 = FindControl($"pnl{text2}{j}");
					if (!DiaDbgUtil.ASRT_CONTINUE(control2 != null))
					{
						(control2 as Panel).Visible = j <= num && text2 == text;
					}
				}
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnMpeShow_Click(object sender, EventArgs e)
	{
	}

	protected void btnMpeHide_Click(object sender, EventArgs e)
	{
		try
		{
			if ("1" == hidEditing.Value)
			{
				_rdlist = new List<Record>(_tmplist);
			}
			SetHiddenField("hidEditing", "0");
			SetHiddenField("hidSrc", rblSrc.SelectedIndex.ToString());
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
			InitFavWidget(ddlFav, "AM_MultipleDataAnalysis");
			SetBtnStatus(btnDel, bEnable: false);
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
			if (txtFav.Text.Trim().Length == 0)
			{
				ShowAlert(hidInfoMsg13.Value);
				return;
			}
			if (grvRecord.Rows.Count == 0)
			{
				ShowAlert(hidInfoMsg14.Value);
				return;
			}
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_MultipleDataAnalysis");
			if (-1 == diaAM.GetFavId(list))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (GridViewRow row in grvRecord.Rows)
				{
					string toolTip = row.Cells[1].ToolTip;
					string toolTip2 = row.Cells[2].ToolTip;
					string toolTip3 = row.Cells[4].ToolTip;
					string toolTip4 = row.Cells[5].ToolTip;
					string text = ((grvRecord.Rows.Count - 1 == row.RowIndex) ? "" : ";");
					stringBuilder.AppendFormat("{0}:{1}:{2}:{3}{4}", toolTip2, toolTip3, toolTip4, toolTip, text);
				}
				list.Insert(2, stringBuilder.ToString());
				diaAM.InsertFav(list);
				InitFavWidget(ddlFav, "AM_MultipleDataAnalysis");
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
			foreach (GridViewRow row in grvRecord.Rows)
			{
				string toolTip = row.Cells[1].ToolTip;
				string toolTip2 = row.Cells[2].ToolTip;
				string toolTip3 = row.Cells[4].ToolTip;
				string toolTip4 = row.Cells[5].ToolTip;
				string text = ((grvRecord.Rows.Count - 1 == row.RowIndex) ? "" : ";");
				stringBuilder.AppendFormat("{0}:{1}:{2}:{3}{4}", toolTip2, toolTip3, toolTip4, toolTip, text);
			}
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_MultipleDataAnalysis");
			diaAM.UpdateFav(diaAM.GetFavId(list), stringBuilder.ToString(), txtFav.Text);
			InitFavWidget(ddlFav, "AM_MultipleDataAnalysis");
			SetBtnStatus(btnDel, bEnable: false);
			grvFav.Visible = false;
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnEditFav_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GridViewRow row in grvFav.Rows)
			{
				string toolTip = row.Cells[1].ToolTip;
				string toolTip2 = row.Cells[2].ToolTip;
				string toolTip3 = row.Cells[4].ToolTip;
				string toolTip4 = row.Cells[5].ToolTip;
				string text = ((grvFav.Rows.Count - 1 == row.RowIndex) ? "" : ";");
				stringBuilder.AppendFormat("{0}:{1}:{2}:{3}{4}", toolTip2, toolTip3, toolTip4, toolTip, text);
			}
			DiaAM diaAM = new DiaAM();
			new List<string>
			{
				diaAM.GetCurrentKid(),
				base.UserID,
				txtFavEdit.Text,
				"AM_MultipleDataAnalysis"
			};
			diaAM.UpdateFav(Convert.ToInt32(hidFavId.Value), stringBuilder.ToString(), txtFavEdit.Text);
			InitFavWidget(ddlFav, "AM_MultipleDataAnalysis");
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
			SetBtnStatus(btnAdd, bEnable: false);
			ddlTag.Items.Clear();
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
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnGetEqFav_Click(object sender, EventArgs e)
	{
		try
		{
			SetBtnStatus(btnAddFav, bEnable: false);
			ddlTagFav.Items.Clear();
			if (HidListFav.Value.Trim().Length == 0)
			{
				ddlEqFav.Items.Clear();
				ddlEqFav.Items.Insert(0, new ListItem());
				return;
			}
			string[] array = HidListFav.Value.Split(';');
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
			ddlEqFav.DataSource = dataTable;
			ddlEqFav.DataBind();
			ddlEqFav.Items.Insert(0, new ListItem());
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
			SetBtnStatus(btnAdd, bEnable: false);
			ddlTag.Items.Clear();
			if (HidList.Value.Trim().Length == 0)
			{
				ddlTag.Items.Insert(0, new ListItem());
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
				if (!DiaDbgUtil.ASRT_CONTINUE(2 == array3.Length))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = int.Parse(array3[0]);
					dataRow[1] = array3[1];
					dataTable.Rows.Add(dataRow);
				}
			}
			ddlTag.DataSource = dataTable;
			ddlTag.DataBind();
			ddlTag.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void btnGetCtagFav_Click(object sender, EventArgs e)
	{
		try
		{
			SetBtnStatus(btnAddFav, bEnable: false);
			ddlTagFav.Items.Clear();
			if (HidListFav.Value.Trim().Length == 0)
			{
				ddlTagFav.Items.Insert(0, new ListItem());
				return;
			}
			string[] array = HidListFav.Value.Split(';');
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
			ddlTagFav.DataSource = dataTable;
			ddlTagFav.DataBind();
			ddlTagFav.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	public void btnRefresh_Click(object sender, EventArgs e)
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

	public void btnRefreshFav_Click(object sender, EventArgs e)
	{
		try
		{
			_CheckBtnStatusFav();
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

	private void _SwitchView()
	{
		bool flag = rblSrc.SelectedIndex == 0;
		bool flag2 = "1" == HidPrivLevel.Value.Trim();
		tblCond.Visible = flag;
		txtFav.Visible = flag;
		txtFavEdit.Visible = !flag && ddlFav.SelectedValue.Trim().Length > 0;
		btnFav.Visible = flag && flag2;
		btnEditFav.Visible = !flag && flag2 && ddlFav.SelectedValue.Trim().Length > 0;
		grvRecord.Visible = flag;
		tblFavCond.Visible = !flag && ddlFav.SelectedValue.Trim().Length > 0;
		tblFav.Visible = !flag;
		grvFav.Visible = !flag && ddlFav.SelectedValue.Trim().Length > 0;
	}
}
