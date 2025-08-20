using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Helpers;
using System.Web.Profile;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using ASP;
using DiaConst;
using Lib.Domain;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using Newtonsoft.Json;

public class Standard : Page, IRequiresSessionState
{
	public class StandardTemplateIDModel
	{
		public string pgid;

		public string templateName;
	}

	public enum ScriptType
	{
		SUM,
		MUL
	}

	public class udModel
	{
		public string hid = "";

		public string eid = "";

		public List<string> eids = new List<string>();

		public string tid = "";

		public List<string> tids = new List<string>();

		public string tagType = "";

		public List<string> tagTypes = new List<string>();

		public string text = "";

		public string inputValue = "";

		public bool changeColor;

		public string serI = "";

		public string serII = "";

		public string unit = "";

		public int targetValue;

		public string targetPgid = "";

		public bool alarm;

		public string imgSrc = "";
	}

	public class resDataModel
	{
		public SoruceModel src = new SoruceModel();

		public List<DIAE_cty_langMapModel> countries = new List<DIAE_cty_langMapModel>();
	}

	public class SoruceModel
	{
		public bool isNew = true;

		public bool isUserdesign;

		public SettingModel settingData = new SettingModel();

		public OverviewModel overviewData = new OverviewModel();

		public ConsumeModel consumeData = new ConsumeModel();

		public AlarmModel alarmData = new AlarmModel();

		public TrendModel trendData = new TrendModel();

		public NoteModel noteData = new NoteModel();

		public List<buttonModel> buttonDatas = new List<buttonModel>();
	}

	public class ConsumeModel
	{
		public class ConsumeComponentModel
		{
			public ConsumeMSCCModel MSCC = new ConsumeMSCCModel();

			public ConsumeMultiBLineModel MultiBLine = new ConsumeMultiBLineModel();
		}

		public class ConsumeMultiBLineModel
		{
			public string unit = "";

			public energyitem energyitem = new energyitem();

			public List<tagModel> tags = new List<tagModel>();
		}

		public class ConsumeMSCCModel
		{
			public string unit = "";

			public energyitem energyitem = new energyitem();

			public List<gpModel> groups = new List<gpModel>();
		}

		public class gpModel
		{
			public int groupid;

			public string groupname = "";
		}

		public class energyitem
		{
			public string title = "";

			public string titleId = "";

			public string titleHid = "";

			public string id = "";

			public string hid = "";
		}

		public int pgid;

		public TitleModel pageTitle = new TitleModel();

		public ConsumeComponentModel components = new ConsumeComponentModel();
	}

	public class CreateGroupModel
	{
		public List<groupModel> groups = new List<groupModel>();
	}

	public class groupModel
	{
		public string groupname = "";

		public List<tagModel> tags = new List<tagModel>();
	}

	public class NoteModel
	{
		public int pgid;

		public TitleModel pageTitle = new TitleModel();

		public picModel picCom = new picModel();
	}

	public class picModel
	{
		public string id = "";

		public string hid = "";

		public string imgSrc = "";
	}

	public class SettingModel
	{
		public string projectName = "";

		public bool isCreateHierarchy = true;

		public bool setMainPage = true;

		public string hierarchyName = "";

		public short hierarchyId;

		public short targetHierarchyId;

		public string aspectRatio = "";

		public string pageSize = "";

		public WeatherModel weather = new WeatherModel();
	}

	public class WeatherModel
	{
		public string id = "";

		public string name = "";

		public string code = "";
	}

	public class buttonModel
	{
		public string btnType = "";

		public string targetPgid = "";

		public string hid = "";

		public string pageType = "";
	}

	public class stdPageModel
	{
		public DIAE_pgMapModel page = new DIAE_pgMapModel();

		public List<DIAE_udMapModel> userDesigns = new List<DIAE_udMapModel>();
	}

	public class OverviewModel
	{
		public class CostModel
		{
			public string id = "";

			public string title = "";

			public string unitName = "";

			public double avgUnitCost;
		}

		public class EmissionModel
		{
			public string title = "";

			public string unitName = "";

			public double coefficient;
		}

		public class componentsModel
		{
			public gaugeModel gauge = new gaugeModel();

			public MSCCModel MSCC = new MSCCModel();

			public textModel text = new textModel();
		}

		public class energyInfoModel
		{
			public List<tagModel> tags = new List<tagModel>();

			public TitleModel title = new TitleModel();

			public TitleModel dayName = new TitleModel();

			public TitleModel dayUnit = new TitleModel();

			public TitleModel monthName = new TitleModel();

			public TitleModel monthUnit = new TitleModel();

			public TitleModel yearName = new TitleModel();

			public TitleModel yearUnit = new TitleModel();
		}

		public class textModel
		{
			public tagModel tag = new tagModel();
		}

		public class gaugeModel
		{
			public TitleModel title = new TitleModel();

			public int alarmValue;

			public string hid = "";

			public string id = "";

			public tagModel tag = new tagModel();
		}

		public class MSCCModel
		{
			public string unit = "";

			public energyModel energyClass = new energyModel();

			public energyModel energyCompare = new energyModel();

			public List<tagModel> tags = new List<tagModel>();
		}

		public class energyModel
		{
			public string title = "";

			public string titleId = "";

			public string titleHid = "";

			public string id = "";

			public string hid = "";
		}

		public int pgid;

		public int targetValue;

		public TitleModel pageTitle = new TitleModel();

		public componentsModel components = new componentsModel();

		public energyInfoModel energyInfo = new energyInfoModel();

		public CostModel cost = new CostModel();

		public EmissionModel emission = new EmissionModel();
	}

	public class AlarmModel
	{
		public int pgid;

		public TitleModel pageTitle = new TitleModel();

		public bool alarm;

		public string serI = "";

		public string serII = "";

		public List<string> csdTitleHids = new List<string>();

		public List<string> csdHids = new List<string>();

		public List<AlarmComponentModel> components = new List<AlarmComponentModel>();
	}

	public class TrendModel
	{
		public int pgid;

		public TitleModel pageTitle = new TitleModel();

		public string serI = "";

		public string serII = "";

		public string unit = "";

		public TitleModel cmdTitle = new TitleModel();

		public string cmdHid = "";

		public List<string> csdTitleHids = new List<string>();

		public List<string> csdHids = new List<string>();

		public List<TrendComponentModel> components = new List<TrendComponentModel>();
	}

	public class TitleModel
	{
		public string id = "";

		public string hid = "";

		public string value = "";
	}

	public class AlarmComponentModel
	{
		public TitleModel title = new TitleModel();

		public tagModel tag = new tagModel();
	}

	public class TrendComponentModel
	{
		public TitleModel title = new TitleModel();

		public tagModel tag = new tagModel();
	}

	public class tagModel
	{
		public string id = "";

		public string hid = "";

		public string type = "";

		public string title = "";

		public int eid;

		public int tid;

		public string tname = "";

		public string name = "";

		public string unit = "";

		public int hier_id;
	}

	public class stdGroupModel
	{
		public string tid = "";

		public string hl = "";

		public string udtp = "";

		public string html = "";

		public string maphtml = "";

		public string cm = "";
	}

	public class stdColorModel
	{
		public IList<string> dataclrs = new List<string>();
	}

	private static string vDBType = DaoConst.dbType;

	private static string vConnStr = DaoConst.ConnString;

	private static string DefaultFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Standard\\Template\\";

	private static string AlarmPageTemplatePath = DefaultFilePath + "AlarmTemplate";

	private static string OverviewPageTemplatePath = DefaultFilePath + "OverviewTemplate";

	private static string TrendPageTemplatePath = DefaultFilePath + "TrendTemplate";

	private static string NotePageTemplatePath = DefaultFilePath + "NoteTemplate";

	private static string ConsumePageTemplatePath = DefaultFilePath + "ConsumeTemplate";

	private static string SourcePath = "C:\\DIAEnergieDCS\\UploadFile\\Source.json";

	private static string ConsumeMSCCGroupTemplatePath = DefaultFilePath + "ConsumeGroupTemplate";

	private static string ColorTemplatePath = DefaultFilePath + "ColorTemplate";

	private static string cmdColorTemplatePath = DefaultFilePath + "cmdColorTemplate";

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

