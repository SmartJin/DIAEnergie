using System;
using System.Collections.Generic;
using System.Linq;
using DiaConst;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;

namespace DiaService;

public class DIAE_alarmGroupService
{
	public DIAE_alarmGroupNotificationItemMultiModel GetNotifyingItem(int alarmGroupId)
	{
		return DIAE_alarmgroupSQLRepository.GetNotifyingItem(alarmGroupId);
	}

	public IEnumerable<DIAE_agusmapMapModel> GetNotifyingPerson(int alarmGroupId)
	{
		return DIAE_alarmgroupSQLRepository.GetNotifyingPerson(alarmGroupId);
	}

	public IEnumerable<DIAE_alarmGroupNotifyPeriodMapModel> GetNotifyingPeriod(int alarmGroupId)
	{
		return DIAE_alarmgroupSQLRepository.GetNotifyingPeriod(alarmGroupId);
	}

	public IEnumerable<DIAE_alarmgroupMapModel> GetCollectionby(DIAE_alarmgroupQbeModel qbe)
	{
		int pTotal = 0;
		return DIAE_alarmgroupSQLRepository.GetCollectionby(qbe, out pTotal);
	}

	public MessageModel Delete(int alarmGroupId)
	{
		return DIAE_alarmgroupSQLRepository.Delete(alarmGroupId);
	}

	public DIAE_alarmgroupMultiModel GetMultiObject(int alarmGroupId)
	{
		return DIAE_alarmgroupSQLRepository.GetMultiObject(alarmGroupId);
	}

	public MessageModel Create(DIAE_alarmgroupMultiModel pInstance)
	{
		DateTime now = DateTime.Now;
		string kidValue = DaoConst.KidValue;
		if (pInstance.DIAE_agtagmapMaps != null && pInstance.DIAE_agtagmapMaps.Count() > 0)
		{
			foreach (DIAE_agtagmapMapModel dIAE_agtagmapMap in pInstance.DIAE_agtagmapMaps)
			{
				dIAE_agtagmapMap.ts = now;
				dIAE_agtagmapMap.kid = kidValue;
				dIAE_agtagmapMap.tkid = kidValue;
			}
		}
		if (pInstance.DIAE_agouttagmapMaps != null && pInstance.DIAE_agouttagmapMaps.Count() > 0)
		{
			foreach (DIAE_agouttagmapMapModel dIAE_agouttagmapMap in pInstance.DIAE_agouttagmapMaps)
			{
				dIAE_agouttagmapMap.ts = now;
				dIAE_agouttagmapMap.kid = kidValue;
				dIAE_agouttagmapMap.tkid = kidValue;
			}
		}
		if (pInstance.DIAE_agslogmapMaps != null && pInstance.DIAE_agslogmapMaps.Count() > 0)
		{
			foreach (DIAE_agslogmapMapModel dIAE_agslogmapMap in pInstance.DIAE_agslogmapMaps)
			{
				dIAE_agslogmapMap.ts = now;
				dIAE_agslogmapMap.kid = kidValue;
			}
		}
		if (pInstance.DIAE_agusmapMaps != null && pInstance.DIAE_agusmapMaps.Count() > 0)
		{
			foreach (DIAE_agusmapMapModel dIAE_agusmapMap in pInstance.DIAE_agusmapMaps)
			{
				dIAE_agusmapMap.ts = now;
				dIAE_agusmapMap.kid = kidValue;
				dIAE_agusmapMap.ukid = kidValue;
			}
		}
		if (pInstance.DIAE_alarmGroupNotifyPeriods != null && pInstance.DIAE_alarmGroupNotifyPeriods.Count() > 0)
		{
			foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
			{
				dIAE_alarmGroupNotifyPeriod.ts = now;
				dIAE_alarmGroupNotifyPeriod.kid = kidValue;
			}
		}
		if (pInstance.DIAE_alarmgroupLineMaps != null && pInstance.DIAE_alarmgroupLineMaps.Count() > 0)
		{
			foreach (DIAE_alarmgroupLineMapModel dIAE_alarmgroupLineMap in pInstance.DIAE_alarmgroupLineMaps)
			{
				dIAE_alarmgroupLineMap.ts = now;
				dIAE_alarmgroupLineMap.kid = kidValue;
			}
		}
		return DIAE_alarmgroupSQLRepository.Create(pInstance);
	}

	public MessageModel Modify(DIAE_alarmgroupMultiModel pInstance)
	{
		DateTime now = DateTime.Now;
		string kidValue = DaoConst.KidValue;
		if (pInstance.DIAE_agtagmapMaps != null && pInstance.DIAE_agtagmapMaps.Count() > 0)
		{
			foreach (DIAE_agtagmapMapModel dIAE_agtagmapMap in pInstance.DIAE_agtagmapMaps)
			{
				dIAE_agtagmapMap.ts = now;
				dIAE_agtagmapMap.kid = kidValue;
				dIAE_agtagmapMap.tkid = kidValue;
			}
		}
		if (pInstance.DIAE_agouttagmapMaps != null && pInstance.DIAE_agouttagmapMaps.Count() > 0)
		{
			foreach (DIAE_agouttagmapMapModel dIAE_agouttagmapMap in pInstance.DIAE_agouttagmapMaps)
			{
				dIAE_agouttagmapMap.ts = now;
				dIAE_agouttagmapMap.kid = kidValue;
				dIAE_agouttagmapMap.tkid = kidValue;
			}
		}
		if (pInstance.DIAE_agslogmapMaps != null && pInstance.DIAE_agslogmapMaps.Count() > 0)
		{
			foreach (DIAE_agslogmapMapModel dIAE_agslogmapMap in pInstance.DIAE_agslogmapMaps)
			{
				dIAE_agslogmapMap.ts = now;
				dIAE_agslogmapMap.kid = kidValue;
			}
		}
		if (pInstance.DIAE_agusmapMaps != null && pInstance.DIAE_agusmapMaps.Count() > 0)
		{
			foreach (DIAE_agusmapMapModel dIAE_agusmapMap in pInstance.DIAE_agusmapMaps)
			{
				dIAE_agusmapMap.ts = now;
				dIAE_agusmapMap.kid = kidValue;
				dIAE_agusmapMap.ukid = kidValue;
			}
		}
		if (pInstance.DIAE_alarmGroupNotifyPeriods != null && pInstance.DIAE_alarmGroupNotifyPeriods.Count() > 0)
		{
			foreach (DIAE_alarmGroupNotifyPeriodMapModel dIAE_alarmGroupNotifyPeriod in pInstance.DIAE_alarmGroupNotifyPeriods)
			{
				dIAE_alarmGroupNotifyPeriod.ts = now;
				dIAE_alarmGroupNotifyPeriod.kid = kidValue;
			}
		}
		if (pInstance.DIAE_alarmgroupLineMaps != null && pInstance.DIAE_alarmgroupLineMaps.Count() > 0)
		{
			foreach (DIAE_alarmgroupLineMapModel dIAE_alarmgroupLineMap in pInstance.DIAE_alarmgroupLineMaps)
			{
				dIAE_alarmgroupLineMap.ts = now;
				dIAE_alarmgroupLineMap.kid = kidValue;
			}
		}
		return DIAE_alarmgroupSQLRepository.Modify(pInstance);
	}
}
