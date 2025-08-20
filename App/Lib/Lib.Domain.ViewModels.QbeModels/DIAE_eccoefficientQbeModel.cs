using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_eccoefficientQbeModel : GenericQbeModel
{
	public int eccid { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public IList<int> eccs { get; set; }
}
