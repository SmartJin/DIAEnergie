using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;

public class XSSFilter
{
	private const string StrRegex = "<[^>]+?style=[\\w]+?:expression\\(|\\b(alert|confirm|prompt)\\b|^\\+/v(8|9)|<[^>]*?=[^>]*?&#[^>]*?>|\\b(and|or)\\b.{1,6}?(=|>|<|\\bin\\b|\\blike\\b)|/\\*.+?\\*/|<\\s*script\\b|<\\s*img\\b|\\bEXEC\\b|UNION.+?SELECT|UPDATE.+?SET|INSERT\\s+INTO.+?VALUES|(SELECT|DELETE).+?FROM|(CREATE|ALTER|DROP|TRUNCATE)\\s+(TABLE|DATABASE)";

	public static bool PostData()
	{
		bool result = false;
		try
		{
			for (int i = 0; i < HttpContext.Current.Request.Form.Count; i++)
			{
				if (!HttpContext.Current.Request.Url.ToString().Contains("DIAE_scriptHandler.ashx") && (result = CheckData(HttpContext.Current.Request.Form[i].ToString())))
				{
					break;
				}
			}
		}
		catch (HttpRequestValidationException)
		{
			return true;
		}
		return result;
	}

	public static bool GetData()
	{
		bool result = false;
		try
		{
			for (int i = 0; i < HttpContext.Current.Request.QueryString.Count; i++)
			{
				if (result = CheckData(HttpContext.Current.Request.QueryString[i].ToString()))
				{
					break;
				}
			}
		}
		catch (HttpRequestValidationException)
		{
			return true;
		}
		return result;
	}

	public static bool CookieData()
	{
		bool result = false;
		try
		{
			for (int i = 0; i < HttpContext.Current.Request.Cookies.Count; i++)
			{
				if (HttpContext.Current.Request.Cookies[i].Name == "_lang")
				{
					IList<string> list = DataHandlerCommon._GetXMLList("language.xml", "en-us");
					List<string> list2 = new List<string>();
					foreach (string item in list)
					{
						string[] array = item.Split(';');
						list2.Add(array[0].ToLower().Replace("-text", ""));
					}
					if (!list2.Contains(HttpContext.Current.Request.Cookies[i].Value.ToLower()))
					{
						result = true;
						break;
					}
				}
				else if (result = CheckData(HttpContext.Current.Request.Cookies[i].Value.ToLower()))
				{
					break;
				}
			}
		}
		catch (HttpRequestValidationException)
		{
			return true;
		}
		return result;
	}

	public static bool referer()
	{
		return CheckData(HttpContext.Current.Request.UrlReferrer.ToString());
	}

	public static bool CheckData(string inputData)
	{
		if (Regex.IsMatch(inputData, "<[^>]+?style=[\\w]+?:expression\\(|\\b(alert|confirm|prompt)\\b|^\\+/v(8|9)|<[^>]*?=[^>]*?&#[^>]*?>|\\b(and|or)\\b.{1,6}?(=|>|<|\\bin\\b|\\blike\\b)|/\\*.+?\\*/|<\\s*script\\b|<\\s*img\\b|\\bEXEC\\b|UNION.+?SELECT|UPDATE.+?SET|INSERT\\s+INTO.+?VALUES|(SELECT|DELETE).+?FROM|(CREATE|ALTER|DROP|TRUNCATE)\\s+(TABLE|DATABASE)"))
		{
			return true;
		}
		return false;
	}
}
