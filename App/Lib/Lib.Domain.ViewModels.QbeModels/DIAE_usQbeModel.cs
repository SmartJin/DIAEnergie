using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_usQbeModel : GenericQbeModel
{
	public string unm { get; set; }

	public string cnm { get; set; }

	public string mp { get; set; }

	public string em { get; set; }

	public string dept { get; set; }

	public string cm { get; set; }

	public short log_pg { get; set; }

	public int hm_pg { get; set; }

	public string kid { get; set; }

	public IEnumerable<int> grp_id { get; set; }
}
