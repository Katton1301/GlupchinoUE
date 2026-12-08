// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class GlupchinoGame : ModuleRules
{
	public GlupchinoGame(ReadOnlyTargetRules Target) : base(Target)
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
			"GlupchinoGame",
			"GlupchinoGame/Variant_Horror",
			"GlupchinoGame/Variant_Horror/UI",
			"GlupchinoGame/Variant_Shooter",
			"GlupchinoGame/Variant_Shooter/AI",
			"GlupchinoGame/Variant_Shooter/UI",
			"GlupchinoGame/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
