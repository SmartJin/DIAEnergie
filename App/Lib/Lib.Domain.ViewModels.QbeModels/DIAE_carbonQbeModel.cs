using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_carbonQbeModel : GenericQbeModel
{
	public int Id { get; set; }

	public string Name { get; set; }

	public string Reference { get; set; }

	public string Remark { get; set; }

	public short Year { get; set; }

	public int AreaId { get; set; }

	public int HierId { get; set; }

	public int Class { get; set; }

	public List<int> Hiers { get; set; }
}
