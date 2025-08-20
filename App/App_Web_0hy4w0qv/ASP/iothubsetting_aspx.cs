using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ASP;

public class iothubsetting_aspx : IoTHubSetting, IHttpHandler
{
	private static bool __initialized;

	private static object __fileDependencies;

	[DebuggerNonUserCode]
	public iothubsetting_aspx()
	{
		base.AppRelativeVirtualPath = "~/IoTHubSetting.aspx";
		if (!__initialized)
		{
			__fileDependencies = GetWrappedFileDependencies(new string[2] { "~/IoTHubSetting.aspx", "~/IoTHubSetting.aspx.cs" });
			__initialized = true;
		}
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control3()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("charset", "utf-8");
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlTitle __BuildControl__control4()
	{
		return new HtmlTitle();
	}

	[DebuggerNonUserCode]
	private HtmlMeta __BuildControl__control5()
	{
		HtmlMeta htmlMeta = new HtmlMeta();
		((IAttributeAccessor)htmlMeta).SetAttribute("http-equiv", "X-UA-Compatible");
		htmlMeta.Content = "IE=edge,chrome=1";
		return htmlMeta;
	}

	[DebuggerNonUserCode]
	private HtmlLink __BuildControl__control6()
	{
		HtmlLink htmlLink = new HtmlLink();
		((IAttributeAccessor)htmlLink).SetAttribute("rel", "stylesheet");
		((IAttributeAccessor)htmlLink).SetAttribute("type", "text/css");
		htmlLink.Href = "css/white-delta/jquery-ui-1.9.2.custom.css";
		return htmlLink;
	}

	[DebuggerNonUserCode]
	private HtmlHead __BuildControl__control2()
	{
		HtmlHead htmlHead = new HtmlHead("head");
		HtmlMeta obj = __BuildControl__control3();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj);
		HtmlTitle obj2 = __BuildControl__control4();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj2);
		HtmlMeta obj3 = __BuildControl__control5();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj3);
		HtmlLink obj4 = __BuildControl__control6();
		((IParserAccessor)htmlHead).AddParsedSubObject((object)obj4);
		htmlHead.SetRenderMethodDelegate(__Render__control2);
		return htmlHead;
	}

	private void __Render__control2(HtmlTextWriter __w, Control parameterContainer)
	{
		parameterContainer.Controls[0].RenderControl(__w);
		parameterContainer.Controls[1].RenderControl(__w);
		parameterContainer.Controls[2].RenderControl(__w);
		parameterContainer.Controls[3].RenderControl(__w);
		__w.Write(Styles.Render(new string[1] { "~/bundles/css/IoTHubSetting" }));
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
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n      "));
		HiddenField obj = __BuildControlcsrftoken();
		((IParserAccessor)htmlForm).AddParsedSubObject((object)obj);
		((IParserAccessor)htmlForm).AddParsedSubObject((object)new LiteralControl("\r\n    \r\n    "));
		return htmlForm;
	}

	[DebuggerNonUserCode]
	private void __BuildControlTree(iothubsetting_aspx __ctrl)
	{
		__ctrl.EnableEventValidation = false;
		__ctrl.ViewStateEncryptionMode = ViewStateEncryptionMode.Never;
		InitializeCulture();
		HtmlHead obj = __BuildControl__control2();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj);
		HtmlForm obj2 = __BuildControlcsrfForm1();
		((IParserAccessor)__ctrl).AddParsedSubObject((object)obj2);
		__ctrl.SetRenderMethodDelegate(__Render__control1);
	}

	private void __Render__control1(HtmlTextWriter __w, Control parameterContainer)
	{
		__w.Write("\r\n<!DOCTYPE html>\r\n\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n");
		parameterContainer.Controls[0].RenderControl(__w);
		__w.Write("\r\n<body>\r\n      <div class=\"maincontainer\">\r\n    <header class=\"page-header\">\r\n      <h1 class=\"page-title langLblTitle\"></h1>\r\n    </header>\r\n\r\n    <div id=\"Panel2\" class=\"TabContainer\">\r\n      <span class=\"TabItemActive langLblTitle\"></span>\r\n    </div>\r\n    <div class=\"ContentPanel\">\r\n      <div>\r\n        <button type=\"button\" id=\"btnAdd\" class=\"langBtnAdd\"></button>\r\n      </div>\r\n      <hr>\r\n      <table id=\"shift-table\" class=\"table-style1\">\r\n        <thead>\r\n          <tr>\r\n            <th><span class=\"langLblConfigName\"></span></th>\r\n            <th><span class=\"langLblURL\"></span></th>\r\n            <th><span class=\"langLblDeviceId\"></span></th>\r\n            <th><span class=\"langLblDef\"></span></th>\r\n            <th><span class=\"langLblCertEnabled\"></span></th>\r\n            <th class=\"col-edit\"><span class=\"langLblEdit\"></span></th>\r\n            <th class=\"col-delete\"><span class=\"langLblDelete\"></span></th>\r\n          </tr>\r\n        </thead>\r\n        <tbody id=\"table-data\">\r\n        </tbody>\r\n      </table>\r\n    </div>\r\n  </div>\r\n\r\n  <!-- form model -->\r\n  <div id=\"dialog-form\">\r\n    <form>\r\n      <p>\r\n        <label for=\"configName\" class=\"langLblConfigName\"></label>\r\n        <input type=\"text\" id=\"name\" name=\"name\"/>\r\n      </p>\r\n      <p>\r\n        <label for=\"keyString\" class=\"langLblKeyString\"></label>\r\n        <input type=\"text\" id=\"connKey\" name=\"connKey\"/><input type=\"button\" id=\"btnVisible\" name=\"btnVisible\" class=\"eye\"/>\r\n      </p>\r\n      <p>\r\n        <label for=\"deviceId\" class=\"langLblDeviceId\"></label>\r\n        <input type=\"text\" id=\"deviceId\" name=\"deviceId\"/>\r\n      </p>\r\n      <p>\r\n        <label for=\"url\" class=\"langLblURL\"></label>\r\n        <input type=\"text\" id=\"url\" name=\"url\"/>\r\n      </p>\r\n      <p>\r\n        <label for=\"default\" class=\"langLblDef\"></label>\r\n        <input type=\"checkbox\" id=\"default\" name=\"default\"/>\r\n      </p>\r\n      <p>\r\n        <label for=\"certificateEnabled\" class=\"langLblCertEnabled\"></label>\r\n        <input type=\"checkbox\" id=\"certificateEnabled\" name=\"certificateEnabled\"/>\r\n      </p>\r\n      <p class=\"cssEnabled\">\r\n        <label for=\"cert\" class=\"langLblCertificate\"></label><input type=\"file\" id=\"certFileUpload\" name=\"certFileUpload\" class=\"validate[required,checkFileType[pfx]\"/>\r\n      </p>\r\n      <p class=\"cssEnabled\">\r\n         <label for=\"certPath\" class=\"langLblCertPath\"></label><input type=\"text\" readonly id=\"certPath\" name=\"certPath\" value=\"\"/><input type=\"button\" id=\"btnDeletePFX\" name=\"btnDeletePFX\"/>\r\n      </p>\r\n      <p class=\"cssEnabled\">\r\n        <label for=\"certPassword\" class=\"langLblCertPassword\"></label>\r\n        <input type=\"password\" id=\"certPassword\" name=\"certPassword\" value=\"\"/><input type=\"button\" id=\"btnPasswordVisible\" name=\"btnPasswordVisible\" class=\"eye\"/>\r\n      </p>  \r\n      <p class=\"error-msg\"></p>\r\n      <input type=\"hidden\" id=\"sid\" name=\"sid\"/>\r\n      <input type=\"hidden\" id=\"def\" name=\"def\"/>\r\n      <input type=\"hidden\" id=\"certEnable\" name=\"certEnable\"/>\r\n      <input type=\"hidden\" id =\"userId\" name=\"userId\"/>\r\n          \r\n     \r\n    \r\n    \r\n    </form>\r\n  </div>\r\n\r\n  <!-- confirm dialog -->\r\n  <div id=\"dialog-confirm\">\r\n    <p class=\"langLblDeleteConfirm\"></p>\r\n  </div>\r\n  <!-- confirm delete dialog -->\r\n  <div id=\"dialog-confirm-delete\">\r\n    <p class=\"langLblDefConfirm\"></p>\r\n  </div>\r\n    ");
		parameterContainer.Controls[1].RenderControl(__w);
		__w.Write("\r\n  ");
		__w.Write(Scripts.Render(new string[1] { "~/bundles/js/IoTHubSetting" }));
		__w.Write("\r\n\r\n</body>\r\n</html>\r\n");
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
		return 1364325683;
	}

	[DebuggerNonUserCode]
	public override void ProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}
}
