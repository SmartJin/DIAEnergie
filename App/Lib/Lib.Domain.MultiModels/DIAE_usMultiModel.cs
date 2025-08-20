using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.MultiModels;

public class DIAE_usMultiModel
{
	public DIAE_usMapModel DIAE_usMap { get; set; }

	public IEnumerable<DIAE_privusergrpMapModel> DIAE_privusergrpMaps { get; set; }

	public IEnumerable<DIAE_uspgmapMapModel> DIAE_uspgmapMaps { get; set; }

	public IEnumerable<DIAE_pgplayMapModel> DIAE_pgplayMaps { get; set; }
}
