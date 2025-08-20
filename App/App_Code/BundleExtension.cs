using System;
using System.Web.Optimization;

public static class BundleExtension
{
	public static Bundle IncludeWithCssRewriteTransform(this Bundle bundle, params string[] virtualPaths)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (!(bundle is StyleBundle))
		{
			throw new ArgumentException("Only available to StyleBundle", "bundle");
		}
		if (virtualPaths != null && virtualPaths.Length != 0)
		{
			IItemTransform val = (IItemTransform)new CssRewriteUrlTransform();
			foreach (string text in virtualPaths)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					bundle.Include(text, (IItemTransform[])(object)new IItemTransform[1] { val });
				}
			}
			return bundle;
		}
		throw new ArgumentNullException("virtualPaths", "Cannot be null or empty");
	}
}
