using System.Collections.Generic;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

namespace DiaService;

public class DIAE_udgroupmapService
{
	public MessageModel Create(IEnumerable<DIAE_udgroupmapMapModel> instances)
	{
		return DIAE_udgroupmapSQLRepository.Create(instances);
	}
}
