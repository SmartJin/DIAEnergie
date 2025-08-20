using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using clComputerBasic;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class InitialSetting : Page, IRequiresSessionState
{
	protected Label lblCountry;

	protected DropDownList ddlNation;

	protected Image imgcountry0;

	protected Image imgcountry1;

	protected Label lblTimeZone;

	protected DropDownList ddlTimeZone;

	protected Image imgtimezone0;

	protected Image imgtimezone1;

	protected Button btnSet;

	protected HiddenField hidSelect;

	protected HiddenField hidSelNation;

	protected HiddenField hidErrSet;

	protected HiddenField hidErrNation;

	protected HtmlForm form1;

	private string vConnStr = DataHandlerCommon.GetConnStr(DataHandlerCommon.GetDBType());

	private string vKid = DataHandlerDBCommon.GetDeviceID();

	private readonly AuthService _AuthService;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
		}
	}

	protected bool _DataValidation()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (ddlNation.SelectedValue == "")
		{
			stringBuilder.Append(hidSelNation.Value);
		}
		if (stringBuilder.Length > 0)
		{
			showMsg(stringBuilder.ToString());
			return false;
		}
		return true;
	}

	protected void showMsg(string AlertMessage)
	{
		Literal literal = new Literal();
		literal.Text = "<script>alert('" + AlertMessage + "')</script><br>";
		Page.Controls.Add(literal);
	}

	protected void btnSet_Click(object sender, EventArgs e)
	{
		string text = "";
		string value = hidErrNation.Value;
		string value2 = hidErrSet.Value;
		if (!_DataValidation())
		{
			return;
		}
		if (string.IsNullOrEmpty(ddlTimeZone.SelectedValue.ToString()))
		{
			showMsg("TimeZone Item" + objDefineError._NOTHING_BE_SELECTED_);
			return;
		}
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("CTY", vKid);
		obj.vl = ddlNation.SelectedValue;
		MessageModel val = DIAE_pmtSQLRepository.Modify(obj);
		if (!val.IsCompleted)
		{
			text = val.MessagesDesc;
		}
		if (text != "")
		{
			showMsg(value + text);
			return;
		}
		DIAE_pmtMapModel obj2 = DIAE_pmtSQLRepository.GetObject("SYSINIT", vKid);
		obj2.vl = "1";
		val = DIAE_pmtSQLRepository.Modify(obj2);
		if (!val.IsCompleted)
		{
			text = val.MessagesDesc;
		}
		if (text != "")
		{
			showMsg(value2 + text);
			return;
		}
		string text2 = "MainPage.aspx";
		text2 = ((!(new AuthService().GetEnable("STANDARD") == "0")) ? "Standard.aspx" : "MainPage.aspx");
		base.ClientScript.RegisterStartupScript(typeof(Page), "body", "<script>location.href='" + text2 + "'</script>");
	}

	protected void _SetItemDefaultValue()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		int pTotal = 0;
		imgcountry0.Visible = false;
		imgcountry1.Visible = false;
		IEnumerable<DIAE_cty_langMapModel> collectionby = DIAE_cty_langSQLRepository.GetCollectionby(new DIAE_cty_langQbeModel
		{
			lang = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value),
			OrderBy = "name"
		}, out pTotal);
		ddlNation.DataValueField = "code";
		ddlNation.DataTextField = "name";
		ddlNation.DataSource = collectionby;
		ddlNation.DataBind();
		ddlNation.Items.Insert(0, new ListItem(""));
		ddlNation.SelectedValue = DataHandlerDBCommon._GetPMTValue("CTY", vKid);
		imgtimezone0.Visible = false;
		imgtimezone1.Visible = false;
		ddlTimeZone.DataSource = new objTimeZone().getCollection();
		ddlTimeZone.DataBind();
		objTimeZone val = new objTimeZone();
		ddlTimeZone.SelectedValue = val.CurrentTimeZoneId;
	}
}