	protected void Page_Load(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty((string)Session["LoginUser"]))
		{
			base.Response.Redirect("Login.aspx");
		}
		if ((from a in DIAE_privgrpSQLRepository.GetMultiObject_FuncByUser(DIAE_usSQLRepository.GetObject(DataHandlerCommon.tokenToUser(base.Request.Cookies["token"].Value)).uid)
			where a.func_id == 54 && a.lev_id != 3
			select a).FirstOrDefault() == null || 1 == 0)
		{
			throw new Exception(DaoConst.noAuthority);
		}
		if (base.IsPostBack)
		{
			AntiForgery.Validate();
		}
		if (!Directory.Exists(DefaultFilePath))
		{
			Directory.CreateDirectory(DefaultFilePath);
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

	[WebMethod]
	public static string PostImg(string filePath)
	{
		return GetHtmlId() + filePath;
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static string GetHtmlIdAPI()
	{
		return GetHtmlId();
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static DIAE_udMapModel GetUD()
	{
		string kidValue = DaoConst.KidValue;
		return DIAE_udSQLRepository.GetObject("13130", kidValue);
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static string GetKID()
	{
		return DaoConst.KidValue;
	}

	[WebMethod]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static string OutputUD(List<StandardTemplateIDModel> STDatas)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		try
		{
			foreach (StandardTemplateIDModel STData in STDatas)
			{
				stdPageModel stdPageModel = new stdPageModel();
				stdPageModel.page = DIAE_pgSQLRepository.GetObject(Convert.ToInt16(STData.pgid), DaoConst.KidValue);
				DIAE_udQbeModel val = new DIAE_udQbeModel();
				val.pgid = Convert.ToInt16(STData.pgid);
				stdPageModel.userDesigns = DIAE_udSQLRepository.GetCollectionby(val, out var _).ToList();
				File.WriteAllText(DefaultFilePath + STData.templateName + ".json", JsonConvert.SerializeObject((object)stdPageModel, (Formatting)1));
			}
			return "success";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	[WebMethod]
	[ApiBasicAuthenticationFilter(54, 1)]
	public static string ModifyUD(List<udModel> udSrcs)
	{
		try
		{
			string kidValue = DaoConst.KidValue;
			foreach (udModel udSrc in udSrcs)
			{
				DIAE_udMapModel val = DIAE_udSQLRepository.GetObject(udSrc.hid, kidValue);
				if (val != null)
				{
					if (modifyUDModel(val, udSrc) == "success")
					{
						DIAE_udSQLRepository.Modify(val);
					}
					continue;
				}
				return "not find ud";
			}
			return "success";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	[WebMethod]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static SoruceModel CheckSrcData(SoruceModel stdData)
	{
		validateSrcData(stdData);
		return stdData;
	}

	[WebMethod]
	[ApiBasicAuthenticationFilter(54, 2)]
	public static resDataModel GetSrcData(string lang)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		resDataModel resDataModel = new resDataModel();
		string path = DefaultFilePath + "Source_" + lang + ".json";
		if (File.Exists(SourcePath))
		{
			try
			{
				resDataModel.src = JsonConvert.DeserializeObject<SoruceModel>(File.ReadAllText(SourcePath));
				resDataModel.src.isNew = false;
			}
			catch (Exception)
			{
				resDataModel.src = JsonConvert.DeserializeObject<SoruceModel>(File.ReadAllText(path));
				resDataModel.src.isNew = true;
			}
		}
		else if (File.Exists(path))
		{
			resDataModel.src = JsonConvert.DeserializeObject<SoruceModel>(File.ReadAllText(path));
			resDataModel.src.isNew = true;
		}
		DIAE_cty_langQbeModel val = new DIAE_cty_langQbeModel();
		val.lang = lang;
		((GenericQbeModel)val).OrderBy = "code";
		int pTotal = 0;
		resDataModel.countries = DIAE_cty_langSQLRepository.GetCollectionby(val, out pTotal).ToList();
		return resDataModel;
	}

	private static bool validateSrcData(SoruceModel src)
	{
		OverviewModel overviewData = src.overviewData;
		if (overviewData.components.gauge.tag.tid > 0)
		{
			checkTag(ref overviewData.components.gauge.tag);
		}
		if (overviewData.components.text.tag.tid > 0)
		{
			checkTag(ref overviewData.components.text.tag);
		}
		checkTags(overviewData.components.MSCC.tags);
		checkTags(overviewData.energyInfo.tags);
		checkAlarm(ref src.alarmData);
		checkTrend(ref src.trendData);
		ConsumeModel consume = src.consumeData;
		return checkConsume(ref consume);
	}

	private static bool checkConsume(ref ConsumeModel consume)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		bool flag = true;
		flag = checkTags(consume.components.MultiBLine.tags.Where((tagModel t) => t.type.ToUpper() == "TAG").ToList());
		IEnumerable<tagModel> enumerable = consume.components.MultiBLine.tags.Where((tagModel t) => t.type.ToUpper() == "FAC");
		List<tagModel> list = new List<tagModel>();
		foreach (tagModel item in enumerable)
		{
			if (DIAE_biiSQLRepository.GetCollectionsBy(new DIAE_biiQbeModel
			{
				bii_id = item.eid,
				bii_type = item.tid
			}).ToList().Count() == 0)
			{
				list.Add(item);
				flag = false;
			}
		}
		foreach (tagModel item2 in list)
		{
			consume.components.MultiBLine.tags.Remove(item2);
		}
		List<ConsumeModel.gpModel> groups = consume.components.MSCC.groups;
		List<ConsumeModel.gpModel> list2 = new List<ConsumeModel.gpModel>();
		foreach (ConsumeModel.gpModel item3 in groups)
		{
			if (DIAE_udgroupSQLRepository.GetCollectionby(new DIAE_udgroupQbeModel
			{
				groupid = item3.groupid
			}).ToList().Count() == 0)
			{
				list2.Add(item3);
			}
		}
		foreach (ConsumeModel.gpModel item4 in list2)
		{
			groups.Remove(item4);
		}
		return flag;
	}

	private static bool checkAlarm(ref AlarmModel alarm)
	{
		bool flag = true;
		List<AlarmComponentModel> list = new List<AlarmComponentModel>();
		foreach (AlarmComponentModel component in alarm.components)
		{
			if (!checkTag(ref component.tag))
			{
				list.Add(component);
				if (flag)
				{
					flag = false;
				}
			}
		}
		foreach (AlarmComponentModel item in list)
		{
			alarm.components.Remove(item);
		}
		return flag;
	}

	private static bool checkTrend(ref TrendModel trend)
	{
		bool flag = true;
		List<TrendComponentModel> list = new List<TrendComponentModel>();
		foreach (TrendComponentModel component in trend.components)
		{
			if (!checkTag(ref component.tag))
			{
				list.Add(component);
				if (flag)
				{
					flag = false;
				}
			}
		}
		foreach (TrendComponentModel item in list)
		{
			trend.components.Remove(item);
		}
		return flag;
	}

	private static bool checkTag(ref tagModel tag)
	{
		DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(tag.tid, DaoConst.KidValue);
		if (tagObject != null && !(tagObject.del == "1"))
		{
			return true;
		}
		tag = new tagModel();
		return false;
	}

	private static bool checkTags(List<tagModel> tags)
	{
		int count = tags.Count;
		bool flag = true;
		List<tagModel> list = new List<tagModel>();
		for (int i = 0; i < count; i++)
		{
			DIAE_shifttagMapModel tagObject = DIAE_tagSQLRepository.GetTagObject(tags[i].tid, DaoConst.KidValue);
			if (tagObject == null || tagObject.del == "1")
			{
				list.Add(tags[i]);
				if (flag)
				{
					flag = false;
				}
			}
		}
		foreach (tagModel item in list)
		{
			tags.Remove(item);
		}
		return flag;
	}

	[WebMethod]
	[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
	public static MessageModel CreateScriptAPI()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new MessageModel();
	}

	public static MessageModel SaveScriptIdToPmt(string scriptId, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = false
		};
		try
		{
			if (DIAE_pmtSQLRepository.GetObject(name, DaoConst.KidValue) == null)
			{
				val = DIAE_pmtSQLRepository.Create(new DIAE_pmtMapModel
				{
					kid = DaoConst.KidValue,
					pnm = "script_sum_id",
					cm = "standard use",
					vl = scriptId
				});
			}
			val.IsCompleted = true;
		}
		catch (Exception ex)
		{
			val.MessagesDesc = ex.Message;
			val.IsCompleted = false;
		}
		return val;
	}

	[WebMethod]
	public static string ModifySDTest(SoruceModel stdData)
	{
		try
		{
			return stdData.noteData.picCom.imgSrc;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	[WebMethod]
	[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
	[ApiBasicAuthenticationFilter(54, 1)]
	public static IEnumerable<MessageModel> CreateGrps(CreateGroupModel grpData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		IList<MessageModel> list = new List<MessageModel>();
		MessageModel val = new MessageModel();
		stdColorModel stdColorModel = new stdColorModel();
		stdColorModel = JsonConvert.DeserializeObject<stdColorModel>(File.ReadAllText(ColorTemplatePath + ".json"));
		stdGroupModel stdGroupModel = new stdGroupModel();
		stdGroupModel = JsonConvert.DeserializeObject<stdGroupModel>(File.ReadAllText(ConsumeMSCCGroupTemplatePath + ".json"));
		foreach (groupModel group in grpData.groups)
		{
			DIAE_udgroupMultiModel val2 = new DIAE_udgroupMultiModel();
			DIAE_udgroupMapModel val3 = new DIAE_udgroupMapModel();
			IList<DIAE_udgroupdetailMapModel> list2 = new List<DIAE_udgroupdetailMapModel>();
			DIAE_udgroupdetailMapModel val4 = new DIAE_udgroupdetailMapModel();
			val3.groupname = group.groupname;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			List<string> list3 = new List<string>();
			int num = 0;
			foreach (tagModel tag in group.tags)
			{
				text = ((!(tag.type != "Ipt")) ? (text + ((text == "") ? tag.tname.ToString() : (";" + tag.tname.ToString()))) : (text + ((text == "") ? tag.tid.ToString() : (";" + tag.tid))));
				text2 = ((!(tag.type != "Ipt")) ? (text2 + ((text2 == "") ? tag.tid.ToString() : (";" + tag.tid))) : (text2 + ((text2 == "") ? tag.eid.ToString() : (";" + tag.eid))));
				text4 += ((text4 == "") ? tag.unit.ToString() : (";" + tag.unit.ToString()));
				text3 += ((text3 == "") ? tag.type.ToString() : (";" + tag.type.ToString()));
				list3.Add(stdColorModel.dataclrs.ToArray()[num]);
				num++;
			}
			ChartMultiSeriesCurChartPropertyModel val5 = DataHandlerCommon.ConvertToJsonObject<ChartMultiSeriesCurChartPropertyModel>(stdGroupModel.html);
			val5.dataclrs = list3;
			val5.unit = text4.Split(';');
			val4.tid = text;
			val4.hl = text2;
			val4.udtp = text3;
			val4.html = DataHandlerCommon.ConvertToJsonString(val5);
			val4.maphtml = stdGroupModel.maphtml;
			val4.cm = stdGroupModel.cm;
			list2.Add(val4);
			val2.DIAE_udgroupMap = val3;
			val2.DIAE_udgroupdetailMaps = list2;
			val = DIAE_udgroupSQLRepository.Create(val2);
			MessageModel obj = val;
			obj.MessagesDesc = obj.MessagesDesc + ";" + group.groupname;
			list.Add(val);
		}
		return list;
	}

	[WebMethod]
	[ApiBasicAuthenticationFilter(54, 1)]
	public static MessageModel CreateSD(SoruceModel stdData)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_00f8: Expected O, but got Unknown
		//IL_14d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Expected O, but got Unknown
		//IL_1667: Unknown result type (might be due to invalid IL or missing references)
		//IL_166c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1679: Unknown result type (might be due to invalid IL or missing references)
		//IL_1689: Expected O, but got Unknown
		//IL_2354: Unknown result type (might be due to invalid IL or missing references)
		//IL_235b: Expected O, but got Unknown
		validateSrcData(stdData);
		new List<udModel>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		string seq = DataHandlerDBCommon.GetSeq("DIAE_UD_STD_SEQ", "DIAE_Seq_Create", DataHandlerCommon.GetDBType());
		MessageModel val = new MessageModel();
		try
		{
			string kidValue = DaoConst.KidValue;
			string text = "1";
			SettingModel settingData = stdData.settingData;
			stdColorModel stdColorModel = new stdColorModel();
			stdColorModel = JsonConvert.DeserializeObject<stdColorModel>(File.ReadAllText(ColorTemplatePath + ".json"));
			DIAE_hierarchyMultiModel pInstance = new DIAE_hierarchyMultiModel
			{
				DIAE_ecchiermapMaps = new List<DIAE_ecchiermapMapModel>(),
				DIAE_hierarchyMap = new DIAE_hierarchyMapModel
				{
					kid = kidValue,
					name = settingData.hierarchyName,
					parent = settingData.targetHierarchyId,
					fp_id = 0,
					cr_id = 0,
					descr = "標準模版",
					ts = DateTime.Now,
					id_cld = 1,
					contract = 1000.0,
					dmdctrl_en = "N"
				}
			};
			text = settingData.targetHierarchyId.ToString();
			if (settingData.isCreateHierarchy)
			{
				val = DIAE_hierarchySQLRepository.Create(pInstance);
				if (!val.IsCompleted)
				{
					throw new Exception("create hierarchy fail, " + val.MessagesDesc);
				}
				text = val.MessagesDesc;
			}
			AlarmModel alarmData = stdData.alarmData;
			string serI = alarmData.serI;
			string serII = alarmData.serII;
			stdPageModel stdPageModel = new stdPageModel();
			stdPageModel = JsonConvert.DeserializeObject<stdPageModel>(File.ReadAllText(AlarmPageTemplatePath + settingData.pageSize + ".json"));
			List<DIAE_udMapModel> userDesigns = stdPageModel.userDesigns;
			string error = "";
			alarmData.pgid = CreatePage(stdPageModel.page, ((settingData.projectName != "") ? (settingData.projectName + "_") : "") + "STD_" + alarmData.pageTitle.value + "_" + seq, text, out error);
			num = Convert.ToInt16(alarmData.pgid);
			if (!string.IsNullOrEmpty(error))
			{
				val.IsCompleted = false;
				val.MessagesDesc = "create AlarmPage error:" + error;
				return val;
			}
			DIAE_udMapModel obj = userDesigns.Where((DIAE_udMapModel u) => u.hid == alarmData.pageTitle.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + alarmData.pageTitle.id);
			obj.hid = "resize_" + GetHtmlId();
			modifyUDModel(obj, new udModel
			{
				text = WebUtility.HtmlEncode(alarmData.pageTitle.value),
				tagType = "TEXT"
			});
			obj.pgid = num;
			val = DIAE_udSQLRepository.Create(obj);
			alarmData.csdTitleHids.Clear();
			alarmData.csdHids.Clear();
			int num6 = 0;
			TrendModel trendData;
			OverviewModel overviewData;
			OverviewModel.MSCCModel msccCom;
			OverviewModel.gaugeModel gaugeCom;
			NoteModel noteData;
			picModel picCom;
			ConsumeModel consumeData;
			ConsumeModel.ConsumeMultiBLineModel consumeMultiBLineCom;
			ConsumeModel.ConsumeMSCCModel consumeMSCCCom;
			string[] targetBtnIDs;
			while (true)
			{
				if (num6 < alarmData.components.Count)
				{
					AlarmComponentModel a = alarmData.components[num6];
					alarmData.csdTitleHids.Add("resize_" + GetHtmlId());
					alarmData.csdHids.Add("resize_" + GetHtmlId());
					DIAE_udMapModel obj2 = userDesigns.Where((DIAE_udMapModel u) => u.hid == a.title.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + a.title.id);
					obj2.hid = alarmData.csdTitleHids[num6];
					obj2.pgid = num;
					modifyUDModel(obj2, new udModel
					{
						text = WebUtility.HtmlEncode(a.title.value),
						tagType = "TEXT"
					});
					val = DIAE_udSQLRepository.Create(obj2);
					DIAE_udMapModel val2 = userDesigns.Where((DIAE_udMapModel u) => u.hid == a.tag.id).SingleOrDefault();
					if (obj2 != null)
					{
						val2.pgid = num;
						val2.hid = alarmData.csdHids[num6];
						udModel src = new udModel
						{
							tid = a.tag.tid.ToString(),
							eid = a.tag.eid.ToString(),
							tagType = a.tag.type,
							alarm = alarmData.alarm,
							serI = serI,
							serII = serII,
							unit = a.tag.unit
						};
						modifyUDModel(val2, src);
						val = DIAE_udSQLRepository.Create(val2);
						num6++;
						continue;
					}
					throw new Exception("找不到對應的 Template, id: " + a.tag.id);
				}
				trendData = stdData.trendData;
				string serI2 = trendData.serI;
				string serII2 = trendData.serII;
				List<tagModel> list = new List<tagModel>();
				stdPageModel stdPageModel2 = new stdPageModel();
				stdPageModel2 = JsonConvert.DeserializeObject<stdPageModel>(File.ReadAllText(TrendPageTemplatePath + settingData.pageSize + ".json"));
				List<DIAE_udMapModel> userDesigns2 = stdPageModel2.userDesigns;
				trendData.pgid = CreatePage(stdPageModel2.page, ((settingData.projectName != "") ? (settingData.projectName + "_") : "") + "STD_" + trendData.pageTitle.value + "_" + seq, text, out error);
				num2 = Convert.ToInt16(trendData.pgid);
				if (!string.IsNullOrEmpty(error))
				{
					val.IsCompleted = false;
					val.MessagesDesc = "create TrendPage error:" + error;
					return val;
				}
				DIAE_udMapModel obj3 = userDesigns2.Where((DIAE_udMapModel u) => u.hid == trendData.pageTitle.id).SingleOrDefault();
				if (obj3 == null)
				{
					throw new Exception("找不到對應的 Trend Template, id: " + trendData.pageTitle.id);
				}
				trendData.pageTitle.hid = "resize_" + GetHtmlId();
				obj3.hid = trendData.pageTitle.hid;
				modifyUDModel(obj3, new udModel
				{
					text = WebUtility.HtmlEncode(trendData.pageTitle.value),
					tagType = "TEXT"
				});
				obj3.pgid = num2;
				val = DIAE_udSQLRepository.Create(obj3);
				trendData.csdTitleHids.Clear();
				trendData.csdHids.Clear();
				int num7 = 0;
				while (true)
				{
					if (num7 < trendData.components.Count)
					{
						TrendComponentModel t = trendData.components[num7];
						trendData.csdTitleHids.Add("resize_" + GetHtmlId());
						trendData.csdHids.Add("resize_" + GetHtmlId());
						DIAE_udMapModel obj4 = userDesigns2.Where((DIAE_udMapModel u) => u.hid == t.title.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Trend Template, id: " + t.title.id);
						obj4.hid = trendData.csdTitleHids[num7];
						obj4.pgid = num2;
						modifyUDModel(obj4, new udModel
						{
							text = WebUtility.HtmlEncode(t.title.value),
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj4);
						DIAE_udMapModel val3 = userDesigns2.Where((DIAE_udMapModel u) => u.hid == t.tag.id).SingleOrDefault();
						if (obj4 != null)
						{
							val3.pgid = num2;
							val3.hid = trendData.csdHids[num7];
							list.Add(t.tag);
							udModel src2 = new udModel
							{
								tid = t.tag.tid.ToString(),
								eid = t.tag.eid.ToString(),
								tagType = t.tag.type,
								serI = serI2,
								serII = serII2,
								unit = t.tag.unit
							};
							modifyUDModel(val3, src2);
							val = DIAE_udSQLRepository.Create(val3);
							num7++;
							continue;
						}
						throw new Exception("找不到對應的 Trend Template, id: " + t.tag.id);
					}
					if (list.Count > 0)
					{
						DIAE_udMapModel obj5 = userDesigns2.Where((DIAE_udMapModel u) => u.hid == trendData.cmdTitle.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Trend Template, id: " + trendData.cmdTitle.id);
						trendData.cmdTitle.hid = "resize_" + GetHtmlId();
						obj5.hid = trendData.cmdTitle.hid;
						modifyUDModel(obj5, new udModel
						{
							text = trendData.cmdTitle.value,
							tagType = "TEXT"
						});
						obj5.pgid = num2;
						val = DIAE_udSQLRepository.Create(obj5);
						DIAE_udMapModel obj6 = userDesigns2.Where((DIAE_udMapModel u) => u.hid == "trend-cmd").SingleOrDefault() ?? throw new Exception("找不到對應的 Trend Template, id: trend-cmd");
						trendData.cmdHid = "resize_" + GetHtmlId();
						obj6.hid = trendData.cmdHid;
						udModel src3 = new udModel
						{
							tids = list.Select((tagModel c) => c.tid.ToString()).ToList(),
							eids = list.Select((tagModel c) => c.eid.ToString()).ToList(),
							tagTypes = list.Select((tagModel c) => c.type.ToString()).ToList(),
							serI = serI2,
							serII = serII2,
							unit = trendData.unit
						};
						obj6.pgid = num2;
						modifyUDModel(obj6, src3, stdColorModel);
						val = DIAE_udSQLRepository.Create(obj6);
					}
					overviewData = stdData.overviewData;
					stdPageModel stdPageModel3 = JsonConvert.DeserializeObject<stdPageModel>(File.ReadAllText(OverviewPageTemplatePath + settingData.pageSize + ".json"));
					List<DIAE_udMapModel> userDesigns3 = stdPageModel3.userDesigns;
					overviewData.pgid = CreatePage(stdPageModel3.page, ((settingData.projectName != "") ? (settingData.projectName + "_") : "") + "STD_" + overviewData.pageTitle.value + "_" + seq, text, out error);
					num3 = Convert.ToInt16(overviewData.pgid);
					if (!string.IsNullOrEmpty(error))
					{
						val.IsCompleted = false;
						val.MessagesDesc = "create OverviewPage error:" + error;
						return val;
					}
					DIAE_udMapModel obj7 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == overviewData.pageTitle.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + overviewData.pageTitle.id);
					overviewData.pageTitle.hid = "resize_" + GetHtmlId();
					obj7.hid = overviewData.pageTitle.hid;
					modifyUDModel(obj7, new udModel
					{
						text = overviewData.pageTitle.value,
						tagType = "TEXT"
					});
					obj7.pgid = num3;
					val = DIAE_udSQLRepository.Create(obj7);
					msccCom = overviewData.components.MSCC;
					if (msccCom.tags.Count > 0)
					{
						DIAE_udMapModel obj8 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == msccCom.energyClass.titleId).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + msccCom.energyClass.titleId);
						obj8.pgid = num3;
						msccCom.energyClass.titleHid = "resize_" + GetHtmlId();
						obj8.hid = msccCom.energyClass.titleHid;
						modifyUDModel(obj8, new udModel
						{
							text = msccCom.energyClass.title,
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj8);
						DIAE_udMapModel obj9 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == msccCom.energyClass.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + msccCom.energyClass.id);
						obj9.pgid = num3;
						msccCom.energyClass.hid = "resize_" + GetHtmlId();
						obj9.hid = msccCom.energyClass.hid;
						udModel src4 = new udModel
						{
							tids = msccCom.tags.Select((tagModel tagModel) => tagModel.tid.ToString()).ToList(),
							eids = msccCom.tags.Select((tagModel tagModel) => tagModel.eid.ToString()).ToList(),
							tagTypes = msccCom.tags.Select((tagModel tagModel) => tagModel.type).ToList(),
							unit = msccCom.unit,
							targetValue = overviewData.targetValue
						};
						modifyUDModel(obj9, src4, stdColorModel);
						val = DIAE_udSQLRepository.Create(obj9);
						DIAE_udMapModel obj10 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == msccCom.energyCompare.titleId).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + msccCom.energyCompare.titleId);
						obj10.pgid = num3;
						msccCom.energyCompare.titleHid = "resize_" + GetHtmlId();
						obj10.hid = msccCom.energyCompare.titleHid;
						modifyUDModel(obj10, new udModel
						{
							text = msccCom.energyCompare.title,
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj10);
						DIAE_udMapModel obj11 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == msccCom.energyCompare.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + msccCom.energyCompare.id);
						obj11.pgid = num3;
						msccCom.energyCompare.hid = "resize_" + GetHtmlId();
						obj11.hid = msccCom.energyCompare.hid;
						src4 = new udModel
						{
							tids = msccCom.tags.Select((tagModel tagModel) => tagModel.tid.ToString()).ToList(),
							eids = msccCom.tags.Select((tagModel tagModel) => tagModel.eid.ToString()).ToList(),
							tagTypes = msccCom.tags.Select((tagModel tagModel) => tagModel.type).ToList(),
							unit = msccCom.unit,
							targetValue = overviewData.targetValue
						};
						modifyUDModel(obj11, src4, stdColorModel);
						val = DIAE_udSQLRepository.Create(obj11);
					}
					gaugeCom = overviewData.components.gauge;
					if (gaugeCom.tag.tid > 0)
					{
						DIAE_udMapModel obj12 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == gaugeCom.title.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + gaugeCom.title.id);
						obj12.pgid = num3;
						gaugeCom.title.hid = "resize_" + GetHtmlId();
						obj12.hid = gaugeCom.title.hid;
						modifyUDModel(obj12, new udModel
						{
							text = gaugeCom.title.value,
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj12);
						DIAE_udMapModel obj13 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == gaugeCom.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + gaugeCom.id);
						obj13.pgid = num3;
						gaugeCom.hid = "resize_" + GetHtmlId();
						obj13.hid = gaugeCom.hid;
						udModel src5 = new udModel
						{
							tagType = gaugeCom.tag.type,
							tid = gaugeCom.tag.tid.ToString()
						};
						modifyUDModel(obj13, src5);
						val = DIAE_udSQLRepository.Create(obj13);
					}
					if (overviewData.energyInfo.tags.Count > 0)
					{
						OverviewModel.energyInfoModel energyInfo = overviewData.energyInfo;
						string[] energyTitleIDs = new string[11]
						{
							energyInfo.title.id,
							energyInfo.dayName.id,
							energyInfo.monthName.id,
							energyInfo.yearName.id,
							"cost-title",
							"cost-unit",
							"emission-title",
							"emission-unit",
							"energy-day-unit",
							"energy-month-unit",
							"energy-year-unit"
						};
						string[] array = new string[11]
						{
							energyInfo.title.value,
							energyInfo.dayName.value,
							energyInfo.monthName.value,
							energyInfo.yearName.value,
							overviewData.cost.title,
							overviewData.cost.unitName,
							overviewData.emission.title,
							overviewData.emission.unitName,
							"kWh",
							"kWh",
							"kWh"
						};
						int i;
						for (i = 0; i < energyTitleIDs.Length; i++)
						{
							DIAE_udMapModel obj14 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == energyTitleIDs[i]).SingleOrDefault() ?? throw new Exception("找不到對應的 Overview Template, id: " + energyTitleIDs[i]);
							obj14.pgid = num3;
							obj14.hid = "resize_" + GetHtmlId();
							modifyUDModel(obj14, new udModel
							{
								text = array[i],
								tagType = "TEXT"
							});
							val = DIAE_udSQLRepository.Create(obj14);
						}
						List<tagModel> tags = overviewData.energyInfo.tags;
						string text2 = "";
						string text3 = "";
						MessageModel val4 = CreateScript(ScriptType.SUM);
						if (!val4.IsCompleted)
						{
							throw new Exception(val4.MessagesDesc);
						}
						text3 = val4.MessagesDesc;
						int[] sns = (from p in DIAE_paralistSQLRepository.GetCollectionBy(new DIAE_paralistQbeModel
							{
								scid = Convert.ToInt16(text3),
								kid = DaoConst.KidValue
							})
							select p.sn).ToArray();
						if (tags.Count > 0)
						{
							val = CreateScriptTag(tags, "SUM", text3, "std_sum_", 1.0, "", sns, 0);
							if (!val.IsCompleted)
							{
								throw new Exception("建立累計值運算點位失敗");
							}
							text2 = val.MessagesDesc;
							string[] energyTagSUMIDs = new string[3] { "energy-day-tag", "energy-month-tag", "energy-year-tag" };
							int i2;
							for (i2 = 0; i2 < energyTagSUMIDs.Length; i2++)
							{
								DIAE_udMapModel obj15 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == energyTagSUMIDs[i2]).SingleOrDefault() ?? throw new Exception("找不到對應的 Overview Template, id: " + energyTagSUMIDs[i2]);
								obj15.pgid = num3;
								obj15.hid = "resize_" + GetHtmlId();
								modifyUDModel(obj15, new udModel
								{
									tid = text2,
									tagType = "FB"
								});
								val = DIAE_udSQLRepository.Create(obj15);
							}
							val4 = CreateScript(ScriptType.MUL);
							if (!val4.IsCompleted)
							{
								throw new Exception(val4.MessagesDesc);
							}
							text3 = val4.MessagesDesc;
							sns = (from p in DIAE_paralistSQLRepository.GetCollectionBy(new DIAE_paralistQbeModel
								{
									scid = Convert.ToInt16(text3),
									kid = DaoConst.KidValue
								})
								select p.sn).ToArray();
							val = CreateScriptTag(new List<tagModel>
							{
								new tagModel
								{
									tid = Convert.ToInt16(text2),
									type = "SCRIPT"
								}
							}, "MUL", text3, "std_cost_", overviewData.cost.avgUnitCost, "", sns, 6);
							if (!val.IsCompleted)
							{
								throw new Exception("建立計算成本運算點位失敗");
							}
							string messagesDesc = val.MessagesDesc;
							DIAE_udMapModel obj16 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == "cost-tag").SingleOrDefault() ?? throw new Exception("找不到對應的 Overview Template, id: cost-tag");
							obj16.pgid = num3;
							obj16.hid = "resize_" + GetHtmlId();
							modifyUDModel(obj16, new udModel
							{
								tid = messagesDesc,
								tagType = "FB"
							});
							val = DIAE_udSQLRepository.Create(obj16);
							val = CreateScriptTag(new List<tagModel>
							{
								new tagModel
								{
									tid = Convert.ToInt16(text2),
									type = "SCRIPT"
								}
							}, "MUL", text3, "std_emission_", overviewData.emission.coefficient, "", sns, 3);
							if (!val.IsCompleted)
							{
								throw new Exception("建立計算成本運算點位失敗");
							}
							string messagesDesc2 = val.MessagesDesc;
							DIAE_udMapModel obj17 = userDesigns3.Where((DIAE_udMapModel u) => u.hid == "emission-tag").SingleOrDefault() ?? throw new Exception("找不到對應的 Overview Template, id: emissionId-tag");
							obj17.pgid = num3;
							obj17.hid = "resize_" + GetHtmlId();
							modifyUDModel(obj17, new udModel
							{
								tid = messagesDesc2,
								tagType = "FB"
							});
							val = DIAE_udSQLRepository.Create(obj17);
						}
					}
					noteData = stdData.noteData;
					stdPageModel stdPageModel4 = new stdPageModel();
					stdPageModel4 = JsonConvert.DeserializeObject<stdPageModel>(File.ReadAllText(NotePageTemplatePath + settingData.pageSize + ".json"));
					List<DIAE_udMapModel> userDesigns4 = stdPageModel4.userDesigns;
					noteData.pgid = CreatePage(stdPageModel4.page, ((settingData.projectName != "") ? (settingData.projectName + "_") : "") + "STD_" + noteData.pageTitle.value + "_" + seq, text, out error);
					num4 = Convert.ToInt16(noteData.pgid);
					if (!string.IsNullOrEmpty(error))
					{
						val.IsCompleted = false;
						val.MessagesDesc = "create NotePage error:" + error;
						return val;
					}
					DIAE_udMapModel obj18 = userDesigns4.Where((DIAE_udMapModel u) => u.hid == noteData.pageTitle.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + noteData.pageTitle.id);
					noteData.pageTitle.hid = "resize_" + GetHtmlId();
					obj18.hid = noteData.pageTitle.hid;
					modifyUDModel(obj18, new udModel
					{
						text = noteData.pageTitle.value,
						tagType = "TEXT"
					});
					obj18.pgid = num4;
					val = DIAE_udSQLRepository.Create(obj18);
					picCom = noteData.picCom;
					if (!string.IsNullOrEmpty(picCom.imgSrc))
					{
						DIAE_udMapModel obj19 = userDesigns4.Where((DIAE_udMapModel u) => u.hid == picCom.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + picCom.id);
						obj19.pgid = num4;
						picCom.hid = "resize_" + GetHtmlId();
						obj19.hid = picCom.hid;
						udModel src6 = new udModel
						{
							imgSrc = picCom.imgSrc
						};
						modifyUDModel(obj19, src6);
						val = DIAE_udSQLRepository.Create(obj19);
					}
					consumeData = stdData.consumeData;
					stdPageModel stdPageModel5 = new stdPageModel();
					stdPageModel5 = JsonConvert.DeserializeObject<stdPageModel>(File.ReadAllText(ConsumePageTemplatePath + settingData.pageSize + ".json"));
					List<DIAE_udMapModel> userDesigns5 = stdPageModel5.userDesigns;
					consumeData.pgid = CreatePage(stdPageModel5.page, ((settingData.projectName != "") ? (settingData.projectName + "_") : "") + "STD_" + consumeData.pageTitle.value + "_" + seq, text, out error);
					num5 = consumeData.pgid;
					if (!string.IsNullOrEmpty(error))
					{
						val.IsCompleted = false;
						val.MessagesDesc = "create consumePage error:" + error;
						return val;
					}
					DIAE_udMapModel obj20 = userDesigns5.Where((DIAE_udMapModel u) => u.hid == consumeData.pageTitle.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + consumeData.pageTitle.id);
					consumeData.pageTitle.hid = "resize_" + GetHtmlId();
					obj20.hid = consumeData.pageTitle.hid;
					modifyUDModel(obj20, new udModel
					{
						text = consumeData.pageTitle.value,
						tagType = "TEXT"
					});
					obj20.pgid = num5;
					val = DIAE_udSQLRepository.Create(obj20);
					consumeMultiBLineCom = consumeData.components.MultiBLine;
					if (consumeMultiBLineCom.tags.Count > 0)
					{
						DIAE_udMapModel obj21 = userDesigns5.Where((DIAE_udMapModel u) => u.hid == consumeMultiBLineCom.energyitem.titleId).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + consumeMultiBLineCom.energyitem.titleId);
						obj21.pgid = num5;
						consumeMultiBLineCom.energyitem.titleHid = "resize_" + GetHtmlId();
						obj21.hid = consumeMultiBLineCom.energyitem.titleHid;
						modifyUDModel(obj21, new udModel
						{
							text = consumeMultiBLineCom.energyitem.title,
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj21);
						DIAE_udMapModel val5 = userDesigns5.Where((DIAE_udMapModel u) => u.hid == consumeMultiBLineCom.energyitem.id).SingleOrDefault();
						if (val5 == null)
						{
							throw new Exception("找不到對應的 Template, id: " + consumeMultiBLineCom.energyitem.id);
						}
						val5.pgid = num5;
						consumeMultiBLineCom.energyitem.hid = "resize_" + GetHtmlId();
						val5.hid = consumeMultiBLineCom.energyitem.hid;
						ChartMultiBLinePropertyModel val6 = DataHandlerCommon.ConvertToJsonObject<ChartMultiBLinePropertyModel>(val5.html);
						string tid = string.Join(";", consumeMultiBLineCom.tags.Select((tagModel tagModel) => tagModel.tid.ToString()).ToArray());
						string hl = string.Join(";", consumeMultiBLineCom.tags.Select((tagModel tagModel) => tagModel.eid.ToString()).ToArray());
						string udtp = string.Join(";", consumeMultiBLineCom.tags.Select((tagModel tagModel) => tagModel.type.ToString()).ToArray());
						List<string> list2 = new List<string>();
						List<string> list3 = new List<string>();
						List<string> list4 = new List<string>();
						List<string> list5 = new List<string>();
						int num8 = 0;
						foreach (tagModel tag in consumeMultiBLineCom.tags)
						{
							list2.Add(val6.sertps.FirstOrDefault());
							list3.Add(stdColorModel.dataclrs.ToArray()[num8]);
							list4.Add(tag.hier_id.ToString());
							list5.Add(DaoConst.KidValue);
							num8++;
						}
						val6.sertps = list2;
						val6.dataclrs = list3;
						val6.fhiers = list4;
						val6.ddtype = "";
						val5.html = DataHandlerCommon.ConvertToJsonString(val6);
						val5.tid = tid;
						val5.hl = hl;
						val5.udtp = udtp;
						val5.kl = string.Join(";", list5);
						val5.kid = DaoConst.KidValue;
						val = DIAE_udSQLRepository.Create(val5);
					}
					List<ConsumeModel.gpModel> groups = consumeData.components.MSCC.groups;
					IList<int> list6 = new List<int>();
					list6 = groups.Select((ConsumeModel.gpModel gpModel) => gpModel.groupid).ToList();
					consumeMSCCCom = consumeData.components.MSCC;
					if (consumeMSCCCom.groups.Count > 0)
					{
						DIAE_udMapModel obj22 = userDesigns5.Where((DIAE_udMapModel u) => u.hid == consumeMSCCCom.energyitem.titleId).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + consumeMSCCCom.energyitem.titleId);
						obj22.pgid = num5;
						consumeMSCCCom.energyitem.titleHid = "resize_" + GetHtmlId();
						obj22.hid = consumeMSCCCom.energyitem.titleHid;
						modifyUDModel(obj22, new udModel
						{
							text = consumeMSCCCom.energyitem.title,
							tagType = "TEXT"
						});
						val = DIAE_udSQLRepository.Create(obj22);
						DIAE_udMapModel obj23 = userDesigns5.Where((DIAE_udMapModel u) => u.hid == consumeMSCCCom.energyitem.id).SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: " + consumeMSCCCom.energyitem.id);
						obj23.pgid = num5;
						consumeMSCCCom.energyitem.hid = "resize_" + GetHtmlId();
						obj23.hid = consumeMSCCCom.energyitem.hid;
						List<string> list7 = new List<string>();
						List<string> list8 = new List<string>();
						List<string> list9 = new List<string>();
						List<string> list10 = new List<string>();
						list7.Add(list6.FirstOrDefault().ToString());
						list8.Add("0");
						list9.Add("Group");
						list10.Add(DaoConst.KidValue);
						List<string> unit = new List<string> { consumeMSCCCom.unit, consumeMSCCCom.unit };
						ChartMultiSeriesCurChartPropertyModel obj24 = DataHandlerCommon.ConvertToJsonObject<ChartMultiSeriesCurChartPropertyModel>(obj23.html);
						obj24.ugrps = list6.AsEnumerable();
						obj24.unit = unit;
						obj24.ugfsize = 12;
						obj24.ugfamily = "微軟正黑體";
						string html = DataHandlerCommon.ConvertToJsonString(obj24);
						obj23.html = html;
						string tid2 = string.Join(";", list7.ToArray());
						string hl2 = string.Join(";", list8.ToArray());
						string udtp2 = string.Join(";", list9.ToArray());
						string kl = string.Join(";", list10.ToArray());
						obj23.tid = tid2;
						obj23.hl = hl2;
						obj23.udtp = udtp2;
						obj23.kl = kl;
						obj23.kid = DaoConst.KidValue;
						val = DIAE_udSQLRepository.Create(obj23);
						IList<DIAE_udgroupmapMapModel> list11 = new List<DIAE_udgroupmapMapModel>();
						foreach (int item in list6)
						{
							DIAE_udgroupmapMapModel val7 = new DIAE_udgroupmapMapModel();
							val7.hid = consumeMSCCCom.energyitem.hid;
							val7.groupid = item;
							val7.kid = DaoConst.KidValue;
							val7.mapid = 0;
							list11.Add(val7);
						}
						val = DIAE_udgroupmapSQLRepository.Create(list11);
					}
					string[] array2 = new string[5] { "alarm", "trend", "overview", "note", "consume" };
					targetBtnIDs = new string[5] { "button-alarm", "button-trend", "button-overview", "button-note", "button-consume" };
					int[] array3 = new int[5] { num, num2, num3, num4, num5 };
					string[] array4 = new string[5]
					{
						alarmData.pageTitle.value,
						trendData.pageTitle.value,
						overviewData.pageTitle.value,
						noteData.pageTitle.value,
						consumeData.pageTitle.value
					};
					List<DIAE_udMapModel>[] array5 = new List<DIAE_udMapModel>[5] { userDesigns, userDesigns2, userDesigns3, userDesigns4, userDesigns5 };
					for (int num9 = 0; num9 < array2.Length; num9++)
					{
						int j;
						for (j = 0; j < targetBtnIDs.Length; j++)
						{
							DIAE_udMapModel obj25 = array5[num9].Where((DIAE_udMapModel val8) => val8.hid == targetBtnIDs[j]).SingleOrDefault();
							obj25.pgid = array3[num9];
							obj25.hid = "resize_" + GetHtmlId();
							modifyUDModel(obj25, new udModel
							{
								targetPgid = array3[j].ToString(),
								text = array4[j],
								tagType = "TEXT"
							});
							DIAE_udSQLRepository.Create(obj25);
						}
					}
					val = CreateScriptTag(new List<tagModel>
					{
						new tagModel
						{
							tid = 0,
							type = "SCRIPT"
						}
					}, "WEATHER", "", settingData.weather.name, overviewData.cost.avgUnitCost, settingData.weather.id, null, 0);
					string text4 = "0";
					if (val.IsCompleted)
					{
						text4 = val.MessagesDesc;
						int num10 = 0;
						while (true)
						{
							if (num10 < array3.Length)
							{
								DIAE_udMapModel obj26 = array5[num10].Where((DIAE_udMapModel val8) => val8.hid == "weather").SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: weather");
								obj26.pgid = array3[num10];
								obj26.hid = "resize_" + GetHtmlId();
								obj26.tid = text4;
								obj26.kid = DaoConst.KidValue;
								obj26.kl = DaoConst.KidValue;
								val = DIAE_udSQLRepository.Create(obj26);
								num10++;
								continue;
							}
							for (int num11 = 0; num11 < array3.Length; num11++)
							{
								DIAE_udMapModel obj27 = array5[num11].Where((DIAE_udMapModel val8) => val8.hid == "clock").SingleOrDefault() ?? throw new Exception("找不到對應的 Template, id: clock");
								obj27.pgid = array3[num11];
								obj27.hid = "resize_" + GetHtmlId();
								obj27.kid = DaoConst.KidValue;
								val = DIAE_udSQLRepository.Create(obj27);
							}
							break;
						}
						break;
					}
					throw new Exception("建立天氣運算點位失敗");
				}
				break;
			}
			File.WriteAllText(SourcePath, JsonConvert.SerializeObject((object)stdData, (Formatting)1));
			val.IsCompleted = true;
			val.MessagesDesc = num3 + ";" + seq;
			return val;
		}
		catch (ArgumentNullException ex)
		{
			DeletePage(num3.ToString(), DaoConst.KidValue);
			DeletePage(num5.ToString(), DaoConst.KidValue);
			DeletePage(num.ToString(), DaoConst.KidValue);
			DeletePage(num2.ToString(), DaoConst.KidValue);
			DeletePage(num4.ToString(), DaoConst.KidValue);
			val.MessagesDesc = "ArgumentNullException: " + ex.Message;
			val.IsCompleted = false;
			return val;
		}
		catch (Exception ex2)
		{
			DeletePage(num3.ToString(), DaoConst.KidValue);
			DeletePage(num5.ToString(), DaoConst.KidValue);
			DeletePage(num.ToString(), DaoConst.KidValue);
			DeletePage(num2.ToString(), DaoConst.KidValue);
			DeletePage(num4.ToString(), DaoConst.KidValue);
			val.MessagesDesc = "Exception: " + ex2.Message;
			val.IsCompleted = false;
			return val;
		}
	}

	public static MessageModel CreateScript(ScriptType scriptType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		MessageModel val = new MessageModel
		{
			IsCompleted = true
		};
		try
		{
			string cm = "This script is using for Standard-Page, so please do not edit or delete it.";
			string text = "";
			string text2 = "";
			List<DIAE_paralist> list = new List<DIAE_paralist>();
			DIAE_script instance = new DIAE_script();
			switch (scriptType)
			{
			case ScriptType.SUM:
			{
				text = "DIAE_Standard_SUM";
				text2 = "Function " + text + "(kwh1,kwh2,kwh3,kwh4,kwh5,kwh6,kwh7,kwh8,kwh9,kwh10,kwh11,kwh12)\n' Input VBScript here\n" + text + "=kwh1+kwh2+kwh3+kwh4+kwh5+kwh6+kwh7+kwh8+kwh9+kwh10+kwh11+kwh12\nEnd Function";
				for (int i = 0; i < 12; i++)
				{
					DIAE_paralist item2 = new DIAE_paralist
					{
						name = "kwh" + (i + 1),
						cm = ""
					};
					list.Add(item2);
				}
				instance = new DIAE_script
				{
					DIAE_paralist = list,
					cm = cm,
					kid = DaoConst.KidValue,
					name = text,
					script = text2
				};
				break;
			}
			case ScriptType.MUL:
			{
				text = "DIAE_Standard_MUL";
				text2 = "Function " + text + "(kwh,mul,div)\n' Input VBScript here\n" + text + "=kwh*(mul/div)\nEnd Function";
				DIAE_paralist item = new DIAE_paralist
				{
					name = "kwh",
					cm = ""
				};
				list.Add(item);
				item = new DIAE_paralist
				{
					name = "mul",
					cm = ""
				};
				list.Add(item);
				item = new DIAE_paralist
				{
					name = "div",
					cm = ""
				};
				list.Add(item);
				instance = new DIAE_script
				{
					DIAE_paralist = list,
					cm = cm,
					kid = DaoConst.KidValue,
					name = text,
					script = text2
				};
				break;
			}
			}
			DIAE_script val2 = DIAE_scriptSQLRepository.GetObject(text, DaoConst.KidValue);
			if (val2 == null)
			{
				val = DIAE_scriptSQLRepository.Create(instance);
			}
			else
			{
				val.MessagesDesc = val2.scid.ToString();
			}
			if (!val.IsCompleted)
			{
				throw new Exception(val.MessagesDesc);
			}
		}
		catch (Exception ex)
		{
			val.IsCompleted = false;
			val.MessagesDesc = ex.Message;
		}
		return val;
	}

	public static MessageModel CreateScriptTag(List<tagModel> tags, string scriptType, string scid, string tagName, double coefficient, string weatherId, int[] sns = null, short scanType = 0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		val.IsCompleted = false;
		try
		{
			IList<DIAE_paralistmap> list = new List<DIAE_paralistmap>();
			string un = "none";
			string reg = $"{scid};{1};{2}";
			string cm = "";
			string it = "1";
			string tp = "SCRIPT";
			DIAE_paralistmap val2 = new DIAE_paralistmap();
			switch (scriptType)
			{
			case "WEATHER":
				tp = "WEATHER";
				un = "C";
				reg = $"{weatherId};{1};{0}";
				val2 = new DIAE_paralistmap();
				cm = tagName;
				it = "2";
				break;
			case "MUL":
			{
				val2 = new DIAE_paralistmap
				{
					index = 0,
					sn = sns[0],
					tid = tags[0].tid,
					type = 2,
					target = 0,
					scantype = scanType,
					interval = 0
				};
				list.Add(val2);
				string text = coefficient.ToString();
				int num = 1;
				int num2 = 1;
				int num3 = 0;
				if (text.IndexOf('.') - 1 >= 0)
				{
					num3 = text.Length - text.IndexOf('.') - 1;
				}
				string text2 = "1";
				for (int j = 0; j < num3; j++)
				{
					text2 += "0";
				}
				num = Convert.ToInt32(coefficient * (double)Convert.ToInt32(text2));
				num2 = Convert.ToInt32(text2);
				val2 = new DIAE_paralistmap
				{
					index = 0,
					sn = sns[1],
					tid = num,
					type = 1,
					target = 0,
					scantype = 0,
					interval = 0
				};
				list.Add(val2);
				val2 = new DIAE_paralistmap
				{
					index = 0,
					sn = sns[2],
					tid = num2,
					type = 1,
					target = 0,
					scantype = 0,
					interval = 0
				};
				list.Add(val2);
				break;
			}
			case "SUM":
			{
				un = "kWH-Relative";
				for (int i = 0; i < sns.Length; i++)
				{
					int tid = 0;
					short type = 1;
					if (i < tags.Count)
					{
						tid = tags[i].tid;
						if (tags[i].type.ToUpper() == "TAG")
						{
							type = 0;
						}
						else if (tags[i].type.ToUpper() == "FB")
						{
							type = 2;
						}
						else if (tags[i].type.ToUpper() == "INPUT")
						{
							type = 1;
						}
					}
					val2 = new DIAE_paralistmap
					{
						index = 0,
						sn = sns[i],
						tid = tid,
						type = type,
						target = 0,
						scantype = 0,
						interval = 0
					};
					list.Add(val2);
				}
				break;
			}
			}
			DateTime value = new DateTime(1970, 1, 1);
			(DateTime.UtcNow.AddHours(8.0).Subtract(value).TotalMilliseconds * 100.0).ToString();
			DIAE_calcTagMapModel val3 = new DIAE_calcTagMapModel
			{
				tagnm = tagName + GetScriptId(),
				eid = 0,
				reg = reg,
				tp = tp,
				su = "1",
				it = it,
				sc = 3,
				un = un,
				rw = 0,
				re = "1",
				ae = "0",
				tbid = 2,
				cm = cm,
				del = "0",
				sts = 1,
				iuid = "0",
				search = "1",
				hier_id = 1,
				paralistmap = list
			};
			DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel
			{
				Tag_Name = val3.tagnm,
				Tag_Hiers = new List<short> { val3.hier_id },
				OrderBy = "tagnm"
			}, out var pTotal);
			if (pTotal > 0)
			{
				throw new ArgumentException();
			}
			DIAE_alm alarmInstance = null;
			val = DIAE_tagSQLRepository.CreateWithAlarm(val3, alarmInstance);
			return val;
		}
		catch (ArgumentException)
		{
			val.MessagesDesc = "Duplicated tag name.";
			return val;
		}
		catch (Exception ex2)
		{
			val.MessagesDesc = ex2.Message;
			return val;
		}
	}

	public static string transHid(string srcID)
	{
		if (string.IsNullOrEmpty(srcID))
		{
			return "resize_" + GetHtmlId();
		}
		return srcID;
	}

	private static int CreatePage(DIAE_pgMapModel pg, string pgnm, string hier_id, out string error)
	{
		return PageCommon.updatePage_UD(vDBType, 0, "0", vConnStr, pgnm, (pg.cm == null) ? "" : pg.cm, pg.tp, (pg.img == null) ? Convert.FromBase64String("") : pg.img, pg.pw, pg.ph, DaoConst.KidValue, "", hier_id, out error);
	}

	private static int UpdatePage(DIAE_pgMapModel pg, int pgid, string pgnm, string hier_id, out string error)
	{
		PageCommon.updatePage_UD(vDBType, pgid, "0", vConnStr, pgnm, (pg.cm == null) ? "" : pg.cm, pg.tp, (pg.img == null) ? Convert.FromBase64String("") : pg.img, pg.pw, pg.ph, DaoConst.KidValue, "", hier_id, out error);
		return pgid;
	}

	private static MessageModel DeletePage(string pgid, string kid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MessageModel val = new MessageModel();
		if (pgid == "0")
		{
			val.IsCompleted = false;
			return val;
		}
		return DIAE_pgSQLRepository.Delete(Convert.ToInt32(pgid));
	}

	private static string modifyUDModel(DIAE_udMapModel ud, udModel src, stdColorModel colorTemaplate = null)
	{
		try
		{
			ud.kid = DaoConst.KidValue;
			ud.kl = DaoConst.KidValue;
			switch (ud.tp)
			{
			case "tmp_Text_":
			{
				string[] array = ud.udnm.Split(';');
				array[1] = src.text;
				switch (src.tagType.ToUpper())
				{
				case "FB":
					array[0] = "FB";
					array[1] = src.tid;
					array[2] = "0";
					ud.udnm = string.Join(";", array);
					break;
				case "TAG":
					array[0] = "Tag";
					array[1] = src.tid;
					array[2] = src.eid;
					ud.udnm = string.Join(";", array);
					break;
				case "TEXT":
				{
					array[0] = "Text";
					if (array[2].ToUpper() == "CUSTOM")
					{
						array[3] = src.targetPgid;
					}
					MatchCollection matchCollection = Regex.Matches(ud.html, "(<span.*?>)(.*)(<\\/span>)");
					List<string> list2 = new List<string>();
					for (int m = 1; m < matchCollection[0].Groups.Count; m++)
					{
						list2.Add(matchCollection[0].Groups[m].Value);
					}
					list2[1] = src.text;
					ud.udnm = string.Join(";", array);
					ud.html = string.Join("", list2);
					break;
				}
				}
				break;
			}
			case "tmp_Pic_":
			{
				MatchCollection matchCollection2 = Regex.Matches(ud.html, "(.*src=\")(.*?)(\".*)");
				List<string> list3 = new List<string>();
				for (int n = 1; n < matchCollection2[0].Groups.Count; n++)
				{
					list3.Add(matchCollection2[0].Groups[n].Value);
				}
				list3[1] = "UploadFile/IMG/" + src.imgSrc;
				ud.html = string.Join("", list3);
				break;
			}
			case "tmp_CompMbyDMY_":
			{
				stdColorModel stdColorModel = new stdColorModel();
				stdColorModel = JsonConvert.DeserializeObject<stdColorModel>(File.ReadAllText(cmdColorTemplatePath + ".json"));
				string tid = string.Join(";", src.tids);
				string hl = string.Join(";", src.eids);
				string udtp = string.Join(";", src.tagTypes);
				CompMbyDMYParameterModel val = JsonConvert.DeserializeObject<CompMbyDMYParameterModel>(ud.html);
				val.title = WebUtility.HtmlEncode(val.title);
				val.serI = src.serI;
				val.serII = src.serII;
				val.dataclrs.Clear();
				val.y_un = src.unit;
				for (int i = 0; i < src.tids.Count; i++)
				{
					List<string> list = new List<string>();
					int num = i % stdColorModel.dataclrs.Count * 2;
					list.Add(stdColorModel.dataclrs[num]);
					list.Add(stdColorModel.dataclrs[num + 1]);
					val.dataclrs.Add(list);
				}
				ud.html = JsonConvert.SerializeObject((object)val);
				ud.tid = tid;
				ud.hl = hl;
				ud.udtp = udtp;
				break;
			}
			case "tmp_MultiSeriesCurChart_":
			{
				string tid2 = string.Join(";", src.tids);
				string hl2 = string.Join(";", src.eids);
				string udtp2 = string.Join(";", src.tagTypes);
				MSCCParameterModel val2 = JsonConvert.DeserializeObject<MSCCParameterModel>(ud.html);
				val2.title = WebUtility.HtmlEncode(val2.title);
				val2.subtitle = WebUtility.HtmlEncode(val2.subtitle);
				val2.unit.Clear();
				val2.dataclrs.Clear();
				val2.eccs.Clear();
				val2.stacks.Clear();
				for (int j = 0; j < val2.unit.Count; j++)
				{
					val2.unit.Add(src.unit);
				}
				for (int k = 0; k < src.tids.Count; k++)
				{
					string item = "";
					int index = k % colorTemaplate.dataclrs.Count;
					val2.dataclrs.Add(colorTemaplate.dataclrs[index]);
					val2.eccs.Add(0);
					val2.stacks.Add(item);
				}
				val2.islabel = 1;
				val2.trnm[0] = src.targetValue.ToString();
				val2.trvl[0] = src.targetValue;
				ud.html = JsonConvert.SerializeObject((object)val2);
				ud.tid = tid2;
				ud.hl = hl2;
				ud.udtp = udtp2;
				string text = ud.kid;
				for (int l = 0; l < src.tids.Count - 1; l++)
				{
					text = text + ";" + ud.kid;
				}
				ud.kl = text;
				break;
			}
			case "tmp_CompSbyDMY_":
			{
				CompSbyDMYParameterModel val3 = JsonConvert.DeserializeObject<CompSbyDMYParameterModel>(ud.html);
				val3.title = WebUtility.HtmlEncode(val3.title);
				val3.serI = src.serI;
				val3.serII = src.serII;
				val3.chk_c = (src.alarm ? 1 : 0);
				val3.chk_c_cmt = (src.alarm ? 1 : 0);
				val3.y_un = src.unit;
				ud.html = JsonConvert.SerializeObject((object)val3);
				if (src.tagType.ToUpper() == "TAG")
				{
					ud.tid = src.tid;
					ud.udtp = "Tag";
				}
				else
				{
					ud.tid = src.tid;
					ud.udtp = "SCRIPT";
				}
				break;
			}
			case "tmp_Gauge_":
				if (src.tagType.ToUpper() == "TAG")
				{
					ud.tid = src.tid;
					ud.udtp = "Tag";
				}
				else
				{
					ud.tid = src.tid;
					ud.udtp = "SCRIPT";
				}
				break;
			}
			return "success";
		}
		catch (Exception ex)
		{
			return "modifyUDModel exception:" + ex.Message;
		}
	}

	private static string GetHtmlId()
	{
		string pError = "";
		string text = "";
		if (DataHandlerCommon.GetDBType() != "MSSQL")
		{
			string pSql = "select nextval('ud_hid_seq')";
			return ADODBInterface.GetData(vConnStr, pSql, out pError);
		}
		return DataHandlerDBCommon.GetSeq("DIAE_UD_HID_SEQ", "DIAE_Seq_Create", vDBType);
	}

	private static string GetScriptId()
	{
		string pError = "";
		string text = "";
		if (DataHandlerCommon.GetDBType() != "MSSQL")
		{
			string pSql = "select nextval('script_id_seq')";
			return ADODBInterface.GetData(vConnStr, pSql, out pError);
		}
		return DataHandlerDBCommon.GetSeq("script_id_seq", "DIAE_Seq_Create", vDBType);
	}
}
