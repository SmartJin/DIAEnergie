using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using AjaxControlToolkit;

public abstract class DiaPageBase : Page
{
	protected const string _KEY_PWRCONSHIS_ = "AM_PwrConsHis";

	protected const string _KEY_MULTIDATAANA_ = "AM_MultipleDataAnalysis";

	protected const string _KEY_ENPI_ = "AM_EnPI";

	protected const string _KEY_EBILLANA_ = "AM_EBillAnalysis";

	protected const string _KEY_WRORKRATE = "AM_WorkRate";

	protected const string _HIERDEMAND_ = "ENUM_TYPES.DEMAND";

	protected readonly string[] _HIERTYPES_ = new string[4] { "ENUM_TYPES.EQ", "ENUM_TYPES.FB", "ENUM_TYPES.LOOP_HIER", "ENUM_TYPES.LOOP_EGY" };

	protected readonly string[] _CHARTCOLORS_ = new string[3] { "#7cb5ec", "#434348", "#90ed7d" };

	protected const int _MAX_LBL_LENGTH_ = 50;

	private DataTable _kidlist;

	private string _kid;

	private DiaAM _am = new DiaAM();

	protected DataTable KidList => _kidlist;

	protected string Kid => _kid;

	protected string UserID
	{
		get
		{
			object obj = Session["LoginUser"];
			if (obj != null)
			{
				return (string)obj;
			}
			return "";
		}
	}

	public DiaPageBase()
	{
		_InitData();
	}

	protected virtual void Page_Load(object sender, EventArgs e)
	{
		Page.Header.DataBind();
		if (base.IsPostBack)
		{
			HandlePostBack();
			return;
		}
		string obj = base.Request.QueryString["std"] ?? string.Empty;
		if ((base.Request.QueryString["usermode"] ?? string.Empty) == "ExePage")
		{
			_ = (base.Request.QueryString["exeuser"] ?? string.Empty) != "";
		}
		if (obj == "1")
		{
			if (Page.FindControl("ddlType") != null)
			{
				((DropDownList)Page.FindControl("ddlType")).Items.FindByValue("FB").Enabled = false;
			}
			if (Page.FindControl("ddlKind") != null)
			{
				((DropDownList)Page.FindControl("ddlKind")).Items.FindByValue("CALC").Enabled = false;
			}
		}
		InitPage();
	}

	protected void Page_Error(object sender, EventArgs e)
	{
		base.Server.Transfer(Path.Combine("~", "ErrorPages/GenericErrorPage.aspx"));
	}

	protected abstract void InitPage();

	protected abstract void HandlePostBack();

	private void _InitData()
	{
		_kidlist = _am.GetKidList();
		_kid = _am.GetCurrentKid();
	}

	protected void InitKidWidget(DropDownList ddl)
	{
		if (!DiaDbgUtil.ASRT_RETURN(_kidlist != null && _kidlist.Rows.Count > 0))
		{
			ddl.DataSource = _kidlist;
			ddl.DataBind();
			ddl.Items.Insert(0, new ListItem());
			ddl.SelectedValue = _kid;
		}
	}

	protected void InitFavWidget(DropDownList ddl, string key)
	{
		DataTable dataSource = DataHandlerCommon.LinqQueryToDataTable(_am.GetFavList(UserID, key).ToList());
		ddl.DataSource = dataSource;
		ddl.DataBind();
		ddl.Items.Insert(0, new ListItem());
	}

	protected void SetBtnStatus(Button btn, bool bEnable)
	{
		btn.Enabled = bEnable;
		btn.BackColor = ColorTranslator.FromHtml(bEnable ? "#3399FF" : "#808080");
	}

	protected void SetHiddenField(string target, string value)
	{
		string script = $"$('#{target}').val('{value}');";
		ScriptManager.RegisterStartupScript(this, GetType(), "", script, addScriptTags: true);
	}

	protected void ShowAlert(string note)
	{
		string script = $"alert('{note}');";
		ScriptManager.RegisterStartupScript(this, GetType(), "alert", script, addScriptTags: true);
	}

	protected void ShowConfirm(string target, string note)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var ret=confirm('{0}');", note);
		stringBuilder.AppendFormat("if(ret) $('#{0}').click();", target);
		ScriptManager.RegisterStartupScript(this, GetType(), "", stringBuilder.ToString(), addScriptTags: true);
	}

	protected void HandleGenericError(Exception ex)
	{
		base.Application.Set($"_DIAEXP_{ex.GetHashCode()}", ex);
		string format = "ErrorPages/GenericErrorPage.aspx?exno={0}";
		base.Response.Redirect(Path.Combine("~", string.Format(format, ex.GetHashCode())), endResponse: false);
	}

	protected bool IsValidQryStr(string json)
	{
		json = json.Trim();
		if (DiaDbgUtil.ASRT_RETURN(json.Length > 0))
		{
			return false;
		}
		if (DiaDbgUtil.ASRT_RETURN("{}" != json))
		{
			return false;
		}
		return true;
	}

	protected void ClearComboBox(ComboBox cb)
	{
		if (cb != null)
		{
			((ListControl)(object)cb).ClearSelection();
			((TextBox)((Control)(object)cb).FindControl("TextBox")).Text = "";
			((ListControl)(object)cb).Items.Clear();
		}
	}

	protected int GetIgnoreCaseIndex(List<string> list, string target)
	{
		return list.FindIndex((string x) => x.Equals(target, StringComparison.OrdinalIgnoreCase));
	}
}
