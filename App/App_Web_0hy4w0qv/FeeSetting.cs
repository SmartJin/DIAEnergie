using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using AjaxControlToolkit;
using ASP;
using Dapper;
using DiaConst;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.ViewModels.QbeModels;

public class FeeSetting : Page, IRequiresSessionState
{
	protected ToolkitScriptManager ToolkitScriptManager1;

	protected Label Label7;

	protected Panel Panel10;

	protected Label Label167;

	protected DropDownList ddlType;

	protected DropDownList ddlSubType;

	protected Button btnPowerSave;

	protected Button btnSummerAssign;

	protected Button btnOffPeakDate;

	protected Label lblMAPID;

	protected Label lblFeeMessage;

	protected Panel Panel40;

	protected Label Label262;

	protected TextBox txtSummerSDate;

	protected CalendarExtender CalendarExtender2;

	protected TextBox txtSummerEDate;

	protected CalendarExtender CalendarExtender3;

	protected Label Label269;

	protected TextBox txtPFBasic;

	protected Label Label263;

	protected TextBox txtCapacity;

	protected Label Label268;

	protected TextBox txtAssignDateS;

	protected CalendarExtender CalendarExtender4;

	protected TextBox txtAssignDateE;

	protected CalendarExtender CalendarExtender5;

	protected Button btnAssignAdd;

	protected GridView GridView1;

	protected Panel Panel27;

	protected Label Label270;

	protected TextBox txtPFH;

	protected Label Label264;

	protected Label Label267;

	protected TextBox txtCapacity0;

	protected Label Label93;

	protected TextBox txtOffPeakDateS;

	protected CalendarExtender CalendarExtender1;

	protected TextBox txtOffPeakDateE;

	protected CalendarExtender CalendarExtender6;

	protected Button btnOffPeakDateAdd;

	protected GridView GridView27;

	protected Panel Panel41;

	protected Label Label271;

	protected TextBox txtPFL;

	protected Label Label265;

	protected TextBox txtCapacity1;

	protected Label lblFeeMessage0;

	protected Label Label19;

	protected TextBox txtPFfree;

	protected Label Label266;

	protected TextBox txtCapacity2;

	protected Button btnPowerSave0;

	protected Panel Panel18;

	protected Label Label272;

	protected Label Label273;

	protected DropDownList ddl15DayPeakSHour;

	protected DropDownList ddl15DayPeakSMin;

	protected DropDownList ddl15DayPeakEHour;

	protected DropDownList ddl15DayPeakEMin;

	protected Button btnTimeAdd5;

	protected GridView GridView2;

	protected Panel Panel1;

	protected Label Label274;

	protected Label Label275;

	protected DropDownList ddl15DayHalfSHour;

	protected DropDownList ddl15DayHalfSMin;

	protected DropDownList ddl15DayHalfEHour;

	protected DropDownList ddl15DayHalfEMin;

	protected Button btnTimeAdd3;

	protected GridView GridView3;

	protected Panel Panel2;

	protected Label Label82;

	protected Label Label83;

	protected DropDownList ddlNon15DayHalfSHour;

	protected DropDownList ddlNon15DayHalfSMin;

	protected DropDownList ddlNon15DayHalfEHour;

	protected DropDownList ddlNon15DayHalfEMin;

	protected Button btnTimeAdd31;

	protected GridView GridView23;

	protected Panel Panel36;

	protected Label Label75;

	protected Label Label81;

	protected DropDownList ddlNon15DayPeakSHour;

	protected DropDownList ddlNon15DayPeakSMin;

	protected DropDownList ddlNon15DayPeakEHour;

	protected DropDownList ddlNon15DayPeakEMin;

	protected Button btnTimeAdd51;

	protected GridView GridView22;

	protected Panel Panel35;

	protected Label Label282;

	protected Label Label283;

	protected DropDownList ddlSunDayOffSHour;

	protected DropDownList ddlSunDayOffSMin;

	protected DropDownList ddlSunDayOffEHour;

	protected DropDownList ddlSunDayOffEMin;

	protected Button btnTimeAdd0;

	protected GridView GridView7;

	protected Panel Panel6;

	protected Label Label94;

	protected Label Label106;

	protected DropDownList ddlNonSunDayOffSHour;

	protected DropDownList ddlNonSunDayOffSMin;

	protected DropDownList ddlNonSunDayOffEHour;

	protected DropDownList ddlNonSunDayOffEMin;

	protected Button btnTimeAdd01;

	protected GridView GridView28;

	protected Panel Panel42;

	protected Label Label109;

	protected Label Label110;

	protected DropDownList ddlNonSunDay2OffSHour;

	protected DropDownList ddlNonSunDay2OffSMin;

	protected DropDownList ddlNonSunDay2OffEHour;

	protected DropDownList ddlNonSunDay2OffEMin;

	protected Button btnTimeAdd101;

	protected GridView GridView29;

	protected Panel Panel43;

	protected Label Label276;

	protected Label Label277;

	protected DropDownList ddl15DayOffSHour;

	protected DropDownList ddl15DayOffSMin;

	protected DropDownList ddl15DayOffEHour;

	protected DropDownList ddl15DayOffEMin;

	protected Button btnTimeAdd4;

	protected GridView GridView4;

	protected Panel Panel3;

	protected Label Label84;

	protected Label Label85;

	protected DropDownList ddlNon15DayOffSHour;

	protected DropDownList ddlNon15DayOffSMin;

	protected DropDownList ddlNon15DayOffEHour;

	protected DropDownList ddlNon15DayOffEMin;

	protected Button btnTimeAdd41;

	protected GridView GridView24;

	protected Panel Panel37;

	protected Label Label278;

	protected Label Label279;

	protected DropDownList ddlSatDayHalfSHour;

	protected DropDownList ddlSatDayHalfSMin;

	protected DropDownList ddlSatDayHalfEHour;

	protected DropDownList ddlSatDayHalfEMin;

	protected Button btnTimeAdd2;

	protected GridView GridView5;

	protected Panel Panel4;

	protected Label Label86;

	protected Label Label87;

	protected DropDownList ddlNonSatDayHalfSHour;

	protected DropDownList ddlNonSatDayHalfSMin;

	protected DropDownList ddlNonSatDayHalfEHour;

	protected DropDownList ddlNonSatDayHalfEMin;

	protected Button btnTimeAdd21;

	protected GridView GridView25;

	protected Panel Panel38;

	protected Label Label280;

	protected Label Label281;

	protected DropDownList ddlSatDayOffSHour;

	protected DropDownList ddlSatDayOffSMin;

	protected DropDownList ddlSatDayOffEHour;

	protected DropDownList ddlSatDayOffEMin;

	protected Button btnTimeAdd1;

	protected GridView GridView6;

	protected Panel Panel5;

	protected Label Label88;

	protected Label Label89;

	protected DropDownList ddlNonSatDayOffSHour;

	protected DropDownList ddlNonSatDayOffSMin;

	protected DropDownList ddlNonSatDayOffEHour;

	protected DropDownList ddlNonSatDayOffEMin;

	protected Button btnTimeAdd1111;

	protected GridView GridView26;

	protected Panel Panel39;

	protected Label Label284;

	protected Label Label285;

	protected Label Label286;

	protected DropDownList ddl15DayHalfSHourE;

	protected DropDownList ddl15DayHalfSMinE;

	protected DropDownList ddl15DayHalfEHourE;

	protected DropDownList ddl15DayHalfEMinE;

	protected Button btnTimeAdd6;

	protected GridView GridView8;

	protected Panel Panel7;

	protected Label Label287;

	protected Label Label288;

	protected Label Label289;

	protected DropDownList ddl15DayHalfSHourN;

	protected DropDownList ddl15DayHalfSMinN;

	protected DropDownList ddl15DayHalfEHourN;

	protected DropDownList ddl15DayHalfEMinN;

	protected Button btnTimeAdd7;

	protected GridView GridView9;

	protected Panel Panel8;

	protected Label Label290;

	protected Label Label292;

	protected Label Label291;

	protected DropDownList ddl15Day2PeakSHour;

	protected DropDownList ddl15Day2PeakSMin;

	protected DropDownList ddl15Day2PeakEHour;

	protected DropDownList ddl15Day2PeakEMin;

	protected Button btnTimeAdd8;

	protected GridView GridView10;

	protected Panel Panel9;

	protected Label Label55;

	protected Label Label56;

	protected Label Label74;

	protected DropDownList ddlNon15Day2PeakSHour;

	protected DropDownList ddlNon15Day2PeakSMin;

	protected DropDownList ddlNon15Day2PeakEHour;

	protected DropDownList ddlNon15Day2PeakEMin;

	protected Button btnTimeAdd81;

	protected GridView GridView21;

	protected Panel Panel34;

	protected Label Label16;

	protected Label Label17;

	protected DropDownList ddl15Day2HalfSHour;

	protected DropDownList ddl15Day2HalfSMin;

	protected DropDownList ddl15Day2HalfEHour;

	protected DropDownList ddl15Day2HalfEMin;

	protected Button btnTimeAdd13;

	protected GridView GridView17;

	protected Panel Panel30;

	protected Label Label1;

	protected Label Label2;

	protected Label Label3;

	protected DropDownList ddl15Day2HalfSHourN;

	protected DropDownList ddl15Day2HalfSMinN;

	protected DropDownList ddl15Day2HalfEHourN;

	protected DropDownList ddl15Day2HalfEMinN;

	protected Button btnTimeAdd17;

	protected GridView GridView11;

	protected Panel Panel12;

	protected Label Label14;

	protected Label Label15;

	protected DropDownList ddl15Day2OffSHour;

	protected DropDownList ddl15Day2OffSMin;

	protected DropDownList ddl15Day2OffEHour;

	protected DropDownList ddl15Day2OffEMin;

	protected Button btnTimeAdd14;

	protected GridView GridView16;

	protected Panel Panel29;

	protected Label Label24;

	protected Label Label26;

	protected DropDownList ddlNon15Day2OffSHour;

	protected DropDownList ddlNon15Day2OffSMin;

	protected DropDownList ddlNon15Day2OffEHour;

	protected DropDownList ddlNon15Day2OffEMin;

	protected Button btnTimeAdd141;

	protected GridView GridView20;

	protected Panel Panel33;

	protected Label Label12;

	protected Label Label13;

	protected DropDownList ddlSatDay2HalfSHour;

	protected DropDownList ddlSatDay2HalfSMin;

	protected DropDownList ddlSatDay2HalfEHour;

	protected DropDownList ddlSatDay2HalfEMin;

	protected Button btnTimeAdd12;

	protected GridView GridView15;

	protected Panel Panel17;

	protected Label Label20;

	protected Label Label21;

	protected DropDownList ddlNonSatDay2HalfSHour;

	protected DropDownList ddlNonSatDay2HalfSMin;

	protected DropDownList ddlNonSatDay2HalfEHour;

	protected DropDownList ddlNonSatDay2HalfEMin;

	protected Button btnTimeAdd121;

	protected GridView GridView18;

	protected Panel Panel31;

	protected Label Label10;

	protected Label Label11;

	protected DropDownList ddlSatDay2OffSHour;

	protected DropDownList ddlSatDay2OffSMin;

	protected DropDownList ddlSatDay2OffEHour;

	protected DropDownList ddlSatDay2OffEMin;

	protected Button btnTimeAdd11;

	protected GridView GridView14;

	protected Panel Panel16;

	protected Label Label22;

	protected Label Label23;

	protected DropDownList ddlNonSatDay2OffSHour;

	protected DropDownList ddlNonSatDay2OffSMin;

	protected DropDownList ddlNonSatDay2OffEHour;

	protected DropDownList ddlNonSatDay2OffEMin;

	protected Button btnTimeAdd111;

	protected GridView GridView19;

	protected Panel Panel32;

	protected Label Label4;

	protected Label Label5;

	protected Label Label6;

	protected DropDownList ddl15Day2HalfSHourE;

	protected DropDownList ddl15Day2HalfSMinE;

	protected DropDownList ddl15Day2HalfEHourE;

	protected DropDownList ddl15Day2HalfEMinE;

	protected Button btnTimeAdd16;

	protected GridView GridView12;

	protected Panel Panel14;

	protected Label Label8;

	protected Label Label9;

	protected DropDownList ddlSunDay2OffSHour;

	protected DropDownList ddlSunDay2OffSMin;

	protected DropDownList ddlSunDay2OffEHour;

	protected DropDownList ddlSunDay2OffEMin;

	protected Button btnTimeAdd10;

	protected GridView GridView13;

	protected Panel Panel15;

	protected Table Table1;

	protected Panel Panel28;

	protected Panel Panel13;

	protected Label Label31;

	protected Label Label30;

	protected Label Label28;

	protected Label Label29;

	protected Label Label32;

	protected Label Label33;

	protected Label Label35;

	protected Label Label39;

	protected TextBox TextBox1;

	protected TextBox TextBox13;

	protected Label Label36;

	protected Label Label40;

	protected TextBox TextBox2;

	protected TextBox TextBox14;

	protected Label Label37;

	protected Label Label41;

	protected TextBox TextBox3;

	protected TextBox TextBox15;

	protected Label Label38;

	protected Label Label42;

	protected TextBox TextBox4;

	protected TextBox TextBox16;

	protected Label Label34;

	protected Label Label57;

	protected Label Label58;

	protected Label Label77;

	protected Label Summer15_Peak31;

	protected Label Summer15_Peak32;

	protected Label Summer15_Peak33;

	protected Label Summer15_Peak34;

	protected Label Label43;

	protected TextBox TextBox5;

	protected TextBox TextBox17;

	protected Label Label61;

	protected Label Label78;

	protected Label Summer15_HalfPeak31;

	protected Label Summer15_HalfPeak32;

	protected Label Summer15_HalfPeak33;

	protected Label Summer15_HalfPeak34;

	protected Label Label44;

	protected TextBox TextBox6;

	protected TextBox TextBox18;

	protected Label Label79;

	protected Label Summer15_HalfPeakE1;

	protected Label Summer15_HalfPeakE2;

	protected Label Summer15_HalfPeakE3;

	protected Label Summer15_HalfPeakE4;

	protected Label Label45;

	protected TextBox TextBox7;

	protected TextBox TextBox19;

	protected Label Label80;

