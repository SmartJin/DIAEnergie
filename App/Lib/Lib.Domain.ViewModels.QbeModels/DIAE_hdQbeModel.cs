using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_hdQbeModel : GenericQbeModel
{
	public string s_time { get; set; }

	public string e_time { get; set; }

	public string kid { get; set; }

	public string cm { get; set; }

	public IList<string> ctys { get; set; }

	public short id_cld { get; set; }

	public IList<short> id_clds { get; set; }

	public string wotype { get; set; }
}
