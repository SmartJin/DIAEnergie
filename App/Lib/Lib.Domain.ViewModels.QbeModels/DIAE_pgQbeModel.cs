using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_pgQbeModel : GenericQbeModel
{
	public int pgid { get; set; }

	public string kid { get; set; }

	public string pgnm { get; set; }

	public string cm { get; set; }

	public string tp { get; set; }

	public string del { get; set; }

	public int pgplayuid { get; set; }

	public int uspgmapuid { get; set; }

	public IEnumerable<short> hier_id { get; set; }
}
