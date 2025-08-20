using System.Collections.Generic;
using Lib.Domain.MapModels;

namespace Lib.Domain.ViewModels.WebApi;

public class SrcSwitchButtonViewModel
{
	public int btnGroupId { get; set; }

	public string componentId { get; set; }

	public bool isActive { get; set; }

	public string btnGroupName { get; set; }

	public int tagGroupId { get; set; }

	public ICollection<DIAE_TAGMapModel> bindingTags { get; set; }

	public string tagGroupName { get; set; }

	public SrcSwitchButtonViewModel()
	{
		bindingTags = new List<DIAE_TAGMapModel>();
	}
}
