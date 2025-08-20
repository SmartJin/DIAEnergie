using System.Collections.Generic;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class DIAE_usService
{
	public IEnumerable<DIAE_usMapModel> GetCollectionby(DIAE_usQbeModel pQbe)
	{
		int pTotal = 0;
		new List<DIAE_usMapModel>();
		return DIAE_usSQLRepository.GetCollectionby(pQbe, out pTotal);
	}
}
