using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_privgrpQbeModel : GenericQbeModel
{
	public string name { get; set; }

	public string kid { get; set; }

	public string cm { get; set; }

	public IEnumerable<int> hier_id { get; set; }
}
