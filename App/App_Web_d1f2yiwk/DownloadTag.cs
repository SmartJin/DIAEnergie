using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ASP;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation.Contracts;
using OfficeOpenXml.DataValidation.Formulas.Contracts;
using OfficeOpenXml.Style;

public class DownloadTag : Page, IRequiresSessionState
{
	private string ConnStr = DaoConst.ConnString;

	private static string _clientLang = "zh-tw";

	private static readonly Dictionary<int, DIAE_hierarchyMapModel> HierarchyDict = new Dictionary<int, DIAE_hierarchyMapModel>();

	private static readonly Dictionary<int, string> ShiftPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> HierarchyPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<string, string> LocationDict = new Dictionary<string, string>();

	private static bool blnTWElectricity = true;

	protected GridView GridView1;

	protected HtmlForm form1;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		_ = HttpContext.Current.Request.Headers;
		string text = DataHandlerCommon.tokenToUser(HttpContext.Current.Request.Cookies.Get("token").Value);
		if (text == "")
		{
			return;
		}
		IList<ScriptTypeMapModel> disableMappingSheet = DataHandlerCommon.GetDisableMappingSheet();
		if (disableMappingSheet.Count > 0 && disableMappingSheet.Where((ScriptTypeMapModel a) => a.tp == "TWElectricity").Count() > 0)
		{
			blnTWElectricity = false;
		}
		_clientLang = HttpContext.Current.Request.Cookies["_lang"].Value;
		GridView1.Columns[0].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Update_Type", _clientLang);
		GridView1.Columns[1].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Tag_ID", _clientLang);
		GridView1.Columns[2].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Tag_Name", _clientLang);
		GridView1.Columns[3].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Equipment_Name", _clientLang);
		GridView1.Columns[4].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Register", _clientLang);
		GridView1.Columns[5].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Data_Type", _clientLang);
		GridView1.Columns[6].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Signed", _clientLang);
		GridView1.Columns[7].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Internal_Tag", _clientLang);
		GridView1.Columns[8].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Decimal", _clientLang);
		GridView1.Columns[9].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Unit", _clientLang);
		GridView1.Columns[11].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Alarm_Enable", _clientLang);
		GridView1.Columns[12].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Equipment_Type", _clientLang);
		GridView1.Columns[13].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Display_Name", _clientLang);
		GridView1.Columns[14].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighHigh_Alarm_Enable", _clientLang);
		GridView1.Columns[15].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighHigh_Alarm_Value", _clientLang);
		GridView1.Columns[16].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighHigh_Alarm_Comment", _clientLang);
		GridView1.Columns[17].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "High_Alarm_Enable", _clientLang);
		GridView1.Columns[18].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "High_Alarm_Value", _clientLang);
		GridView1.Columns[19].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "High_Alarm_Comment", _clientLang);
		GridView1.Columns[20].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Low_Alarm_Enable", _clientLang);
		GridView1.Columns[21].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Low_Alarm_Value", _clientLang);
		GridView1.Columns[22].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Low_Alarm_Comment", _clientLang);
		GridView1.Columns[23].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowLow_Alarm_Enable", _clientLang);
		GridView1.Columns[24].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowLow_Alarm_Value", _clientLang);
		GridView1.Columns[25].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowLow_Alarm_Comment", _clientLang);
		GridView1.Columns[26].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Percent_Alarm_Initial", _clientLang);
		GridView1.Columns[27].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighPercent_Alarm_Enable", _clientLang);
		GridView1.Columns[28].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighPercent_Alarm_Value", _clientLang);
		GridView1.Columns[29].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "HighPercent_Alarm_Comment", _clientLang);
		GridView1.Columns[30].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowPercent_Alarm_Enable", _clientLang);
		GridView1.Columns[31].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowPercent_Alarm_Value", _clientLang);
		GridView1.Columns[32].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "LowPercent_Alarm_Comment", _clientLang);
		GridView1.Columns[33].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Event_Enable", _clientLang);
		GridView1.Columns[34].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Event_Type", _clientLang);
		GridView1.Columns[35].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Peak_Alarm_Enable", _clientLang);
		GridView1.Columns[36].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Peak_Alarm_Value", _clientLang);
		GridView1.Columns[37].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Peak_Alarm_Comment", _clientLang);
		GridView1.Columns[38].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Valley_Alarm_Enable", _clientLang);
		GridView1.Columns[39].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Valley_Alarm_Value", _clientLang);
		GridView1.Columns[40].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Valley_Alarm_Comment", _clientLang);
		GridView1.Columns[41].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Normal_Alarm_Enable", _clientLang);
		GridView1.Columns[42].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Normal_Alarm_Value", _clientLang);
		GridView1.Columns[43].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Normal_Alarm_Comment", _clientLang);
		GridView1.Columns[44].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Day_Alarm_Enable", _clientLang);
		GridView1.Columns[45].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Day_Alarm_Value", _clientLang);
		GridView1.Columns[46].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Day_Alarm_Comment", _clientLang);
		GridView1.Columns[47].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Week_Alarm_Enable", _clientLang);
		GridView1.Columns[48].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Week_Alarm_Value", _clientLang);
		GridView1.Columns[49].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Week_Alarm_Comment", _clientLang);
		GridView1.Columns[50].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Month_Alarm_Enable", _clientLang);
		GridView1.Columns[51].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Month_Alarm_Value", _clientLang);
		GridView1.Columns[52].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Month_Alarm_Comment", _clientLang);
		GridView1.Columns[53].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Year_Alarm_Enable", _clientLang);
		GridView1.Columns[54].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Year_Alarm_Value", _clientLang);
		GridView1.Columns[55].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Year_Alarm_Comment", _clientLang);
		GridView1.Columns[56].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Query", _clientLang);
		GridView1.Columns[57].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Hierarchy", _clientLang);
		GridView1.Columns[58].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "isSave", _clientLang);
		GridView1.Columns[59].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Condition", _clientLang);
		GridView1.Columns[60].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Scale", _clientLang);
		GridView1.Columns[61].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Offset", _clientLang);
		if (blnTWElectricity)
		{
			GridView1.Columns[68].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "EBMAP", _clientLang);
		}
		else
		{
			GridView1.Columns[68].Visible = false;
		}
		GridView1.Columns[62].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "DIACloud_DX_Register", _clientLang);
		GridView1.Columns[63].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "Abbreviation", _clientLang);
		GridView1.Columns[64].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "AFDD", _clientLang);
		GridView1.Columns[65].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "AFDDClassfication", _clientLang);
		GridView1.Columns[66].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "AFDDAbnormal", _clientLang);
		GridView1.Columns[67].HeaderText = DataHandlerCommon._GetXMLNode("DownloadTag.aspx.xml", "AFDDSuggestion", _clientLang);
		IList<short> source = (from a in DIAE_hierarchySQLRepository.GetHierTreeList1(DIAE_hierarchySQLRepository.getHierbyUser(text, DaoConst.KidValue).ToList())
			select a.hier_id).ToList();
		string text2 = "";
		if (source.Count() > 0)
		{
			text2 = " and PG.hier_id in(" + string.Join(",", source.ToArray()) + ") ";
		}
		string text3 = " SELECT 'None' as upty,Tag.TID, Tag.TagNM, EQ.EQNM, Tag.Reg, Tag.TP,";
		text3 += "case Tag.SU when '0' then 'Unsigned' else  'Signed' end as SU, Tag.SC, case Tag.IT when '0' then 'False' when '1' then 'True' else 'Shift' end as IT ,";
		text3 += " Tag.UN, Tag.RW, Tag.AE, '0' as TNM, Tag.CM, ";
		text3 += " CASE WHEN ISNULL(ALM.HHE,'')='' THEN '0' ELSE ALM.HHE END AS hhe, CASE WHEN ALM.HHV IS NULL THEN '0' ELSE ALM.HHV END AS hhv, CASE WHEN ALM.HHC IS NULL THEN '' ELSE ALM.HHC END AS hhc, ";
		text3 += " CASE WHEN ISNULL(ALM.HE,'')='' THEN '0' ELSE ALM.HE END AS he, CASE WHEN ALM.HV IS NULL THEN '0' ELSE ALM.HV END AS hv, CASE WHEN ALM.HC IS NULL THEN '' ELSE ALM.HC END AS hc, ";
		text3 += " CASE WHEN ISNULL(ALM.LE,'')='' THEN '0' ELSE ALM.LE END AS le, CASE WHEN ALM.LV IS NULL THEN '0' ELSE ALM.LV END AS lv, CASE WHEN ALM.LC IS NULL THEN '' ELSE ALM.LC END AS lc, ";
		text3 += " CASE WHEN ISNULL(ALM.LLE,'')='' THEN '0' ELSE ALM.LLE END AS lle, CASE WHEN ALM.LLV IS NULL THEN '0' ELSE ALM.LLV END AS llv, CASE WHEN ALM.LLC IS NULL THEN '' ELSE ALM.LLC END AS llc, ";
		text3 += " CASE WHEN ISNULL(ALM.PI,'')='' THEN '0' ELSE ALM.PI END AS pi, ";
		text3 += " CASE WHEN ISNULL(ALM.HPE,'')='' THEN '0' ELSE ALM.HPE END AS hpe, CASE WHEN ALM.HPV IS NULL THEN '0' ELSE ALM.HPV END AS hpv, CASE WHEN ALM.HPC IS NULL THEN '' ELSE ALM.HPC END AS hpc, ";
		text3 += " CASE WHEN ISNULL(ALM.LPE,'')='' THEN '0' ELSE ALM.LPE END AS lpe, CASE WHEN ALM.LPV IS NULL THEN '0' ELSE ALM.LPV END AS lpv, CASE WHEN ALM.LPC IS NULL THEN '' ELSE ALM.LPC END AS lpc, ";
		text3 += " CASE WHEN ISNULL(ALM.EE,'')='' THEN '0' ELSE ALM.EE END AS ee,CASE WHEN ISNULL(ALM.EEMD,'')='' THEN '0' ELSE ALM.EEMD END AS eemd, ";
		text3 += " CASE WHEN ISNULL(ALM.PE,'')='' THEN '0' ELSE ALM.PE END AS pe, CASE WHEN ALM.PV IS NULL THEN '0' ELSE ALM.PV END AS pv, CASE WHEN ALM.PC IS NULL THEN '' ELSE ALM.PC END AS pc, ";
		text3 += " CASE WHEN ISNULL(ALM.OE,'')='' THEN '0' ELSE ALM.OE END AS oe, CASE WHEN ALM.OV IS NULL THEN '0' ELSE ALM.OV END AS ov, CASE WHEN ALM.OC IS NULL THEN '' ELSE ALM.OC END AS oc, ";
		text3 += " CASE WHEN ISNULL(ALM.FE,'')='' THEN '0' ELSE ALM.FE END AS fe, CASE WHEN ALM.FV IS NULL THEN '0' ELSE ALM.FV END AS fv, CASE WHEN ALM.FC IS NULL THEN '' ELSE ALM.FC END AS fc, ";
		text3 += " CASE WHEN ISNULL(ALM.DE,'')='' THEN '0' ELSE ALM.DE END AS de, CASE WHEN ALM.DV IS NULL THEN '0' ELSE ALM.DV END AS dv, CASE WHEN ALM.DC IS NULL THEN '' ELSE ALM.DC END AS dc, ";
		text3 += " CASE WHEN ISNULL(ALM.WE,'')='' THEN '0' ELSE ALM.WE END AS we, CASE WHEN ALM.WV IS NULL THEN '0' ELSE ALM.WV END AS wv, CASE WHEN ALM.WC IS NULL THEN '' ELSE ALM.WC END AS wc, ";
		text3 += " CASE WHEN ISNULL(ALM.ME,'')='' THEN '0' ELSE ALM.ME END AS me, CASE WHEN ALM.MV IS NULL THEN '0' ELSE ALM.MV END AS mv, CASE WHEN ALM.MC IS NULL THEN '' ELSE ALM.MC END AS mc, ";
		text3 += " CASE WHEN ISNULL(ALM.YE,'')='' THEN '0' ELSE ALM.YE END AS ye, CASE WHEN ALM.YV IS NULL THEN '0' ELSE ALM.YV END AS yv, CASE WHEN ALM.YC IS NULL THEN '' ELSE ALM.YC END AS yc, ";
		text3 += " Tag.SEARCH, PG.hier_id, Tag.RE, Tag.IUID, Tag.SCALE, Tag.OFFSET, case Tag.TP when 'TWPEAK' then convert(varchar(2),EBMAP.ebmapid)+':'+EBSTY.name+EBTY.name when'TWOFFPEAK' then convert(varchar(2),EBMAP.ebmapid)+':'+EBSTY.name+EBTY.name when 'TWHALFPEAK' then convert(varchar(2),EBMAP.ebmapid)+':'+EBSTY.name+EBTY.name when 'TWFLOW' then convert(varchar(2),EBMAP.ebmapid)+':'+EBSTY.name+EBTY.name else '' end  as EBMAP ";
		text3 += ",Tag.DIACloudTagId ,Tag.abbreviation, Tag.AFDD,Tag.AFDDClassfication,Tag.AFDDAbnormal,Tag.AFDDSuggestion,EQ.tp as EqTp ";
		text3 += " FROM DIAE_tag as TAG LEFT JOIN ";
		text3 += " DIAE_eq as EQ ON TAG.EID = EQ.EID LEFT OUTER JOIN dbo.DIAE_pg as PG ON EQ.pgid = PG.pgid LEFT JOIN";
		text3 += " DIAE_alm as ALM ON Tag.TID = ALM.TID  ";
		text3 += " LEFT JOIN DIAE_EBMAP as EBMAP on EBMAP.ebmapid= TAG.tbid ";
		text3 += $" LEFT JOIN (select * from  DIAE_EBSTY_LANG where lang_id='{_clientLang}') as EBSTY on EBMAP.ebstyid =EBSTY.ebsty_id ";
		text3 += $" LEFT JOIN (select * from  DIAE_EBTY_LANG where lang_id='{_clientLang}') as EBTY on EBMAP.ebtyid =EBTY.ebty_id ";
		text3 = text3 + " WHERE Tag.DEL ='0' and EQ.RT <>'' and EQ.tp <> 'Visual' and TAG.it not in ('3','4') " + text2;
		text3 += " and EQ.RT in (select eid from DIAE_eq where eid in(select rt from DIAE_eq where rt <>'' and del<>'1')  and tp='ICS')";
		text3 += "union ";
		text3 += " SELECT 'None' as upty,Tag.TID, Tag.TagNM, EQ.EQNM, Tag.Reg, Tag.TP";
		text3 += ",case Tag.SU when '0' then 'Unsigned' else  'Signed' end as SU, Tag.SC,case Tag.IT when '0' then 'False'  when '1' then 'True' else 'Shift' end as IT , ";
		text3 += " Tag.UN, Tag.RW, Tag.AE, '0' as TNM, Tag.CM, ";
		text3 += " CASE WHEN ISNULL(ALM.HHE,'')='' THEN '0' ELSE ALM.HHE END AS hhe, CASE WHEN ALM.HHV IS NULL THEN '0' ELSE ALM.HHV END AS hhv, CASE WHEN ALM.HHC IS NULL THEN '' ELSE ALM.HHC END AS hhc, ";
		text3 += " CASE WHEN ISNULL(ALM.HE,'')='' THEN '0' ELSE ALM.HE END AS he, CASE WHEN ALM.HV IS NULL THEN '0' ELSE ALM.HV END AS hv, CASE WHEN ALM.HC IS NULL THEN '' ELSE ALM.HC END AS hc, ";
		text3 += " CASE WHEN ISNULL(ALM.LE,'')='' THEN '0' ELSE ALM.LE END AS le, CASE WHEN ALM.LV IS NULL THEN '0' ELSE ALM.LV END AS lv, CASE WHEN ALM.LC IS NULL THEN '' ELSE ALM.LC END AS lc, ";
		text3 += " CASE WHEN ISNULL(ALM.LLE,'')='' THEN '0' ELSE ALM.LLE END AS lle, CASE WHEN ALM.LLV IS NULL THEN '0' ELSE ALM.LLV END AS llv, CASE WHEN ALM.LLC IS NULL THEN '' ELSE ALM.LLC END AS llc, ";
		text3 += " CASE WHEN ISNULL(ALM.PI,'')='' THEN '0' ELSE ALM.PI END AS pi, ";
		text3 += " CASE WHEN ISNULL(ALM.HPE,'')='' THEN '0' ELSE ALM.HPE END AS hpe, CASE WHEN ALM.HPV IS NULL THEN '0' ELSE ALM.HPV END AS hpv, CASE WHEN ALM.HPC IS NULL THEN '' ELSE ALM.HPC END AS hpc, ";
		text3 += " CASE WHEN ISNULL(ALM.LPE,'')='' THEN '0' ELSE ALM.LPE END AS lpe, CASE WHEN ALM.LPV IS NULL THEN '0' ELSE ALM.LPV END AS lpv, CASE WHEN ALM.LPC IS NULL THEN '' ELSE ALM.LPC END AS lpc, ";
		text3 += " CASE WHEN ISNULL(ALM.EE,'')='' THEN '0' ELSE ALM.EE END AS ee,CASE WHEN ISNULL(ALM.EEMD,'')='' THEN '0' ELSE ALM.EEMD END AS eemd, ";
		text3 += " CASE WHEN ISNULL(ALM.PE,'')='' THEN '0' ELSE ALM.PE END AS pe, CASE WHEN ALM.PV IS NULL THEN '0' ELSE ALM.PV END AS pv, CASE WHEN ALM.PC IS NULL THEN '' ELSE ALM.PC END AS pc, ";
		text3 += " CASE WHEN ISNULL(ALM.OE,'')='' THEN '0' ELSE ALM.OE END AS oe, CASE WHEN ALM.OV IS NULL THEN '0' ELSE ALM.OV END AS ov, CASE WHEN ALM.OC IS NULL THEN '' ELSE ALM.OC END AS oc, ";
		text3 += " CASE WHEN ISNULL(ALM.FE,'')='' THEN '0' ELSE ALM.FE END AS fe, CASE WHEN ALM.FV IS NULL THEN '0' ELSE ALM.FV END AS fv, CASE WHEN ALM.FC IS NULL THEN '' ELSE ALM.FC END AS fc, ";
		text3 += " CASE WHEN ISNULL(ALM.DE,'')='' THEN '0' ELSE ALM.DE END AS de, CASE WHEN ALM.DV IS NULL THEN '0' ELSE ALM.DV END AS dv, CASE WHEN ALM.DC IS NULL THEN '' ELSE ALM.DC END AS dc, ";
		text3 += " CASE WHEN ISNULL(ALM.WE,'')='' THEN '0' ELSE ALM.WE END AS we, CASE WHEN ALM.WV IS NULL THEN '0' ELSE ALM.WV END AS wv, CASE WHEN ALM.WC IS NULL THEN '' ELSE ALM.WC END AS wc, ";
		text3 += " CASE WHEN ISNULL(ALM.ME,'')='' THEN '0' ELSE ALM.ME END AS me, CASE WHEN ALM.MV IS NULL THEN '0' ELSE ALM.MV END AS mv, CASE WHEN ALM.MC IS NULL THEN '' ELSE ALM.MC END AS mc, ";
		text3 += " CASE WHEN ISNULL(ALM.YE,'')='' THEN '0' ELSE ALM.YE END AS ye, CASE WHEN ALM.YV IS NULL THEN '0' ELSE ALM.YV END AS yv, CASE WHEN ALM.YC IS NULL THEN '' ELSE ALM.YC END AS yc, ";
		text3 += " Tag.SEARCH, PG.hier_id, Tag.RE, Tag.IUID, Tag.SCALE, Tag.OFFSET , '' as EBMAP ";
		text3 += ",Tag.DIACloudTagId,Tag.abbreviation, Tag.AFDD,Tag.AFDDClassfication,Tag.AFDDAbnormal,Tag.AFDDSuggestion,EQ.tp as EqTp  ";
		text3 += " FROM DIAE_tag as TAG LEFT JOIN ";
		text3 += " DIAE_eq as EQ ON TAG.EID = EQ.EID LEFT OUTER JOIN dbo.DIAE_pg as PG ON EQ.pgid = PG.pgid LEFT JOIN";
		text3 += " DIAE_alm as ALM ON Tag.TID = ALM.TID  ";
		text3 = text3 + " WHERE Tag.DEL ='0' and EQ.RT <>'' and EQ.tp <> 'Visual' and TAG.it not in ('3','4') " + text2;
		text3 += "and EQ.RT in (";
		text3 += "select eid from DIAE_eq where eid in (";
		text3 += "select eid  from DIAE_eq where eid in(select rt from DIAE_eq where rt <>'' and del<>'1')  and (tp='Router' or tp='DIALink')";
		text3 += "and rt in (select eid from DIAE_eq where tp='ICS')))";
		text3 += "union ";
		text3 += " SELECT 'None' as upty,Tag.TID, Tag.TagNM, EQ.EQNM, Tag.Reg, Tag.TP";
		text3 += ",case Tag.SU when '0' then 'Unsigned' else  'Signed' end as SU, Tag.SC,case Tag.IT when '0' then 'False'  when '1' then 'True' else 'Shift' end as IT , ";
		text3 += " Tag.UN, Tag.RW, Tag.AE, '0' as TNM, Tag.CM, ";
		text3 += " CASE WHEN ISNULL(ALM.HHE,'')='' THEN '0' ELSE ALM.HHE END AS hhe, CASE WHEN ALM.HHV IS NULL THEN '0' ELSE ALM.HHV END AS hhv, CASE WHEN ALM.HHC IS NULL THEN '' ELSE ALM.HHC END AS hhc, ";
		text3 += " CASE WHEN ISNULL(ALM.HE,'')='' THEN '0' ELSE ALM.HE END AS he, CASE WHEN ALM.HV IS NULL THEN '0' ELSE ALM.HV END AS hv, CASE WHEN ALM.HC IS NULL THEN '' ELSE ALM.HC END AS hc, ";
		text3 += " CASE WHEN ISNULL(ALM.LE,'')='' THEN '0' ELSE ALM.LE END AS le, CASE WHEN ALM.LV IS NULL THEN '0' ELSE ALM.LV END AS lv, CASE WHEN ALM.LC IS NULL THEN '' ELSE ALM.LC END AS lc, ";
		text3 += " CASE WHEN ISNULL(ALM.LLE,'')='' THEN '0' ELSE ALM.LLE END AS lle, CASE WHEN ALM.LLV IS NULL THEN '0' ELSE ALM.LLV END AS llv, CASE WHEN ALM.LLC IS NULL THEN '' ELSE ALM.LLC END AS llc, ";
		text3 += " CASE WHEN ISNULL(ALM.PI,'')='' THEN '0' ELSE ALM.PI END AS pi, ";
		text3 += " CASE WHEN ISNULL(ALM.HPE,'')='' THEN '0' ELSE ALM.HPE END AS hpe, CASE WHEN ALM.HPV IS NULL THEN '0' ELSE ALM.HPV END AS hpv, CASE WHEN ALM.HPC IS NULL THEN '' ELSE ALM.HPC END AS hpc, ";
		text3 += " CASE WHEN ISNULL(ALM.LPE,'')='' THEN '0' ELSE ALM.LPE END AS lpe, CASE WHEN ALM.LPV IS NULL THEN '0' ELSE ALM.LPV END AS lpv, CASE WHEN ALM.LPC IS NULL THEN '' ELSE ALM.LPC END AS lpc, ";
		text3 += " CASE WHEN ISNULL(ALM.EE,'')='' THEN '0' ELSE ALM.EE END AS ee,CASE WHEN ISNULL(ALM.EEMD,'')='' THEN '0' ELSE ALM.EEMD END AS eemd, ";
		text3 += " CASE WHEN ISNULL(ALM.PE,'')=''  THEN '0' ELSE ALM.PE END AS pe, CASE WHEN ALM.PV IS NULL THEN '0' ELSE ALM.PV END AS pv, CASE WHEN ALM.PC IS NULL THEN '' ELSE ALM.PC END AS pc, ";
		text3 += " CASE WHEN ISNULL(ALM.OE,'')='' THEN '0' ELSE ALM.OE END AS oe, CASE WHEN ALM.OV IS NULL THEN '0' ELSE ALM.OV END AS ov, CASE WHEN ALM.OC IS NULL THEN '' ELSE ALM.OC END AS oc, ";
		text3 += " CASE WHEN ISNULL(ALM.FE,'')='' THEN '0' ELSE ALM.FE END AS fe, CASE WHEN ALM.FV IS NULL THEN '0' ELSE ALM.FV END AS fv, CASE WHEN ALM.FC IS NULL THEN '' ELSE ALM.FC END AS fc, ";
		text3 += " CASE WHEN ISNULL(ALM.DE,'')='' THEN '0' ELSE ALM.DE END AS de, CASE WHEN ALM.DV IS NULL THEN '0' ELSE ALM.DV END AS dv, CASE WHEN ALM.DC IS NULL THEN '' ELSE ALM.DC END AS dc, ";
		text3 += " CASE WHEN ISNULL(ALM.WE,'')='' THEN '0' ELSE ALM.WE END AS we, CASE WHEN ALM.WV IS NULL THEN '0' ELSE ALM.WV END AS wv, CASE WHEN ALM.WC IS NULL THEN '' ELSE ALM.WC END AS wc, ";
		text3 += " CASE WHEN ISNULL(ALM.ME,'')='' THEN '0' ELSE ALM.ME END AS me, CASE WHEN ALM.MV IS NULL THEN '0' ELSE ALM.MV END AS mv, CASE WHEN ALM.MC IS NULL THEN '' ELSE ALM.MC END AS mc, ";
		text3 += " CASE WHEN ISNULL(ALM.YE,'')='' THEN '0' ELSE ALM.YE END AS ye, CASE WHEN ALM.YV IS NULL THEN '0' ELSE ALM.YV END AS yv, CASE WHEN ALM.YC IS NULL THEN '' ELSE ALM.YC END AS yc, ";
		text3 += " Tag.SEARCH, PG.hier_id, Tag.RE, Tag.IUID, Tag.SCALE, Tag.OFFSET ,'' as EBMAP ";
		text3 += ",Tag.DIACloudTagId,Tag.abbreviation , Tag.AFDD,Tag.AFDDClassfication,Tag.AFDDAbnormal,Tag.AFDDSuggestion,EQ.tp as EqTp  ";
		text3 += " FROM DIAE_tag as TAG LEFT JOIN ";
		text3 += " DIAE_eq as EQ ON TAG.EID = EQ.EID LEFT OUTER JOIN dbo.DIAE_pg as PG ON EQ.pgid = PG.pgid LEFT JOIN";
		text3 += " DIAE_alm as ALM ON Tag.TID = ALM.TID ";
		text3 = text3 + " WHERE Tag.DEL ='0' and EQ.tp = 'Visual' " + text2;
		string pError = "";
		DataTable dataTable = ADODBInterface.OpenDataTable(ConnStr, text3, out pError);
		BuildHierarchyPath();
		dataTable.Columns.Add("vPath", typeof(string));
		if (dataTable.Rows.Count > 0)
		{
			for (int num = 0; num <= dataTable.Rows.Count - 1; num++)
			{
				short key = Convert.ToInt16(dataTable.Rows[num]["hier_id"].ToString());
				HierarchyPathDict.TryGetValue(key, out var value);
				dataTable.Rows[num]["vPath"] = value;
				if (dataTable.Rows[num]["EqTp"].ToString() == "OPCUAC")
				{
					dataTable.Rows[num]["Reg"] = HttpUtility.HtmlDecode(dataTable.Rows[num]["Reg"].ToString());
				}
			}
		}
		GridView1.DataSource = dataTable;
		GridView1.DataBind();
		ExportEPPlus();
	}

	private void ExportEPPlus()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddf: Expected O, but got Unknown
		ExcelPackage val = new ExcelPackage();
		ExcelWorksheet val2 = val.Workbook.Worksheets.Add("Sheet1");
		if (GridView1.HeaderRow.Cells.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < GridView1.HeaderRow.Cells.Count; i++)
		{
			ExcelRange obj = val2.Cells[1, i + 1];
			ExcelFill fill = ((ExcelRangeBase)obj).Style.Fill;
			fill.PatternType = (ExcelFillStyle)1;
			fill.BackgroundColor.SetColor(Color.LightBlue);
			_ = ((ExcelRangeBase)obj).Style.HorizontalAlignment;
			((ExcelRangeBase)val2.Cells[1, i + 1]).AutoFitColumns();
			val2.Column(i + 1).Style.Locked = true;
			((ExcelRangeBase)val2.Cells[1, i + 1]).Value = GridView1.HeaderRow.Cells[i].Text.Replace("&nbsp;", "");
		}
		val2.View.FreezePanes(2, 1);
		for (int j = 0; j <= GridView1.Rows.Count - 1; j++)
		{
			for (int k = 0; k < GridView1.HeaderRow.Cells.Count; k++)
			{
				if (k != 65 && k != 66 && k != 67)
				{
					((ExcelRangeBase)val2.Cells[j + 2, k + 1]).Value = GridView1.Rows[j].Cells[k].Text.Replace("&nbsp;", "");
				}
				else
				{
					((ExcelRangeBase)val2.Cells[j + 2, k + 1]).Value = GridView1.Rows[j].Cells[k].Text.Replace("&nbsp;", "").Replace("&lt;br/&gt;", Environment.NewLine);
				}
				if (k == 4)
				{
					((ExcelRangeBase)val2.Cells[j + 2, k + 1]).Value = HttpUtility.HtmlDecode(GridView1.Rows[j].Cells[k].Text);
				}
			}
		}
		IExcelDataValidationList obj2 = val2.DataValidations.AddListValidation("A2:A65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj2).Formula.Values.Add("None");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj2).Formula.Values.Add("Add");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj2).Formula.Values.Add("Update");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj2).Formula.Values.Add("Delete");
		((IExcelDataValidation)obj2).ShowErrorMessage = true;
		((IExcelDataValidation)obj2).Error = "Select from List of Values ...";
		string pError = "";
		string pSql = "select eqnm from DIAE_eq where del<>'1' and tp not in ('ICS','Router') order by eqnm  ";
		DataTable dataTable = ADODBInterface.OpenDataTable(ConnStr, pSql, out pError);
		if (dataTable.Rows.Count > 0)
		{
			IExcelDataValidationList val3 = val2.DataValidations.AddListValidation("D2:D65534");
			ExcelWorksheet val4 = val.Workbook.Worksheets.Add("EQ");
			val4.Protection.IsProtected = true;
			val4.Hidden = (eWorkSheetHidden)1;
			for (int l = 0; l <= dataTable.Rows.Count - 1; l++)
			{
				((ExcelRangeBase)val4.Cells[l + 1, 1]).Value = dataTable.Rows[l]["eqnm"].ToString();
			}
			val2.Names.Add("EQNM", (ExcelRangeBase)(object)val4.Cells["A1:A" + dataTable.Rows.Count]);
			((IExcelDataValidationFormula)((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)val3).Formula).ExcelFormula = "EQNM";
			((IExcelDataValidation)val3).ShowErrorMessage = true;
			((IExcelDataValidation)val3).Error = "Select from List of Values ...";
		}
		IExcelDataValidationList val5 = val2.DataValidations.AddListValidation("F2:F65534");
		pSql = "select vl from DIAE_pmt  where  pnm='TAGDT'  ";
		dataTable = ADODBInterface.OpenDataTable(ConnStr, pSql, out pError);
		if (dataTable.Rows.Count > 0)
		{
			ExcelWorksheet val6 = val.Workbook.Worksheets.Add("UNIT");
			val6.Protection.IsProtected = true;
			val6.Hidden = (eWorkSheetHidden)1;
			string[] array = dataTable.Rows[0][0].ToString().Split(';');
			for (int m = 0; m <= array.Length - 1; m++)
			{
				((ExcelRangeBase)val6.Cells[m + 1, 1]).Value = array[m];
			}
			val2.Names.Add("Datatype", (ExcelRangeBase)(object)val6.Cells["A1:A" + array.Length]);
			((IExcelDataValidationFormula)((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)val5).Formula).ExcelFormula = "Datatype";
			((IExcelDataValidation)val5).ShowErrorMessage = true;
			((IExcelDataValidation)val5).Error = "Select from List of Values ...";
		}
		IExcelDataValidationList obj3 = val2.DataValidations.AddListValidation("G2:G65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj3).Formula.Values.Add("Unsigned");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj3).Formula.Values.Add("Signed");
		((IExcelDataValidation)obj3).ShowErrorMessage = true;
		((IExcelDataValidation)obj3).Error = "Select from List of Values ...";
		IExcelDataValidationList obj4 = val2.DataValidations.AddListValidation("H2:H65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj4).Formula.Values.Add("True");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj4).Formula.Values.Add("False");
		((IExcelDataValidation)obj4).ShowErrorMessage = true;
		((IExcelDataValidation)obj4).Error = "Select from List of Values ...";
		IExcelDataValidationList val7 = val2.DataValidations.AddListValidation("J2:J65534");
		pSql = "select unm from DIAE_un   ";
		dataTable = ADODBInterface.OpenDataTable(ConnStr, pSql, out pError);
		if (dataTable.Rows.Count > 0)
		{
			ExcelWorksheet val8 = val.Workbook.Worksheets.Add("un");
			val8.Protection.IsProtected = true;
			val8.Hidden = (eWorkSheetHidden)1;
			for (int n = 0; n <= dataTable.Rows.Count - 1; n++)
			{
				((ExcelRangeBase)val8.Cells[n + 1, 1]).Value = dataTable.Rows[n]["unm"].ToString();
			}
			val2.Names.Add("unm", (ExcelRangeBase)(object)val8.Cells["A1:A" + dataTable.Rows.Count]);
			((IExcelDataValidationFormula)((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)val7).Formula).ExcelFormula = "unm";
			((IExcelDataValidation)val7).ShowErrorMessage = true;
			((IExcelDataValidation)val7).Error = "Select from List of Values ...";
		}
		IExcelDataValidationList obj5 = val2.DataValidations.AddListValidation("K2:K65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj5).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj5).Formula.Values.Add("2");
		((IExcelDataValidation)obj5).ShowErrorMessage = true;
		((IExcelDataValidation)obj5).Error = "Select from List of Values ...";
		IExcelDataValidationList obj6 = val2.DataValidations.AddListValidation("L2:L65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj6).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj6).Formula.Values.Add("1");
		((IExcelDataValidation)obj6).ShowErrorMessage = true;
		((IExcelDataValidation)obj6).Error = "Select from List of Values ...";
		IExcelDataValidationList obj7 = val2.DataValidations.AddListValidation("O2:O65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj7).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj7).Formula.Values.Add("1");
		((IExcelDataValidation)obj7).ShowErrorMessage = true;
		((IExcelDataValidation)obj7).Error = "Select from List of Values ...";
		IExcelDataValidationList obj8 = val2.DataValidations.AddListValidation("R2:R65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj8).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj8).Formula.Values.Add("1");
		((IExcelDataValidation)obj8).ShowErrorMessage = true;
		((IExcelDataValidation)obj8).Error = "Select from List of Values ...";
		IExcelDataValidationList obj9 = val2.DataValidations.AddListValidation("U2:U65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj9).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj9).Formula.Values.Add("1");
		((IExcelDataValidation)obj9).ShowErrorMessage = true;
		((IExcelDataValidation)obj9).Error = "Select from List of Values ...";
		IExcelDataValidationList obj10 = val2.DataValidations.AddListValidation("X2:X65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj10).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj10).Formula.Values.Add("1");
		((IExcelDataValidation)obj10).ShowErrorMessage = true;
		((IExcelDataValidation)obj10).Error = "Select from List of Values ...";
		IExcelDataValidationList obj11 = val2.DataValidations.AddListValidation("AB2:AB65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj11).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj11).Formula.Values.Add("1");
		((IExcelDataValidation)obj11).ShowErrorMessage = true;
		((IExcelDataValidation)obj11).Error = "Select from List of Values ...";
		IExcelDataValidationList obj12 = val2.DataValidations.AddListValidation("AE2:AE65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj12).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj12).Formula.Values.Add("1");
		((IExcelDataValidation)obj12).ShowErrorMessage = true;
		((IExcelDataValidation)obj12).Error = "Select from List of Values ...";
		IExcelDataValidationList obj13 = val2.DataValidations.AddListValidation("AH2:AH65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj13).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj13).Formula.Values.Add("1");
		((IExcelDataValidation)obj13).ShowErrorMessage = true;
		((IExcelDataValidation)obj13).Error = "Select from List of Values ...";
		IExcelDataValidationList obj14 = val2.DataValidations.AddListValidation("AJ2:AJ65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj14).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj14).Formula.Values.Add("1");
		((IExcelDataValidation)obj14).ShowErrorMessage = true;
		((IExcelDataValidation)obj14).Error = "Select from List of Values ...";
		IExcelDataValidationList obj15 = val2.DataValidations.AddListValidation("AM2:AM65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj15).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj15).Formula.Values.Add("1");
		((IExcelDataValidation)obj15).ShowErrorMessage = true;
		((IExcelDataValidation)obj15).Error = "Select from List of Values ...";
		IExcelDataValidationList obj16 = val2.DataValidations.AddListValidation("AP2:AP65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj16).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj16).Formula.Values.Add("1");
		((IExcelDataValidation)obj16).ShowErrorMessage = true;
		((IExcelDataValidation)obj16).Error = "Select from List of Values ...";
		IExcelDataValidationList obj17 = val2.DataValidations.AddListValidation("AS2:AS65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj17).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj17).Formula.Values.Add("1");
		((IExcelDataValidation)obj17).ShowErrorMessage = true;
		((IExcelDataValidation)obj17).Error = "Select from List of Values ...";
		IExcelDataValidationList obj18 = val2.DataValidations.AddListValidation("AV2:AV65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj18).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj18).Formula.Values.Add("1");
		((IExcelDataValidation)obj18).ShowErrorMessage = true;
		((IExcelDataValidation)obj18).Error = "Select from List of Values ...";
		IExcelDataValidationList obj19 = val2.DataValidations.AddListValidation("AY2:AY65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj19).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj19).Formula.Values.Add("1");
		((IExcelDataValidation)obj19).ShowErrorMessage = true;
		((IExcelDataValidation)obj19).Error = "Select from List of Values ...";
		IExcelDataValidationList obj20 = val2.DataValidations.AddListValidation("BB2:BB65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj20).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj20).Formula.Values.Add("1");
		((IExcelDataValidation)obj20).ShowErrorMessage = true;
		((IExcelDataValidation)obj20).Error = "Select from List of Values ...";
		IExcelDataValidationList obj21 = val2.DataValidations.AddListValidation("BE2:BE65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj21).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj21).Formula.Values.Add("1");
		((IExcelDataValidation)obj21).ShowErrorMessage = true;
		((IExcelDataValidation)obj21).Error = "Select from List of Values ...";
		IExcelDataValidationList val9 = val2.DataValidations.AddListValidation("BF2:BF65534");
		BuildHierarchyPath();
		ExcelWorksheet val10 = val.Workbook.Worksheets.Add("hierarchyMap");
		val10.Hidden = (eWorkSheetHidden)1;
		int num = 0;
		foreach (KeyValuePair<int, string> item in HierarchyPathDict)
		{
			((ExcelRangeBase)val10.Cells[num + 1, 1]).Value = item.Value;
			((ExcelRangeBase)val10.Cells[num + 1, 2]).Value = item.Key;
			num++;
		}
		val2.Names.Add("Hierarchy", (ExcelRangeBase)(object)val10.Cells["A1: A" + num]);
		((IExcelDataValidationFormula)((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)val9).Formula).ExcelFormula = "hierarchyMap!$A$1:$A$" + num;
		((IExcelDataValidation)val9).ShowErrorMessage = true;
		((IExcelDataValidation)val9).Error = "Select from List of Values ...";
		IExcelDataValidationList obj22 = val2.DataValidations.AddListValidation("BG2:BG65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj22).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj22).Formula.Values.Add("1");
		((IExcelDataValidation)obj22).ShowErrorMessage = true;
		((IExcelDataValidation)obj22).Error = "Select from List of Values ...";
		if (blnTWElectricity)
		{
			IExcelDataValidationList val11 = val2.DataValidations.AddListValidation("BQ2:BQ65534");
			int pTotal = 0;
			IEnumerable<DIAE_ebmapMapModel> collectionBy = DIAE_ebmapSQLRepository.GetCollectionBy(new DIAE_ebmapQbeModel
			{
				lang = _clientLang,
				OrderBy = "b.name,c.name"
			}, out pTotal);
			if (pTotal > 0)
			{
				ExcelWorksheet val12 = val.Workbook.Worksheets.Add("ebmap");
				val12.Protection.IsProtected = true;
				val12.Hidden = (eWorkSheetHidden)1;
				int num2 = 0;
				foreach (DIAE_ebmapMapModel item2 in collectionBy)
				{
					((ExcelRangeBase)val12.Cells[num2 + 1, 1]).Value = item2.ebmapid + ":" + item2.ebstyname + item2.ebtyname;
					num2++;
				}
				val2.Names.Add("EBMAP", (ExcelRangeBase)(object)val12.Cells["A1:A" + pTotal]);
				((IExcelDataValidationFormula)((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)val11).Formula).ExcelFormula = "EBMAP";
				((IExcelDataValidation)val11).ShowErrorMessage = true;
				((IExcelDataValidation)val11).Error = "Select from List of Values ...";
			}
		}
		IExcelDataValidationList obj23 = val2.DataValidations.AddListValidation("BM2:BM65534");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj23).Formula.Values.Add("0");
		((IExcelDataValidationWithFormula<IExcelDataValidationFormulaList>)(object)obj23).Formula.Values.Add("1");
		((IExcelDataValidation)obj23).ShowErrorMessage = true;
		((IExcelDataValidation)obj23).Error = "Select from List of Values ...";
		base.Response.Clear();
		base.Response.AddHeader("content-disposition", "attachment; filename=TAG_IN.xlsx");
		base.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		base.Response.BinaryWrite(val.GetAsByteArray());
		base.Response.End();
	}

	private static void BuildHierarchyPath()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		int pTotal;
		List<DIAE_hierarchyMapModel> source = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			OrderBy = "hier_id"
		}, out pTotal).ToList();
		HierarchyDict.Clear();
		HierarchyPathDict.Clear();
		foreach (DIAE_hierarchyMapModel item in source.Where((DIAE_hierarchyMapModel node) => !HierarchyDict.ContainsKey(node.hier_id)))
		{
			HierarchyDict.Add(item.hier_id, item);
		}
		foreach (KeyValuePair<int, DIAE_hierarchyMapModel> item2 in HierarchyDict)
		{
			DIAE_hierarchyMapModel value = item2.Value;
			List<string> list = new List<string>();
			while (value.parent >= 0)
			{
				list.Add(value.name);
				if (!HierarchyDict.TryGetValue(value.parent, out value))
				{
					break;
				}
			}
			list.Reverse();
			if (!HierarchyPathDict.ContainsKey(item2.Key))
			{
				HierarchyPathDict.Add(item2.Key, string.Join("/", list));
			}
		}
	}

	protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
	{
		if (!blnTWElectricity)
		{
			e.Row.Cells[63].Visible = false;
		}
	}
}
