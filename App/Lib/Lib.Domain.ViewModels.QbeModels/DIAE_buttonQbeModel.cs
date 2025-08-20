using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_buttonQbeModel
{
	public IEnumerable<DIAE_buttonConditionMapModel> conditions { get; set; }

	public string op { get; set; }
}
