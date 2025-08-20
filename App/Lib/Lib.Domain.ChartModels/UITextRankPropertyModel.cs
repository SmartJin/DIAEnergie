using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class UITextRankPropertyModel
{
	public string name { get; set; }

	public string un { get; set; }

	public IEnumerable<string> category { get; set; }

	public IEnumerable<UITextRankValueModel> data { get; set; }

	public IEnumerable<UITextRankValueModel> target { get; set; }
}
