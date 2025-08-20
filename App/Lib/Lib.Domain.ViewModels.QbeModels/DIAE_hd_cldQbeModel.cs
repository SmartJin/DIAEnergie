using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_hd_cldQbeModel : GenericQbeModel
{
	public short id { get; set; }

	public string name { get; set; }

	public string descri { get; set; }

	public string type { get; set; }

	public string def { get; set; }

	public IList<short> ids { get; set; }
}
