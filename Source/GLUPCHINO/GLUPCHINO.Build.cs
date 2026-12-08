// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class GLUPCHINO : ModuleRules
{
	public GLUPCHINO(ReadOnlyTargetRules Target) : base(Target)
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
			"GLUPCHINO",
			"GLUPCHINO/Variant_Horror",
			"GLUPCHINO/Variant_Horror/UI",
			"GLUPCHINO/Variant_Shooter",
			"GLUPCHINO/Variant_Shooter/AI",
			"GLUPCHINO/Variant_Shooter/UI",
			"GLUPCHINO/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
