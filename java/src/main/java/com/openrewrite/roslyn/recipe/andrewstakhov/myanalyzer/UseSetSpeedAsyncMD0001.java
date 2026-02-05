package com.openrewrite.roslyn.recipe.andrewstakhov.myanalyzer;

import org.openrewrite.NlsRewrite;
import com.openrewrite.roslyn.recipe.RoslynRecipe;

public class UseSetSpeedAsyncMD0001 extends RoslynRecipe {

    @Override
    public String getRecipeId() {
        return "MD0001";
    }

    @Override
    public String getNugetPackageName() {
        return "AndrewStakhov.MyAnalyzer";
    }

    @Override
    public String getNugetPackageVersion() {
        return "1.0.0";
    }

    @Override
    public @NlsRewrite.DisplayName String getDisplayName() {
        return "Use SetSpeedAsync inside async methods";
    }

    @Override
    public @NlsRewrite.Description String getDescription() {
        return "Blah.";
    }
}
