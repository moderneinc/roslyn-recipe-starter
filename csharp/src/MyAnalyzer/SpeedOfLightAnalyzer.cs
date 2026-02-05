using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace MyAnalyzer
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class SpeedOfLightAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "MY0001";
        public const long SpeedOfLight = 299_792_458;

        // You can change these strings in the Resources.resx file. If you do not want your analyzer to be localize-able, you can use regular strings for Title and MessageFormat.
        // See https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Localizing%20Analyzers.md for more on localization
        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Naming";

        private static readonly DiagnosticDescriptor Rule = new(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            // TODO: Consider registering other actions that act on syntax instead of or in addition to symbols
            // See https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Analyzer%20Actions%20Semantics.md for more information
            context.RegisterOperationAction(AnalyzeOperation, OperationKind.Invocation);
        }

        private static void AnalyzeOperation(OperationAnalysisContext context)
        {
            var operation = (IInvocationOperation)context.Operation;
            var methodSymbolId = operation.TargetMethod.GetDocumentationCommentId();
            if (methodSymbolId != "M:Sample.Spaceship.SetSpeed(System.Int64)")
                return;
            
            var firstArg = operation.Arguments[0];
            var actualSpeed = firstArg.ConstantValue.HasValue ? (long)firstArg.ConstantValue.Value! : (long)firstArg.Value.ConstantValue.Value!;
            
            if (actualSpeed <= SpeedOfLight)
                return;

            var diagnostic = Diagnostic.Create(Rule,
                // The highlighted area in the analyzed source code. Keep it as specific as possible.
                firstArg.Syntax.GetLocation(),
                // The value is passed to the 'MessageFormat' argument of your rule.
                actualSpeed);

            // Reporting a diagnostic is the primary outcome of analyzers.
            context.ReportDiagnostic(diagnostic);
        }
    }
}
