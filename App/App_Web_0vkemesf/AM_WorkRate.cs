using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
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

public class AM_WorkRate : DiaPageBase, IRequiresSessionState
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

	protected HtmlHead Head1;

	protected System.Web.UI.WebControls.Image imgTitle;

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

	protected DropDownList selColumn;

	protected UpdatePanel upPart3;

	protected Label lblChkSum;

	protected CheckBox chkSummary;

	protected UpdatePanel UpdatePanel1;

	protected Table tblPart3;

	protected Label lblWrkClr;

	protected Label lblWrk;

	protected Label lblNonWrkClr;

	protected Label lblNonWrk;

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

	protected HiddenField hidWorkRate;

	protected HiddenField hidNonWorkRate;

	protected HiddenField hidNoTag;

	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		InitKidWidget(ddlKid);
		InitFavWidget(ddlFav, "AM_WorkRate");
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
					grvFav.Visible = false;
					return;
				}
				DiaAM diaAM = new DiaAM();
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_WorkRate", text);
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
				text3 = ddlTag.SelectedItem.Text.Split(' ')[1];
			}
			else if ("FB" == text5)
			{
				text4 = txtHier.Value;
				item = "";
				item2 = "0";
				text2 = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidCalTAG.Value;
				text3 = ddlTag.SelectedItem.Text.Split(' ')[1];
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
			if (text3.Trim().Length > 0)
			{
				text3 = text3.Remove(text3.Length - 1).Substring(1);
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
			InitFavWidget(ddlFav, "AM_WorkRate");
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
			DiaAM diaAM = new DiaAM();
			List<string> list = new List<string>();
			list.Add(diaAM.GetCurrentKid());
			list.Add(base.UserID);
			list.Add(txtFav.Text);
			list.Add("AM_WorkRate");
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
				InitFavWidget(ddlFav, "AM_WorkRate");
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
			list.Add("AM_WorkRate");
			diaAM.UpdateFav(diaAM.GetFavId(list), stringBuilder.ToString(), txtFav.Text);
			InitFavWidget(ddlFav, "AM_WorkRate");
			SetBtnStatus(btnDel, bEnable: false);
			grvFav.Visible = false;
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
		grvFav.Visible = !flag && ddlFav.SelectedValue.Trim().Length > 0;
	}

	protected void btnQry_Click(object sender, EventArgs e)
	{
		try
		{
			Literal literal = new Literal();
			if (DiaDbgUtil.ASRT_RETURN(grvRecord.Rows.Count > 0 || ddlFav.SelectedIndex > 0))
			{
				return;
			}
			DiaAM diaAM = new DiaAM();
			string arg = (ddlStH.Visible ? ddlStH.SelectedValue : "00");
			string arg2 = (ddlStM.Visible ? ddlStM.SelectedValue : "00");
			string arg3 = (ddlEndH.Visible ? ddlEndH.SelectedValue : "23");
			string arg4 = (ddlEndM.Visible ? ddlEndM.SelectedValue : "59");
			string value = $"{txtSt.Text} {arg}:{arg2}:00";
			string value2 = $"{txtEnd.Text} {arg3}:{arg4}:59";
			DiaQryCondObj diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(value), Convert.ToDateTime(value2), rblData.SelectedValue);
			Table table = new Table();
			table.Width = 800;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			int num = Convert.ToInt32(selColumn.SelectedValue);
			bool flag = chkSummary.Checked;
			int num2 = 0;
			if (rblSrc.SelectedIndex == 0)
			{
				num = ((grvRecord.Rows.Count >= 2) ? num : ((grvRecord.Rows.Count == 0) ? 1 : grvRecord.Rows.Count));
				tableCell.Width = 800 / num;
				foreach (GridViewRow row in grvRecord.Rows)
				{
					if (!flag)
					{
						tableCell = new TableCell();
						diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(value), Convert.ToDateTime(value2), rblData.SelectedValue);
						literal = new Literal();
						literal.ID = "ltChart" + num2;
					}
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
					int sht = 0;
					if (toolTip == "FB")
					{
						DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(row.Cells[5].ToolTip), row.Cells[1].ToolTip);
						if (val != null)
						{
							sht = Convert.ToInt32(val.Tag_It);
						}
					}
					diaQryCondObj.AddShift(sht);
					diaQryCondObj.AddKid(row.Cells[1].ToolTip);
					diaQryCondObj.AddType(toolTip);
					diaQryCondObj.AddEq(row.Cells[4].ToolTip);
					diaQryCondObj.AddTag(row.Cells[5].ToolTip);
					diaQryCondObj.AddName(name);
					if (!flag)
					{
						setChart(diaQryCondObj, literal, num);
						tableCell.Controls.Add(literal);
						tableRow.Controls.Add(tableCell);
						if ((num2 + 1) % num == 0)
						{
							table.Rows.Add(tableRow);
							tableRow = new TableRow();
						}
						else if (num2 + 1 == grvRecord.Rows.Count)
						{
							table.Rows.Add(tableRow);
						}
					}
					num2++;
				}
				if (!flag)
				{
					updpCht.ContentTemplateContainer.Controls.Add(table);
				}
			}
			else
			{
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_WorkRate", ddlFav.SelectedValue);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					return;
				}
				string[] array = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				num = ((array.Length >= 2) ? num : ((array.Length == 0) ? 1 : array.Length));
				tableCell.Width = 800 / num;
				string[] array2 = array;
				foreach (string obj in array2)
				{
					if (!flag)
					{
						tableCell = new TableCell();
						diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(value), Convert.ToDateTime(value2), rblData.SelectedValue);
						literal = new Literal
						{
							ID = "ltChart" + num2
						};
					}
					string[] array3 = obj.Split(':');
					if (DiaDbgUtil.ASRT_CONTINUE(4 == array3.Length))
					{
						continue;
					}
					string name2 = "";
					string text3 = "0";
					string text4 = array3[0];
					if ("HIER" == text4)
					{
						string hierTxtById = diaAM.GetHierTxtById(array3[2]);
						hierTxtById = hierTxtById.Replace("\\", "|");
						string egyTxtById = diaAM.GetEgyTxtById(array3[1]);
						egyTxtById = egyTxtById.Replace("\\", "|");
						name2 = $"[{hierTxtById}]+[{egyTxtById}]";
					}
					int sht2 = 0;
					if ("TAG" == text4 || "FB" == text4)
					{
						DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(int.Parse(array3[2]), array3[3]);
						if (val2 != null)
						{
							text3 = val2.Tag_Del;
							sht2 = Convert.ToInt32(val2.Tag_It);
						}
					}
					diaQryCondObj.AddShift(sht2);
					if ("1" == text3)
					{
						continue;
					}
					diaQryCondObj.AddKid(array3[3]);
					diaQryCondObj.AddType(text4);
					diaQryCondObj.AddEq(array3[1]);
					diaQryCondObj.AddTag(array3[2]);
					diaQryCondObj.AddName(name2);
					if (diaQryCondObj.TagList.Count != 0)
					{
						if (!flag)
						{
							setChart(diaQryCondObj, literal, num);
							tableCell.Controls.Add(literal);
							tableRow.Controls.Add(tableCell);
							if ((num2 + 1) % num == 0)
							{
								table.Rows.Add(tableRow);
								tableRow = new TableRow();
							}
							else if (num2 + 1 == array.Length)
							{
								table.Rows.Add(tableRow);
							}
						}
						num2++;
						continue;
					}
					ShowAlert(hidNoTag.Value);
					return;
				}
				if (!flag)
				{
					updpCht.ContentTemplateContainer.Controls.Add(table);
				}
			}
			if (flag)
			{
				setChart(diaQryCondObj, ltChart, 1);
				updpCht.ContentTemplateContainer.Controls.Add(ltChart);
			}
			int selectedIndex = rblData.SelectedIndex;
			if (-1 != selectedIndex)
			{
				_RefreshUI();
				rblData.SelectedIndex = selectedIndex;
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

	private void setChart(DiaQryCondObj pobj, Literal plit, int pcol)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected O, but got Unknown
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Expected O, but got Unknown
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Expected O, but got Unknown
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Expected O, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected O, but got Unknown
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected O, but got Unknown
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected O, but got Unknown
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Expected O, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Expected O, but got Unknown
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Expected O, but got Unknown
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Expected O, but got Unknown
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Expected O, but got Unknown
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		string hisByCondition = new DiaAM().GetHisByCondition(pobj);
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
		Highcharts val = new Highcharts(plit.ID);
		Chart val2 = new Chart();
		val2.DefaultSeriesType = (ChartTypes)6;
		if (4 == num)
		{
			ShowAlert(hidInfoMsg5.Value);
			return;
		}
		int num2 = int.Parse(window_width.Value);
		if (num2 >= 800)
		{
			num2 = 800;
		}
		val2.Width = Number.op_Implicit(num2 / pcol);
		Number? width = val2.Width;
		val2.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
		Gradient val3 = new Gradient();
		val3.LinearGradient = new int[4];
		val3.Stops = new object[2, 2]
		{
			{ 0, "rgba(255,255,255,0)" },
			{
				1,
				Color.White
			}
		};
		val2.BackgroundColor = new BackColorOrGradient(val3);
		val2.ZoomType = (ZoomTypes)2;
		val2.Animation = new Animation(true);
		val.InitChart(val2);
		Title val4 = new Title();
		val4.Text = "";
		val.SetTitle(val4);
		Subtitle val5 = new Subtitle();
		string arg = ((1 == chartInfo.Count) ? chartInfo[0].Name : hidComp.Value);
		val5.Text = $"({arg})";
		val.SetSubtitle(val5);
		Legend legend = new Legend();
		val.SetLegend(legend);
		Exporting val6 = new Exporting();
		val6.Url = "HighchartsExport.axd";
		string text = "DIAE_WorkRate_Chart_";
		text = ((pobj.EqList.Count != 1) ? "DIAE_WorkRate_Chart_Average" : ("DIAE_WorkRate_Chart_" + val5.Text));
		val6.Filename = text;
		val6.Width = val2.Width;
		val6.Enabled = false;
		val.SetExporting(val6);
		XAxis val7 = new XAxis();
		val7.Type = (AxisTypes)2;
		_ = rblData.SelectedValue;
		switch (rblData.SelectedValue)
		{
		case "D":
		{
			XAxisLabels val10 = new XAxisLabels();
			val10.Formatter = "ShowDlyXLbl";
			val7.Labels = val10;
			break;
		}
		case "W":
		{
			val7.TickInterval = Number.op_Implicit(604800000.0);
			XAxisLabels val9 = new XAxisLabels();
			val9.Formatter = "ShowWlyXLbl";
			val7.Labels = val9;
			break;
		}
		case "M":
			val7.TickInterval = Number.op_Implicit(2592000000.0);
			break;
		case "Y":
			val7.TickInterval = Number.op_Implicit(31104000000.0);
			break;
		case "Q":
		{
			val7.TickInterval = Number.op_Implicit(7776000000.0);
			XAxisLabels val8 = new XAxisLabels();
			val8.Formatter = "ShowQtrXLbl";
			val7.Labels = val8;
			break;
		}
		}
		val.SetXAxis(val7);
		List<YAxis> list5 = new List<YAxis>();
		if (1 == num)
		{
			YAxisTitle val11 = new YAxisTitle();
			val11.Text = list[0];
			YAxis val12 = new YAxis();
			val12.Title = val11;
			list5.Add(val12);
		}
		else if (2 == num)
		{
			YAxisTitle val13 = new YAxisTitle();
			val13.Text = list[0];
			YAxis val14 = new YAxis();
			val14.Title = val13;
			double num3 = double.MinValue;
			double num4 = double.MaxValue;
			foreach (double item3 in list3)
			{
				num3 = Math.Max(num3, item3);
			}
			foreach (double item4 in list2)
			{
				num4 = Math.Min(num4, item4);
			}
			val14.Max = Number.op_Implicit(1.2 * num3);
			if (num4 >= 0.0)
			{
				val14.Min = Number.op_Implicit(0.0);
			}
			list5.Add(val14);
		}
		else if (3 == num)
		{
			YAxisTitle val15 = new YAxisTitle();
			val15.Text = list[0];
			YAxis val16 = new YAxis();
			val16.Title = val15;
			double num5 = double.MaxValue;
			foreach (double item5 in list2)
			{
				num5 = Math.Min(num5, item5);
			}
			val16.Min = Number.op_Implicit(num5);
			list5.Add(val16);
		}
		else if (4 == num)
		{
			foreach (string item6 in list)
			{
				YAxisTitle val17 = new YAxisTitle();
				string style = $"color: '{_CHARTCOLORS_[list.IndexOf(item6)]}'";
				val17.Text = item6;
				val17.Style = style;
				YAxisLabels val18 = new YAxisLabels();
				val18.Format = "{value} " + item6;
				val18.Style = style;
				YAxis val19 = new YAxis();
				val19.Title = val17;
				val19.Labels = val18;
				if (list.IndexOf(item6) > 0)
				{
					val19.Opposite = true;
				}
				if (list.Count == chartInfo.Count && list2[list.IndexOf(item6)] >= 0.0)
				{
					val19.Min = Number.op_Implicit(0.0);
				}
				list5.Add(val19);
			}
		}
		else
		{
			DiaDbgUtil.ASRT(condition: false);
		}
		val.SetYAxis(list5.ToArray());
		Tooltip val20 = new Tooltip();
		val20.Shared = true;
		val.SetTooltip(val20);
		List<Series> list6 = new List<Series>();
		_HandlePieChart(diaChartPtyList, list6);
		val.SetSeries(list6.ToArray());
		plit.Text = val.ToHtmlString();
		plit.Visible = true;
	}

	private void _HandlePieChart(DiaChartPtyList clst, List<Series> all)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected O, but got Unknown
		try
		{
			decimal num = default(decimal);
			decimal num2 = default(decimal);
			decimal num3 = 100m;
			List<DiaChartPtyObj> chartInfo = clst.ChartInfo;
			List<SeriesData> list = new List<SeriesData>();
			Series val = new Series();
			string un = chartInfo[0].Un;
			foreach (DiaChartPtyObj item in chartInfo)
			{
				string[] data = item.Data;
				foreach (string text in data)
				{
					if (text != null)
					{
						string[] array = new Regex(",").Split(text);
						if (!DiaDbgUtil.ASRT_CONTINUE(2 == array.Length) && array[1].Trim().Length > 0 && array[1].Trim() != "null")
						{
							num2 += Convert.ToDecimal(array[1]);
							++num;
						}
					}
				}
			}
			num = ((num == 0m) ? 1m : num);
			SeriesData val2 = new SeriesData();
			val2.Name = hidWorkRate.Value;
			val2.Y = Number.op_Implicit(Convert.ToDouble(Math.Round(num2 / num, 1)));
			list.Add(val2);
			val2 = new SeriesData();
			val2.Name = hidNonWorkRate.Value;
			val2.Y = Number.op_Implicit(Convert.ToDouble(Math.Abs(num3 - Math.Round(num2 / num, 1))));
			list.Add(val2);
			PlotOptionsPie val3 = new PlotOptionsPie();
			PlotOptionsPieDataLabels val4 = new PlotOptionsPieDataLabels();
			val4.Enabled = true;
			val4.Format = "{point.percentage:.1f} %";
			int num4 = -20;
			if (chkSummary.Checked || selColumn.SelectedValue == "1")
			{
				num4 = -50;
			}
			val4.Distance = Number.op_Implicit(num4);
			val4.Style = "color: 'white', font: 'bold 8px Verdana'";
			val3.DataLabels = val4;
			val3.ShowInLegend = true;
			PlotOptionsPieTooltip val5 = new PlotOptionsPieTooltip();
			val5.HeaderFormat = "<p style=\"color: {point.point.color}\">{point.key}</p>: ";
			val5.PointFormat = "<b>{point.y}</b>";
			val5.ValueSuffix = $" {un}";
			val3.Tooltip = val5;
			val.PlotOptionsPie = val3;
			object[] array2 = list.ToArray();
			val.Data = new Data(array2);
			all.Add(val);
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
