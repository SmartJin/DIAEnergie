using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_hierarchyQbeModel : GenericQbeModel
{
	public short hier_id { get; set; }

	public string kid { get; set; }

	public short parent { get; set; }

	public IList<short> hiers { get; set; }
}
