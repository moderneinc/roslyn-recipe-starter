package com.openrewrite.roslyn.recipe.andrewstakhov.myanalyzer;

import org.openrewrite.NlsRewrite;
import com.openrewrite.roslyn.recipe.RoslynRecipe;

public class SampleAB0001 extends RoslynRecipe {

    @Override
    public String getRecipeId() {
        return "AB0001";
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
        return "Type name contains the company name";
    }

    @Override
    public @NlsRewrite.Description String getDescription() {
        return "Type names should not contain the company name.";
    }
}
