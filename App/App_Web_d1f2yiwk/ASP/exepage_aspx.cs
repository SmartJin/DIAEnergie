using System.Diagnostics;
using System.Web;
using System.Web.Helpers;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class exepage_aspx : ExePage, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public exepage_aspx()
	{
		base.AppRelativeVirtualPath = "~/ExePage.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[4] { "~/ExePage.aspx", "~/ExePage.aspx.cs", "~/include/UICssHeaders.inc", "~/include/UIJsHeaders.inc" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control2()
	{
		HtmlTitle htmlTitle = new HtmlTitle();
		((IParserAccessor)htmlTitle).AddParsedSubObject((object)new LiteralControl("Delta"));
		return htmlTitle;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control4()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "Content-Type");
		htmlMeta.Content = "text/html; charset=utf-8";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control5()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "manifest");
		htmlLink.Href = "/manifest.json";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/headerE.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control7()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/sidemenu_accordion1.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control8()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/ExePage.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control9()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "shortcut icon");
		htmlLink.Href = "favicon.ico";
		((IAttributeAccessor)htmlLink).SetAttribute("type", "image/x-icon");
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control10()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/bootstrap/css/bootstrap.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control11()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/jquery.bootgrid.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control12()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/jquery.colorpicker.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control13()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control14()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/icoshape.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control15()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/InputVal.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control16()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/groupbutton.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control17()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/validationEngine.jquery.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control18()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/jquery_notification.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control19()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "js/jss/jqvmap-master/dist/jqvmap.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control20()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/button.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control21()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/clock.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control22()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/table.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control23()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/weather.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control24()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/OnOff.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control25()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIMeter.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control26()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/tpet-layout.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control27()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/tpet-layout1.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control28()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIMAP.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control29()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/CO2.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control30()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/weather2.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control31()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIComparables.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control32()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIAccordion.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control33()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/navalarmbox.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control34()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIresize.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control35()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIdialog.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control36()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIJQVmap.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control37()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIAlarm.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control38()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/UIPic.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control39()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/ui.dynatree.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control40()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControlHead1()
	{
		HtmlHead htmlHead = (Head1 = new HtmlHead("head"));
		htmlHead.ID = "Head1";
		HtmlTitle obj = __BuildControl__control2();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlMeta obj2 = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlMeta obj3 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		HtmlLink obj5 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj5);
		HtmlLink obj6 = __BuildControl__control7();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj6);
		HtmlLink obj7 = __BuildControl__control8();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj7);
		HtmlLink obj8 = __BuildControl__control9();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj8);
		HtmlLink obj9 = __BuildControl__control10();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj9);
		HtmlLink obj10 = __BuildControl__control11();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj10);
		HtmlLink obj11 = __BuildControl__control12();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj11);
		HtmlLink obj12 = __BuildControl__control13();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj12);
		HtmlLink obj13 = __BuildControl__control14();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj13);
		HtmlLink obj14 = __BuildControl__control15();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj14);
		HtmlLink obj15 = __BuildControl__control16();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj15);
		HtmlLink obj16 = __BuildControl__control17();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj16);
		HtmlLink obj17 = __BuildControl__control18();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj17);
		HtmlLink obj18 = __BuildControl__control19();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj18);
		HtmlLink obj19 = __BuildControl__control20();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj19);
		HtmlLink obj20 = __BuildControl__control21();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj20);
		HtmlLink obj21 = __BuildControl__control22();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj21);
		HtmlLink obj22 = __BuildControl__control23();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj22);
		HtmlLink obj23 = __BuildControl__control24();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj23);
		HtmlLink obj24 = __BuildControl__control25();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj24);
		HtmlLink obj25 = __BuildControl__control26();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj25);
		HtmlLink obj26 = __BuildControl__control27();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj26);
		HtmlLink obj27 = __BuildControl__control28();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj27);
		HtmlLink obj28 = __BuildControl__control29();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj28);
		HtmlLink obj29 = __BuildControl__control30();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj29);
		HtmlLink obj30 = __BuildControl__control31();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj30);
		HtmlLink obj31 = __BuildControl__control32();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj31);
		HtmlLink obj32 = __BuildControl__control33();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj32);
		HtmlLink obj33 = __BuildControl__control34();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj33);
		HtmlLink obj34 = __BuildControl__control35();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj34);
		HtmlLink obj35 = __BuildControl__control36();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj35);
		HtmlLink obj36 = __BuildControl__control37();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj36);
		HtmlLink obj37 = __BuildControl__control38();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj37);
		HtmlLink obj38 = __BuildControl__control39();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj38);
		HtmlLink obj39 = __BuildControl__control40();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj39);
		htmlHead.SetRenderMethodDelegate(__RenderHead1);
		return htmlHead;
	}

	private void __RenderHead1(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		parameterContainer.Controls[3].RenderControl(__w);
		parameterContainer.Controls[4].RenderControl(__w);
		parameterContainer.Controls[5].RenderControl(__w);
		parameterContainer.Controls[6].RenderControl(__w);
		__w.Write("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\t<!-- CSS Files -->\r\n\t");
		parameterContainer.Controls[7].RenderControl(__w);
		parameterContainer.Controls[8].RenderControl(__w);
		parameterContainer.Controls[9].RenderControl(__w);
		parameterContainer.Controls[10].RenderControl(__w);
		parameterContainer.Controls[11].RenderControl(__w);
		parameterContainer.Controls[12].RenderControl(__w);
		parameterContainer.Controls[13].RenderControl(__w);
		parameterContainer.Controls[14].RenderControl(__w);
		parameterContainer.Controls[15].RenderControl(__w);
		parameterContainer.Controls[16].RenderControl(__w);
		parameterContainer.Controls[17].RenderControl(__w);
		parameterContainer.Controls[18].RenderControl(__w);
		parameterContainer.Controls[19].RenderControl(__w);
		parameterContainer.Controls[20].RenderControl(__w);
		parameterContainer.Controls[21].RenderControl(__w);
		parameterContainer.Controls[22].RenderControl(__w);
		parameterContainer.Controls[23].RenderControl(__w);
		parameterContainer.Controls[24].RenderControl(__w);
		parameterContainer.Controls[25].RenderControl(__w);
		parameterContainer.Controls[26].RenderControl(__w);
		parameterContainer.Controls[27].RenderControl(__w);
		parameterContainer.Controls[28].RenderControl(__w);
		parameterContainer.Controls[29].RenderControl(__w);
		parameterContainer.Controls[30].RenderControl(__w);
		parameterContainer.Controls[31].RenderControl(__w);
		parameterContainer.Controls[32].RenderControl(__w);
		parameterContainer.Controls[33].RenderControl(__w);
		parameterContainer.Controls[34].RenderControl(__w);
		parameterContainer.Controls[35].RenderControl(__w);
		parameterContainer.Controls[36].RenderControl(__w);
		parameterContainer.Controls[37].RenderControl(__w);
		__w.Write("<!--Jquery dynatree 套件樣式-->");
		__w.Write("\r\n    <!--");
		parameterContainer.Controls[38].RenderControl(__w);
		__w.Write(HttpUtility.HtmlEncode(Styles.Render(new string[1] { "~/bundles/css/preview" })));
		__w.Write("-->\r\n");
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlUT()
	{
		HiddenField hiddenField = (UT = new HiddenField());
		hiddenField.ID = "UT";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HiddenField __BuildControlcsrftoken()
	{
		HiddenField hiddenField = (csrftoken = new HiddenField());
		hiddenField.ID = "csrftoken";
		return hiddenField;
	}

	[DebuggerNonUserCode]
	private HtmlForm __BuildControlcsrfForm1()
	{
		HtmlForm htmlForm = (csrfForm1 = new HtmlForm());
		htmlForm.ID = "csrfForm1";
		HiddenField obj = __BuildControlUT();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		HiddenField obj2 = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj2);
		htmlForm.SetRenderMethodDelegate(__RendercsrfForm1);
		return htmlForm;
	}

	private void __RendercsrfForm1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n        ");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n      ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n     ");
		__w.Write(AntiForgery.GetHtml());
		__w.Write("\r\n    ");
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(exepage_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControlHead1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<!--[if IE]>\r\n<script src=\"js/html5.js\"></script>\r\n<![endif]-->\r\n<body>\r\n    <div id=\"pad-screen\">\r\n        <div id=\"pad-skin\" class=\"ui-widget-content\">\r\n            <div id=\"pad-content\">\r\n    \t        <div id=\"iframe\" >\r\n        \t        <!--jquery 插入html 位址-->\r\n                </div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n    ");
		string text = ((HttpContext.Current.Request.Cookies["_lang"] == null) ? "zh-tw" : HttpContext.Current.Request.Cookies["_lang"].Value);
		base.Response.WriteFile("DIALOGLIST/UIControl.htm");
		__w.Write("\r\n   \r\n    <div id=\"LangSession\"  style=\"display :none;background-color:transparent\">\r\n        ");
		base.Response.Write(text);
		__w.Write("\r\n    </div>\r\n    <div id=\"AppleID\" style=\"display :none;background-color:transparent\"></div>\r\n    <div id=\"nav-mainmenu\" class=\"nav-box exe-mainmenu\" style=\"display:none;\" >\r\n        <div id=\"user-menu\" class=\"box-title\">選單<span/></div>\r\n        <select id=\"nav-system\"></select>\r\n        <a href=\"MainPage.aspx\"><div id=\"nav-home1\" class=\"navbtn1 R1\" title=\"Back Home\"></div>  </a>\r\n    </div>\r\n      <div id=\"Home_ad\" style=\"height:10px; position:absolute;z-index:5000;\">\r\n            <div id=\"nav-home\" class=\"navbtn R nav-link\" title=\"Back Home\"></div>\r\n    </div>\r\n    <div id=\"StopCEBC\" style=\"height:10px; position:absolute;z-index:5001;display:none;\">\r\n            <div id=\"nav-StopCEBC\" class=\"navbtn R nav-link\" title=\"Reconnect\"></div>\r\n    </div>\r\n    <!--<div id=\"exitButton1\" style=\"height:10px;position:absolute;z-index:5002\">\r\n        <input type=\"button\" class=\"navbtn R nav-link\" id=\"exitButton\" value=\"0\"/>\r\n    </div>-->\r\n    <div id=\"divExec_Player\" style=\"display:none;position:absolute;\">\r\n        <div id=\"divExec_PMode\" class=\"player-pause\" title=\"Play Mode\"></div>\r\n    </div>\r\n     ");
		__w.Write("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n\t<!-- JS Files -->\r\n\t<script type=\"text/javascript\" src=\"js/jquery-1.9.1.min.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery-migrate/1.1.1/jquery-migrate.min.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.cookie.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery-ui.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.blockUI.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/priset.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/json2.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.contextmenu.r2.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/highcharts_4.1.9/highcharts.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/highcharts_4.1.9/highcharts-3d.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/highcharts_4.1.9/highcharts-more.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/modules/modules_4.1.9/solid-gauge.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/modules/modules_4.1.9/exporting.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/modules/export-csv.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/modules/modules_4.1.9/canvas-tools.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/modules/modules_4.1.9/highcharts-export-clientside.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/amcharts/amcharts.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/amcharts/pie.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/amcharts/serial.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/amcharts/themes/light.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/tytabs.jquery.min.js\"></script>\r\n\t<script type='text/javascript' src='js/jquery.colorpicker.js'></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.mousewheel.min.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.iviewer.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.browser.min.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/url/url.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/decimal.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/bootgrid/jquery.bootgrid.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/jqvmap-master/dist/jquery.vmap.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/jqvmap-master/dist/maps/jquery.vmap.tw.mill.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/jqvmap-master/dist/maps/jquery.vmap.cn.mill.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.inq.parameter.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIGeticsID.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIXMLtext.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/ajaxfileupload.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/Toolbarjs.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/stdlib.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.string.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/DIAE.EnCode.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/snap.svg.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/d3.v3.min.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/diae.inq.common.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/Common.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/Common_Dialog.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/ExeCTEvent.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIValidate.js\"></script>\r\n\r\n\t<script type=\"text/javascript\" src=\"js/jquery.validationEngine.js\" charset=\"utf-8\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery_notification_v.1.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIText.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UITextBox.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UITable.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIselect.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIPic.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIFlash.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/diae.notification.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UInotification.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIMeter.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UITClock.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIClock.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIGauge.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIMAP.js\"></script>\r\n\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIBarAvgPC.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UICO2.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIComparables.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIAccordion.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIUsrMan.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/UISingleButton.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/UISrcButton.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/UIlayer.js\" ></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/UIMiscMultiBline.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIMultiSeriesCurChart.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIUtilRate.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIAchieveGoal.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIWeather3.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIMultiItemTime.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIHierTree.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIChartCommon.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jquery.dynatree.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/common_Dialog.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/GetResource.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/lanset.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIonoff.js\"></script><!-- Always after lanset-->\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIInputval.js\"></script>\r\n\t\r\n    <script type=\"text/javascript\" src=\"js/jss/sysMenu.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/diae.expbtn.js\"></script>\r\n    <script type=\"text/javascript\" src=\"js/jss/diae.i18n.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UICompSbyDMY.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UICompMbyDMY.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIAlarm.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIEvent.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIColorOnOff.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UITextRank.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIProgressBar.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIAFDD.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UISquare.js\" ></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIInternalInput.js\"></script>\r\n\t<script type=\"text/javascript\" src=\"js/jss/UIDefinitions.js\"></script> \r\n\t<script type=\"text/javascript\" src=\"js/jss/ExePage.js\"></script>\r\n\t<!-- Always on the bottom -->\r\n");
		__w.Write("\r\n     <!--");
		__w.Write(HttpUtility.HtmlEncode(Scripts.Render(new string[1] { "~/bundles/js/preview" })));
		__w.Write("-->\r\n     ");
		base.Response.Write("<script type='text/javascript' src='js/languages/jquery.validationEngine-" + text + ".js' charset='utf-8'></script>");
		__w.Write("\r\n     <div id=\"blockSubWindow\" style=\"display:none;cursor: default;\">\r\n        <div class=\"ui-dialog-titlebar ui-widget-header ui-corner-all ui-helper-clearfix\" style=\"height:20px;width:100%\"><button id=\"btnCloseBlockUI\" class=\"ui-button ui-widget ui-state-default ui-corner-all ui-button-icon-only ui-dialog-titlebar-close\" role=\"button\" aria-disabled=\"false\" title=\"close\"><span id=\"blockClose\"></span></button></div>\r\n        <iframe  name=\"subWindow\" id=\"subWindow\" src=\"\" frameborder=\"0\" scrolling=\"no\" ></iframe>\r\n    </div>\r\n    <input type=\"hidden\" id=\"ExePage_UNM\" value=\"");
		__w.Write(Session["LoginUser"]);
		__w.Write("\" />\r\n    <input type=\"hidden\" id=\"ExePage_PGID\" value=\"");
		__w.Write((Session["PGID"] ?? "").ToString());
		__w.Write("\" />\r\n    <input type=\"hidden\" id=\"hidErrMsg\" />\r\n    <input type=\"hidden\" id=\"hidWidth\" />\r\n    <input type=\"hidden\" id=\"hidHeight\" />\r\n    <input type=\"hidden\" id=\"hidButtonId\" />\r\n    <input type=\"hidden\" id=\"hidConfirm\" />\r\n    <input type=\"hidden\" id=\"hidCancel\" />\r\n    <input type=\"hidden\" id=\"hidControl\" />\r\n    <div style=\"display:none;\">\r\n     <input type=\"text\" id=\"txthid_HTv\" readonly=\"readonly\" />\r\n     <input type=\"hidden\" id=\"hidhid_HTv\"  />\r\n     <div id=\"divhid_HierT\" class=\"EnergyLoop_Menu\"></div>\r\n    </div>\r\n    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n</body>\r\n</html>");
	}

	[DebuggerNonUserCode]
	protected override void FrameworkInitialize()
	{
		base.FrameworkInitialize();
		__BuildControlTree(this);
		AddWrappedFileDependencies(__fileDependencies);
		base.Request.ValidateInput();
	}

	[DebuggerNonUserCode]
	public override int GetTypeHashCode()
	{
		return -467722649;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
