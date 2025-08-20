using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_privfuncQbeModel : GenericQbeModel
{
	public short parent { get; set; }

	public string func_page { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public string lang_id { get; set; }

	public IEnumerable<short> grps { get; set; }
}
