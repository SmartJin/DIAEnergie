using Lib.Domain.MapModels;

namespace Lib.Domain.ViewModels.WebApi;

public class TagGroupMapViewModel
{
	public long id { get; set; }

	public DIAE_TAGMapModel tag { get; set; }

	public DIAE_EQMapModel device { get; set; }
}