	protected Label NonSummer15_HalfPeak31;

	protected Label NonSummer15_HalfPeak32;

	protected Label NonSummer15_HalfPeak33;

	protected Label NonSummer15_HalfPeak34;

	protected Label Label46;

	protected TextBox TextBox8;

	protected TextBox TextBox20;

	protected Label Label66;

	protected Label Label294;

	protected Label Summer15_OffPeak331;

	protected Label Summer15_OffPeak332;

	protected Label Summer15_OffPeak333;

	protected Label Summer15_OffPeak334;

	protected Label Label47;

	protected TextBox TextBox9;

	protected TextBox TextBox21;

	protected Label Label293;

	protected Label NonSummer15_OffPeak3331;

	protected Label NonSummer15_OffPeak3332;

	protected Label NonSummer15_OffPeak3333;

	protected Label NonSummer15_OffPeak3334;

	protected Label Label300;

	protected TextBox TextBox116;

	protected TextBox TextBox117;

	protected Label Label71;

	protected Label Label76;

	protected Label Label295;

	protected Label Summer6_HalfPeak331;

	protected Label Summer6_HalfPeak332;

	protected Label Summer6_HalfPeak333;

	protected Label Summer6_HalfPeak334;

	protected Label Label48;

	protected TextBox TextBox10;

	protected TextBox TextBox22;

	protected Label Label298;

	protected Label NonSummer6_HalfPeak3331;

	protected Label NonSummer6_HalfPeak3332;

	protected Label NonSummer6_HalfPeak3333;

	protected Label NonSummer6_HalfPeak3334;

	protected Label Label299;

	protected TextBox TextBox118;

	protected TextBox TextBox119;

	protected Label Label69;

	protected Label Label297;

	protected Label Summer6_OffPeak331;

	protected Label Summer6_OffPeak332;

	protected Label Summer6_OffPeak333;

	protected Label Summer6_OffPeak334;

	protected Label Label49;

	protected TextBox TextBox11;

	protected TextBox TextBox23;

	protected Label Label296;

	protected Label NonSummer6_OffPeak3331;

	protected Label NonSummer6_OffPeak3332;

	protected Label NonSummer6_OffPeak3333;

	protected Label NonSummer6_OffPeak3334;

	protected Label Label301;

	protected TextBox TextBox120;

	protected TextBox TextBox121;

	protected Label Label73;

	protected Label Label70;

	protected Label Label324;

	protected Label Summer7_OffPeak331;

	protected Label Summer7_OffPeak332;

	protected Label Summer7_OffPeak333;

	protected Label Summer7_OffPeak334;

	protected Label Label67;

	protected TextBox TextBox12;

	protected Label Label325;

	protected Label NonSummer7_OffPeak331;

	protected Label NonSummer7_OffPeak332;

	protected Label NonSummer7_OffPeak333;

	protected Label NonSummer7_OffPeak334;

	protected Label Label330;

	protected TextBox TextBox24;

	protected Panel Panel19;

	protected Label Label18;

	protected Label Label25;

	protected Label Label50;

	protected Label Label51;

	protected Label Label52;

	protected Label Label53;

	protected Label Label54;

	protected Label Label59;

	protected TextBox TextBox25;

	protected TextBox TextBox36;

	protected Label Label60;

	protected Label Label62;

	protected TextBox TextBox26;

	protected TextBox TextBox37;

	protected Label Label63;

	protected Label Label64;

	protected TextBox TextBox27;

	protected TextBox TextBox38;

	protected Label Label65;

	protected Label Label68;

	protected TextBox TextBox28;

	protected TextBox TextBox39;

	protected Label Label72;

	protected Label Label90;

	protected Label Label91;

	protected Label Label92;

	protected Label Summer15_Peak1;

	protected Label Summer15_Peak2;

	protected Label Summer15_Peak3;

	protected Label Summer15_Peak4;

	protected Label Label95;

	protected TextBox TextBox29;

	protected TextBox TextBox40;

	protected Label Label96;

	protected Label Label102;

	protected Label Summer15_HalfPeak1;

	protected Label Summer15_HalfPeak2;

	protected Label Summer15_HalfPeak3;

	protected Label Summer15_HalfPeak4;

	protected Label Label104;

	protected TextBox TextBox30;

	protected TextBox TextBox41;

	protected Label Label105;

	protected Label NonSummer15_HalfPeak1;

	protected Label NonSummer15_HalfPeak2;

	protected Label NonSummer15_HalfPeak3;

	protected Label NonSummer15_HalfPeak4;

	protected Label Label107;

	protected TextBox TextBox31;

	protected TextBox TextBox42;

	protected Label Label108;

	protected Label Label302;

	protected Label Summer15_OffPeak31;

	protected Label Summer15_OffPeak32;

	protected Label Summer15_OffPeak33;

	protected Label Summer15_OffPeak34;

	protected Label Label111;

	protected TextBox TextBox32;

	protected TextBox TextBox43;

	protected Label Label304;

	protected Label NonSummer15_OffPeak31;

	protected Label NonSummer15_OffPeak32;

	protected Label NonSummer15_OffPeak33;

	protected Label NonSummer15_OffPeak34;

	protected Label Label308;

	protected TextBox TextBox122;

	protected TextBox TextBox123;

	protected Label Label112;

	protected Label Label113;

	protected Label Label303;

	protected Label Summer6_HalfPeak31;

	protected Label Summer6_HalfPeak32;

	protected Label Summer6_HalfPeak33;

	protected Label Summer6_HalfPeak34;

	protected Label Label115;

	protected TextBox TextBox33;

	protected TextBox TextBox44;

	protected Label Label305;

	protected Label NonSummer6_HalfPeak31;

	protected Label NonSummer6_HalfPeak32;

	protected Label NonSummer6_HalfPeak33;

	protected Label NonSummer6_HalfPeak34;

	protected Label Label309;

	protected TextBox TextBox124;

	protected TextBox TextBox125;

	protected Label Label116;

	protected Label Label307;

	protected Label Summer6_OffPeak31;

	protected Label Summer6_OffPeak32;

	protected Label Summer6_OffPeak33;

	protected Label Summer6_OffPeak34;

	protected Label Label119;

	protected TextBox TextBox34;

	protected TextBox TextBox45;

	protected Label Label306;

	protected Label NonSummer6_OffPeak31;

	protected Label NonSummer6_OffPeak32;

	protected Label NonSummer6_OffPeak33;

	protected Label NonSummer6_OffPeak34;

	protected Label Label310;

	protected TextBox TextBox126;

	protected TextBox TextBox127;

	protected Label Label120;

	protected Label Label121;

	protected Label Label326;

	protected Label Summer7_OffPeak31;

	protected Label Summer7_OffPeak32;

	protected Label Summer7_OffPeak33;

	protected Label Summer7_OffPeak34;

	protected Label Label123;

	protected TextBox TextBox35;

	protected Label Label327;

	protected Label NonSummer7_OffPeak31;

	protected Label NonSummer7_OffPeak32;

	protected Label NonSummer7_OffPeak33;

	protected Label NonSummer7_OffPeak34;

	protected Label Label331;

	protected TextBox TextBox46;

	protected Panel Panel20;

	protected Label Label97;

	protected Label Label98;

	protected Label Label99;

	protected Label Label100;

	protected Label Label101;

	protected Label Label103;

	protected Label Label127;

	protected Label Label128;

	protected TextBox TextBox47;

	protected TextBox TextBox56;

	protected Label Label129;

	protected Label Label130;

	protected TextBox TextBox48;

	protected TextBox TextBox57;

	protected Label Label131;

	protected Label Label132;

	protected TextBox TextBox49;

	protected TextBox TextBox58;

	protected Label Label133;

	protected Label Label134;

	protected TextBox TextBox50;

	protected TextBox TextBox59;

	protected Label Label135;

	protected Label Label136;

	protected Label Label137;

	protected Label Label311;

	protected Label Summer15_2Peak1;

	protected Label Summer15_2Peak2;

	protected Label Summer15_2Peak3;

	protected Label Summer15_2Peak4;

	protected Label Label141;

	protected TextBox TextBox51;

	protected TextBox TextBox60;

	protected Label Label316;

	protected Label NonSummer15_2Peak1;

	protected Label NonSummer15_2Peak2;

	protected Label NonSummer15_2Peak3;

	protected Label NonSummer15_2Peak4;

	protected Label Label320;

	protected TextBox TextBox128;

	protected TextBox TextBox129;

	protected Label Label151;

	protected Label Label312;

	protected Label Summer15_2OffPeak1;

	protected Label Summer15_2OffPeak2;

	protected Label Summer15_2OffPeak3;

	protected Label Summer15_2OffPeak4;

	protected Label Label154;

	protected TextBox TextBox52;

	protected TextBox TextBox61;

	protected Label Label317;

	protected Label NonSummer15_2OffPeak1;

	protected Label NonSummer15_2OffPeak2;

	protected Label NonSummer15_2OffPeak3;

	protected Label NonSummer15_2OffPeak4;

	protected Label Label321;

	protected TextBox TextBox130;

	protected TextBox TextBox131;

	protected Label Label155;

	protected Label Label156;

	protected Label Label313;

	protected Label Summer6_2HalfPeak1;

	protected Label Summer6_2HalfPeak2;

	protected Label Summer6_2HalfPeak3;

	protected Label Summer6_2HalfPeak4;

	protected Label Label158;

	protected TextBox TextBox53;

	protected TextBox TextBox62;

	protected Label Label318;

	protected Label NonSummer6_2HalfPeak1;

	protected Label NonSummer6_2HalfPeak2;

	protected Label NonSummer6_2HalfPeak3;

	protected Label NonSummer6_2HalfPeak4;

	protected Label Label322;

	protected TextBox TextBox132;

	protected TextBox TextBox133;

	protected Label Label159;

	protected Label Label314;

	protected Label Summer6_2OffPeak1;

	protected Label Summer6_2OffPeak2;

	protected Label Summer6_2OffPeak3;

	protected Label Summer6_2OffPeak4;

	protected Label Label162;

	protected TextBox TextBox54;

	protected TextBox TextBox63;

	protected Label Label319;

	protected Label NonSummer6_2OffPeak1;

	protected Label NonSummer6_2OffPeak2;

	protected Label NonSummer6_2OffPeak3;

	protected Label NonSummer6_2OffPeak4;

	protected Label Label323;

	protected TextBox TextBox134;

	protected TextBox TextBox135;

	protected Label Label163;

	protected Label Label164;

	protected Label Label328;

	protected Label Summer7_2OffPeak1;

	protected Label Summer7_2OffPeak2;

	protected Label Summer7_2OffPeak3;

	protected Label Summer7_2OffPeak4;

	protected Label Label166;

	protected TextBox TextBox55;

	protected Label Label329;

	protected Label NonSummer7_2OffPeak1;

	protected Label NonSummer7_2OffPeak2;

	protected Label NonSummer7_2OffPeak3;

	protected Label NonSummer7_2OffPeak4;

	protected Label Label332;

	protected TextBox TextBox64;

	protected Panel Panel21;

	protected Label Label211;

	protected Label Label190;

	protected Label Label191;

	protected Label Label192;

	protected Label Label194;

	protected Label Label193;

	protected TextBox TextBox66;

	protected Label Label196;

	protected Label Label195;

	protected TextBox TextBox67;

	protected Label Label213;

	protected Label Label212;

	protected Label Label197;

	protected Label Label198;

	protected Label Label199;

	protected Label Label202;

	protected Label Label200;

	protected TextBox TextBox68;

	protected Label Label203;

	protected Label Label201;

	protected TextBox TextBox69;

	protected Label Label214;

	protected Label Label204;

	protected Label Label205;

	protected Label Label206;

	protected Label Label209;

	protected Label Label207;

	protected TextBox TextBox70;

	protected Label Label210;

	protected Label Label208;

	protected TextBox TextBox71;

	protected Panel Panel22;

	protected Label Label138;

	protected Label Label142;

	protected Label Label143;

	protected Label Label144;

	protected Label Label145;

	protected TextBox TextBox72;

	protected Label Label146;

	protected Label Label147;

	protected TextBox TextBox73;

	protected Panel Panel23;

	protected Label Label27;

	protected Label Label148;

	protected Label Label149;

	protected Label Label150;

	protected TextBox TextBox74;

	protected TextBox TextBox80;

	protected Label Label175;

	protected TextBox TextBox75;

	protected TextBox TextBox81;

	protected Label Label215;

	protected TextBox TextBox76;

	protected TextBox TextBox82;

	protected Label Label216;

	protected TextBox TextBox77;

	protected TextBox TextBox83;

	protected Label Label217;

	protected TextBox TextBox78;

	protected TextBox TextBox84;

	protected Label Label218;

	protected TextBox TextBox79;

	protected TextBox TextBox85;

	protected Panel Panel24;

	protected Label Label168;

	protected Label Label176;

	protected Label Label177;

	protected Label Label219;

	protected TextBox TextBox86;

	protected TextBox TextBox90;

	protected Label Label220;

	protected TextBox TextBox87;

	protected TextBox TextBox91;

	protected Label Label221;

	protected TextBox TextBox88;

	protected TextBox TextBox92;

	protected Label Label222;

	protected TextBox TextBox89;

	protected TextBox TextBox93;

	protected Panel Panel25;

	protected Label Label223;

	protected Label Label225;

	protected Label Label226;

	protected Label Label228;

	protected Label Label259;

	protected Label Label260;

	protected Label Label258;

	protected TextBox TextBox94;

	protected TextBox TextBox105;

	protected Label Label261;

	protected TextBox TextBox95;

	protected TextBox TextBox106;

	protected Label Label229;

	protected Label Label232;

	protected TextBox TextBox96;

	protected TextBox TextBox107;

	protected Label Label231;

	protected TextBox TextBox97;

	protected TextBox TextBox108;

	protected Label Label233;

	protected TextBox TextBox98;

	protected TextBox TextBox109;

	protected Label Label235;

	protected TextBox TextBox99;

	protected TextBox TextBox110;

	protected Label Label237;

	protected Label Label238;

	protected Label Label239;

	protected Label Label241;

	protected Label Label242;

	protected TextBox TextBox100;

	protected TextBox TextBox111;

	protected Label Label243;

	protected Label Label244;

	protected Label Label245;

	protected TextBox TextBox101;

