// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Simulate_Racetrack : ModuleRules
{
	public Simulate_Racetrack(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Simulate_Racetrack",
			"Simulate_Racetrack/Variant_Horror",
			"Simulate_Racetrack/Variant_Horror/UI",
			"Simulate_Racetrack/Variant_Shooter",
			"Simulate_Racetrack/Variant_Shooter/AI",
			"Simulate_Racetrack/Variant_Shooter/UI",
			"Simulate_Racetrack/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
