using System.IO;
using System.Web;
using System.Xml;

public class DiaXmlParser
{
	private const string _SOURCE_ = "Conf";

	private XmlDocument _doc;

	private bool _bValid;

	private string _cate = "";

	private string _fname = "";

	public bool Valid => _bValid;

	public DiaXmlParser()
	{
	}

	public DiaXmlParser(string fname)
	{
		_fname = fname;
		if (_IsFileExisted())
		{
			_doc = new XmlDocument();
			_doc.Load(_GenFullPath());
			_bValid = true;
		}
	}

	public void SetFile(string fname)
	{
		_bValid = false;
		_fname = fname;
		if (_IsFileExisted())
		{
			if (_doc == null)
			{
				_doc = new XmlDocument();
			}
			_doc.Load(_GenFullPath());
			_bValid = true;
		}
	}

	private bool _IsFileExisted()
	{
		if (_fname.Trim().Length == 0)
		{
			return false;
		}
		return File.Exists(_GenFullPath());
	}

	public void SetCategory(string cate, string root = "")
	{
		if (_doc != null)
		{
			if (root.Trim().Length == 0)
			{
				root = "Conf";
			}
			_cate = $"{root}/{cate}";
		}
	}

	public XmlNodeList GetNodeList()
	{
		return _doc.SelectNodes(_cate);
	}

	private string _GenFullPath()
	{
		return string.Format("{0}\\{1}\\{2}", HttpRuntime.AppDomainAppPath, "Conf", _fname);
	}
}
