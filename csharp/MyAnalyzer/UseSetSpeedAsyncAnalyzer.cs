using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace MyAnalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class UseSetSpeedAsyncAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "MD0001";
        private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            DiagnosticId,
            "Use SetSpeedAsync inside async methods",
            "Use 'SetSpeedAsync' instead of 'SetSpeed' inside async methods",
            "Usage",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
        }

        private void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
        {
            var invocation = (InvocationExpressionSyntax)context.Node;
            var symbol = context.SemanticModel.GetSymbolInfo(invocation).Symbol as IMethodSymbol;
            if (symbol == null || symbol.Name != "SetSpeed")
                return;

            if (symbol.Parameters.Length != 1 || !symbol.Parameters[0].Type.SpecialType.Equals(SpecialType.System_Int64))
                return;

            if (symbol.ContainingType == null || symbol.ContainingType.ToDisplayString() != "MyAnalyzer.Sample.Spaceship")
                return;

            // Find the enclosing method
            var methodDecl = invocation.FirstAncestorOrSelf<MethodDeclarationSyntax>();
            if (methodDecl == null || !methodDecl.Modifiers.Any(SyntaxKind.AsyncKeyword))
                return;

            var diagnostic = Diagnostic.Create(Rule, invocation.GetLocation());
            context.ReportDiagnostic(diagnostic);
        }
    }

    