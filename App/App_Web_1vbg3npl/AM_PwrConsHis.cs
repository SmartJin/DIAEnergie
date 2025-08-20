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

public class AM_PwrConsHis : DiaPageBase, IRequiresSessionState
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

	protected UpdatePanel updpSrc;

	protected Table tblSrc;

	protected Table tblPart1;

	protected Label lblPart2;

	protected Label lblType;

	protected RadioButtonList rblPrd;

	protected UpdatePanel updPart2;

	protected Label lblStart;

	protected RadioButtonList rblDef;

	protected TextBox txtSt;

	protected CalendarExtender calextSt;

	protected DropDownList ddlStH;

	protected Label lblSt;

	protected DropDownList ddlStM;

	protected Label lblTo;

	protected TextBox txtEnd;

	protected CalendarExtender calextEnd;

	protected DropDownList ddlEndH;

	protected Label lblEt;

	protected DropDownList ddlEndM;

	protected Table tblRange;

	protected UpdatePanel updpSt;

	protected Label lblPart4;

	protected RadioButtonList rblData;

	protected UpdatePanel upPart4;

	protected Table tblPrd;

	protected Table tblPart2;

	protected Label lblPart3;

	protected RadioButtonList rblChart;

	protected UpdatePanel upPart3;

	protected Table tblPart3;

	protected Button btnQry;

	protected Button btnExpCht;

	protected Button btnExpExcel;

	protected UpdatePanel updpQry;

	protected Table tblBtns;

	protected Literal ltChart;

	protected UpdatePanel updpCht;

	protected Panel PanCont;

	protected Button btnClose;

	protected Label lblLeg;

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

	protected Label lblFavId;

	protected GridView grvRecord;

	protected GridView grvFav;

	protected TextBox txtFav;

	protected Button btnFav;

	protected Button btnUpdFav;

	protected Button btnMpeShow;

	protected Button btnMpeHide;

	protected Button btnOK;

	protected Button btnCancel;

	protected UpdatePanel upanQry;

	protected Panel panDialog;

	protected ModalPopupExtender mpeDlg;

	protected HiddenField window_width;

	protected HiddenField window_height;

	protected HiddenField hidSrc;

	protected HiddenField hidEditing;

	protected HiddenField HidList;

	protected HiddenField HidPrivLevel;

	protected HiddenField hidInfoMsg1;

	protected HiddenField hidInfoMsg2;

	protected HiddenField hidInfoMsg3;

	protected HiddenField hidInfoMsg4;

	protected HiddenField hidInfoMsg5;

	protected HiddenField hidInfoMsg6;

	protected HiddenField hidInfoMsg7;

	protected HiddenField hidInfoMsg8;

	protected HiddenField hidInfoMsg9;

	protected HiddenField hidInfoMsg10;

	protected HiddenField hidInfoMsg11;

	protected HiddenField hidInfoMsg12;

	protected HiddenField hidInfoMsg13;

	protected HiddenField hidInfoMsg14;

	protected HiddenField hidInfoMsg15;

	protected HiddenField hidInfoMsg16;

	protected HiddenField hidCalTAG;

	protected HiddenField hidEquTAG;

	protected HiddenField hidHIER;

	protected HiddenField hidTitle;

	protected HiddenField hidComp;

	protected HiddenField hidNoTag;

	protected HtmlForm form1;

	private int _selidx;

	private List<Record> _rdlist;

	private List<Record> _tmplist;

	private const int _UMAX_ = 3;

	private const int _MAX_ = 12;

	private const int _MTLIMIT_ = 4320;

	private const int _HLIMIT_ = 72;

	private const int _DLIMIT_ = 90;

	private const int _WLIMIT_ = 52;

	private const int _MLIMIT_ = 36;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		InitKidWidget(ddlKid);
		InitFavWidget(ddlFav, "AM_PwrConsHis");
		for (int i = 0; i < 24; i++)
		{
			string text = ((i <= 9) ? $"0{i}" : i.ToString());
			ddlStH.Items.Add(new ListItem(text, text));
			ddlEndH.Items.Add(new ListItem(text, text));
		}
		for (int j = 0; j < 60; j++)
		{
			string text2 = ((j <= 9) ? $"0{j}" : j.ToString());
			ddlStM.Items.Add(new ListItem(text2, text2));
			ddlEndM.Items.Add(new ListItem(text2, text2));
		}
		txtSt.Attributes.Add("ReadOnly", "ReadOnly");
		txtEnd.Attributes.Add("ReadOnly", "ReadOnly");
		_RefreshUI();
		_rdlist = new List<Record>();
		_tmplist = new List<Record>();
		grvRecord.DataSource = _rdlist;
		ViewState["_PCHCFM_"] = _rdlist;
		ViewState["_PCHTMP_"] = _tmplist;
	}

	protected override void HandlePostBack()
	{
		List<string> list = new List<string>(_HIERTYPES_);
		string script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex]});";
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		if ("HIER" == ddlType.SelectedValue)
		{
			script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex + 1]});";
			ScriptManager.RegisterStartupScript(this, GetType(), "GenerateEgyTree", script, addScriptTags: true);
		}
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();", addScriptTags: true);
		string value = hidSrc.Value;
		_selidx = ((value.Trim().Length != 0) ? int.Parse(value) : 0);
		btnFav.Visible = rblSrc.SelectedIndex == 0 && "1" == HidPrivLevel.Value.Trim();
		if (ViewState["_PCHCFM_"] is List<Record> rdlist)
		{
			_rdlist = rdlist;
		}
		if (ViewState["_PCHTMP_"] is List<Record> tmplist)
		{
			_tmplist = tmplist;
		}
		grvRecord.DataSource = (("0" == hidEditing.Value) ? _rdlist : _tmplist);
	}

	protected void ddlKid_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKid"))
			{
				ddlEq.Visible = false;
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

	protected void ddlFav_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlFav"))
			{
				string text = dropDownList.SelectedValue.Trim();
				SetBtnStatus(btnDel, text.Length > 0);
				if (text.Length == 0)
				{
					_SetFavDisplay(bVisible: false);
					return;
				}
				DiaAM diaAM = new DiaAM();
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_PwrConsHis", text);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					_SetFavDisplay(bVisible: false);
					return;
				}
				string[] obj = new string[5] { "kind", "name", "tag", "machine", "hierarchy" };
				List<string> list = new List<string>();
				string[] array = obj;
				foreach (string item in array)
				{
					list.Add(item);
				}
				string[] favs = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				DataTable dataTable = diaAM.GenFavView(list, favs);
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
				grvFav.DataSource = dataTable;
				grvFav.DataBind();
				lblFavId.Text = "ID: " + text;
				_SetFavDisplay(bVisible: true);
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

	private void _SetFavDisplay(bool bVisible)
	{
		lblFavId.Visible = bVisible;
		grvFav.Visible = bVisible;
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
			SetBtnStatus(btnAdd, flag);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private string _getUnitFromStr(string pStr, string pSp1, string pSp2)
	{
		if (pSp1 == "")
		{
			return "";
		}
		int num = pStr.IndexOf(pSp1);
		int num2 = ((pStr.IndexOf(pSp2) == -1) ? (pStr.Length - 1) : ((pSp2 == "") ? (pStr.Length - 1) : pStr.IndexOf(pSp2)));
		int length = num2 - num - 1;
		if (num == -1 && num2 == -1)
		{
			return "";
		}
		return pStr.Substring(num + 1, length);
	}

	protected void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (12 == grvRecord.Rows.Count)
			{
				ShowAlert(hidInfoMsg1.Value);
				return;
			}
			List<Record> obj = (List<Record>)grvRecord.DataSource;
			List<string> list = new List<string>();
			foreach (Record item5 in obj)
			{
				string[] array = item5.Tag.Split(' ');
				if (array.Length == 2 && !DiaDbgUtil.ASRT_CONTINUE(array[1].StartsWith("(") && array[1].EndsWith(")")))
				{
					string text = array[1].ToLower();
					text = text.Remove(text.Length - 1).Substring(1);
					if (-1 == list.IndexOf(text))
					{
						list.Add(text);
					}
				}
			}
			if (3 == list.Count)
			{
				ShowAlert(hidInfoMsg2.Value);
				return;
			}
			string item = "";
			string item2 = "";
			string text2 = "";
			string item3 = "";
			string text3 = "";
			string text4 = "";
			string item4 = "";
			string text5 = ddlType.Text.Trim();
			if ("TAG" == text5)
			{
				if (DiaDbgUtil.ASRT_RETURN(ddlTag.SelectedItem.Text.Trim().Split(' ').Length >= 2))
				{
					return;
				}
				text4 = txtHier.Value;
				item = ddlEq.SelectedItem.Text.Trim();
				item2 = ddlEq.Text;
				text2 = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidEquTAG.Value;
				text3 = _getUnitFromStr(ddlTag.SelectedItem.Text, "(", ")");
			}
			else if ("FB" == text5)
			{
				text4 = txtHier.Value;
				item = "";
				item2 = "0";
				text2 = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidCalTAG.Value;
				text3 = _getUnitFromStr(ddlTag.SelectedItem.Text, "(", ")");
			}
			else if ("HIER" == text5)
			{
				text4 = txtHier.Value;
				item = "";
				item2 = parent_eg_key.Value;
				text2 = txtEgHier.Value;
				item3 = parent_key.Value;
				if ("\\" == text2.Substring(text2.Length - 1))
				{
					text2 = text2.Remove(text2.Length - 1);
				}
				item4 = hidHIER.Value;
				text3 = "";
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
			}
			if ((grvRecord.Rows.Count >= 2 && list.Count >= 2 && list.IndexOf(text3.ToLower()) >= 0) | (grvRecord.Rows.Count >= 2 && 1 == list.Count && -1 == list.IndexOf(text3.ToLower())))
			{
				ShowAlert(hidInfoMsg3.Value);
				return;
			}
			List<string> list2 = new List<string>();
			list2.Add(ddlKid.SelectedItem.Text);
			list2.Add(ddlKid.Text);
			list2.Add(item4);
			list2.Add(ddlType.Text);
			list2.Add(item);
			list2.Add(item2);
			list2.Add(text2);
			list2.Add(item3);
			if ("\\" == text4.Substring(text4.Length - 1))
			{
				text4 = text4.Remove(text4.Length - 1);
			}
			list2.Add(text4);
			if (DiaDbgUtil.ASRT_RETURN(9 == list2.Count))
			{
				return;
			}
			_tmplist.Add(new Record(list2));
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
				ViewState["_PCHCFM_"] = list;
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
				lblSel.ToolTip = text;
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
				ViewState["_PCHTMP_"] = _rdlist;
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
			mpeDlg.Hide();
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
			InitFavWidget(ddlFav, "AM_PwrConsHis");
			SetBtnStatus(btnDel, bEnable: false);
			_SetFavDisplay(bVisible: false);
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
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_PwrConsHis");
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
				InitFavWidget(ddlFav, "AM_PwrConsHis");
				SetBtnStatus(btnDel, bEnable: false);
				_SetFavDisplay(bVisible: false);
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
			list.Add("AM_PwrConsHis");
			diaAM.UpdateFav(diaAM.GetFavId(list), stringBuilder.ToString(), txtFav.Text);
			InitFavWidget(ddlFav, "AM_PwrConsHis");
			SetBtnStatus(btnDel, bEnable: false);
			_SetFavDisplay(bVisible: false);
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

	protected void rbl_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			RadioButtonList radioButtonList = sender as RadioButtonList;
			if (!DiaDbgUtil.ASRT_RETURN(radioButtonList != null) && !DiaDbgUtil.ASRT_RETURN(radioButtonList.ID.Equals("rblPrd") || radioButtonList.ID.Equals("rblDef")))
			{
				(("rblPrd" == radioButtonList.ID) ? rblDef : rblPrd).SelectedIndex = -1;
				_RefreshUI();
			}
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
			string text = ((-1 != rblPrd.SelectedIndex) ? rblPrd.SelectedItem.Value : "");
			DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
			DateTime dateTime = currentTime;
			string text2 = currentTime.Hour.ToString();
			string text3 = text2;
			string text4 = currentTime.Minute.ToString();
			switch (text)
			{
			case "Y":
				dateTime = currentTime.AddMonths(-12);
				break;
			case "Q":
				dateTime = currentTime.AddMonths(-3);
				break;
			case "M":
				dateTime = currentTime.AddMonths(-1);
				break;
			case "W":
				dateTime = currentTime.AddDays(-7.0);
				break;
			case "D":
				dateTime = currentTime.AddDays(-1.0);
				break;
			case "H":
				dateTime = currentTime.AddHours(-1.0);
				text3 = dateTime.Hour.ToString();
				break;
			}
			if (-1 != rblPrd.SelectedIndex)
			{
				txtSt.Text = dateTime.ToString("yyyy-MM-dd");
				txtEnd.Text = currentTime.ToString("yyyy-MM-dd");
				bool enabled = ddlStH.Enabled;
				if (!enabled)
				{
					ddlStH.Enabled = true;
					ddlStM.Enabled = true;
					ddlEndH.Enabled = true;
					ddlEndM.Enabled = true;
				}
				if (1 == text3.Trim().Length)
				{
					text3 = $"0{text3}";
				}
				if (1 == text2.Trim().Length)
				{
					text2 = $"0{text2}";
				}
				if (1 == text4.Trim().Length)
				{
					text4 = $"0{text4}";
				}
				ddlStH.SelectedValue = text3;
				ddlStM.SelectedValue = text4;
				ddlEndH.SelectedValue = text2;
				ddlEndM.SelectedValue = text4;
				if (!enabled)
				{
					ddlStH.Enabled = false;
					ddlStM.Enabled = false;
					ddlEndH.Enabled = false;
					ddlEndM.Enabled = false;
				}
			}
			bool flag = -1 != rblDef.SelectedIndex;
			if (txtSt.Enabled != flag)
			{
				txtSt.Enabled = flag;
			}
			if (ddlStH.Enabled != flag)
			{
				ddlStH.Enabled = flag;
			}
			if (ddlStM.Enabled != flag)
			{
				ddlStM.Enabled = flag;
			}
			if (txtEnd.Enabled != flag)
			{
				txtEnd.Enabled = flag;
			}
			if (ddlEndH.Enabled != flag)
			{
				ddlEndH.Enabled = flag;
			}
			if (ddlEndM.Enabled != flag)
			{
				ddlEndM.Enabled = flag;
			}
			if (!("H" == text || "D" == text || flag))
			{
				rblData.Items[0].Attributes.Add("hidden", "hidden");
			}
			if (!("D" == text || "W" == text || flag))
			{
				rblData.Items[1].Attributes.Add("hidden", "hidden");
			}
			if (!("W" == text || "M" == text || "Q" == text || "Y" == text || flag))
			{
				rblData.Items[2].Attributes.Add("hidden", "hidden");
			}
			if (!("M" == text || "Q" == text || flag))
			{
				rblData.Items[3].Attributes.Add("hidden", "hidden");
			}
			if (!("Q" == text || "Y" == text || flag))
			{
				rblData.Items[4].Attributes.Add("hidden", "hidden");
			}
			if (!("Y" == text || flag))
			{
				rblData.Items[5].Attributes.Add("hidden", "hidden");
			}
			int[] array = new int[6] { 0, 0, 2, 2, 2, 2 };
			int num = ((text.Trim().Length > 0) ? rblPrd.SelectedIndex : 3);
			rblData.SelectedIndex = array[num];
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
		btnFav.Visible = flag && flag2;
		grvRecord.Visible = flag;
		tblFav.Visible = !flag;
		_SetFavDisplay(!flag && ddlFav.SelectedValue.Trim().Length > 0);
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Expected O, but got Unknown
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Expected O, but got Unknown
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected O, but got Unknown
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Expected O, but got Unknown
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Expected O, but got Unknown
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Expected O, but got Unknown
		//IL_095d: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Expected O, but got Unknown
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Expected O, but got Unknown
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Expected O, but got Unknown
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Expected O, but got Unknown
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected O, but got Unknown
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Expected O, but got Unknown
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Expected O, but got Unknown
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Invalid comparison between I4 and Unknown
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected O, but got Unknown
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Expected O, but got Unknown
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Expected O, but got Unknown
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Expected O, but got Unknown
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Expected O, but got Unknown
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Expected O, but got Unknown
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ltChart.Visible = false;
			ltChart.Text = "";
			if (DiaDbgUtil.ASRT_RETURN(grvRecord.Rows.Count > 0 || ddlFav.SelectedIndex > 0))
			{
				return;
			}
			string arg = (ddlStH.Visible ? ddlStH.SelectedValue : "00");
			string arg2 = (ddlStM.Visible ? ddlStM.SelectedValue : "00");
			string arg3 = (ddlEndH.Visible ? ddlEndH.SelectedValue : "23");
			string arg4 = (ddlEndM.Visible ? ddlEndM.SelectedValue : "59");
			string value = $"{txtSt.Text} {arg}:{arg2}:00";
			DiaQryCondObj diaQryCondObj = new DiaQryCondObj(end: Convert.ToDateTime($"{txtEnd.Text} {arg3}:{arg4}:59"), start: Convert.ToDateTime(value), dtype: rblData.SelectedValue);
			DiaAM diaAM = new DiaAM();
			if (rblSrc.SelectedIndex == 0)
			{
				foreach (GridViewRow row in grvRecord.Rows)
				{
					string name = "";
					string toolTip = row.Cells[2].ToolTip;
					if (toolTip == "HIER")
					{
						string text = row.Cells[3].Text;
						text = text.Replace("\\", "|");
						string text2 = row.Cells[5].Text;
						text2 = text2.Replace("\\", "|");
						name = $"[{text}]+[{text2}]";
					}
					diaQryCondObj.AddKid(row.Cells[1].ToolTip);
					diaQryCondObj.AddType(toolTip);
					diaQryCondObj.AddEq(row.Cells[4].ToolTip);
					diaQryCondObj.AddTag(row.Cells[5].ToolTip);
					diaQryCondObj.AddName(name);
				}
			}
			else
			{
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_PwrConsHis", ddlFav.SelectedValue);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					return;
				}
				string[] array = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(':');
					if (!DiaDbgUtil.ASRT_CONTINUE(4 == array2.Length))
					{
						string name2 = "";
						string text3 = "0";
						string text4 = array2[0];
						if ("HIER" == text4)
						{
							string hierTxtById = diaAM.GetHierTxtById(array2[2]);
							hierTxtById = hierTxtById.Replace("\\", "|");
							string egyTxtById = diaAM.GetEgyTxtById(array2[1]);
							egyTxtById = egyTxtById.Replace("\\", "|");
							name2 = $"[{hierTxtById}]+[{egyTxtById}]";
						}
						if ("TAG" == text4 || "FB" == text4)
						{
							text3 = DIAE_tagSQLRepository.GetObject(int.Parse(array2[2]), array2[3]).Tag_Del;
						}
						if (!("1" == text3))
						{
							diaQryCondObj.AddKid(array2[3]);
							diaQryCondObj.AddType(text4);
							diaQryCondObj.AddEq(array2[1]);
							diaQryCondObj.AddTag(array2[2]);
							diaQryCondObj.AddName(name2);
						}
					}
				}
				if (diaQryCondObj.TagList.Count == 0)
				{
					ShowAlert(hidNoTag.Value);
					return;
				}
			}
			string hisByCondition = diaAM.GetHisByCondition(diaQryCondObj);
			if (!IsValidQryStr(hisByCondition))
			{
				return;
			}
			DiaChartPtyList diaChartPtyList = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(hisByCondition);
			List<DiaChartPtyObj> chartInfo = diaChartPtyList.ChartInfo;
			if (DiaDbgUtil.ASRT_RETURN(chartInfo.Count >= 1))
			{
				return;
			}
			List<string> list = new List<string>();
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			int num = 0;
			if (1 == chartInfo.Count)
			{
				num = 1;
				DiaChartPtyObj diaChartPtyObj = chartInfo[0];
				list.Add(diaChartPtyObj.Un);
				list2.Add(diaChartPtyObj.Min);
				list3.Add(diaChartPtyObj.Max);
			}
			else
			{
				num = 2;
				foreach (DiaChartPtyObj item in chartInfo)
				{
					if (-1 == GetIgnoreCaseIndex(list, item.Un))
					{
						list.Add(item.Un);
					}
					list2.Add(item.Min);
					list3.Add(item.Max);
					list4.Add(item.Total);
				}
				foreach (double item2 in list2)
				{
					if (!(item2 >= 0.0))
					{
						num = 3;
						break;
					}
				}
				if (list.Count > 1)
				{
					num = 4;
				}
			}
			Highcharts val = new Highcharts("Chart");
			Chart val2 = new Chart();
			ChartTypes[] array3 = new ChartTypes[4];
			RuntimeHelpers.InitializeArray(array3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			ChartTypes[] array4 = (ChartTypes[])(object)array3;
			int selectedIndex = rblChart.SelectedIndex;
			if (DiaDbgUtil.ASRT_RETURN(selectedIndex <= array4.Length))
			{
				return;
			}
			val2.DefaultSeriesType = array4[selectedIndex];
			if (4 == num && (2 == selectedIndex || 3 == selectedIndex))
			{
				ShowAlert(hidInfoMsg5.Value);
				return;
			}
			int num2 = int.Parse(window_width.Value);
			if (num2 >= 800)
			{
				num2 = 800;
			}
			val2.Width = Number.op_Implicit(num2);
			Number? width = val2.Width;
			val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
			val2.ZoomType = (ZoomTypes)2;
			val2.Animation = new Animation(true);
			val.InitChart(val2);
			Title val3 = new Title();
			val3.Text = ((rblSrc.SelectedIndex == 0) ? hidTitle.Value : ddlFav.SelectedItem.Text);
			val.SetTitle(val3);
			Subtitle val4 = new Subtitle();
			string arg5 = ((1 == chartInfo.Count) ? chartInfo[0].Name : hidComp.Value);
			val4.Text = $"({arg5})";
			val.SetSubtitle(val4);
			Legend legend = new Legend();
			val.SetLegend(legend);
			Exporting val5 = new Exporting();
			val5.Url = "HighchartsExport.axd";
			val5.Filename = "DIAE_PwrConsHist_Chart";
			val5.Width = val2.Width;
			val5.Enabled = false;
			val.SetExporting(val5);
			XAxis val6 = new XAxis();
			val6.Type = (AxisTypes)2;
			_ = rblData.SelectedValue;
			switch (rblData.SelectedValue)
			{
			case "D":
			{
				XAxisLabels val9 = new XAxisLabels();
				val9.Formatter = "ShowDlyXLbl";
				val6.Labels = val9;
				break;
			}
			case "W":
			{
				val6.TickInterval = Number.op_Implicit(604800000.0);
				XAxisLabels val8 = new XAxisLabels();
				val8.Formatter = "ShowWlyXLbl";
				val6.Labels = val8;
				break;
			}
			case "M":
				val6.TickInterval = Number.op_Implicit(2592000000.0);
				break;
			case "Y":
				val6.TickInterval = Number.op_Implicit(31104000000.0);
				break;
			case "Q":
			{
				val6.TickInterval = Number.op_Implicit(7776000000.0);
				XAxisLabels val7 = new XAxisLabels();
				val7.Formatter = "ShowQtrXLbl";
				val6.Labels = val7;
				break;
			}
			}
			val.SetXAxis(val6);
			List<YAxis> list5 = new List<YAxis>();
			if (1 == num)
			{
				YAxisTitle val10 = new YAxisTitle();
				val10.Text = list[0];
				YAxis val11 = new YAxis();
				val11.Title = val10;
				list5.Add(val11);
			}
			else if (2 == num)
			{
				YAxisTitle val12 = new YAxisTitle();
				val12.Text = list[0];
				YAxis val13 = new YAxis();
				val13.Title = val12;
				double num3 = double.MinValue;
				double num4 = double.MaxValue;
				foreach (double item3 in list3)
				{
					if (3 == selectedIndex)
					{
						if (double.MinValue == num3)
						{
							num3 = 0.0;
						}
						num3 += item3;
					}
					else
					{
						num3 = Math.Max(num3, item3);
					}
				}
				foreach (double item4 in list2)
				{
					if (3 == selectedIndex)
					{
						if (double.MaxValue == num4)
						{
							num4 = 0.0;
						}
						num4 += item4;
					}
					else
					{
						num4 = Math.Min(num4, item4);
					}
				}
				val13.Max = Number.op_Implicit(1.2 * num3);
				if (num4 >= 0.0)
				{
					val13.Min = Number.op_Implicit(0.0);
				}
				list5.Add(val13);
			}
			else if (3 == num)
			{
				YAxisTitle val14 = new YAxisTitle();
				val14.Text = list[0];
				YAxis val15 = new YAxis();
				val15.Title = val14;
				double num5 = double.MaxValue;
				foreach (double item5 in list2)
				{
					num5 = Math.Min(num5, item5);
				}
				val15.Min = Number.op_Implicit(num5);
				list5.Add(val15);
			}
			else if (4 == num)
			{
				foreach (string item6 in list)
				{
					YAxisTitle val16 = new YAxisTitle();
					string style = $"color: '{_CHARTCOLORS_[list.IndexOf(item6)]}'";
					val16.Text = item6;
					val16.Style = style;
					YAxisLabels val17 = new YAxisLabels();
					val17.Format = "{value} " + item6;
					val17.Style = style;
					YAxis val18 = new YAxis();
					val18.Title = val16;
					val18.Labels = val17;
					if (list.IndexOf(item6) > 0)
					{
						val18.Opposite = true;
					}
					if (list.Count == chartInfo.Count && list2[list.IndexOf(item6)] >= 0.0)
					{
						val18.Min = Number.op_Implicit(0.0);
					}
					list5.Add(val18);
				}
			}
			else
			{
				DiaDbgUtil.ASRT(condition: false);
			}
			val.SetYAxis(list5.ToArray());
			Tooltip val19 = new Tooltip();
			val19.Shared = true;
			val.SetTooltip(val19);
			List<Series> list6 = new List<Series>();
			if (6 == (int?)val2.DefaultSeriesType)
			{
				_HandlePieChart(diaChartPtyList, list6);
			}
			else
			{
				_HandleNonPieChart(diaChartPtyList, num, list6);
			}
			val.SetSeries(list6.ToArray());
			ltChart.Text = val.ToHtmlString();
			ltChart.Visible = true;
			int selectedIndex2 = rblData.SelectedIndex;
			if (-1 != selectedIndex2)
			{
				_RefreshUI();
				rblData.SelectedIndex = selectedIndex2;
			}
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

	private void _HandlePieChart(DiaChartPtyList clst, List<Series> all)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			List<DiaChartPtyObj> chartInfo = clst.ChartInfo;
			object[] array2;
			if (1 == chartInfo.Count)
			{
				List<SeriesData> list = new List<SeriesData>();
				DiaChartPtyObj diaChartPtyObj = chartInfo[0];
				string[] data = diaChartPtyObj.Data;
				foreach (string text in data)
				{
					if (text != null)
					{
						string[] array = new Regex(",").Split(text);
						if (!DiaDbgUtil.ASRT_CONTINUE(2 == array.Length) && array[1].Trim().Length > 0 && array[1].Trim() != "null")
						{
							TimeSpan value = TimeSpan.FromMilliseconds(long.Parse(array[0]));
							DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0);
							SeriesData val = new SeriesData();
							val.Name = _ConvertExp(dateTime.Add(value));
							val.Y = Number.op_Implicit(Convert.ToDouble(array[1]));
							list.Add(val);
						}
					}
				}
				Series val2 = new Series();
				val2.Name = diaChartPtyObj.Name;
				PlotOptionsPie val3 = new PlotOptionsPie();
				PlotOptionsPieDataLabels val4 = new PlotOptionsPieDataLabels();
				val4.Enabled = true;
				val4.Format = "{point.percentage:.1f} %";
				val4.Distance = Number.op_Implicit(-50);
				val4.Style = "color: 'white', font: 'bold 8px Verdana'";
				val3.DataLabels = val4;
				val3.ShowInLegend = true;
				PlotOptionsPieTooltip val5 = new PlotOptionsPieTooltip();
				val5.ValueSuffix = $" {diaChartPtyObj.Un}";
				val3.Tooltip = val5;
				val2.PlotOptionsPie = val3;
				array2 = list.ToArray();
				val2.Data = new Data(array2);
				all.Add(val2);
				return;
			}
			List<SeriesData> list2 = new List<SeriesData>();
			Series val6 = new Series();
			string arg = "";
			foreach (DiaChartPtyObj item in chartInfo)
			{
				SeriesData val7 = new SeriesData();
				val7.Name = item.Name;
				val7.Y = Number.op_Implicit(item.Total);
				arg = item.Un;
				list2.Add(val7);
			}
			PlotOptionsPie val8 = new PlotOptionsPie();
			PlotOptionsPieDataLabels val9 = new PlotOptionsPieDataLabels();
			val9.Enabled = true;
			val9.Format = "{point.percentage:.1f} %";
			val9.Distance = Number.op_Implicit(-50);
			val9.Style = "color: 'white', font: 'bold 8px Verdana'";
			val8.DataLabels = val9;
			val8.ShowInLegend = true;
			PlotOptionsPieTooltip val10 = new PlotOptionsPieTooltip();
			val10.HeaderFormat = "<p style=\"color: {point.point.color}\">{point.key}</p>: ";
			val10.PointFormat = "<b>{point.y}</b>";
			val10.ValueSuffix = $" {arg}";
			val8.Tooltip = val10;
			val6.PlotOptionsPie = val8;
			array2 = list2.ToArray();
			val6.Data = new Data(array2);
			all.Add(val6);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private void _HandleNonPieChart(DiaChartPtyList clst, int status, List<Series> all)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Expected O, but got Unknown
		try
		{
			List<DiaChartPtyObj> chartInfo = clst.ChartInfo;
			foreach (DiaChartPtyObj item in chartInfo)
			{
				List<object> list = new List<object>();
				if (item.Data == null)
				{
					continue;
				}
				string[] data = item.Data;
				foreach (string text in data)
				{
					if (text == null)
					{
						continue;
					}
					string[] array = new Regex(",").Split(text);
					if (!DiaDbgUtil.ASRT_CONTINUE(2 == array.Length) && array[0].Trim().Length != 0)
					{
						double?[] array2 = new double?[2]
						{
							Convert.ToDouble(array[0]),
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
				val.Name = item.Name;
				if (3 == rblChart.SelectedIndex)
				{
					PlotOptionsColumn val2 = new PlotOptionsColumn();
					val2.Stacking = (Stackings)0;
					val.PlotOptionsColumn = val2;
				}
				PlotOptionsSeriesTooltip val3 = new PlotOptionsSeriesTooltip();
				val3.ValueSuffix = $" {item.Un}";
				switch (rblData.SelectedItem.Value)
				{
				case "D":
					val3.XDateFormat = "%Y-%m-%d";
					break;
				case "Mt":
					val3.XDateFormat = "%Y-%m-%d %H:%M";
					break;
				case "Hr":
					val3.XDateFormat = "%Y-%m-%d %H:00";
					break;
				case "W":
					val3.XDateFormat = "%Y-W%W";
					break;
				case "M":
					val3.XDateFormat = "%Y-%m";
					break;
				case "Y":
					val3.XDateFormat = "%Y";
					break;
				case "Q":
					val3.XDateFormat = "%Y-Q%Q";
					break;
				}
				PlotOptionsSeries val4 = new PlotOptionsSeries();
				val4.Tooltip = val3;
				val.PlotOptionsSeries = val4;
				if (4 == status)
				{
					val.YAxis = chartInfo.IndexOf(item).ToString();
				}
				val.Data = new Data(list.ToArray());
				all.Add(val);
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	private string _ConvertExp(DateTime dt)
	{
		string result = "";
		try
		{
			string selectedValue = rblData.SelectedValue;
			if ("Mt" == selectedValue)
			{
				result = dt.ToString("yyyy-MM-dd HH:mm");
			}
			else if ("D" == selectedValue)
			{
				result = dt.ToString("yyyy-MM-dd");
			}
			else if ("W" == selectedValue)
			{
				int weekNumByDate = DiaCommUtil.GetWeekNumByDate(dt);
				result = string.Format("{0} W{1}", dt.ToString("yyyy"), weekNumByDate);
			}
			else if ("M" == selectedValue)
			{
				result = dt.ToString("yyyy-MM");
			}
			else if ("Q" == selectedValue)
			{
				int num = ((dt.Month % 3 != 0) ? 1 : 0);
				result = string.Format("{0} Q{1}", dt.ToString("yyyy"), dt.Month / 3 + num);
			}
			else if ("Y" == selectedValue)
			{
				result = dt.ToString("yyyy");
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
		return result;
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

	private bool _IsValidItvl(DateTime start, DateTime end, ref string msg)
	{
		bool result = true;
		try
		{
			string selectedValue = rblData.SelectedValue;
			if ("Mt" == selectedValue)
			{
				if (!(result = end.Subtract(start).TotalMinutes <= 4320.0))
				{
					msg = hidInfoMsg14.Value;
				}
			}
			else if ("Hr" == selectedValue)
			{
				if (!(result = end.Subtract(start).TotalHours <= 72.0))
				{
					msg = hidInfoMsg6.Value;
				}
			}
			else if ("D" == selectedValue)
			{
				if (!(result = end.Subtract(start).TotalDays <= 90.0))
				{
					msg = hidInfoMsg7.Value;
				}
			}
			else if ("W" == selectedValue)
			{
				if (!(result = DiaCommUtil.GetWeeksBtwnDate(start, end) <= 52))
				{
					msg = hidInfoMsg8.Value;
				}
			}
			else if ("M" == selectedValue)
			{
				if (!(result = DiaCommUtil.GetMonthsBtwnDate(start, end) <= 36))
				{
					msg = hidInfoMsg9.Value;
				}
			}
			else if (!("Q" == selectedValue))
			{
				_ = "Y" == selectedValue;
			}
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
		return result;
	}

	protected void scrMgr_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
		((ScriptManager)(object)scrMgr).AsyncPostBackErrorMessage = e.Exception.Message;
	}
}
