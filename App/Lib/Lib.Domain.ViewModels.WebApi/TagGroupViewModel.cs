using System.Collections.Generic;

namespace Lib.Domain.ViewModels.WebApi;

public class TagGroupViewModel
{
	public int tgid { get; set; }

	public string name { get; set; }

	public virtual ICollection<TagGroupMapViewModel> tags { get; set; }

	public TagGroupViewModel()
	{
		tags = new List<TagGroupMapViewModel>();
	}
}
