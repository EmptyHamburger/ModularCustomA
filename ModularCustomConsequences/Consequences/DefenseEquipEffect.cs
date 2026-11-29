using BattleUI;
using BattleUI.Operation;
using ModularSkillScripts;

namespace MTCustomScripts.Consequences;

public class ConsequenceDefenseEquipEffect : IModularConsequence
{
	public void ExecuteConsequence(ModularSA modular, string section, string circledSection, string[] circles)
	{

		BattleUIRoot battleUIRoot = SingletonBehavior<BattleUIRoot>.Instance;
		NewOperationController operationController = battleUIRoot?.NewOperationController;
		if (operationController != null)
		{
			SinActionModel sinAction = modular.modsa_selfAction.SinAction;
			foreach (NewOperationSinActionSlot sinActionSlot in operationController.SinActionSlotList)
			{
				if (sinAction == sinActionSlot.SinAction)
				{
					sinActionSlot.SetData(sinAction, SingletonBehavior<BattleObjectManager>.Instance.GetView(sinAction.UnitModel), false);
					if (!Singleton<StageController>.Instance.IsAbnormalityBattle())
					{
						operationController.UpdateAllSlotForNormal(false);
					}
					NewOperationSinSlot defSlot = sinActionSlot.GetDefSlot();
					defSlot?.RevelEquipedDefEffect();
				}
			}
		}
	}
}
