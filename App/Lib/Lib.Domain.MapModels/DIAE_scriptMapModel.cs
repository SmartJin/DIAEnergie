using System.Collections.Generic;

namespace Lib.Domain.MapModels;

public class DIAE_scriptMapModel : DIAE_script
{
	public ICollection<DIAE_paralistMapModel> paraMapList { get; set; }
}
