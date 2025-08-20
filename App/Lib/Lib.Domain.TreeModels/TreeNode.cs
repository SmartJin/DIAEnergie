namespace Lib.Domain.TreeModels;

public class TreeNode
{
	public string key { get; set; }

	public string icon { get; set; }

	public bool isLazy { get; set; }

	public bool isFolder { get; set; }

	public string title { get; set; }
}