	protected TextBox TextBox112;

	protected Label Label247;

	protected Label Label248;

	protected Label Label249;

	protected TextBox TextBox102;

	protected TextBox TextBox113;

	protected Label Label251;

	protected Label Label252;

	protected Label Label253;

	protected TextBox TextBox103;

	protected TextBox TextBox114;

	protected Label Label255;

	protected Label Label256;

	protected Label Label257;

	protected TextBox TextBox104;

	protected TextBox TextBox115;

	protected Panel Panel26;

	protected Panel Panel11;

	protected View View1;

	protected MultiView MultiView1;

	protected HtmlForm form1;

	private static string vConnStr = DaoConst.ConnString;

	private string vKid = DaoConst.KidValue;

	protected DefaultProfile Profile => (DefaultProfile)Context.Profile;

	protected global_asax ApplicationInstance => (global_asax)Context.ApplicationInstance;

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!base.IsPostBack)
		{
			_SetItemDefaultValue();
		}
	}

	protected void _SetItemDefaultValue()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		string lang_id = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		string pError = "";
		int pTotal = 0;
		DataTable dataTable = new DataTable();
		IEnumerable<ComboItemModel<int, string>> enumerable = from a in DIAE_ebty_langSQLRepository.GetCollectionby(new DIAE_ebty_langQbeModel
			{
				OrderBy = "ebty_id",
				lang_id = lang_id
			}, out pTotal)
			where a.ebty_id < 3
			select new ComboItemModel<int, string>
			{
				Value = a.ebty_id,
				Text = a.name
			};
		List<ComboItemModel<int, string>> list = new List<ComboItemModel<int, string>>();
		foreach (ComboItemModel<int, string> item in enumerable)
		{
			if (list.Where((ComboItemModel<int, string> b) => b.Value == item.Value).Count() == 0)
			{
				list.Add(item);
			}
		}
		ddlType.DataSource = list;
		ddlType.DataBind();
		ddlType_SelectedIndexChanged(ddlType, null);
		string text = DataHandlerDBCommon._GetPMTValue("SummerDate", vKid);
		string[] array = text.Split(':');
		if (array.Length == 2)
		{
			txtSummerSDate.Text = array[0];
			txtSummerEDate.Text = array[1];
		}
		_getAssignDate();
		getOffPeakDate();
		_GetContract();
		text = DataHandlerDBCommon._GetPMTValue("PowerFactorValue", vKid);
		txtPFBasic.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("PowerFactorValueH", vKid);
		txtPFH.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("PowerFactorValueL", vKid);
		txtPFL.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("PowerFactorValueFree", vKid);
		txtPFfree.Text = text;
		_GetBillTimeNew();
		ddl15DayHalfEHour.Items.Clear();
		ddl15DayHalfSHour.Items.Clear();
		ddl15DayOffEHour.Items.Clear();
		ddl15DayOffSHour.Items.Clear();
		ddl15DayPeakEHour.Items.Clear();
		ddl15DayPeakSHour.Items.Clear();
		ddlSatDayHalfEHour.Items.Clear();
		ddlSatDayHalfSHour.Items.Clear();
		ddlSatDayOffEHour.Items.Clear();
		ddlSatDayOffSHour.Items.Clear();
		ddlSunDayOffEHour.Items.Clear();
		ddlSunDayOffSHour.Items.Clear();
		ddlNon15DayHalfEHour.Items.Clear();
		ddlNon15DayHalfSHour.Items.Clear();
		ddlNon15DayOffEHour.Items.Clear();
		ddlNon15DayOffSHour.Items.Clear();
		ddlNon15DayPeakEHour.Items.Clear();
		ddlNon15DayPeakSHour.Items.Clear();
		ddlSatDayHalfEHour.Items.Clear();
		ddlSatDayHalfSHour.Items.Clear();
		ddlSatDayOffEHour.Items.Clear();
		ddlSatDayOffSHour.Items.Clear();
		ddlSunDayOffEHour.Items.Clear();
		ddlSunDayOffSHour.Items.Clear();
		ddlNonSunDayOffEHour.Items.Clear();
		ddlNonSunDayOffSHour.Items.Clear();
		ddlNonSatDayHalfEHour.Items.Clear();
		ddlNonSatDayHalfSHour.Items.Clear();
		ddlNonSatDayOffEHour.Items.Clear();
		ddlNonSatDayOffSHour.Items.Clear();
		ddlSunDayOffEHour.Items.Clear();
		ddlSunDayOffSHour.Items.Clear();
		ddl15DayHalfSHourE.Items.Clear();
		ddl15DayHalfEHourE.Items.Clear();
		ddl15DayHalfSHourN.Items.Clear();
		ddl15DayHalfEHourN.Items.Clear();
		ddl15Day2PeakSHour.Items.Clear();
		ddl15Day2PeakEHour.Items.Clear();
		ddl15Day2HalfSHourN.Items.Clear();
		ddl15Day2HalfEHourN.Items.Clear();
		ddl15Day2HalfSHourE.Items.Clear();
		ddl15Day2HalfEHourE.Items.Clear();
		ddlSunDay2OffSHour.Items.Clear();
		ddlSunDay2OffEHour.Items.Clear();
		ddlNonSunDay2OffSHour.Items.Clear();
		ddlNonSunDay2OffEHour.Items.Clear();
		ddlSatDay2OffEHour.Items.Clear();
		ddlSatDay2OffSHour.Items.Clear();
		ddlSatDay2HalfEHour.Items.Clear();
		ddlSatDay2HalfSHour.Items.Clear();
		ddlNonSatDay2OffEHour.Items.Clear();
		ddlNonSatDay2OffSHour.Items.Clear();
		ddlNonSatDay2HalfEHour.Items.Clear();
		ddlNonSatDay2HalfSHour.Items.Clear();
		ddl15Day2OffEHour.Items.Clear();
		ddl15Day2OffSHour.Items.Clear();
		ddl15Day2HalfEHour.Items.Clear();
		ddl15Day2HalfSHour.Items.Clear();
		ddlNon15Day2OffEHour.Items.Clear();
		ddlNon15Day2OffSHour.Items.Clear();
		for (int num = 0; num <= 23; num++)
		{
			ddl15DayHalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayHalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayPeakEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayPeakSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDayHalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDayHalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSunDayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSunDayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSunDayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSunDayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayHalfSHourE.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayHalfEHourE.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayHalfSHourN.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15DayHalfEHourN.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2PeakSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2PeakEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSHourN.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEHourN.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSHourE.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEHourE.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSunDay2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSunDay2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSunDay2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSunDay2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDay2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDay2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDay2HalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlSatDay2HalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayHalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayHalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayPeakEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15DayPeakSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDayHalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDayHalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDayOffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDayOffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15Day2PeakSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15Day2PeakEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDay2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDay2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDay2HalfEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNonSatDay2HalfSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15Day2OffEHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
			ddlNon15Day2OffSHour.Items.Add(new ListItem(num.ToString().PadLeft(2, '0'), num.ToString().PadLeft(2, '0')));
		}
		ddl15DayHalfEMin.Items.Clear();
		ddl15DayHalfSMin.Items.Clear();
		ddl15DayOffEMin.Items.Clear();
		ddl15DayOffSMin.Items.Clear();
		ddl15DayPeakEMin.Items.Clear();
		ddl15DayPeakSMin.Items.Clear();
		ddlSatDayHalfEMin.Items.Clear();
		ddlSatDayHalfSMin.Items.Clear();
		ddlSatDayOffEMin.Items.Clear();
		ddlSatDayOffSMin.Items.Clear();
		ddlSunDayOffEMin.Items.Clear();
		ddlSunDayOffSMin.Items.Clear();
		ddlNonSunDayOffEMin.Items.Clear();
		ddlNonSunDayOffSMin.Items.Clear();
		ddl15DayHalfSMinE.Items.Clear();
		ddl15DayHalfEMinE.Items.Clear();
		ddl15DayHalfSMinN.Items.Clear();
		ddl15DayHalfEMinN.Items.Clear();
		ddl15Day2PeakSMin.Items.Clear();
		ddl15Day2PeakEMin.Items.Clear();
		ddl15Day2HalfSMinN.Items.Clear();
		ddl15Day2HalfEMinN.Items.Clear();
		ddl15Day2HalfSMinE.Items.Clear();
		ddl15Day2HalfEMinE.Items.Clear();
		ddlSunDay2OffEMin.Items.Clear();
		ddlSunDay2OffSMin.Items.Clear();
		ddlNonSunDay2OffEMin.Items.Clear();
		ddlNonSunDay2OffSMin.Items.Clear();
		ddlSatDay2OffEMin.Items.Clear();
		ddlSatDay2OffSMin.Items.Clear();
		ddlSatDay2HalfEMin.Items.Clear();
		ddlSatDay2HalfSMin.Items.Clear();
		ddl15Day2OffEMin.Items.Clear();
		ddl15Day2OffSMin.Items.Clear();
		ddl15Day2HalfEMin.Items.Clear();
		ddl15Day2HalfSMin.Items.Clear();
		ddlNon15DayHalfEMin.Items.Clear();
		ddlNon15DayHalfSMin.Items.Clear();
		ddlNon15DayOffEMin.Items.Clear();
		ddlNon15DayOffSMin.Items.Clear();
		ddlNon15DayPeakEMin.Items.Clear();
		ddlNon15DayPeakSMin.Items.Clear();
		ddlNonSatDayHalfEMin.Items.Clear();
		ddlNonSatDayHalfSMin.Items.Clear();
		ddlNonSatDayOffEMin.Items.Clear();
		ddlNonSatDayOffSMin.Items.Clear();
		ddlNon15Day2PeakSMin.Items.Clear();
		ddlNon15Day2PeakEMin.Items.Clear();
		ddlNonSatDay2OffEMin.Items.Clear();
		ddlNonSatDay2OffSMin.Items.Clear();
		ddlNonSatDay2HalfEMin.Items.Clear();
		ddlNonSatDay2HalfSMin.Items.Clear();
		ddlNon15Day2OffEMin.Items.Clear();
		ddlNon15Day2OffSMin.Items.Clear();
		for (int num2 = 0; num2 <= 59; num2++)
		{
			ddl15DayHalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayHalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayPeakEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayPeakSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDayHalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDayHalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSunDayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSunDayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSunDayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSunDayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayHalfSMinE.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayHalfEMinE.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayHalfSMinN.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15DayHalfEMinN.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2PeakSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2PeakEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSMinN.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEMinN.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSMinE.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEMinE.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSunDay2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSunDay2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSunDay2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSunDay2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDay2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDay2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDay2HalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlSatDay2HalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddl15Day2HalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayHalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayHalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayPeakEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15DayPeakSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDayHalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDayHalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDayOffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDayOffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15Day2PeakSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15Day2PeakEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDay2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDay2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDay2HalfEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNonSatDay2HalfSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15Day2OffEMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
			ddlNon15Day2OffSMin.Items.Add(new ListItem(num2.ToString().PadLeft(2, '0'), num2.ToString().PadLeft(2, '0')));
		}
		string text2 = _GetResourceName("FeeSetting_Name", out pError);
		string text3 = _GetResourceName("FeeSetting_Value", out pError);
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_Peak%'", out pError);
		GridView2.DataSource = dataTable;
		GridView2.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_Peak%'", out pError);
		GridView23.DataSource = dataTable;
		GridView23.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeak%' AND charindex('E',REPLACE(PNM,'Summer15_HalfPeak',''),0) = 0", out pError);
		GridView3.DataSource = dataTable;
		GridView3.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_HalfPeak%' AND charindex('E',REPLACE(PNM,'NonSummer15_HalfPeak',''),0) = 0", out pError);
		GridView23.DataSource = dataTable;
		GridView23.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_OffPeak%'", out pError);
		GridView4.DataSource = dataTable;
		GridView4.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_OffPeak%'", out pError);
		GridView24.DataSource = dataTable;
		GridView24.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer6_OffPeak%'", out pError);
		GridView6.DataSource = dataTable;
		GridView6.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer6_OffPeak%'", out pError);
		GridView26.DataSource = dataTable;
		GridView26.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer6_HalfPeak%'", out pError);
		GridView5.DataSource = dataTable;
		GridView5.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer6_HalfPeak%'", out pError);
		GridView25.DataSource = dataTable;
		GridView25.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer7_OffPeak%'", out pError);
		GridView7.DataSource = dataTable;
		GridView7.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer7_OffPeak%'", out pError);
		GridView28.DataSource = dataTable;
		GridView28.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_HalfPeakE%'", out pError);
		GridView8.DataSource = dataTable;
		GridView8.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_HalfPeak%'", out pError);
		GridView9.DataSource = dataTable;
		GridView9.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2Peak%'", out pError);
		GridView10.DataSource = dataTable;
		GridView10.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_2Peak%'", out pError);
		GridView21.DataSource = dataTable;
		GridView21.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_2HalfPeak%'", out pError);
		GridView11.DataSource = dataTable;
		GridView11.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2HalfPeakE%'", out pError);
		GridView12.DataSource = dataTable;
		GridView12.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer7_2OffPeak%'", out pError);
		GridView13.DataSource = dataTable;
		GridView13.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer7_2OffPeak%'", out pError);
		GridView29.DataSource = dataTable;
		GridView29.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer6_2OffPeak%'", out pError);
		GridView14.DataSource = dataTable;
		GridView14.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer6_2OffPeak%'", out pError);
		GridView19.DataSource = dataTable;
		GridView19.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer6_2HalfPeak%'", out pError);
		GridView15.DataSource = dataTable;
		GridView15.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer6_2HalfPeak%'", out pError);
		GridView18.DataSource = dataTable;
		GridView18.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2OffPeak%'", out pError);
		GridView16.DataSource = dataTable;
		GridView16.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'NonSummer15_2OffPeak%'", out pError);
		GridView20.DataSource = dataTable;
		GridView20.DataBind();
		dataTable = ADODBInterface.OpenDataTable(vConnStr, " SELECT pnm as " + text2 + ",vl as " + text3 + " FROM DIAE_pmt WHERE pnm LIKE 'Summer15_2HalfPeak%' AND charindex('E',REPLACE(PNM,'Summer15_2HalfPeak',''),0) = 0", out pError);
		GridView17.DataSource = dataTable;
		GridView17.DataBind();
	}

	private void _getAssignDate()
	{
		string text = DataHandlerDBCommon._GetPMTValue("SummerDateFlex", vKid);
		if (string.IsNullOrEmpty(text))
		{
			GridView1.DataSource = null;
			GridView1.DataBind();
			return;
		}
		string[] array = text.Split(',');
		GridView1.DataSource = GetDataTableFromArray(array);
		GridView1.DataBind();
	}

	private void getOffPeakDate()
	{
		string text = DataHandlerDBCommon._GetPMTValue("OffPeakDate", vKid);
		if (string.IsNullOrEmpty(text))
		{
			GridView27.DataSource = null;
			GridView27.DataBind();
			return;
		}
		string[] array = text.Split(',');
		GridView27.DataSource = GetDataTableFromArray(array);
		GridView27.DataBind();
	}

	private static DataTable GetDataTableFromArray(string[] array)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("DateAssign", typeof(string));
		for (int i = 0; i < array.Length; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = array[i];
			dataTable.Rows.Add(dataRow);
		}
		dataTable.DefaultView.Sort = "DateAssign";
		return dataTable;
	}

	protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		string lang_id = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "" : HttpContext.Current.Request.Cookies["_lang"].Value);
		DIAE_ebsty_langQbeModel val = new DIAE_ebsty_langQbeModel
		{
			lang_id = lang_id,
			ebty_id = Convert.ToInt16(ddlType.SelectedValue),
			OrderBy = "ebsty_id"
		};
		int pTotal = 0;
		IEnumerable<ComboItemModel<int, string>> dataSource = from a in DIAE_ebsty_langSQLRepository.GetCollectionby(val, out pTotal)
			select new ComboItemModel<int, string>
			{
				Value = a.ebsty_id,
				Text = a.name
			};
		ddlSubType.DataSource = dataSource;
		ddlSubType.DataBind();
		ddlSubType.SelectedIndex = -1;
		ddlSubType_SelectedIndexChanged(ddlSubType, null);
		if (ddlType.SelectedValue != "")
		{
			Label30.Text = ddlType.SelectedItem.Text;
			Label25.Text = ddlType.SelectedItem.Text;
			Label98.Text = ddlType.SelectedItem.Text;
		}
		_setVisible(ddlType.SelectedValue, ddlSubType.SelectedValue);
		_LoadData(ddlType.SelectedValue, ddlSubType.SelectedValue);
		lblMAPID.Text = _GETMAPID(ddlType.SelectedValue, ddlSubType.SelectedValue);
	}

	protected void ddlSubType_SelectedIndexChanged(object sender, EventArgs e)
	{
		_setVisible(ddlType.SelectedValue, ddlSubType.SelectedValue);
		_LoadData(ddlType.SelectedValue, ddlSubType.SelectedValue);
		lblMAPID.Text = _GETMAPID(ddlType.SelectedValue, ddlSubType.SelectedValue);
	}

	protected string _GETMAPID(string pMTYPE, string pSTYPE)
	{
		string pError = "";
		return ADODBInterface.GetData(vConnStr, "select EBMAPID from DIAE_EBMAP where EBTYID=" + Common._Addquotation(pMTYPE) + " and EBSTYID=" + Common._Addquotation(pSTYPE), out pError);
	}

	protected void _setVisible(string pMType, string pSubType)
	{
		Panel22.Visible = false;
		Panel23.Visible = false;
		Panel24.Visible = false;
		Panel25.Visible = false;
		Panel26.Visible = false;
		Panel14.Visible = false;
		Panel36.Visible = false;
		Panel41.Visible = false;
		Panel27.Visible = false;
		btnSummerAssign.Visible = false;
		switch (pMType)
		{
		case "6":
			Panel18.Visible = false;
			Panel21.Visible = false;
			Panel20.Visible = false;
			Panel19.Visible = false;
			Panel22.Visible = false;
			Panel23.Visible = true;
			Panel24.Visible = false;
			Panel25.Visible = false;
			Panel26.Visible = false;
			Panel27.Visible = false;
			Panel9.Visible = false;
			break;
		case "5":
			Panel18.Visible = false;
			switch (pSubType)
			{
			case "7":
				Panel21.Visible = false;
				Panel20.Visible = false;
				Panel19.Visible = false;
				Panel22.Visible = false;
				Panel23.Visible = false;
				Panel24.Visible = false;
				Panel25.Visible = false;
				Panel26.Visible = true;
				Panel27.Visible = false;
				break;
			case "6":
				Panel21.Visible = false;
				Panel20.Visible = false;
				Panel19.Visible = false;
				Panel22.Visible = false;
				Panel23.Visible = false;
				Panel24.Visible = false;
				Panel25.Visible = true;
				Panel26.Visible = false;
				Panel27.Visible = false;
				break;
			case "5":
				Panel21.Visible = false;
				Panel20.Visible = false;
				Panel19.Visible = false;
				Panel22.Visible = false;
				Panel23.Visible = false;
				Panel24.Visible = true;
				Panel25.Visible = false;
				Panel26.Visible = false;
				Panel27.Visible = false;
				break;
			}
			Panel9.Visible = false;
			break;
		case "3":
			Panel21.Visible = false;
			Panel20.Visible = false;
			Panel19.Visible = false;
			Panel22.Visible = true;
			Panel23.Visible = false;
			Panel24.Visible = false;
			Panel25.Visible = false;
			Panel26.Visible = false;
			Panel18.Visible = false;
			Panel27.Visible = false;
			Panel9.Visible = false;
			break;
		case "1":
		case "2":
			Panel18.Visible = true;
			switch (pSubType)
			{
			case "1":
				Panel21.Visible = true;
				Panel20.Visible = false;
				Panel19.Visible = false;
				Label267.Visible = false;
				Label264.Visible = true;
				btnSummerAssign.Visible = false;
				Panel12.Visible = false;
				Panel15.Visible = true;
				Panel43.Visible = true;
				Panel16.Visible = true;
				Panel32.Visible = true;
				Panel17.Visible = true;
				Panel31.Visible = true;
				Panel29.Visible = true;
				Panel33.Visible = true;
				Panel30.Visible = false;
				Panel9.Visible = true;
				Panel8.Visible = false;
				Panel7.Visible = false;
				Panel6.Visible = false;
				Panel42.Visible = false;
				Panel5.Visible = false;
				Panel39.Visible = false;
				Panel4.Visible = false;
				Panel38.Visible = false;
				Panel3.Visible = false;
				Panel37.Visible = false;
				Panel2.Visible = false;
				Panel1.Visible = false;
				Panel35.Visible = false;
				Panel34.Visible = true;
				break;
			case "2":
				Panel21.Visible = false;
				Panel20.Visible = true;
				Panel19.Visible = false;
				btnSummerAssign.Visible = false;
				Label267.Visible = true;
				Label264.Visible = false;
				Panel12.Visible = false;
				Panel15.Visible = false;
				Panel43.Visible = false;
				Panel16.Visible = false;
				Panel32.Visible = false;
				Panel17.Visible = false;
				Panel31.Visible = false;
				Panel29.Visible = false;
				Panel33.Visible = false;
				Panel30.Visible = false;
				Panel9.Visible = false;
				Panel8.Visible = true;
				Panel7.Visible = false;
				Panel6.Visible = true;
				Panel42.Visible = true;
				Panel5.Visible = true;
				Panel39.Visible = true;
				Panel4.Visible = true;
				Panel38.Visible = true;
				Panel3.Visible = true;
				Panel37.Visible = true;
				Panel2.Visible = true;
				Panel1.Visible = true;
				Panel35.Visible = false;
				Panel34.Visible = false;
				break;
			case "3":
				Panel21.Visible = false;
				Panel20.Visible = false;
				Panel19.Visible = true;
				btnSummerAssign.Visible = true;
				Label267.Visible = true;
				Label264.Visible = false;
				Panel27.Visible = true;
				Panel12.Visible = false;
				Panel15.Visible = false;
				Panel43.Visible = false;
				Panel16.Visible = false;
				Panel32.Visible = false;
				Panel17.Visible = false;
				Panel31.Visible = false;
				Panel29.Visible = false;
				Panel33.Visible = false;
				Panel30.Visible = false;
				Panel9.Visible = false;
				Panel8.Visible = true;
				Panel7.Visible = true;
				Panel6.Visible = true;
				Panel42.Visible = true;
				Panel5.Visible = true;
				Panel39.Visible = true;
				Panel4.Visible = true;
				Panel38.Visible = true;
				Panel3.Visible = true;
				Panel37.Visible = true;
				Panel2.Visible = true;
				Panel1.Visible = true;
				Panel35.Visible = false;
				Panel34.Visible = false;
				break;
			}
			break;
		}
	}

	protected bool _LoadData(string pMType, string pSubType)
	{
		bool result = false;
		string text = "";
		string pError = "";
		text = " select * from DIAE_EB where EBMAPID =(select EBMAPID from DIAE_EBMAP where EBTYID=" + Common._Addquotation(pMType) + " and EBSTYID=" + Common._Addquotation(pSubType) + ")";
		DataTable dataTable = ADODBInterface.OpenDataTable(vConnStr, text, out pError);
		if (dataTable.Rows.Count > 0)
		{
			switch (pMType)
			{
			case "6":
				TextBox72.Text = dataTable.Rows[0]["v1"].ToString();
				TextBox73.Text = dataTable.Rows[0]["v2"].ToString();
				break;
			case "5":
				switch (ddlSubType.SelectedValue)
				{
				case "7":
					TextBox94.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox95.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox96.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox97.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox98.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox99.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox100.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox101.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox102.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox103.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox104.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox105.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox106.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox107.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox108.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox109.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox110.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox111.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox112.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox113.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox114.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox115.Text = dataTable.Rows[0]["v22"].ToString();
					break;
				case "6":
					TextBox86.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox87.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox88.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox89.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox90.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox91.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox92.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox93.Text = dataTable.Rows[0]["v8"].ToString();
					break;
				case "5":
					TextBox74.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox75.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox76.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox77.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox78.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox79.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox80.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox81.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox82.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox83.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox84.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox85.Text = dataTable.Rows[0]["v12"].ToString();
					break;
				}
				break;
			case "3":
				TextBox66.Text = dataTable.Rows[0]["v1"].ToString();
				TextBox67.Text = dataTable.Rows[0]["v2"].ToString();
				TextBox68.Text = dataTable.Rows[0]["v3"].ToString();
				TextBox69.Text = dataTable.Rows[0]["v4"].ToString();
				TextBox70.Text = dataTable.Rows[0]["v5"].ToString();
				TextBox71.Text = dataTable.Rows[0]["v6"].ToString();
				break;
			case "2":
				switch (pSubType)
				{
				case "1":
					TextBox47.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox48.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox49.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox50.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox51.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox52.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox53.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox54.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox55.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox56.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox57.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox58.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox59.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox60.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox61.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox62.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox63.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox64.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox128.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox129.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox130.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox131.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox132.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox133.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox134.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox135.Text = dataTable.Rows[0]["v26"].ToString();
					break;
				case "2":
					TextBox25.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox26.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox27.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox28.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox29.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox30.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox31.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox32.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox33.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox34.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox35.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox36.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox37.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox38.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox39.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox40.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox41.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox42.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox43.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox44.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox45.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox46.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox122.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox123.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox124.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox125.Text = dataTable.Rows[0]["v26"].ToString();
					TextBox126.Text = dataTable.Rows[0]["v27"].ToString();
					TextBox127.Text = dataTable.Rows[0]["v28"].ToString();
					break;
				case "3":
					TextBox1.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox2.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox3.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox4.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox5.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox6.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox7.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox8.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox9.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox10.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox11.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox12.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox13.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox14.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox15.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox16.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox17.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox18.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox19.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox20.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox21.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox22.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox23.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox24.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox116.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox117.Text = dataTable.Rows[0]["v26"].ToString();
					TextBox118.Text = dataTable.Rows[0]["v27"].ToString();
					TextBox119.Text = dataTable.Rows[0]["v28"].ToString();
					TextBox120.Text = dataTable.Rows[0]["v29"].ToString();
					TextBox121.Text = dataTable.Rows[0]["v30"].ToString();
					break;
				}
				break;
			case "1":
				switch (pSubType)
				{
				case "1":
					TextBox47.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox48.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox49.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox50.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox51.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox52.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox53.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox54.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox55.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox56.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox57.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox58.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox59.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox60.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox61.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox62.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox63.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox64.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox128.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox129.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox130.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox131.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox132.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox133.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox134.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox135.Text = dataTable.Rows[0]["v26"].ToString();
					break;
				case "2":
					TextBox25.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox26.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox27.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox28.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox29.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox30.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox31.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox32.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox33.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox34.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox35.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox36.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox37.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox38.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox39.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox40.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox41.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox42.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox43.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox44.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox45.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox46.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox122.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox123.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox124.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox125.Text = dataTable.Rows[0]["v26"].ToString();
					TextBox126.Text = dataTable.Rows[0]["v27"].ToString();
					TextBox127.Text = dataTable.Rows[0]["v28"].ToString();
					break;
				case "3":
					TextBox1.Text = dataTable.Rows[0]["v1"].ToString();
					TextBox2.Text = dataTable.Rows[0]["v2"].ToString();
					TextBox3.Text = dataTable.Rows[0]["v3"].ToString();
					TextBox4.Text = dataTable.Rows[0]["v4"].ToString();
					TextBox5.Text = dataTable.Rows[0]["v5"].ToString();
					TextBox6.Text = dataTable.Rows[0]["v6"].ToString();
					TextBox7.Text = dataTable.Rows[0]["v7"].ToString();
					TextBox8.Text = dataTable.Rows[0]["v8"].ToString();
					TextBox9.Text = dataTable.Rows[0]["v9"].ToString();
					TextBox10.Text = dataTable.Rows[0]["v10"].ToString();
					TextBox11.Text = dataTable.Rows[0]["v11"].ToString();
					TextBox12.Text = dataTable.Rows[0]["v12"].ToString();
					TextBox13.Text = dataTable.Rows[0]["v13"].ToString();
					TextBox14.Text = dataTable.Rows[0]["v14"].ToString();
					TextBox15.Text = dataTable.Rows[0]["v15"].ToString();
					TextBox16.Text = dataTable.Rows[0]["v16"].ToString();
					TextBox17.Text = dataTable.Rows[0]["v17"].ToString();
					TextBox18.Text = dataTable.Rows[0]["v18"].ToString();
					TextBox19.Text = dataTable.Rows[0]["v19"].ToString();
					TextBox20.Text = dataTable.Rows[0]["v20"].ToString();
					TextBox21.Text = dataTable.Rows[0]["v21"].ToString();
					TextBox22.Text = dataTable.Rows[0]["v22"].ToString();
					TextBox23.Text = dataTable.Rows[0]["v23"].ToString();
					TextBox24.Text = dataTable.Rows[0]["v24"].ToString();
					TextBox116.Text = dataTable.Rows[0]["v25"].ToString();
					TextBox117.Text = dataTable.Rows[0]["v26"].ToString();
					TextBox118.Text = dataTable.Rows[0]["v27"].ToString();
					TextBox119.Text = dataTable.Rows[0]["v28"].ToString();
					TextBox120.Text = dataTable.Rows[0]["v29"].ToString();
					TextBox121.Text = dataTable.Rows[0]["v30"].ToString();
					break;
				}
				break;
			}
		}
		return result;
	}

	protected void setBillTime(string pKey, string pField)
	{
		string text = "";
		string pError = "";
		DataTable dataTable = new DataTable();
		dataTable = ADODBInterface.OpenDataTable(pSql: (pField == "Summer15_HalfPeak3") ? ("SELECT vl FROM DIAE_pmt WHERE pnm LIKE '" + pKey + "%' AND charindex('E',REPLACE(PNM,'" + pKey + "',''),0) = 0 ") : ((!(pField == "Summer15_HalfPeak")) ? ("SELECT vl FROM DIAE_pmt WHERE pnm LIKE '" + pKey + "%'") : ("SELECT vl FROM DIAE_pmt WHERE pnm LIKE '" + pKey + "%' AND charindex('E',REPLACE(PNM,'" + pKey + "',''),0) = 0 ")), pConnStr: vConnStr, pError: out pError);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		for (int i = 0; i <= dataTable.Rows.Count - 1; i++)
		{
			((Label)FindControl(pField + (i + 1))).Text = dataTable.Rows[i]["vl"].ToString();
		}
		if (dataTable.Rows.Count < 4)
		{
			for (int j = dataTable.Rows.Count; j <= 3; j++)
			{
				((Label)FindControl(pField + (j + 1))).Visible = false;
			}
			for (int k = 0; k < dataTable.Rows.Count; k++)
			{
				((Label)FindControl(pField + (k + 1))).Visible = true;
			}
		}
		else
		{
			((Label)FindControl(pField + "4")).Visible = true;
		}
	}

	protected void _GetBillTimeNew()
	{
		setBillTime("Summer15_2Peak", "Summer15_2Peak");
		setBillTime("Summer15_2OffPeak", "Summer15_2OffPeak");
		setBillTime("Summer6_2HalfPeak", "Summer6_2HalfPeak");
		setBillTime("Summer6_2OffPeak", "Summer6_2OffPeak");
		setBillTime("Summer7_2OffPeak", "Summer7_2OffPeak");
		setBillTime("NonSummer7_2OffPeak", "NonSummer7_2OffPeak");
		setBillTime("NonSummer15_2Peak", "NonSummer15_2Peak");
		setBillTime("NonSummer15_2OffPeak", "NonSummer15_2OffPeak");
		setBillTime("NonSummer6_2HalfPeak", "NonSummer6_2HalfPeak");
		setBillTime("NonSummer6_2OffPeak", "NonSummer6_2OffPeak");
		setBillTime("Summer15_Peak", "Summer15_Peak");
		setBillTime("Summer15_HalfPeak", "Summer15_HalfPeak");
		setBillTime("Summer15_OffPeak", "Summer15_OffPeak3");
		setBillTime("Summer6_HalfPeak", "Summer6_HalfPeak3");
		setBillTime("Summer6_OffPeak", "Summer6_OffPeak3");
		setBillTime("Summer7_OffPeak", "Summer7_OffPeak3");
		setBillTime("NonSummer7_OffPeak", "NonSummer7_OffPeak3");
		setBillTime("NonSummer15_HalfPeak", "NonSummer15_HalfPeak");
		setBillTime("NonSummer15_OffPeak", "NonSummer15_OffPeak3");
		setBillTime("NonSummer6_HalfPeak", "NonSummer6_HalfPeak3");
		setBillTime("NonSummer6_OffPeak", "NonSummer6_OffPeak3");
		setBillTime("Summer15_Peak", "Summer15_Peak3");
		setBillTime("Summer15_HalfPeak", "Summer15_HalfPeak3");
		setBillTime("Summer15_OffPeak", "Summer15_OffPeak33");
		setBillTime("Summer6_HalfPeak", "Summer6_HalfPeak33");
		setBillTime("Summer6_OffPeak", "Summer6_OffPeak33");
		setBillTime("Summer7_OffPeak", "Summer7_OffPeak33");
		setBillTime("NonSummer7_OffPeak", "NonSummer7_OffPeak33");
		setBillTime("NonSummer15_HalfPeak", "NonSummer15_HalfPeak3");
		setBillTime("Summer15_HalfPeakE", "Summer15_HalfPeakE");
		setBillTime("NonSummer15_OffPeak", "NonSummer15_OffPeak333");
		setBillTime("NonSummer6_HalfPeak", "NonSummer6_HalfPeak333");
		setBillTime("NonSummer6_OffPeak", "NonSummer6_OffPeak333");
	}

	protected void _GetContract()
	{
		string text = "";
		text = DataHandlerDBCommon._GetPMTValue("ContractCapacity", vKid);
		txtCapacity.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("NonSummerContractCapacity", vKid);
		txtCapacity0.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("HalfPeakContractCapacity", vKid);
		txtCapacity1.Text = text;
		text = DataHandlerDBCommon._GetPMTValue("OffPeakContractCapacity", vKid);
		txtCapacity2.Text = text;
	}

	protected void LoadGVDetail(GridView pGv, string pName, string pValue, string pKey)
	{
		string text = "";
		string pError = "";
		DataTable dataTable = new DataTable();
		dataTable = ADODBInterface.OpenDataTable(pSql: (!(pKey == "Summer15_HalfPeak")) ? ("SELECT pnm as " + pName + ",vl as " + pValue + " FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid)) : ("SELECT pnm as " + pName + ",vl as " + pValue + " FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid) + " AND charindex('E',REPLACE(PNM,'Summer15_HalfPeak',''),0) = 0"), pConnStr: vConnStr, pError: out pError);
		pGv.DataSource = dataTable;
		pGv.DataBind();
		switch (pKey)
		{
		case "Summer15_HalfPeak":
			setBillTime(pKey, pKey + "3");
			break;
		case "Summer15_Peak":
			setBillTime(pKey, pKey + "3");
			break;
		case "NonSummer15_HalfPeak":
			setBillTime(pKey, pKey + "3");
			break;
		case "Summer15_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "33");
			break;
		case "NonSummer15_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "333");
			break;
		case "Summer6_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "33");
			break;
		case "NonSummer6_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "333");
			break;
		case "Summer7_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "33");
			break;
		case "NonSummer7_OffPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "33");
			break;
		case "Summer6_HalfPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "33");
			break;
		case "NonSummer6_HalfPeak":
			setBillTime(pKey, pKey + "3");
			setBillTime(pKey, pKey + "333");
			break;
		default:
			setBillTime(pKey, pKey);
			break;
		}
	}

	protected void _AddTime(string key, string stime, string etime, GridView gv)
	{
		string text = "";
		string pError = "";
		string text2 = "";
		string text3 = "";
		string alertMessage = _GetResourceName("btnAssignAdd_Click_Success", out pError);
		string text4 = _GetResourceName("btnAssignAdd_Click_Fail", out pError);
		string pName = _GetResourceName("FeeSetting_Name", out pError);
		string pValue = _GetResourceName("FeeSetting_Value", out pError);
		new DataTable();
		switch (key)
		{
		case "Summer15_OffPeak":
			text3 = "週 一 到週五-離峰時間-";
			break;
		case "Summer6_HalfPeak":
			text3 = "週六-半尖峰時間-";
			break;
		case "Summer7_OffPeak":
			text3 = "週日及離峰日-離峰時間-";
			break;
		case "Summer15_2Peak":
			text3 = "週一到週五尖峰時間(二段式)-";
			break;
		case "Summer15_Peak":
			text3 = "週 一 到週五-尖峰時間-夏日指定30天-";
			break;
		case "Summer15_HalfPeakE":
			text3 = "週 一 到週五-半尖峰時間-夏日指定以外日期-";
			break;
		case "Summer6_OffPeak":
			text3 = "週六-離峰時間-";
			break;
		case "Summer15_HalfPeak":
			text3 = "週 一 到週五-半尖峰時間-夏日指定30天-";
			break;
		case "NonSummer15_HalfPeak":
			text3 = "週 一 到週五-半尖峰時間-非夏日-";
			break;
		}
		text2 = ADODBInterface.GetData(pSql: (!(key != "Summer15_HalfPeak")) ? ("SELECT MAX(CAST( REPLACE(pnm,'" + key + "','') AS int))+1  FROM DIAE_pmt WHERE pnm like '" + key + "%' AND kid=" + Common._Addquotation(vKid) + " and pnm not like '" + key + "E%'") : ("SELECT MAX(CAST( REPLACE(pnm,'" + key + "','') AS int)) +1 FROM DIAE_pmt WHERE pnm like '" + key + "%'  AND kid=" + Common._Addquotation(vKid)), pConnStr: vConnStr, pError: out pError);
		text = "INSERT INTO DIAE_pmt(vl,pnm,kid,cm)VALUES(N" + Common._Addquotation(stime + "~" + etime) + ",N" + Common._Addquotation(key + ((text2 == "") ? "1" : text2)) + ",N" + Common._Addquotation(vKid) + ",N" + Common._Addquotation(text3 + text2) + ")";
		if (ADODBInterface.ExcuteSQL(vConnStr, text, out pError) != -999)
		{
			LoadGVDetail(gv, pName, pValue, key);
			showMsg(alertMessage);
		}
		else
		{
			showMsg(text4 + ",Error:" + pError);
		}
	}

	protected void showMsg(string AlertMessage)
	{
		Literal literal = new Literal();
		literal.Text = "<script>alert('" + AlertMessage + "')</script><br>";
		Page.Header.Controls.AddAt(0, literal);
	}

	protected void btnTimeAdd8_Click(object sender, EventArgs e)
	{
		string text = ddl15Day2PeakSHour.SelectedValue + ":" + ddl15Day2PeakSMin.SelectedValue;
		string text2 = ddl15Day2PeakEHour.SelectedValue + ":" + ddl15Day2PeakEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_2Peak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_2Peak", text, text2, GridView10);
		}
	}

	protected void btnTimeAdd81_Click(object sender, EventArgs e)
	{
		string text = ddlNon15Day2PeakSHour.SelectedValue + ":" + ddlNon15Day2PeakSMin.SelectedValue;
		string text2 = ddlNon15Day2PeakEHour.SelectedValue + ":" + ddlNon15Day2PeakEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_2Peak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_2Peak", text, text2, GridView21);
		}
	}

	protected void btnTimeAdd7_Click(object sender, EventArgs e)
	{
		string text = ddl15DayHalfSHourN.SelectedValue + ":" + ddl15DayHalfSMinN.SelectedValue;
		string text2 = ddl15DayHalfEHourN.SelectedValue + ":" + ddl15DayHalfEMinN.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_HalfPeak", text, text2, GridView9);
		}
	}

	protected void btnTimeAdd13_Click(object sender, EventArgs e)
	{
		string text = ddl15Day2HalfSHour.SelectedValue + ":" + ddl15Day2HalfSMin.SelectedValue;
		string text2 = ddl15Day2HalfEHour.SelectedValue + ":" + ddl15Day2HalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_2HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_2HalfPeak", text, text2, GridView17);
		}
	}

	protected void btnTimeAdd12_Click(object sender, EventArgs e)
	{
		string text = ddlSatDay2HalfSHour.SelectedValue + ":" + ddlSatDay2HalfSMin.SelectedValue;
		string text2 = ddlSatDay2HalfEHour.SelectedValue + ":" + ddlSatDay2HalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer6_2HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer6_2HalfPeak", text, text2, GridView15);
		}
	}

	protected void btnTimeAdd121_Click(object sender, EventArgs e)
	{
		string text = ddlNonSatDay2HalfSHour.SelectedValue + ":" + ddlNonSatDay2HalfSMin.SelectedValue;
		string text2 = ddlNonSatDay2HalfEHour.SelectedValue + ":" + ddlNonSatDay2HalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer6_2HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer6_2HalfPeak", text, text2, GridView18);
		}
	}

	protected void btnTimeAdd11_Click(object sender, EventArgs e)
	{
		string text = ddlSatDay2OffSHour.SelectedValue + ":" + ddlSatDay2OffSMin.SelectedValue;
		string text2 = ddlSatDay2OffEHour.SelectedValue + ":" + ddlSatDay2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer6_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer6_2OffPeak", text, text2, GridView14);
		}
	}

	protected void btnTimeAdd111_Click(object sender, EventArgs e)
	{
		string text = ddlNonSatDay2OffSHour.SelectedValue + ":" + ddlNonSatDay2OffSMin.SelectedValue;
		string text2 = ddlNonSatDay2OffEHour.SelectedValue + ":" + ddlNonSatDay2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer6_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer6_2OffPeak", text, text2, GridView19);
		}
	}

	protected void btnTimeAdd10_Click(object sender, EventArgs e)
	{
		string text = ddlSunDay2OffSHour.SelectedValue + ":" + ddlSunDay2OffSMin.SelectedValue;
		string text2 = ddlSunDay2OffEHour.SelectedValue + ":" + ddlSunDay2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer7_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer7_2OffPeak", text, text2, GridView13);
		}
	}

	protected void btnTimeAdd101_Click(object sender, EventArgs e)
	{
		string text = ddlNonSunDay2OffSHour.SelectedValue + ":" + ddlNonSunDay2OffSMin.SelectedValue;
		string text2 = ddlNonSunDay2OffEHour.SelectedValue + ":" + ddlNonSunDay2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer7_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer7_2OffPeak", text, text2, GridView29);
		}
	}

	protected void btnTimeAdd17_Click(object sender, EventArgs e)
	{
		string text = ddl15Day2HalfSHourN.SelectedValue + ":" + ddl15Day2HalfSMinN.SelectedValue;
		string text2 = ddl15Day2HalfEHourN.SelectedValue + ":" + ddl15Day2HalfEMinN.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_2HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_2HalfPeak", text, text2, GridView11);
		}
	}

	protected void btnTimeAdd16_Click(object sender, EventArgs e)
	{
		string text = ddl15Day2HalfSHourE.SelectedValue + ":" + ddl15Day2HalfSMinE.SelectedValue;
		string text2 = ddl15Day2HalfEHourE.SelectedValue + ":" + ddl15Day2HalfEMinE.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_2HalfPeakE"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_2HalfPeakE", text, text2, GridView8);
		}
	}

	protected void btnTimeAdd6_Click(object sender, EventArgs e)
	{
		string text = ddl15DayHalfSHourE.SelectedValue + ":" + ddl15DayHalfSMinE.SelectedValue;
		string text2 = ddl15DayHalfEHourE.SelectedValue + ":" + ddl15DayHalfEMinE.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_HalfPeakE"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_HalfPeakE", text, text2, GridView8);
		}
	}

	protected void btnTimeAdd0_Click(object sender, EventArgs e)
	{
		string text = ddlSunDayOffSHour.SelectedValue + ":" + ddlSunDayOffSMin.SelectedValue;
		string text2 = ddlSunDayOffEHour.SelectedValue + ":" + ddlSunDayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer7_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer7_OffPeak", text, text2, GridView7);
		}
	}

	protected void btnTimeAdd01_Click(object sender, EventArgs e)
	{
		string text = ddlNonSunDayOffSHour.SelectedValue + ":" + ddlNonSunDayOffSMin.SelectedValue;
		string text2 = ddlNonSunDayOffEHour.SelectedValue + ":" + ddlNonSunDayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer7_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer7_OffPeak", text, text2, GridView28);
		}
	}

	protected void btnTimeAdd1_Click(object sender, EventArgs e)
	{
		string text = ddlSatDayOffSHour.SelectedValue + ":" + ddlSatDayOffSMin.SelectedValue;
		string text2 = ddlSatDayOffEHour.SelectedValue + ":" + ddlSatDayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer6_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer6_OffPeak", text, text2, GridView6);
		}
	}

	protected void btnTimeAdd1111_Click(object sender, EventArgs e)
	{
		string text = ddlNonSatDayOffSHour.SelectedValue + ":" + ddlNonSatDayOffSMin.SelectedValue;
		string text2 = ddlNonSatDayOffEHour.SelectedValue + ":" + ddlNonSatDayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer6_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer6_OffPeak", text, text2, GridView26);
		}
	}

	protected void btnTimeAdd2_Click(object sender, EventArgs e)
	{
		string text = ddlSatDayHalfSHour.SelectedValue + ":" + ddlSatDayHalfSMin.SelectedValue;
		string text2 = ddlSatDayHalfEHour.SelectedValue + ":" + ddlSatDayHalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer6_HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer6_HalfPeak", text, text2, GridView5);
		}
	}

	protected void btnTimeAdd21_Click(object sender, EventArgs e)
	{
		string text = ddlNonSatDayHalfSHour.SelectedValue + ":" + ddlNonSatDayHalfSMin.SelectedValue;
		string text2 = ddlNonSatDayHalfEHour.SelectedValue + ":" + ddlNonSatDayHalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer6_HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer6_HalfPeak", text, text2, GridView25);
		}
	}

	protected void btnTimeAdd4_Click(object sender, EventArgs e)
	{
		string text = ddl15DayOffSHour.SelectedValue + ":" + ddl15DayOffSMin.SelectedValue;
		string text2 = ddl15DayOffEHour.SelectedValue + ":" + ddl15DayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_OffPeak", text, text2, GridView4);
		}
	}

	protected void btnTimeAdd41_Click(object sender, EventArgs e)
	{
		string text = ddlNon15DayOffSHour.SelectedValue + ":" + ddlNon15DayOffSMin.SelectedValue;
		string text2 = ddlNon15DayOffEHour.SelectedValue + ":" + ddlNon15DayOffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_OffPeak", text, text2, GridView24);
		}
	}

	protected void btnTimeAdd14_Click(object sender, EventArgs e)
	{
		string text = ddl15Day2OffSHour.SelectedValue + ":" + ddl15Day2OffSMin.SelectedValue;
		string text2 = ddl15Day2OffEHour.SelectedValue + ":" + ddl15Day2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_2OffPeak", text, text2, GridView16);
		}
	}

	protected void btnTimeAdd141_Click(object sender, EventArgs e)
	{
		string text = ddlNon15Day2OffSHour.SelectedValue + ":" + ddlNon15Day2OffSMin.SelectedValue;
		string text2 = ddlNon15Day2OffEHour.SelectedValue + ":" + ddlNon15Day2OffEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_2OffPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_2OffPeak", text, text2, GridView20);
		}
	}

	protected void btnTimeAdd3_Click(object sender, EventArgs e)
	{
		string text = ddl15DayHalfSHour.SelectedValue + ":" + ddl15DayHalfSMin.SelectedValue;
		string text2 = ddl15DayHalfEHour.SelectedValue + ":" + ddl15DayHalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_HalfPeak", text, text2, GridView3);
		}
	}

	protected void btnTimeAdd31_Click(object sender, EventArgs e)
	{
		string text = ddlNon15DayHalfSHour.SelectedValue + ":" + ddlNon15DayHalfSMin.SelectedValue;
		string text2 = ddlNon15DayHalfEHour.SelectedValue + ":" + ddlNon15DayHalfEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_HalfPeak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_HalfPeak", text, text2, GridView23);
		}
	}

	protected void btnTimeAdd5_Click(object sender, EventArgs e)
	{
		string text = ddl15DayPeakSHour.SelectedValue + ":" + ddl15DayPeakSMin.SelectedValue;
		string text2 = ddl15DayPeakEHour.SelectedValue + ":" + ddl15DayPeakEMin.SelectedValue;
		if (_ValidateTime(text, text2, "Summer15_Peak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("Summer15_Peak", text, text2, GridView2);
		}
	}

	protected void btnTimeAdd51_Click(object sender, EventArgs e)
	{
		string text = ddlNon15DayPeakSHour.SelectedValue + ":" + ddlNon15DayPeakSMin.SelectedValue;
		string text2 = ddlNon15DayPeakEHour.SelectedValue + ":" + ddlNon15DayPeakEMin.SelectedValue;
		if (_ValidateTime(text, text2, "NonSummer15_Peak"))
		{
			if (text2 == "00:00")
			{
				text2 = "24:00";
			}
			_AddTime("NonSummer15_Peak", text, text2, GridView22);
		}
	}

	protected string _GetResourceName(string pResource, out string pError)
	{
		pError = "";
		string result = "";
		try
		{
			result = GetLocalResourceObject(pResource).ToString();
		}
		catch (Exception ex)
		{
			pError = MethodBase.GetCurrentMethod().Name + "--" + ex.Message;
		}
		return result;
	}

	protected void GridView9_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView9.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView9.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView9);
		}
	}

	protected void GridView17_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView17.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView17.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView17);
		}
	}

	protected void GridView16_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView16.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView16.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView16);
		}
	}

	protected void GridView20_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView20.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView20.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView20);
		}
	}

	protected void GridView15_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView15.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView15.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView15);
		}
	}

	protected void GridView18_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView18.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView18.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView18);
		}
	}

	protected void GridView14_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView14.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView14.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView14);
		}
	}

	protected void GridView19_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView19.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView19.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView19);
		}
	}

	protected void GridView13_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView13.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView13.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView13);
		}
	}

	protected void GridView29_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView29.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView29.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView29);
		}
	}

	protected void GridView12_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView12.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView12.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView12);
		}
	}

	protected void GridView11_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView11.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView11.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView11);
		}
	}

	protected void GridView10_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView10.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView10.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView10);
		}
	}

	protected void GridView21_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView21.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView21.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView21);
		}
	}

	protected void GridView8_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView8.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView8.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView8);
		}
	}

	protected void GridView4_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView4.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView4.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView4);
		}
	}

	protected void GridView24_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView24.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView24.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView24);
		}
	}

	protected void GridView5_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView5.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView5.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView5);
		}
	}

	protected void GridView25_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView25.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView25.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView25);
		}
	}

	protected void GridView6_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView6.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView6.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView6);
		}
	}

	protected void GridView26_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView26.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView26.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView26);
		}
	}

	protected void GridView7_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView7.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView7.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView7);
		}
	}

	protected void GridView28_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView28.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView28.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView28);
		}
	}

	protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		if (e.CommandName == "DeleteDate" && GridView1.Rows.Count > 0)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			if (GridView1.Rows[index].RowType == DataControlRowType.DataRow)
			{
				_DeleteData(GridView1.Rows[index].Cells[1].Text);
			}
		}
	}

	protected void GridView27_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		if (e.CommandName == "DeleteDate" && GridView27.Rows.Count > 0)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			if (GridView27.Rows[index].RowType == DataControlRowType.DataRow)
			{
				_DeleteOffPeakData(GridView27.Rows[index].Cells[1].Text);
			}
		}
	}

	protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView2.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView2.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView2);
		}
	}

	protected void GridView22_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView22.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView22.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView22);
		}
	}

	protected void GridView3_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView3.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView3.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView3);
		}
	}

	protected void GridView23_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		int index = Convert.ToInt32(e.CommandArgument);
		GridViewRow gridViewRow = GridView23.Rows[index];
		string pError = "";
		_GetResourceName("DeleteAllitems", out pError);
		if (gridViewRow.RowType == DataControlRowType.DataRow && e.CommandName == "Del" && GridView23.Rows.Count >= 1)
		{
			_DeleteTime(gridViewRow.Cells[1].Text, GridView23);
		}
	}

	protected void _DeleteData(string key)
	{
		string pError = "";
		string alertMessage = _GetResourceName("_DeleteData_Success", out pError);
		string alertMessage2 = _GetResourceName("_DeleteData_Fail", out pError);
		List<string> list = DataHandlerDBCommon._GetPMTValue("SummerDateFlex", vKid).Split(',').ToList();
		list.Remove(key);
		string text = "";
		for (int i = 0; i <= list.Count - 1; i++)
		{
			text = ((i != list.Count - 1) ? (text + list[i] + ",") : (text + list[i]));
		}
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("SummerDateFlex", vKid);
		obj.vl = text;
		if (DIAE_pmtSQLRepository.Modify(obj).IsCompleted)
		{
			showMsg(alertMessage);
			_SetItemDefaultValue();
		}
		else
		{
			showMsg(alertMessage2);
		}
		_getAssignDate();
	}

	protected void _DeleteOffPeakData(string key)
	{
		string pError = "";
		string alertMessage = _GetResourceName("_DeleteData_Success", out pError);
		string alertMessage2 = _GetResourceName("_DeleteData_Fail", out pError);
		List<string> list = DataHandlerDBCommon._GetPMTValue("OffPeakDate", vKid).Split(',').ToList();
		list.Remove(key);
		string text = "";
		for (int i = 0; i <= list.Count - 1; i++)
		{
			text = ((i != list.Count - 1) ? (text + list[i] + ",") : (text + list[i]));
		}
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("OffPeakDate", vKid);
		obj.vl = text;
		if (DIAE_pmtSQLRepository.Modify(obj).IsCompleted)
		{
			showMsg(alertMessage);
			_SetItemDefaultValue();
		}
		else
		{
			showMsg(alertMessage2);
		}
		getOffPeakDate();
	}

	protected bool _DataValidation(string pStatus)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string pError = "";
		string value = _GetResourceName("_DataValidation_FEE_Summer_SDATE", out pError);
		string value2 = _GetResourceName("_DataValidation_FEE_Summer_EDATE", out pError);
		string value3 = _GetResourceName("_DataValidation_FEE_Summer_DateCompare", out pError);
		string value4 = _GetResourceName("_DataValidation_Summer_Assign_SDATE", out pError);
		string value5 = _GetResourceName("_DataValidation_Summer_Assign_EDATE", out pError);
		string value6 = _GetResourceName("_DataValidation_Summer_Assign_Compare", out pError);
		string value7 = _GetResourceName("_DataValidation_Summer_count", out pError);
		string value8 = _GetResourceName("_DataValidation_Summer_Repeat", out pError);
		string text = "";
		string text2 = "";
		new DataTable();
		string dBType = DataHandlerCommon.GetDBType();
		string[] array = new string[0];
		switch (pStatus)
		{
		case "FEE":
			if (txtSummerSDate.Text.Trim() == "")
			{
				stringBuilder.Append(value);
			}
			if (txtSummerEDate.Text.Trim() == "")
			{
				stringBuilder.Append(value2);
			}
			if (txtSummerSDate.Text.Trim() != "" && txtSummerEDate.Text.Trim() != "" && Convert.ToDateTime(txtSummerSDate.Text.Trim()) > Convert.ToDateTime(txtSummerEDate.Text.Trim()))
			{
				stringBuilder.Append(value3);
			}
			break;
		case "OffPeakDate":
		{
			if (txtOffPeakDateS.Text.Trim() == "")
			{
				stringBuilder.Append(value4);
			}
			if (txtOffPeakDateE.Text.Trim() == "")
			{
				stringBuilder.Append(value5);
			}
			if ((txtOffPeakDateS.Text.Trim() == "" || txtOffPeakDateE.Text.Trim() == "") && DateTime.Parse(txtOffPeakDateS.Text) > DateTime.Parse(txtOffPeakDateE.Text))
			{
				stringBuilder.Append(value6);
			}
			text = "";
			array = DataHandlerDBCommon._GetPMTValue("OffPeakDate", vKid).Split(',');
			for (int j = 0; j <= array.Length - 1; j++)
			{
				text = ((j != array.Length - 1) ? ((!(dBType != "MSSQL")) ? (text + "SELECT " + Common._Addquotation(array[j]) + " AS ADATE UNION ") : (text + "SELECT to_timestamp(" + Common._Addquotation(array[j]) + ",'MM/DD') AS ADATE UNION ")) : ((!(dBType != "MSSQL")) ? (text + "SELECT  " + Common._Addquotation(array[j]) + "  AS ADATE ") : (text + "SELECT to_timestamp(" + Common._Addquotation(array[j]) + ",'MM/DD')  AS ADATE ")));
			}
			if (ADODBInterface.OpenDataTable(pSql: (!(dBType != "MSSQL")) ? ((" SELECT * FROM (" + text + ") AS A  WHERE A.ADATE BETWEEN " + Common._Addquotation(txtOffPeakDateS.Text) + " AND " + Common._Addquotation(txtOffPeakDateE.Text)) ?? "") : (" SELECT * FROM (" + text + ") AS A  WHERE A.ADATE BETWEEN to_timestamp(" + Common._Addquotation(txtOffPeakDateS.Text) + ",'MM/DD') AND to_timestamp(" + Common._Addquotation(txtOffPeakDateE.Text) + ",'MM/DD')"), pConnStr: vConnStr, pError: out pError).Rows.Count > 0)
			{
				stringBuilder.Append(value8);
			}
			break;
		}
		case "SummerAssignDate":
		{
			if (GridView1.Rows.Count + 1 >= 30)
			{
				stringBuilder.Append(value7);
			}
			if (txtAssignDateS.Text.Trim() == "")
			{
				stringBuilder.Append(value4);
			}
			if (txtAssignDateE.Text.Trim() == "")
			{
				stringBuilder.Append(value5);
			}
			if ((txtAssignDateS.Text.Trim() == "" || txtAssignDateE.Text.Trim() == "") && DateTime.Parse(txtAssignDateS.Text) > DateTime.Parse(txtAssignDateE.Text))
			{
				stringBuilder.Append(value6);
			}
			text = "";
			array = DataHandlerDBCommon._GetPMTValue("SummerDateFlex", vKid).Split(',');
			for (int i = 0; i <= array.Length - 1; i++)
			{
				text = ((i != array.Length - 1) ? ((!(dBType != "MSSQL")) ? (text + "SELECT " + Common._Addquotation(array[i]) + " AS ADATE UNION ") : (text + "SELECT to_timestamp(" + Common._Addquotation(array[i]) + ",'MM/DD') AS ADATE UNION ")) : ((!(dBType != "MSSQL")) ? (text + "SELECT  " + Common._Addquotation(array[i]) + "  AS ADATE ") : (text + "SELECT to_timestamp(" + Common._Addquotation(array[i]) + ",'MM/DD')  AS ADATE ")));
			}
			if (ADODBInterface.OpenDataTable(pSql: (!(dBType != "MSSQL")) ? ((" SELECT * FROM (" + text + ") AS A  WHERE A.ADATE BETWEEN " + Common._Addquotation(txtAssignDateS.Text) + " AND " + Common._Addquotation(txtAssignDateE.Text)) ?? "") : (" SELECT * FROM (" + text + ") AS A  WHERE A.ADATE BETWEEN to_timestamp(" + Common._Addquotation(txtAssignDateS.Text) + ",'MM/DD') AND to_timestamp(" + Common._Addquotation(txtAssignDateE.Text) + ",'MM/DD')"), pConnStr: vConnStr, pError: out pError).Rows.Count > 0)
			{
				stringBuilder.Append(value8);
			}
			break;
		}
		}
		if (stringBuilder.Length > 0)
		{
			showMsg(stringBuilder.ToString());
			return false;
		}
		return true;
	}

	protected void btnOffPeakDate_Click(object sender, EventArgs e)
	{
		Panel41.Visible = !Panel41.Visible;
	}

	protected void btnOffPeakDateAdd_Click(object sender, EventArgs e)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		string pError = "";
		string text = "";
		string alertMessage = _GetResourceName("btnAssignAdd_Click_Success", out pError);
		string text2 = _GetResourceName("btnAssignAdd_Click_Fail", out pError);
		if (Convert.ToDateTime(txtOffPeakDateE.Text) < Convert.ToDateTime(txtOffPeakDateS.Text))
		{
			showMsg(text2 + pError);
		}
		else if (_DataValidation("OffPeakDate"))
		{
			TimeSpan timeSpan = Convert.ToDateTime(txtOffPeakDateE.Text).Subtract(Convert.ToDateTime(txtOffPeakDateS.Text));
			for (int i = 0; i <= timeSpan.Days; i++)
			{
				text = ((i != 0) ? (text + "," + Convert.ToDateTime(txtOffPeakDateS.Text).AddDays(i).ToString("MM/dd")) : (text + Convert.ToDateTime(txtOffPeakDateS.Text).AddDays(i).ToString("MM/dd")));
			}
			DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("OffPeakDate", vKid);
			MessageModel val2 = new MessageModel();
			if (val == null)
			{
				val = new DIAE_pmtMapModel();
				val.vl = ((val.vl == "") ? "" : (val.vl + ",")) + text;
				val.pnm = "OffPeakDate";
				val.kid = vKid;
				val2 = DIAE_pmtSQLRepository.Create(val);
			}
			else
			{
				val.vl = ((val.vl == "") ? "" : (val.vl + ",")) + text;
				val2 = DIAE_pmtSQLRepository.Modify(val);
			}
			if (val2.IsCompleted)
			{
				showMsg(alertMessage);
				_SetItemDefaultValue();
			}
			else
			{
				showMsg(text2 + pError);
			}
		}
	}

	protected void btnAssignAdd_Click(object sender, EventArgs e)
	{
		string pError = "";
		string text = "";
		string alertMessage = _GetResourceName("btnAssignAdd_Click_Success", out pError);
		string text2 = _GetResourceName("btnAssignAdd_Click_Fail", out pError);
		if (Convert.ToDateTime(txtAssignDateE.Text) < Convert.ToDateTime(txtAssignDateS.Text))
		{
			showMsg(text2 + pError);
		}
		else if (_DataValidation("SummerAssignDate"))
		{
			TimeSpan timeSpan = Convert.ToDateTime(txtAssignDateE.Text).Subtract(Convert.ToDateTime(txtAssignDateS.Text));
			for (int i = 0; i <= timeSpan.Days; i++)
			{
				text = ((i != 0) ? (text + "," + Convert.ToDateTime(txtAssignDateS.Text).AddDays(i).ToString("MM/dd")) : (text + Convert.ToDateTime(txtAssignDateS.Text).AddDays(i).ToString("MM/dd")));
			}
			DIAE_pmtMapModel val = DIAE_pmtSQLRepository.GetObject("SummerDateFlex", vKid);
			val.vl = ((val.vl == "") ? "" : (val.vl + ",")) + text;
			if (DIAE_pmtSQLRepository.Modify(val).IsCompleted)
			{
				showMsg(alertMessage);
				_SetItemDefaultValue();
			}
			else
			{
				showMsg(text2 + pError);
			}
		}
	}

	protected void btnPowerSave0_Click(object sender, EventArgs e)
	{
		string pError = "";
		string text = _GetResourceName("btnPowerSave0_Click_SummerDate", out pError);
		string text2 = _GetResourceName("btnPowerSave0_Click_Capcity", out pError);
		string text3 = _GetResourceName("btnPowerSave0_Click_NonSummerCapacity", out pError);
		string text4 = _GetResourceName("btnPowerSave0_Click_HalfPeakCapacity", out pError);
		string text5 = _GetResourceName("btnPowerSave0_Click_OffPeakCapacity", out pError);
		string text6 = _GetResourceName("btnPowerSave0_Click_PFB", out pError);
		string text7 = _GetResourceName("btnPowerSave0_Click_PFL", out pError);
		string text8 = _GetResourceName("btnPowerSave0_Click_PFH", out pError);
		string text9 = _GetResourceName("btnPowerSave0_Click_PFFree", out pError);
		string value = _GetResourceName("btnPowerSave0_Click_Success", out pError);
		StringBuilder stringBuilder = new StringBuilder();
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		int result5 = 0;
		float result6 = 0f;
		float result7 = 0f;
		float result8 = 0f;
		if (!_DataValidation("FEE"))
		{
			return;
		}
		DIAE_pmtMapModel obj = DIAE_pmtSQLRepository.GetObject("SummerDate", vKid);
		obj.vl = txtSummerSDate.Text + ":" + txtSummerEDate.Text;
		if (!DIAE_pmtSQLRepository.Modify(obj).IsCompleted)
		{
			stringBuilder.Append(text + pError);
		}
		if (int.TryParse(txtCapacity.Text.Trim(), out result))
		{
			DIAE_pmtMapModel obj2 = DIAE_pmtSQLRepository.GetObject("ContractCapacity", vKid);
			obj2.vl = txtCapacity.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj2).IsCompleted)
			{
				stringBuilder.Append(text2 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text2);
		}
		if (int.TryParse(txtCapacity0.Text.Trim(), out result2))
		{
			DIAE_pmtMapModel obj3 = DIAE_pmtSQLRepository.GetObject("NonSummerContractCapacity", vKid);
			obj3.vl = txtCapacity0.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj3).IsCompleted)
			{
				stringBuilder.Append(text3 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text3);
		}
		if (int.TryParse(txtCapacity1.Text.Trim(), out result3))
		{
			DIAE_pmtMapModel obj4 = DIAE_pmtSQLRepository.GetObject("HalfPeakContractCapacity", vKid);
			obj4.vl = txtCapacity1.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj4).IsCompleted)
			{
				stringBuilder.Append(text4 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text4);
		}
		if (int.TryParse(txtCapacity2.Text.Trim(), out result4))
		{
			DIAE_pmtMapModel obj5 = DIAE_pmtSQLRepository.GetObject("OffPeakContractCapacity", vKid);
			obj5.vl = txtCapacity2.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj5).IsCompleted)
			{
				stringBuilder.Append(text5 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text5);
		}
		if (int.TryParse(txtPFBasic.Text.Trim(), out result5))
		{
			if (result8 > 100f)
			{
				stringBuilder.Append(text6);
			}
			else
			{
				DIAE_pmtMapModel obj6 = DIAE_pmtSQLRepository.GetObject("PowerFactorValue", vKid);
				obj6.vl = txtPFBasic.Text.Trim();
				if (!DIAE_pmtSQLRepository.Modify(obj6).IsCompleted)
				{
					stringBuilder.Append(text6 + pError);
				}
			}
		}
		else
		{
			stringBuilder.Append(text6);
		}
		if (float.TryParse(txtPFH.Text.Trim(), out result6))
		{
			DIAE_pmtMapModel obj7 = DIAE_pmtSQLRepository.GetObject("PowerFactorValueH", vKid);
			obj7.vl = txtPFH.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj7).IsCompleted)
			{
				stringBuilder.Append(text8 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text8);
		}
		if (float.TryParse(txtPFL.Text.Trim(), out result7))
		{
			DIAE_pmtMapModel obj8 = DIAE_pmtSQLRepository.GetObject("PowerFactorValueL", vKid);
			obj8.vl = txtPFL.Text.Trim();
			if (!DIAE_pmtSQLRepository.Modify(obj8).IsCompleted)
			{
				stringBuilder.Append(text7 + pError);
			}
		}
		else
		{
			stringBuilder.Append(text7);
		}
		if (float.TryParse(txtPFfree.Text.Trim(), out result8))
		{
			if (result8 > 1f)
			{
				stringBuilder.Append(text9);
			}
			else
			{
				DIAE_pmtMapModel obj9 = DIAE_pmtSQLRepository.GetObject("PowerFactorValueFree", vKid);
				obj9.vl = txtPFfree.Text.Trim();
				if (!DIAE_pmtSQLRepository.Modify(obj9).IsCompleted)
				{
					stringBuilder.Append(text9 + pError);
				}
			}
		}
		else
		{
			stringBuilder.Append(text9);
		}
		if (stringBuilder.ToString() == "")
		{
			stringBuilder.Append(value);
		}
		showMsg(stringBuilder.ToString());
	}

	protected void btnSummerAssign_Click(object sender, EventArgs e)
	{
		Panel27.Visible = !Panel27.Visible;
	}

	protected void btnPowerSave_Click(object sender, EventArgs e)
	{
		string selectedValue = ddlSubType.SelectedValue;
		string pError = "";
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string text12 = "";
		string text13 = "";
		string text14 = "";
		string text15 = "";
		string text16 = "";
		string text17 = "";
		string text18 = "";
		string text19 = "";
		string text20 = "";
		string text21 = "";
		string text22 = "";
		string text23 = "";
		string text24 = "";
		string text25 = "";
		string text26 = "";
		string text27 = "";
		string text28 = "";
		string text29 = "";
		string text30 = "";
		string pMessage = _GetResourceName("btnPowerSave_Click_Message", out pError);
		switch (ddlType.SelectedValue)
		{
		case "6":
			text = TextBox72.Text;
			text2 = TextBox73.Text;
			break;
		case "5":
			switch (selectedValue)
			{
			case "7":
				text = TextBox94.Text;
				text2 = TextBox95.Text;
				text3 = TextBox96.Text;
				text4 = TextBox97.Text;
				text5 = TextBox98.Text;
				text6 = TextBox99.Text;
				text7 = TextBox100.Text;
				text8 = TextBox101.Text;
				text9 = TextBox102.Text;
				text10 = TextBox103.Text;
				text11 = TextBox104.Text;
				text12 = TextBox105.Text;
				text13 = TextBox106.Text;
				text14 = TextBox107.Text;
				text15 = TextBox108.Text;
				text16 = TextBox109.Text;
				text17 = TextBox110.Text;
				text18 = TextBox111.Text;
				text19 = TextBox112.Text;
				text20 = TextBox113.Text;
				text21 = TextBox114.Text;
				text22 = TextBox115.Text;
				break;
			case "6":
				text = TextBox86.Text;
				text2 = TextBox87.Text;
				text3 = TextBox88.Text;
				text4 = TextBox89.Text;
				text5 = TextBox90.Text;
				text6 = TextBox91.Text;
				text7 = TextBox92.Text;
				text8 = TextBox93.Text;
				break;
			case "5":
				text = TextBox74.Text;
				text2 = TextBox75.Text;
				text3 = TextBox76.Text;
				text4 = TextBox77.Text;
				text5 = TextBox78.Text;
				text6 = TextBox79.Text;
				text7 = TextBox80.Text;
				text8 = TextBox81.Text;
				text9 = TextBox82.Text;
				text10 = TextBox83.Text;
				text11 = TextBox84.Text;
				text12 = TextBox85.Text;
				break;
			}
			break;
		case "3":
			text = TextBox66.Text;
			text2 = TextBox67.Text;
			text3 = TextBox68.Text;
			text4 = TextBox69.Text;
			text5 = TextBox70.Text;
			text6 = TextBox71.Text;
			break;
		case "2":
			switch (selectedValue)
			{
			case "1":
				text = TextBox47.Text;
				text2 = TextBox48.Text;
				text3 = TextBox49.Text;
				text4 = TextBox50.Text;
				text5 = TextBox51.Text;
				text6 = TextBox52.Text;
				text7 = TextBox53.Text;
				text8 = TextBox54.Text;
				text9 = TextBox55.Text;
				text10 = TextBox56.Text;
				text11 = TextBox57.Text;
				text12 = TextBox58.Text;
				text13 = TextBox59.Text;
				text14 = TextBox60.Text;
				text15 = TextBox61.Text;
				text16 = TextBox62.Text;
				text17 = TextBox63.Text;
				text18 = TextBox64.Text;
				text19 = TextBox128.Text;
				text20 = TextBox129.Text;
				text21 = TextBox130.Text;
				text22 = TextBox131.Text;
				text23 = TextBox132.Text;
				text24 = TextBox133.Text;
				text25 = TextBox134.Text;
				text26 = TextBox135.Text;
				break;
			case "2":
				text = TextBox25.Text;
				text2 = TextBox26.Text;
				text3 = TextBox27.Text;
				text4 = TextBox28.Text;
				text5 = TextBox29.Text;
				text6 = TextBox30.Text;
				text7 = TextBox31.Text;
				text8 = TextBox32.Text;
				text9 = TextBox33.Text;
				text10 = TextBox34.Text;
				text11 = TextBox35.Text;
				text12 = TextBox36.Text;
				text13 = TextBox37.Text;
				text14 = TextBox38.Text;
				text15 = TextBox39.Text;
				text16 = TextBox40.Text;
				text17 = TextBox41.Text;
				text18 = TextBox42.Text;
				text19 = TextBox43.Text;
				text20 = TextBox44.Text;
				text21 = TextBox45.Text;
				text22 = TextBox46.Text;
				text23 = TextBox122.Text;
				text24 = TextBox123.Text;
				text25 = TextBox124.Text;
				text26 = TextBox125.Text;
				text27 = TextBox126.Text;
				text28 = TextBox127.Text;
				break;
			case "3":
				text = TextBox1.Text;
				text2 = TextBox2.Text;
				text3 = TextBox3.Text;
				text4 = TextBox4.Text;
				text5 = TextBox5.Text;
				text6 = TextBox6.Text;
				text7 = TextBox7.Text;
				text8 = TextBox8.Text;
				text9 = TextBox9.Text;
				text10 = TextBox10.Text;
				text11 = TextBox11.Text;
				text12 = TextBox12.Text;
				text13 = TextBox13.Text;
				text14 = TextBox14.Text;
				text15 = TextBox15.Text;
				text16 = TextBox16.Text;
				text17 = TextBox17.Text;
				text18 = TextBox18.Text;
				text19 = TextBox19.Text;
				text20 = TextBox20.Text;
				text21 = TextBox21.Text;
				text22 = TextBox22.Text;
				text23 = TextBox23.Text;
				text24 = TextBox24.Text;
				text25 = TextBox116.Text;
				text26 = TextBox117.Text;
				text27 = TextBox118.Text;
				text28 = TextBox119.Text;
				text29 = TextBox120.Text;
				text30 = TextBox121.Text;
				break;
			}
			break;
		case "1":
			switch (selectedValue)
			{
			case "1":
				text = TextBox47.Text;
				text2 = TextBox48.Text;
				text3 = TextBox49.Text;
				text4 = TextBox50.Text;
				text5 = TextBox51.Text;
				text6 = TextBox52.Text;
				text7 = TextBox53.Text;
				text8 = TextBox54.Text;
				text9 = TextBox55.Text;
				text10 = TextBox56.Text;
				text11 = TextBox57.Text;
				text12 = TextBox58.Text;
				text13 = TextBox59.Text;
				text14 = TextBox60.Text;
				text15 = TextBox61.Text;
				text16 = TextBox62.Text;
				text17 = TextBox63.Text;
				text18 = TextBox64.Text;
				text19 = TextBox128.Text;
				text20 = TextBox129.Text;
				text21 = TextBox130.Text;
				text22 = TextBox131.Text;
				text23 = TextBox132.Text;
				text24 = TextBox133.Text;
				text25 = TextBox134.Text;
				text26 = TextBox135.Text;
				break;
			case "2":
				text = TextBox25.Text;
				text2 = TextBox26.Text;
				text3 = TextBox27.Text;
				text4 = TextBox28.Text;
				text5 = TextBox29.Text;
				text6 = TextBox30.Text;
				text7 = TextBox31.Text;
				text8 = TextBox32.Text;
				text9 = TextBox33.Text;
				text10 = TextBox34.Text;
				text11 = TextBox35.Text;
				text12 = TextBox36.Text;
				text13 = TextBox37.Text;
				text14 = TextBox38.Text;
				text15 = TextBox39.Text;
				text16 = TextBox40.Text;
				text17 = TextBox41.Text;
				text18 = TextBox42.Text;
				text19 = TextBox43.Text;
				text20 = TextBox44.Text;
				text21 = TextBox45.Text;
				text22 = TextBox46.Text;
				text23 = TextBox122.Text;
				text24 = TextBox123.Text;
				text25 = TextBox124.Text;
				text26 = TextBox125.Text;
				text27 = TextBox126.Text;
				text28 = TextBox127.Text;
				break;
			case "3":
				text = TextBox1.Text;
				text2 = TextBox2.Text;
				text3 = TextBox3.Text;
				text4 = TextBox4.Text;
				text5 = TextBox5.Text;
				text6 = TextBox6.Text;
				text7 = TextBox7.Text;
				text8 = TextBox8.Text;
				text9 = TextBox9.Text;
				text10 = TextBox10.Text;
				text11 = TextBox11.Text;
				text12 = TextBox12.Text;
				text13 = TextBox13.Text;
				text14 = TextBox14.Text;
				text15 = TextBox15.Text;
				text16 = TextBox16.Text;
				text17 = TextBox17.Text;
				text18 = TextBox18.Text;
				text19 = TextBox19.Text;
				text20 = TextBox20.Text;
				text21 = TextBox21.Text;
				text22 = TextBox22.Text;
				text23 = TextBox23.Text;
				text24 = TextBox24.Text;
				text25 = TextBox116.Text;
				text26 = TextBox117.Text;
				text27 = TextBox118.Text;
				text28 = TextBox119.Text;
				text29 = TextBox120.Text;
				text30 = TextBox121.Text;
				break;
			}
			break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("update DIAE_EB set ");
		stringBuilder.Append(" CTY=(select VL from DIAE_PMT where pnm='CTY')");
		stringBuilder.Append(", V1=" + ((text == "") ? "null" : text));
		stringBuilder.Append(", V2=" + ((text2 == "") ? "null" : text2));
		stringBuilder.Append(", V3=" + ((text3 == "") ? "null" : text3));
		stringBuilder.Append(", V4=" + ((text4 == "") ? "null" : text4));
		stringBuilder.Append(", V5=" + ((text5 == "") ? "null" : text5));
		stringBuilder.Append(", V6=" + ((text6 == "") ? "null" : text6));
		stringBuilder.Append(", V7=" + ((text7 == "") ? "null" : text7));
		stringBuilder.Append(", V8=" + ((text8 == "") ? "null" : text8));
		stringBuilder.Append(", V9=" + ((text9 == "") ? "null" : text9));
		stringBuilder.Append(", V10=" + ((text10 == "") ? "null" : text10));
		stringBuilder.Append(", V11=" + ((text11 == "") ? "null" : text11));
		stringBuilder.Append(", V12=" + ((text12 == "") ? "null" : text12));
		stringBuilder.Append(", V13=" + ((text13 == "") ? "null" : text13));
		stringBuilder.Append(", V14=" + ((text14 == "") ? "null" : text14));
		stringBuilder.Append(", V15=" + ((text15 == "") ? "null" : text15));
		stringBuilder.Append(", V16=" + ((text16 == "") ? "null" : text16));
		stringBuilder.Append(", V17=" + ((text17 == "") ? "null" : text17));
		stringBuilder.Append(", V18=" + ((text18 == "") ? "null" : text18));
		stringBuilder.Append(", V19=" + ((text19 == "") ? "null" : text19));
		stringBuilder.Append(", V20=" + ((text20 == "") ? "null" : text20));
		stringBuilder.Append(", V21=" + ((text21 == "") ? "null" : text21));
		stringBuilder.Append(", V22=" + ((text22 == "") ? "null" : text22));
		stringBuilder.Append(", V23=" + ((text23 == "") ? "null" : text23));
		stringBuilder.Append(", V24=" + ((text24 == "") ? "null" : text24));
		stringBuilder.Append(", V25=" + ((text25 == "") ? "null" : text25));
		stringBuilder.Append(", V26=" + ((text26 == "") ? "null" : text26));
		stringBuilder.Append(", V27=" + ((text27 == "") ? "null" : text27));
		stringBuilder.Append(", V28=" + ((text28 == "") ? "null" : text28));
		stringBuilder.Append(", V29=" + ((text29 == "") ? "null" : text29));
		stringBuilder.Append(", V30=" + ((text30 == "") ? "null" : text30));
		stringBuilder.Append(" where EBMAPID =" + Common._Addquotation(lblMAPID.Text));
		int pResult = 0;
		try
		{
			using (SqlConnection sqlConnection = new SqlConnection(DaoConst.ConnString))
			{
				pResult = SqlMapper.Execute((IDbConnection)sqlConnection, stringBuilder.ToString(), (object)null, (IDbTransaction)null, (int?)null, (CommandType?)null);
			}
			SetMessage(lblFeeMessage, pResult, pMessage, pError);
		}
		catch (Exception)
		{
			SetMessage(lblFeeMessage, -999, pMessage, pError);
		}
	}

	protected void SetMessage(Label pLbl, int pResult, string pMessage, string pError)
	{
		string pError2 = "";
		string text = _GetResourceName("SetMessage_Success", out pError2);
		string text2 = _GetResourceName("SetMessage_Fail", out pError2);
		pLbl.ForeColor = ((pResult != -999) ? Color.Blue : Color.Red);
		if (pResult != -999)
		{
			showMsg(pMessage + text);
		}
		else
		{
			showMsg(pMessage + text2 + pError);
		}
	}

	protected void _DeleteTime(string pKey, GridView pGv)
	{
		string pError = "";
		string alertMessage = _GetResourceName("_DeleteData_Success", out pError);
		string text = _GetResourceName("_DeleteData_Fail", out pError);
		new DataTable();
		string pSql = "DELETE FROM  DIAE_pmt WHERE pnm=" + Common._Addquotation(pKey) + " AND kid =" + Common._Addquotation(vKid);
		int num = ADODBInterface.ExcuteSQL(vConnStr, pSql, out pError);
		string pName = _GetResourceName("FeeSetting_Name", out pError);
		string pValue = _GetResourceName("FeeSetting_Value", out pError);
		pKey = pKey.Substring(0, pKey.Length - 1);
		if (num != -999)
		{
			LoadGVDetail(pGv, pName, pValue, pKey);
			showMsg(alertMessage);
		}
		else
		{
			showMsg(text + ":" + pError);
		}
	}

	protected bool _ValidateTime(string pStime, string pEtime, string pKey)
	{
		string pError = "";
		string value = _GetResourceName("_ValidateTime_Time", out pError);
		string value2 = _GetResourceName("_ValidateTime_TimeCount", out pError);
		string value3 = _GetResourceName("_ValidateTime_TimeRepeat", out pError);
		string text = "";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		text2 = ADODBInterface.GetData(pSql: (!(pKey != "Summer15_HalfPeak")) ? ("SELECT MAX(CAST( REPLACE(pnm,'" + pKey + "','') AS int))+1  FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid) + " AND pnm not like '" + pKey + "E%'") : ("SELECT MAX(CAST( REPLACE(pnm,'" + pKey + "','') AS int)) +1 FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid)), pConnStr: vConnStr, pError: out pError);
		if (text2 != "" && Convert.ToInt16(text2) > 4)
		{
			stringBuilder.Append(value2);
		}
		if (ADODBInterface.OpenDataTable(pSql: (!(pKey != "Summer15_HalfPeak")) ? ("SELECT vl FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid) + " AND " + Common._Addquotation(pStime) + " >= SUBSTRING (VL,1,CHARindex('~',vl)-1) AND " + Common._Addquotation(pStime) + " < SUBSTRING (VL,CHARindex('~',vl)+1,5) AND pnm not like '" + pKey + "E%'") : ("SELECT vl FROM DIAE_pmt WHERE pnm like '" + pKey + "%' AND kid=" + Common._Addquotation(vKid) + " AND " + Common._Addquotation(pStime) + " >= SUBSTRING (VL,1,CHARindex('~',vl)-1) AND " + Common._Addquotation(pStime) + " < SUBSTRING (VL,CHARindex('~',vl)+1,5)"), pConnStr: vConnStr, pError: out pError).Rows.Count > 0)
		{
			stringBuilder.Append(value3);
		}
		if (pEtime != "00:00" && DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd") + " " + pStime + ":00") >= DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd") + " " + pEtime + ":00"))
		{
			stringBuilder.Append(value);
		}
		if (stringBuilder.ToString().Length > 0)
		{
			showMsg(stringBuilder.ToString());
			return false;
		}
		return true;
	}
}
