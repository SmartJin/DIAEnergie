using System.Diagnostics;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class downloadtag_aspx : DownloadTag, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public downloadtag_aspx()
	{
		base.AppRelativeVirtualPath = "~/DownloadTag.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/DownloadTag.aspx", "~/DownloadTag.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control3()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlTitle obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		return htmlHead;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control5()
	{
		return new BoundField
		{
			DataField = "upty",
			HeaderText = "Update Type"
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control7(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.Red;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control8(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.Red;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control6()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "TID";
		boundField.HeaderText = "Tag ID";
		__BuildControl__control7(boundField.HeaderStyle);
		__BuildControl__control8(boundField.ItemStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control10(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.FromArgb(255, 51, 0);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control11(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.FromArgb(255, 51, 0);
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control9()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "TagNM";
		boundField.HeaderText = "Tag Name";
		__BuildControl__control10(boundField.HeaderStyle);
		__BuildControl__control11(boundField.ItemStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control13(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.FromArgb(255, 51, 0);
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control14(TableItemStyle __ctrl)
	{
		__ctrl.BackColor = Color.Yellow;
		__ctrl.ForeColor = Color.FromArgb(255, 51, 0);
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control12()
	{
		BoundField boundField = new BoundField();
		boundField.DataField = "EQNM";
		boundField.HeaderText = "Equipment Name";
		__BuildControl__control13(boundField.HeaderStyle);
		__BuildControl__control14(boundField.ItemStyle);
		return boundField;
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control15()
	{
		return new BoundField
		{
			DataField = "REG",
			HeaderText = "Register"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control16()
	{
		return new BoundField
		{
			DataField = "TP",
			HeaderText = "Data Type"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control17()
	{
		return new BoundField
		{
			DataField = "SU",
			HeaderText = "Signed Unsigned"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control18()
	{
		return new BoundField
		{
			DataField = "IT",
			HeaderText = "Internal Tag"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control19()
	{
		return new BoundField
		{
			DataField = "SC",
			HeaderText = "Decimal"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control20()
	{
		return new BoundField
		{
			DataField = "UN",
			HeaderText = "Unit"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control21()
	{
		return new BoundField
		{
			DataField = "RW",
			HeaderText = "0:R 2:RW"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control22()
	{
		return new BoundField
		{
			DataField = "AE",
			HeaderText = "Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control23()
	{
		return new BoundField
		{
			DataField = "TNM",
			HeaderText = "Equipment Type"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control24()
	{
		return new BoundField
		{
			DataField = "CM",
			HeaderText = "Display Name"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control25()
	{
		return new BoundField
		{
			DataField = "HHE",
			HeaderText = "HighHigh Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control26()
	{
		return new BoundField
		{
			DataField = "HHV",
			HeaderText = "HighHigh Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control27()
	{
		return new BoundField
		{
			DataField = "HHC",
			HeaderText = " HighHigh Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control28()
	{
		return new BoundField
		{
			DataField = "HE",
			HeaderText = "High Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control29()
	{
		return new BoundField
		{
			DataField = "HV",
			HeaderText = "High Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control30()
	{
		return new BoundField
		{
			DataField = "HC",
			HeaderText = "High Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control31()
	{
		return new BoundField
		{
			DataField = "LE",
			HeaderText = "Low Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control32()
	{
		return new BoundField
		{
			DataField = "LV",
			HeaderText = "Low Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control33()
	{
		return new BoundField
		{
			DataField = "LC",
			HeaderText = "Low Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control34()
	{
		return new BoundField
		{
			DataField = "LLE",
			HeaderText = "LowLow Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control35()
	{
		return new BoundField
		{
			DataField = "LLV",
			HeaderText = "LowLow Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control36()
	{
		return new BoundField
		{
			DataField = "LLC",
			HeaderText = "LowLow Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control37()
	{
		return new BoundField
		{
			DataField = "PI",
			HeaderText = "Percent Alarm Initial"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control38()
	{
		return new BoundField
		{
			DataField = "HPE",
			HeaderText = "High Percent Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control39()
	{
		return new BoundField
		{
			DataField = "HPV",
			HeaderText = "High Percent Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control40()
	{
		return new BoundField
		{
			DataField = "HPC",
			HeaderText = "High Percent Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control41()
	{
		return new BoundField
		{
			DataField = "LPE",
			HeaderText = "Low Percent Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control42()
	{
		return new BoundField
		{
			DataField = "LPV",
			HeaderText = "Low Percent Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control43()
	{
		return new BoundField
		{
			DataField = "LPC",
			HeaderText = "Low Percent Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control44()
	{
		return new BoundField
		{
			DataField = "EE",
			HeaderText = "Event Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control45()
	{
		return new BoundField
		{
			DataField = "EEMD",
			HeaderText = "Event Type"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control46()
	{
		return new BoundField
		{
			DataField = "PE",
			HeaderText = "Peak Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control47()
	{
		return new BoundField
		{
			DataField = "PV",
			HeaderText = "PeakAlarmValue"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control48()
	{
		return new BoundField
		{
			DataField = "PC",
			HeaderText = "Peak Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control49()
	{
		return new BoundField
		{
			DataField = "OE",
			HeaderText = "Valley Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control50()
	{
		return new BoundField
		{
			DataField = "OV",
			HeaderText = "Valley Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control51()
	{
		return new BoundField
		{
			DataField = "OC",
			HeaderText = "Valley Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control52()
	{
		return new BoundField
		{
			DataField = "FE",
			HeaderText = "Normal Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control53()
	{
		return new BoundField
		{
			DataField = "FV",
			HeaderText = "Normal Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control54()
	{
		return new BoundField
		{
			DataField = "FC",
			HeaderText = "Normal Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control55()
	{
		return new BoundField
		{
			DataField = "DE",
			HeaderText = "Day Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control56()
	{
		return new BoundField
		{
			DataField = "DV",
			HeaderText = "Day Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control57()
	{
		return new BoundField
		{
			DataField = "DC",
			HeaderText = "Day Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control58()
	{
		return new BoundField
		{
			DataField = "WE",
			HeaderText = "Week Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control59()
	{
		return new BoundField
		{
			DataField = "WV",
			HeaderText = "Week Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control60()
	{
		return new BoundField
		{
			DataField = "WC",
			HeaderText = "Week Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control61()
	{
		return new BoundField
		{
			DataField = "ME",
			HeaderText = "Month Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control62()
	{
		return new BoundField
		{
			DataField = "MV",
			HeaderText = "Month Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control63()
	{
		return new BoundField
		{
			DataField = "MC",
			HeaderText = "Month Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control64()
	{
		return new BoundField
		{
			DataField = "YE",
			HeaderText = "Year Alarm Enable"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control65()
	{
		return new BoundField
		{
			DataField = "YV",
			HeaderText = "Year Alarm Value"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control66()
	{
		return new BoundField
		{
			DataField = "YC",
			HeaderText = "Year Alarm Comment"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control67()
	{
		return new BoundField
		{
			DataField = "Search",
			HeaderText = "Query"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control68()
	{
		return new BoundField
		{
			DataField = "vPath",
			HeaderText = "Hierarchy"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control69()
	{
		return new BoundField
		{
			DataField = "RE",
			HeaderText = "Save"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control70()
	{
		return new BoundField
		{
			DataField = "IUID",
			HeaderText = "Condition"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control71()
	{
		return new BoundField
		{
			DataField = "SCALE",
			HeaderText = "Value scale"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control72()
	{
		return new BoundField
		{
			DataField = "OFFSET",
			HeaderText = "Value offset"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control73()
	{
		return new BoundField
		{
			DataField = "DIACloudTagId",
			HeaderText = "DIACloud Register"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control74()
	{
		return new BoundField
		{
			DataField = "Abbreviation",
			HeaderText = "Abbreviation"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control75()
	{
		return new BoundField
		{
			DataField = "AFDD",
			HeaderText = "Enable AFDD"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control76()
	{
		return new BoundField
		{
			DataField = "AFDDClassfication",
			HeaderText = "AFDD Classification"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control77()
	{
		return new BoundField
		{
			DataField = "AFDDAbnormal",
			HeaderText = "AFDD Abnormal Condition"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control78()
	{
		return new BoundField
		{
			DataField = "AFDDSuggestion",
			HeaderText = "AFDD Suggestion"
		};
	}

	[DebuggerNonUserCode]
	private BoundField __BuildControl__control79()
	{
		return new BoundField
		{
			DataField = "EBMAP",
			HeaderText = ""
		};
	}

	[DebuggerNonUserCode]
	private void __BuildControl__control4(DataControlFieldCollection __ctrl)
	{
		BoundField field = __BuildControl__control5();
		__ctrl.Add(field);
		BoundField field2 = __BuildControl__control6();
		__ctrl.Add(field2);
		BoundField field3 = __BuildControl__control9();
		__ctrl.Add(field3);
		BoundField field4 = __BuildControl__control12();
		__ctrl.Add(field4);
		BoundField field5 = __BuildControl__control15();
		__ctrl.Add(field5);
		BoundField field6 = __BuildControl__control16();
		__ctrl.Add(field6);
		BoundField field7 = __BuildControl__control17();
		__ctrl.Add(field7);
		BoundField field8 = __BuildControl__control18();
		__ctrl.Add(field8);
		BoundField field9 = __BuildControl__control19();
		__ctrl.Add(field9);
		BoundField field10 = __BuildControl__control20();
		__ctrl.Add(field10);
		BoundField field11 = __BuildControl__control21();
		__ctrl.Add(field11);
		BoundField field12 = __BuildControl__control22();
		__ctrl.Add(field12);
		BoundField field13 = __BuildControl__control23();
		__ctrl.Add(field13);
		BoundField field14 = __BuildControl__control24();
		__ctrl.Add(field14);
		BoundField field15 = __BuildControl__control25();
		__ctrl.Add(field15);
		BoundField field16 = __BuildControl__control26();
		__ctrl.Add(field16);
		BoundField field17 = __BuildControl__control27();
		__ctrl.Add(field17);
		BoundField field18 = __BuildControl__control28();
		__ctrl.Add(field18);
		BoundField field19 = __BuildControl__control29();
		__ctrl.Add(field19);
		BoundField field20 = __BuildControl__control30();
		__ctrl.Add(field20);
		BoundField field21 = __BuildControl__control31();
		__ctrl.Add(field21);
		BoundField field22 = __BuildControl__control32();
		__ctrl.Add(field22);
		BoundField field23 = __BuildControl__control33();
		__ctrl.Add(field23);
		BoundField field24 = __BuildControl__control34();
		__ctrl.Add(field24);
		BoundField field25 = __BuildControl__control35();
		__ctrl.Add(field25);
		BoundField field26 = __BuildControl__control36();
		__ctrl.Add(field26);
		BoundField field27 = __BuildControl__control37();
		__ctrl.Add(field27);
		BoundField field28 = __BuildControl__control38();
		__ctrl.Add(field28);
		BoundField field29 = __BuildControl__control39();
		__ctrl.Add(field29);
		BoundField field30 = __BuildControl__control40();
		__ctrl.Add(field30);
		BoundField field31 = __BuildControl__control41();
		__ctrl.Add(field31);
		BoundField field32 = __BuildControl__control42();
		__ctrl.Add(field32);
		BoundField field33 = __BuildControl__control43();
		__ctrl.Add(field33);
		BoundField field34 = __BuildControl__control44();
		__ctrl.Add(field34);
		BoundField field35 = __BuildControl__control45();
		__ctrl.Add(field35);
		BoundField field36 = __BuildControl__control46();
		__ctrl.Add(field36);
		BoundField field37 = __BuildControl__control47();
		__ctrl.Add(field37);
		BoundField field38 = __BuildControl__control48();
		__ctrl.Add(field38);
		BoundField field39 = __BuildControl__control49();
		__ctrl.Add(field39);
		BoundField field40 = __BuildControl__control50();
		__ctrl.Add(field40);
		BoundField field41 = __BuildControl__control51();
		__ctrl.Add(field41);
		BoundField field42 = __BuildControl__control52();
		__ctrl.Add(field42);
		BoundField field43 = __BuildControl__control53();
		__ctrl.Add(field43);
		BoundField field44 = __BuildControl__control54();
		__ctrl.Add(field44);
		BoundField field45 = __BuildControl__control55();
		__ctrl.Add(field45);
		BoundField field46 = __BuildControl__control56();
		__ctrl.Add(field46);
		BoundField field47 = __BuildControl__control57();
		__ctrl.Add(field47);
		BoundField field48 = __BuildControl__control58();
		__ctrl.Add(field48);
		BoundField field49 = __BuildControl__control59();
		__ctrl.Add(field49);
		BoundField field50 = __BuildControl__control60();
		__ctrl.Add(field50);
		BoundField field51 = __BuildControl__control61();
		__ctrl.Add(field51);
		BoundField field52 = __BuildControl__control62();
		__ctrl.Add(field52);
		BoundField field53 = __BuildControl__control63();
		__ctrl.Add(field53);
		BoundField field54 = __BuildControl__control64();
		__ctrl.Add(field54);
		BoundField field55 = __BuildControl__control65();
		__ctrl.Add(field55);
		BoundField field56 = __BuildControl__control66();
		__ctrl.Add(field56);
		BoundField field57 = __BuildControl__control67();
		__ctrl.Add(field57);
		BoundField field58 = __BuildControl__control68();
		__ctrl.Add(field58);
		BoundField field59 = __BuildControl__control69();
		__ctrl.Add(field59);
		BoundField field60 = __BuildControl__control70();
		__ctrl.Add(field60);
		BoundField field61 = __BuildControl__control71();
		__ctrl.Add(field61);
		BoundField field62 = __BuildControl__control72();
		__ctrl.Add(field62);
		BoundField field63 = __BuildControl__control73();
		__ctrl.Add(field63);
		BoundField field64 = __BuildControl__control74();
		__ctrl.Add(field64);
		BoundField field65 = __BuildControl__control75();
		__ctrl.Add(field65);
		BoundField field66 = __BuildControl__control76();
		__ctrl.Add(field66);
		BoundField field67 = __BuildControl__control77();
		__ctrl.Add(field67);
		BoundField field68 = __BuildControl__control78();
		__ctrl.Add(field68);
		BoundField field69 = __BuildControl__control79();
		__ctrl.Add(field69);
	}

	[DebuggerNonUserCode]
	private GridView __BuildControlGridView1()
	{
		GridView gridView = (GridView1 = new GridView());
		gridView.ApplyStyleSheetSkin(this);
		gridView.ID = "GridView1";
		gridView.AutoGenerateColumns = false;
		gridView.ShowHeaderWhenEmpty = true;
		__BuildControl__control4(gridView.Columns);
		gridView.RowCreated += base.GridView1_RowCreated;
		return gridView;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlform1()
	{
		HtmlForm htmlForm = (form1 = new HtmlForm());
		htmlForm.ID = "form1";
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    <div>   \r\n        "));
		GridView obj = __BuildControlGridView1();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    </div>\r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(downloadtag_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n"));
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n<body>\r\n    "));
		HtmlForm obj2 = __BuildControlform1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		((IParserAccessor)__ctrl).AddParsedSubObject((object)new LiteralControl("\r\n</body>\r\n</html>\r\n"));
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
		AddWrappedFileDependencies(__fileDependencies);
		ValidateRequestMode = ValidateRequestMode.Disabled;
	}

	[DebuggerNonUserCode]
	public override int GetTypeHashCode()
	{
		return 1301654953;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
