using System;
using System.Collections.Generic;
using System.Data;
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
using Newtonsoft.Json;

public class AM_EnPI : DiaPageBase, IRequiresSessionState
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

	protected System.Web.UI.WebControls.Image imgTitle;

	protected Label lblTitle;

	protected Panel PanTitle;

	protected ToolkitScriptManager scrMgr;

	protected Label lblTxt;

	protected Label lblSrc;

	protected Label lblSed;

	protected Button btnPopup;

	protected Label lblSel;

	protected UpdatePanel updpSrc;

	protected Label lblPart4;

	protected RadioButtonList rblChart;

	protected Table tblSrc;

	protected Table tblPart1;

	protected Label lblBase;

	protected Label lblKind;

	protected Label lblHier;

	protected Label lblBline;

	protected Button btnGetBiiInfo;

	protected Label lblValue;

	protected DropDownList ddlKind;

	protected HtmlInputText txtBiiHier;

	protected DropDownList ddlBline;

	protected TextBox txtValue;

	protected Table tblBase;

	protected UpdatePanel upanBase;

	protected Label lblMach;

	protected Label lblType;

	protected Label lblName;

	protected DropDownList ddlKs;

	protected DropDownList ddlBiiType;

	protected DropDownList ddlItem;

	protected Table tblIndex;

	protected Table tblPart2;

	protected Label lblPart3;

	protected Label lblPrd;

	protected RadioButtonList rblPrd;

	protected Label lblSt;

	protected TextBox txtSt;

	protected CalendarExtender calextSt;

	protected Label lblEnd;

	protected TextBox txtEnd;

	protected CalendarExtender calextEnd;

	protected Table tblPeriod;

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

	protected HiddenField hidBiiList;

	protected HiddenField HidPrivLevel;

	protected HiddenField hidErrMsg1;

	protected HiddenField hidErrMsg2;

	protected HiddenField hidErrMsg3;

	protected HiddenField hidInfoMsg1;

	protected HiddenField hidInfoMsg2;

	protected HiddenField hidInfoMsg10;

	protected HiddenField hidInfoMsg11;

	protected HiddenField hidInfoMsg12;

	protected HiddenField hidInfoMsg13;

	protected HiddenField hidCalTAG;

	protected HiddenField hidEquTAG;

	protected HiddenField hidEgyLoop;

	protected HiddenField hidTitle;

	protected HiddenField hidComp;

	protected HtmlForm form1;

	private static string[,] tablebi = new string[12, 4];

	private int _selidx;

	private List<Record> _rdlist;

	private List<Record> _tmplist;

	private const int _MAX = 5;

	private const string _BIIKEY_ = "ENUM_TYPES.BII";

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected override void InitPage()
	{
		InitKidWidget(ddlKid);
		InitFavWidget(ddlFav, "AM_EnPI");
		_RefreshBiiTree();
		txtSt.Attributes.Add("ReadOnly", "ReadOnly");
		DateTime currentTime = DataHandlerDBCommon.GetCurrentTime();
		txtSt.Text = currentTime.AddDays(-1.0).ToString("yyyy-MM-dd");
		txtEnd.Attributes.Add("ReadOnly", "ReadOnly");
		txtEnd.Text = currentTime.ToString("yyyy-MM-dd");
		ddlKind.SelectedValue = "REAL";
		ddlKind_SelectedIndexChanged(ddlKind, null);
		_rdlist = new List<Record>();
		_tmplist = new List<Record>();
		grvRecord.DataSource = _rdlist;
		ViewState["_ENPICFM_"] = _rdlist;
		ViewState["_ENPITMP_"] = _tmplist;
	}

	protected override void HandlePostBack()
	{
		List<string> list = new List<string>(_HIERTYPES_);
		string script = $"GenerateTree('{base.Kid}',{list[ddlType.SelectedIndex]});";
		ScriptManager.RegisterStartupScript(this, GetType(), "GenerateTree", script, addScriptTags: true);
		_RefreshBiiTree();
		ScriptManager.RegisterStartupScript(this, GetType(), "RefreshUiComponent", "RefreshUiComponent();", addScriptTags: true);
		string value = hidSrc.Value;
		_selidx = ((value.Trim().Length != 0) ? int.Parse(value) : 0);
		btnFav.Visible = rblSrc.SelectedIndex == 0 && "1" == HidPrivLevel.Value.Trim();
		if (ViewState["_ENPICFM_"] is List<Record> rdlist)
		{
			_rdlist = rdlist;
		}
		if (ViewState["_ENPITMP_"] is List<Record> tmplist)
		{
			_tmplist = tmplist;
		}
		grvRecord.DataSource = (("0" == hidEditing.Value) ? _rdlist : _tmplist);
	}

	private void _RefreshBiiTree()
	{
		try
		{
			string script = string.Format("GenerateTree('{0}',{1});", base.Kid, "ENUM_TYPES.BII");
			ScriptManager.RegisterStartupScript(this, GetType(), "GenerateBiiTree", script, addScriptTags: true);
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
			if (!DiaDbgUtil.ASRT_RETURN(sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKid")))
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
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_EnPI", text);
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
						empty = hidEgyLoop.Value;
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

	protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			bool bEnable = lblSel.ToolTip.Length > 0 && ddlItem.Text.Trim().Length > 0;
			SetBtnStatus(btnQry, bEnable);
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
			if (5 == grvRecord.Rows.Count)
			{
				ShowAlert(hidErrMsg1.Value);
				return;
			}
			List<Record> list = (List<Record>)grvRecord.DataSource;
			if (list.Count >= 1)
			{
				DiaAM diaAM = new DiaAM();
				int num = 0;
				string text = diaAM.GetUnitByTag(tid: int.Parse(ddlTag.Text), kid: base.Kid);
				string text2 = diaAM.GetUnitByTag(tid: int.Parse(list[0].Tval), kid: list[0].Mval);
				if (!text.ToLower().Equals(text2.ToLower()))
				{
					ShowAlert(hidErrMsg2.Value);
					return;
				}
			}
			string item = "";
			string item2 = "";
			string text3 = "";
			string item3 = "";
			string text4 = "";
			string selectedValue = ddlType.SelectedValue;
			string item4 = "";
			if ("TAG" == selectedValue)
			{
				if (DiaDbgUtil.ASRT_RETURN(ddlTag.SelectedItem.Text.Trim().Split(' ').Length >= 2))
				{
					return;
				}
				text4 = txtHier.Value;
				item = ddlEq.SelectedItem.Text.Trim();
				item2 = ddlEq.Text;
				text3 = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidEquTAG.Value;
			}
			else if ("FB" == selectedValue)
			{
				text4 = txtHier.Value;
				item = "";
				item2 = "0";
				text3 = ddlTag.SelectedItem.Text.Trim();
				item3 = ddlTag.Text;
				item4 = hidCalTAG.Value;
			}
			else if ("HIER" == selectedValue)
			{
				text4 = txtHier.Value;
				item = "";
				item2 = parent_eg_key.Value;
				text3 = txtEgHier.Value;
				item3 = parent_key.Value;
				if ("\\" == text3.Substring(text3.Length - 1))
				{
					text3 = text3.Remove(text3.Length - 1);
				}
				item4 = hidEgyLoop.Value;
			}
			List<string> list2 = new List<string>();
			list2.Add(ddlKid.SelectedItem.Text);
			list2.Add(ddlKid.Text);
			list2.Add(item4);
			list2.Add(ddlType.Text);
			list2.Add(item);
			list2.Add(item2);
			list2.Add(text3);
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
				ViewState["_ENPICFM_"] = list;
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
			SetBtnStatus(btnQry, lblSel.ToolTip.Length > 0);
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
				ViewState["_ENPITMP_"] = _rdlist;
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
			InitFavWidget(ddlFav, "AM_EnPI");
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
			list.Add("AM_EnPI");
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
				InitFavWidget(ddlFav, "AM_EnPI");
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
			list.Add("AM_EnPI");
			diaAM.UpdateFav(diaAM.GetFavId(list), stringBuilder.ToString(), txtFav.Text);
			InitFavWidget(ddlFav, "AM_EnPI");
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
					dataRow[1] = HttpUtility.HtmlEncode(array3[1]);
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
					dataRow[1] = HttpUtility.HtmlEncode(array3[1]);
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

	public void btnGetBiiInfo_Click(object sender, EventArgs e)
	{
		try
		{
			ddlBline.Items.Clear();
			if (HidList.Value.Trim().Length == 0)
			{
				ddlBline.Items.Insert(0, new ListItem());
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
			ddlBline.DataSource = dataTable;
			ddlBline.DataBind();
			ddlBline.Items.Insert(0, new ListItem());
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlKs_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKs"))
			{
				if (dropDownList.SelectedItem.Text.Trim().Length == 0)
				{
					ddlBiiType.Items.Clear();
					ddlItem.Items.Clear();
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

	protected void ddlKind_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlKind"))
			{
				bool flag = "CALC" == dropDownList.SelectedValue;
				{
					foreach (TableRow row in tblBase.Rows)
					{
						row.Cells[1].Visible = flag;
						row.Cells[2].Visible = flag;
						row.Cells[3].Visible = !flag;
					}
					return;
				}
			}
			DiaDbgUtil.ASRT(condition: false);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlBiiType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (ddlBiiType.SelectedIndex == 0)
			{
				ddlItem.Items.Clear();
				SetBtnStatus(btnQry, bEnable: false);
				return;
			}
			DataTable biiItemsByType = new DiaAM().GetBiiItemsByType(base.Kid, ddlBiiType.SelectedValue);
			ddlItem.DataSource = biiItemsByType;
			ddlItem.DataBind();
			ddlItem.Items.Insert(0, new ListItem());
			if (biiItemsByType.Rows.Count > 0)
			{
				tablebi = new string[biiItemsByType.Rows.Count, 4];
				for (int i = 0; i < biiItemsByType.Rows.Count; i++)
				{
					tablebi[i, 0] = biiItemsByType.Rows[i][0].ToString();
					tablebi[i, 1] = biiItemsByType.Rows[i][1].ToString();
					tablebi[i, 2] = biiItemsByType.Rows[i][2].ToString();
					tablebi[i, 3] = biiItemsByType.Rows[i][3].ToString();
				}
			}
			SetBtnStatus(btnQry, bEnable: false);
		}
		catch (Exception ex)
		{
			HandleGenericError(ex);
		}
	}

	protected void ddlBline_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (sender is DropDownList dropDownList && dropDownList.ID.Equals("ddlBline"))
			{
				SetBtnStatus(btnQry, lblSel.ToolTip.Length > 0);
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
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Expected O, but got Unknown
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Expected O, but got Unknown
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Expected O, but got Unknown
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Expected O, but got Unknown
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Expected O, but got Unknown
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected O, but got Unknown
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Expected O, but got Unknown
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Expected O, but got Unknown
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Expected O, but got Unknown
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Expected O, but got Unknown
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Expected O, but got Unknown
		//IL_0b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Expected O, but got Unknown
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Expected O, but got Unknown
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Expected O, but got Unknown
		try
		{
			ltChart.Visible = false;
			ltChart.Text = "";
			if (ddlKind.SelectedValue == "REAL")
			{
				double result = 0.0;
				if (!double.TryParse(txtValue.Text, out result))
				{
					return;
				}
			}
			if (DiaDbgUtil.ASRT_RETURN(grvRecord.Rows.Count > 0 || ddlFav.SelectedIndex > 0))
			{
				return;
			}
			DateTime dateTime = Convert.ToDateTime(txtSt.Text);
			DateTime dateTime2 = Convert.ToDateTime(txtEnd.Text + " 23:59:59");
			if (DateTime.Compare(dateTime, dateTime2) > 0)
			{
				ShowAlert(hidErrMsg3.Value);
				return;
			}
			DiaQryCondObj diaQryCondObj = new DiaQryCondObj(dateTime, dateTime2, rblPrd.SelectedValue);
			DiaAM diaAM = new DiaAM();
			if (rblSrc.SelectedIndex == 0)
			{
				foreach (GridViewRow row in grvRecord.Rows)
				{
					string toolTip = row.Cells[2].ToolTip;
					string name = "";
					int sht = 0;
					if (toolTip == "HIER")
					{
						string text = row.Cells[3].Text;
						text = text.Replace("\\", "|");
						string text2 = row.Cells[5].Text;
						text2 = text2.Replace("\\", "|");
						name = $"[{text}]+[{text2}]";
					}
					if (toolTip == "FB")
					{
						DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(row.Cells[5].ToolTip), row.Cells[1].ToolTip);
						if (val != null)
						{
							sht = Convert.ToInt32(val.Tag_It);
						}
					}
					diaQryCondObj.AddKid(row.Cells[1].ToolTip);
					diaQryCondObj.AddType(toolTip);
					diaQryCondObj.AddEq(row.Cells[4].ToolTip);
					diaQryCondObj.AddTag(row.Cells[5].ToolTip);
					diaQryCondObj.AddName(name);
					diaQryCondObj.AddShift(sht);
				}
			}
			else
			{
				IEnumerable<DIAE_ftv2MapModel> favList = diaAM.GetFavList(base.UserID, "AM_EnPI", ddlFav.SelectedValue);
				if (DiaDbgUtil.ASRT_RETURN(1 == favList.Count()))
				{
					return;
				}
				string[] array = ((DIAE_ft)favList.FirstOrDefault()).ftl.Split(';');
				foreach (string obj in array)
				{
					int sht2 = 0;
					string[] array2 = obj.Split(':');
					if (DiaDbgUtil.ASRT_CONTINUE(4 == array2.Length))
					{
						continue;
					}
					string text3 = array2[0];
					string name2 = "";
					if ("HIER" == text3)
					{
						string hierTxtById = diaAM.GetHierTxtById(array2[2]);
						hierTxtById = hierTxtById.Replace("\\", "|");
						string egyTxtById = diaAM.GetEgyTxtById(array2[1]);
						egyTxtById = egyTxtById.Replace("\\", "|");
						name2 = $"[{hierTxtById}]+[{egyTxtById}]";
					}
					if (text3 == "FB")
					{
						DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(array2[2]), array2[3]);
						if (val2 != null)
						{
							sht2 = Convert.ToInt32(val2.Tag_It);
						}
					}
					diaQryCondObj.AddKid(array2[3]);
					diaQryCondObj.AddType(text3);
					diaQryCondObj.AddEq(array2[1]);
					diaQryCondObj.AddTag(array2[2]);
					diaQryCondObj.AddName(name2);
					diaQryCondObj.AddShift(sht2);
				}
			}
			string hisByCondition = diaAM.GetHisByCondition(diaQryCondObj);
			if (!IsValidQryStr(hisByCondition))
			{
				return;
			}
			List<DiaChartPtyObj> chartInfo = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(hisByCondition).ChartInfo;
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
				if (DiaDbgUtil.ASRT_RETURN(1 == list.Count))
				{
					return;
				}
			}
			Highcharts val3 = new Highcharts("Chart");
			Chart val4 = new Chart();
			bool selected = rblChart.Items[0].Selected;
			val4.DefaultSeriesType = (ChartTypes)(selected ? 1 : 4);
			int num2 = int.Parse(window_width.Value);
			if (num2 >= 800)
			{
				num2 = 800;
			}
			val4.Width = Number.op_Implicit(num2);
			Number? width = val4.Width;
			val4.Height = Number.op_Implicit((int)((width.HasValue ? Number.op_Implicit(width.GetValueOrDefault()) : ((double?)null)) * 0.5625).Value);
			val4.ZoomType = (ZoomTypes)2;
			val4.Animation = new Animation(true);
			val3.InitChart(val4);
			Title val5 = new Title();
			val5.Text = ((rblSrc.SelectedIndex == 0) ? hidTitle.Value : ddlFav.SelectedItem.Text);
			val3.SetTitle(val5);
			Subtitle val6 = new Subtitle();
			string arg = ((1 == chartInfo.Count) ? chartInfo[0].Name : hidComp.Value);
			val6.Text = $"({arg})";
			val3.SetSubtitle(val6);
			Legend legend = new Legend();
			val3.SetLegend(legend);
			Exporting val7 = new Exporting();
			val7.Url = "HighchartsExport.axd";
			val7.Filename = "DIAE_EnPI_Chart";
			val7.Width = val4.Width;
			val7.Enabled = false;
			val3.SetExporting(val7);
			XAxis val8 = new XAxis();
			val8.Type = (AxisTypes)2;
			val3.SetXAxis(val8);
			double? max = null;
			double? min = null;
			if (1 == num)
			{
				max = list3[0];
				min = list2[0];
			}
			else if (2 == num)
			{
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
				max = 1.2 * num3;
				if (num4 >= 0.0)
				{
					min = 0.0;
				}
			}
			else
			{
				if (3 != num)
				{
					DiaDbgUtil.ASRT(condition: false);
					return;
				}
				double num5 = double.MaxValue;
				foreach (double item5 in list2)
				{
					num5 = Math.Min(num5, item5);
				}
				min = num5;
			}
			YAxis val9 = new YAxis();
			List<Series> list5 = new List<Series>();
			if ("CALC" == ddlKind.SelectedValue)
			{
				if (ddlBline.SelectedIndex > 0)
				{
					list5.Add(_GetSerByCtag(ref max, ref min));
				}
			}
			else if (txtValue.Text.Length > 0)
			{
				_SetBaseline(val9, ref max, ref min);
			}
			if (max.HasValue)
			{
				double? num6 = max;
				val9.Max = (num6.HasValue ? new Number?(Number.op_Implicit(num6.GetValueOrDefault())) : ((Number?)null));
			}
			if (min.HasValue)
			{
				double? num6 = min;
				val9.Min = (num6.HasValue ? new Number?(Number.op_Implicit(num6.GetValueOrDefault())) : ((Number?)null));
			}
			YAxisTitle val10 = new YAxisTitle();
			val10.Text = $"{list[0]}";
			val9.Title = val10;
			List<YAxis> list6 = new List<YAxis>();
			list6.Add(val9);
			val3.SetYAxis(list6.ToArray());
			Tooltip val11 = new Tooltip();
			val11.Shared = true;
			val3.SetTooltip(val11);
			foreach (DiaChartPtyObj item6 in chartInfo)
			{
				List<object> list7 = new List<object>();
				int num7 = 0;
				string[] array = item6.Data;
				foreach (string text4 in array)
				{
					if (DiaDbgUtil.ASRT_CONTINUE(text4 != null))
					{
						num7++;
						continue;
					}
					string[] array3 = new Regex(",").Split(text4);
					if (DiaDbgUtil.ASRT_CONTINUE(2 == array3.Length))
					{
						num7++;
						continue;
					}
					if (array3[0].Trim().Length == 0)
					{
						num7++;
						continue;
					}
					double?[] array4 = new double?[2]
					{
						Convert.ToDouble(array3[0]),
						null
					};
					if (array3[1].Trim().Length > 0 && array3[1].Trim() != "null")
					{
						double value = Convert.ToDouble(array3[1]);
						value = Math.Round(value, 3);
						array4[1] = value;
					}
					list7.Add(array4);
					num7++;
				}
				Series val12 = new Series();
				val12.Name = item6.Name;
				if (2 == num)
				{
					val12.Type = (ChartTypes)1;
				}
				if (3 == num)
				{
					val12.Type = (ChartTypes)4;
				}
				PlotOptionsSeriesTooltip val13 = new PlotOptionsSeriesTooltip();
				val13.ValueSuffix = $" {item6.Un}";
				string value2 = rblPrd.SelectedItem.Value;
				if (!(value2 == "D"))
				{
					if (value2 == "M")
					{
						val13.XDateFormat = "%Y-%m";
					}
				}
				else
				{
					val13.XDateFormat = "%Y-%m-%d";
				}
				PlotOptionsSeries val14 = new PlotOptionsSeries();
				val14.Tooltip = val13;
				val12.PlotOptionsSeries = val14;
				val12.Data = new Data(list7.ToArray());
				list5.Add(val12);
			}
			val3.SetSeries(list5.ToArray());
			ltChart.Text = val3.ToHtmlString();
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

	private Series _GetSerByCtag(ref double? max, ref double? min)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		DiaQryCondObj diaQryCondObj = new DiaQryCondObj(Convert.ToDateTime(txtSt.Text), Convert.ToDateTime(txtEnd.Text + " 23:59:59"), rblPrd.SelectedValue);
		int sht = 0;
		diaQryCondObj.AddKid(base.Kid);
		diaQryCondObj.AddType("FB");
		diaQryCondObj.AddEq("0");
		diaQryCondObj.AddTag(ddlBline.SelectedValue);
		diaQryCondObj.AddName(ddlBline.SelectedItem.Text);
		DIAE_TAGMapModel val = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(ddlBline.SelectedValue), base.Kid);
		if (val != null)
		{
			sht = Convert.ToInt32(val.Tag_It);
		}
		diaQryCondObj.AddShift(sht);
		string hisByCondition = new DiaAM().GetHisByCondition(diaQryCondObj);
		if (IsValidQryStr(hisByCondition))
		{
			DiaChartPtyList diaChartPtyList = new JavaScriptSerializer().Deserialize<DiaChartPtyList>(hisByCondition);
			if (!DiaDbgUtil.ASRT_RETURN(1 == diaChartPtyList.ChartInfo.Count))
			{
				DiaChartPtyObj diaChartPtyObj = diaChartPtyList.ChartInfo[0];
				List<object> list = new List<object>();
				bool flag = false;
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
							Convert.ToDouble(array[0]),
							null
						};
						if (array[1].Trim().Length > 0 && array[1].Trim() != "null")
						{
							array2[1] = Convert.ToDouble(array[1]);
						}
						list.Add(array2);
						if (!flag)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					if (!max.HasValue || max < diaChartPtyObj.Max)
					{
						max = diaChartPtyObj.Max * 1.05;
					}
					if (!min.HasValue || min > diaChartPtyObj.Min)
					{
						min = diaChartPtyObj.Min * 0.95;
					}
				}
				Series val2 = new Series
				{
					Name = diaChartPtyObj.Name,
					Data = new Data(list.ToArray()),
					Type = (ChartTypes)1,
					Color = ColorTranslator.FromHtml("#FF0000")
				};
				PlotOptionsSeries val3 = new PlotOptionsSeries();
				val3.DashStyle = (DashStyles)6;
				val2.PlotOptionsSeries = val3;
				return val2;
			}
			return new Series();
		}
		return new Series();
	}

	private void _SetBaseline(YAxis yaxis, ref double? max, ref double? min)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		double result = 0.0;
		if (!double.TryParse(txtValue.Text, out result))
		{
			return;
		}
		List<YAxisPlotLines> list = new List<YAxisPlotLines>();
		YAxisPlotLines val = new YAxisPlotLines();
		val.Value = Number.op_Implicit(result);
		val.Color = ColorTranslator.FromHtml("#FF0000");
		val.Width = Number.op_Implicit(3);
		val.DashStyle = (DashStyles)6;
		YAxisPlotLinesLabel val2 = new YAxisPlotLinesLabel();
		val2.Text = hidInfoMsg1.Value;
		val.Label = val2;
		list.Add(val);
		yaxis.PlotLines = list.ToArray();
		if (max.HasValue || min.HasValue)
		{
			if (max.HasValue && result > max)
			{
				max = 1.05 * result;
			}
			if (min.HasValue && result < min)
			{
				min = 0.95 * result;
			}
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
}
