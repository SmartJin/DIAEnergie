namespace Lib.Domain.ViewModels.QbeModels;

public class GenericQbeModel
{
	public int CurrentPage { get; set; }

	public int PageSize { get; set; }

	public string OrderBy { get; set; }

	public bool IsAsc { get; set; }

	public string AuthUser { get; set; }

	public string Lang { get; set; }
}
