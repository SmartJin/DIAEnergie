using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_TAGQbeModel : GenericQbeModel
{
	public string Tag_Name { get; set; }

	public string Tag_Del { get; set; }

	public string Tag_Search { get; set; }

	public int Tag_Eqid { get; set; }

	public string Tag_Kid { get; set; }

	public string Tag_Unit { get; set; }

	public int Tag_Agid { get; set; }

	public string Tag_Tp { get; set; }

	public List<string> Tag_Tps { get; set; }

	public string Tag_It { get; set; }

	public short Tag_HierId { get; set; }

	public int Tag_ID { get; set; }

	public List<short> Tag_Hiers { get; set; }

	public string Tag_Reg { get; set; }

	public string Tag_Tbid { get; set; }

	public string Tag_Alarm { get; set; }

	public string Tag_Category { get; set; }

	public string Tag_Rw { get; set; }
}
