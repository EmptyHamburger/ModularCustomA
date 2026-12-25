using ModularSkillScripts;
using System;

namespace MTCustomScripts.Consequences;

public class ConsequenceAddBuffAbility : IModularConsequence
{
	public void ExecuteConsequence(ModularSA modular, string section, string circledSection, string[] circles)
	{
		BuffModel buffModel = modular.modsa_buffModel;
		if (buffModel == null) return;

		string abilityName = circles[0];
		if (Activator.CreateInstance(typeof(BuffAbility).Assembly.GetType($"BuffAbility_{abilityName}")) is BuffAbility ability)
		{
			BuffReferenceData buffData = StyxUtils.TreatBuffData(circles[1]);
			float value = circles.Length < 3 ? 0 : modular.GetNumFromParamString(circles[2]) / 100;
			int turnLimit = circles.Length < 4 ? 0 : modular.GetNumFromParamString(circles[3]);
			OPERATOR_TYPE operatorType = circles.Length < 5 ? OPERATOR_TYPE.NONE : Enum.Parse<OPERATOR_TYPE>(circles[4]);
			ATTRIBUTE_TYPE attributeType = circles.Length < 6 ? ATTRIBUTE_TYPE.NONE : Enum.Parse<ATTRIBUTE_TYPE>(circles[5]);
			ATK_BEHAVIOUR atkBehaviour = circles.Length < 7 ? ATK_BEHAVIOUR.NONE : Enum.Parse<ATK_BEHAVIOUR>(circles[6]);

			BuffConstructorParam buffConstructorParam = new(abilityName, value, buffData, operatorType, attributeType, atkBehaviour, turnLimit);
			buffModel._abilityList.Add(ability);
			ability.Init(buffConstructorParam);
		}
	}
}
