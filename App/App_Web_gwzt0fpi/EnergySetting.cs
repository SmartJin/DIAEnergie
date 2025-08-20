using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

public class EnergySetting : Page, IRequiresSessionState
{
	protected HtmlInputHidden pl;

	protected Image Image2;

	protected Label langLblTitle;

	protected Label langLblEgy;

	protected Panel Panel2;

	protected Label langLblSegmentType;

	protected DropDownList ddlEType;

	protected Label langLblStartTime;

	protected DropDownList ddlTSTIME;

	protected Label Label1;

	protected DropDownList ddlTSMIN;

	protected Label langLblEndTime;

	protected DropDownList ddlTETIME;

	protected Label Label2;

	protected DropDownList ddlTEMIN;

	protected ImageButton imgAdd;

	protected ImageButton imgEdit;

	protected Label lblMessage;

	protected HiddenField hidIndex;

	protected GridView GridView1;

	protected Panel Panel6;

	protected View View2;

	protected MultiView MultiView1;

	protected HtmlForm form1;

	private static string vConnStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType(), "4");

	private string vKid = DataHandlerDBCommon.GetDeviceID();

	private static string _clientLang = "zh-tw";

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		_clientLang = HttpContext.Current.Request.Cookies["_lang"].Value;
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
		}
	}

	protected void _ClearMessage()
	{
		lblMessage.Text = "";
	}

	protected void _SetItemDefaultValue()
	{
		_ClearMessage();
		_SetInitialRow();
		for (int num = 23; num >= 0; num--)
		{
			ddlTSTIME.Items.Insert(0, new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlTETIME.Items.Insert(0, new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
		}
		for (int num2 = 59; num2 >= 0; num2--)
		{
			ddlTSMIN.Items.Insert(0, new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlTEMIN.Items.Insert(0, new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
		}
		ddlTSMIN.SelectedValue = "00";
		ddlTEMIN.SelectedValue = "00";
		ddlEType.Items.Clear();
		ddlEType.Items.Insert(0, new ListItem(DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_Peak", _clientLang), "P"));
		ddlEType.Items.Insert(1, new ListItem(DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_OffPeak", _clientLang), "V"));
		ddlEType.Items.Insert(2, new ListItem(DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_Flat", _clientLang), "N"));
		imgAdd.Visible = true;
		imgEdit.Visible = false;
	}

	protected string _DataValidationEdit(int index)
	{
		string result = "";
		string value = "2014/04/09 " + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + ":00";
		string value2 = "2014/04/09 " + ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue + ":00";
		DataTable dataTable = (DataTable)ViewState["CurrentTable"];
		if (ddlTSTIME.SelectedValue + ddlTSMIN.SelectedValue == ddlTETIME.SelectedValue + ddlTEMIN.SelectedValue)
		{
			return DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidationTimeTheSame", _clientLang);
		}
		string vNow = DateTime.Now.ToString("yyyy/MM/dd") + " ";
		string vTom = DateTime.Now.AddDays(1.0).ToString("yyyy/MM/dd") + " ";
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (ddlTEMIN.SelectedValue == "00")
		{
			text = "59";
			text2 = ((!(ddlTETIME.SelectedValue == "00")) ? (Convert.ToInt32(ddlTETIME.SelectedValue) - 1).ToString().PadLeft(2, '0') : "23");
		}
		else
		{
			text = (Convert.ToInt32(ddlTEMIN.SelectedValue) - 1).ToString().PadLeft(2, '0');
			text2 = ddlTETIME.SelectedValue;
		}
		text3 = text2 + ":" + text;
		text4 = ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue;
		DateTime vStart = Convert.ToDateTime(vNow + text4);
		if (text3 == "00:00")
		{
			vNow = vTom;
		}
		DateTime vEnd = Convert.ToDateTime(vNow + text3);
		DataTable dataTable2 = dataTable.Clone();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			if (i != index)
			{
				dataTable2.ImportRow(dataTable.Rows[i]);
			}
		}
		if (dataTable2.AsEnumerable().Where(delegate(DataRow a)
		{
			if (vStart >= Convert.ToDateTime(vNow + a.Field<string>("ESTIME")) && vStart < Convert.ToDateTime((a.Field<string>("EETIME") == "00:00") ? (vTom + a.Field<string>("EETIME")) : (vNow + a.Field<string>("EETIME"))))
			{
				return true;
			}
			return vEnd >= Convert.ToDateTime(vNow + a.Field<string>("ESTIME")) && vEnd < Convert.ToDateTime((a.Field<string>("EETIME") == "00:00") ? (vTom + a.Field<string>("EETIME")) : (vNow + a.Field<string>("EETIME")));
		}).Count() > 0)
		{
			return DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidation_Repeat", _clientLang);
		}
		if (dataTable.Select("ESTIME='" + ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue + "' and EETIME ='" + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + "'").Count() > 0)
		{
			return DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidation_Exist", _clientLang);
		}
		if (ddlTETIME.SelectedValue == "00")
		{
			value = "2014/04/10 " + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + ":00";
			if (Convert.ToDateTime(value) <= Convert.ToDateTime(value2))
			{
				return DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Time", _clientLang);
			}
		}
		else if (Convert.ToDateTime(value) <= Convert.ToDateTime(value2))
		{
			return DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Time", _clientLang);
		}
		return result;
	}

	protected bool _DataValidation(out string vError)
	{
		bool result = true;
		vError = "";
		new StringBuilder();
		string value = "2014/04/09 " + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + ":00";
		string value2 = "2014/04/09 " + ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue + ":00";
		DataTable dataTable = (DataTable)ViewState["CurrentTable"];
		if (ddlTSTIME.SelectedValue + ddlTSMIN.SelectedValue == ddlTETIME.SelectedValue + ddlTEMIN.SelectedValue)
		{
			result = false;
			vError = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidationTimeTheSame", _clientLang);
			return false;
		}
		string vNow = DateTime.Now.ToString("yyyy/MM/dd") + " ";
		string vTom = DateTime.Now.AddDays(1.0).ToString("yyyy/MM/dd") + " ";
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (ddlTEMIN.SelectedValue == "00")
		{
			text = "59";
			text2 = ((!(ddlTETIME.SelectedValue == "00")) ? (Convert.ToInt32(ddlTETIME.SelectedValue) - 1).ToString().PadLeft(2, '0') : "23");
		}
		else
		{
			text = (Convert.ToInt32(ddlTEMIN.SelectedValue) - 1).ToString().PadLeft(2, '0');
			text2 = ddlTETIME.SelectedValue;
		}
		text3 = text2 + ":" + text;
		text4 = ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue;
		DateTime vStart = Convert.ToDateTime(vNow + text4);
		if (text3 == "00:00")
		{
			vNow = vTom;
		}
		DateTime vEnd = Convert.ToDateTime(vNow + text3);
		if (dataTable.AsEnumerable().Where(delegate(DataRow a)
		{
			if (vStart >= Convert.ToDateTime(vNow + a.Field<string>("ESTIME")) && vStart < Convert.ToDateTime((a.Field<string>("EETIME") == "00:00") ? (vTom + a.Field<string>("EETIME")) : (vNow + a.Field<string>("EETIME"))))
			{
				return true;
			}
			return vEnd >= Convert.ToDateTime(vNow + a.Field<string>("ESTIME")) && vEnd < Convert.ToDateTime((a.Field<string>("EETIME") == "00:00") ? (vTom + a.Field<string>("EETIME")) : (vNow + a.Field<string>("EETIME")));
		}).Count() > 0)
		{
			result = false;
			vError = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidation_Repeat", _clientLang);
			return false;
		}
		if (dataTable.Select("ESTIME='" + ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue + "' and EETIME ='" + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + "'").Count() > 0)
		{
			result = false;
			vError = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "DataValidation_Exist", _clientLang);
			return false;
		}
		if (ddlTETIME.SelectedValue == "00")
		{
			value = "2014/04/10 " + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue + ":00";
			if (Convert.ToDateTime(value) <= Convert.ToDateTime(value2))
			{
				result = false;
				vError = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Time", _clientLang);
				return false;
			}
		}
		else if (Convert.ToDateTime(value) <= Convert.ToDateTime(value2))
		{
			result = false;
			vError = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Time", _clientLang);
			return false;
		}
		return result;
	}

	private void _AddNewRowToGrid()
	{
		if (ViewState["CurrentTable"] != null)
		{
			DataTable dataTable = (DataTable)ViewState["CurrentTable"];
			DataRow dataRow = null;
			dataRow = dataTable.NewRow();
			dataRow["ETYPE"] = ddlEType.SelectedItem.Text;
			dataRow["ESTIME"] = ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue;
			dataRow["EETIME"] = ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue;
			dataRow["ETYPEID"] = ddlEType.SelectedValue;
			dataTable.Rows.Add(dataRow);
			ViewState["CurrentTable"] = dataTable;
			GridView1.DataSource = dataTable;
			GridView1.DataBind();
		}
		else
		{
			base.Response.Write("ViewState is null");
		}
	}

	protected void _showMsg(string AlertMessage)
	{
		base.ClientScript.RegisterStartupScript(GetType(), "AMge", "alert('" + AlertMessage + "');", addScriptTags: true);
	}

	private void _SetInitialRow()
	{
		GridView1.Columns[0].HeaderText = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "langLblSegmentType", _clientLang);
		GridView1.Columns[1].HeaderText = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "langLblStartTime", _clientLang);
		GridView1.Columns[2].HeaderText = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "langLblEndTime", _clientLang);
		GridView1.Columns[3].HeaderText = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "langLblDelete", _clientLang);
		GridView1.Columns[4].HeaderText = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "langLblEdit", _clientLang);
		GridView1.Columns[3].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		GridView1.Columns[4].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		DataTable dataTable = new DataTable();
		DataRow dataRow = null;
		dataTable.Columns.Add(new DataColumn("ETYPE", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ESTIME", typeof(string)));
		dataTable.Columns.Add(new DataColumn("EETIME", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ETYPEID", typeof(string)));
		string text = DataHandlerDBCommon._GetPMTValue("ES", vKid);
		if (text.Length > 0)
		{
			string[] array = text.Split(';');
			if (array.Length != 0)
			{
				string text2 = "";
				for (int i = 0; i <= array.Length - 1; i++)
				{
					if (array[i] != "" && array[i].Split('~').Length >= 1)
					{
						string text3 = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_Peak", _clientLang);
						string text4 = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_OffPeak", _clientLang);
						string text5 = DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "_SetInitialRow_Flat", _clientLang);
						text2 = ((array[i].Split('~')[0] == "P") ? text3 : ((array[i].Split('~')[0] == "V") ? text4 : ((array[i].Split('~')[0] == "N") ? text5 : "")));
						dataRow = dataTable.NewRow();
						dataRow["ETYPE"] = ((array[i].Split('~').Length != 0) ? text2 : "");
						dataRow["ESTIME"] = ((array[i].Split('~').Length > 1) ? array[i].Split('~')[1] : "");
						dataRow["EETIME"] = ((array[i].Split('~').Length > 2) ? array[i].Split('~')[2] : "");
						dataRow["ETYPEID"] = ((array[i].Split('~').Length != 0) ? array[i].Split('~')[0] : "");
						dataTable.Rows.Add(dataRow);
					}
				}
			}
		}
		ViewState["CurrentTable"] = dataTable;
		GridView1.DataSource = dataTable;
		GridView1.DataBind();
	}

	protected void btnSet_Click(object sender, EventArgs e)
	{
		string text = ddlEType.SelectedValue + "~" + ddlTSTIME.SelectedValue + ":" + ddlTSMIN.SelectedValue + "~" + ddlTETIME.SelectedValue + ":" + ddlTEMIN.SelectedValue;
		string text2 = "";
		string text3 = "";
		string vError = "";
		new DataTable();
		if (_DataValidation(out vError))
		{
			DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("ES", vKid);
			text3 = ((!(val.vl != "")) ? text : (val.vl + ";" + text));
			val.vl = text3;
			MessageModel obj = DIAE_pmtSQLRepository.Modify(val);
			if (obj.IsCompleted)
			{
				_AddNewRowToGrid();
			}
			text2 = ((!obj.IsCompleted) ? DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Fail", _clientLang) : DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Success", _clientLang));
		}
		else
		{
			text2 = vError;
		}
		_showMsg(text2);
	}

	protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		string text2 = "";
		if (ViewState["CurrentTable"] == null)
		{
			return;
		}
		dataTable = (DataTable)ViewState["CurrentTable"];
		int index = Convert.ToInt32(e.RowIndex);
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Remove(dataTable.Rows[index]);
			ViewState["CurrentTable"] = dataTable;
			GridView1.DataSource = dataTable;
			GridView1.DataBind();
			for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
			{
				text = ((i != 0) ? (text + ";" + dataTable.Rows[i]["ETYPEID"].ToString() + "~" + dataTable.Rows[i]["ESTIME"].ToString() + "~" + dataTable.Rows[i]["EETIME"].ToString()) : (dataTable.Rows[i]["ETYPEID"].ToString() + "~" + dataTable.Rows[i]["ESTIME"].ToString() + "~" + dataTable.Rows[i]["EETIME"].ToString()));
			}
			DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("ES", vKid);
			obj.vl = text;
			text2 = ((!DIAE_pmtSQLRepository.Modify(obj).IsCompleted) ? DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "RowDeleting_Fail", _clientLang) : DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "RowDeleting_Success", _clientLang));
			_showMsg(text2);
		}
	}

	protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		if (e.CommandName == "EditRow")
		{
			DataTable obj = (DataTable)ViewState["CurrentTable"];
			int index = Convert.ToInt32(e.CommandArgument);
			DataRow dataRow = obj.Rows[index];
			ddlEType.SelectedValue = dataRow[3].ToString();
			ddlTSTIME.SelectedValue = dataRow[1].ToString().Split(':')[0];
			ddlTSMIN.SelectedValue = dataRow[1].ToString().Split(':')[1];
			ddlTETIME.SelectedValue = dataRow[2].ToString().Split(':')[0];
			ddlTEMIN.SelectedValue = dataRow[2].ToString().Split(':')[1];
			hidIndex.Value = index.ToString();
			imgAdd.Visible = false;
			imgEdit.Visible = true;
		}
	}

	protected void btnEdit_Click(object sender, ImageClickEventArgs e)
	{
		DataTable dataTable = (DataTable)ViewState["CurrentTable"];
		int num = Convert.ToInt32(hidIndex.Value);
		string text = _DataValidationEdit(num);
		if (text == "")
		{
			if (dataTable.Rows.Count > 0)
			{
				string text2 = "";
				string format = "{0}~{1}~{2}";
				string format2 = "{0}:{1}";
				string text3 = "";
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (i == 0)
					{
						if (num == i)
						{
							dataTable.Rows[i]["ETYPEID"] = ddlEType.SelectedValue;
							dataTable.Rows[i]["ESTIME"] = string.Format(format2, ddlTSTIME.SelectedValue, ddlTSMIN.SelectedValue);
							dataTable.Rows[i]["EETIME"] = string.Format(format2, ddlTETIME.SelectedValue, ddlTEMIN.SelectedValue);
							text2 += string.Format(format, ddlEType.SelectedValue, string.Format(format2, ddlTSTIME.SelectedValue, ddlTSMIN.SelectedValue), string.Format(format2, ddlTETIME.SelectedValue, ddlTEMIN.SelectedValue));
						}
						else
						{
							text2 += string.Format(format, dataTable.Rows[i]["ETYPEID"].ToString(), dataTable.Rows[i]["ESTIME"].ToString(), dataTable.Rows[i]["EETIME"].ToString());
						}
					}
					else if (num == i)
					{
						dataTable.Rows[i]["ETYPEID"] = ddlEType.SelectedValue;
						dataTable.Rows[i]["ESTIME"] = string.Format(format2, ddlTSTIME.SelectedValue, ddlTSMIN.SelectedValue);
						dataTable.Rows[i]["EETIME"] = string.Format(format2, ddlTETIME.SelectedValue, ddlTEMIN.SelectedValue);
						text2 = text2 + ";" + string.Format(format, ddlEType.SelectedValue, string.Format(format2, ddlTSTIME.SelectedValue, ddlTSMIN.SelectedValue), string.Format(format2, ddlTETIME.SelectedValue, ddlTEMIN.SelectedValue));
					}
					else
					{
						text2 = text2 + ";" + string.Format(format, dataTable.Rows[i]["ETYPEID"].ToString(), dataTable.Rows[i]["ESTIME"].ToString(), dataTable.Rows[i]["EETIME"].ToString());
					}
				}
				DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("ES", vKid);
				obj.vl = text2;
				MessageModel obj2 = DIAE_pmtSQLRepository.Modify(obj);
				if (obj2.IsCompleted)
				{
					ViewState["CurrentTable"] = dataTable;
					GridView1.DataSource = dataTable;
					GridView1.DataBind();
				}
				text3 = ((!obj2.IsCompleted) ? DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnEdit_Click_Fail", _clientLang) : DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnEdit_Click_Success", _clientLang));
				_showMsg(text3);
				imgAdd.Visible = true;
				imgEdit.Visible = false;
			}
			_showMsg(DataHandlerCommon._GetXMLNode("EnergySetting.aspx.xml", "btnSet_Click_Success", _clientLang));
		}
		else
		{
			_showMsg(text);
		}
	}
}
