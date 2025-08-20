using System.Collections.Generic;

namespace Lib.Domain.TreeModels;

public class TreeFolder
{
	public string parent { get; set; }

	public string title { get; set; }

	public string key { get; set; }

	public string icon { get; set; }

	public bool isLazy { get; set; }

	public bool isFolder { get; set; }

	public List<TreeFolder> children { get; set; }

	public string IdType { get; set; }

	public string register { get; set; }

	public bool hideCheckbox { get; set; }

	public ushort NamespaceIndex { get; set; }

	public string dataType { get; set; }

	public bool isLeaf { get; set; }

	public bool isGoodStatus { get; set; }
}
