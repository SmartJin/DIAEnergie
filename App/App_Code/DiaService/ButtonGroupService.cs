using System.Collections.Generic;
using System.Data;
using Lib.Domain;

namespace DiaService;

public class ButtonGroupService
{
	public IEnumerable<DIAE_ud_src_btn_group> GetAllButtonGroups()
	{
		return DIAE_ud_src_btn_groupSQLRepository.GetAll();
	}

	public DIAE_ud_src_btn_group GetButtonGroupByName(string name)
	{
		return DIAE_ud_src_btn_groupSQLRepository.GetByName(name);
	}

	public void CreateButtonGroup(DIAE_ud_src_btn_group btnGroup)
	{
		if (DIAE_ud_src_btn_groupSQLRepository.GetByName(btnGroup.name) != null)
		{
			throw new DuplicateNameException();
		}
		DIAE_ud_src_btn_groupSQLRepository.Create(btnGroup);
	}
}
