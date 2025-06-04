using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;

namespace MyAnalyzer;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(UseSetSpeedAsyncCodeFixProvider)), Shared]
public class UseSetSpeedAsyncCodeFixProvider : CodeFixProvider
{
    public sealed override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create(UseSetSpeedAsyncAnalyzer.DiagnosticId);

    public sealed override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var invocation = root!.FindNode(context.Span).FirstAncestorOrSelf<InvocationExpressionSyntax>();
        if (invocation == null) return;

        context.RegisterCodeFix(
            Microsoft.CodeAnalysis.CodeActions.CodeAction.Create(
                "Use SetSpeedAsync",
                ct => ReplaceWithAsync(context.Document, invocation, ct),
                nameof(UseSetSpeedAsyncCodeFixProvider)),
            context.Diagnostics);
    }

    private async Task<Document> ReplaceWithAsync(Document document, InvocationExpressionSyntax invocation, CancellationToken ct)
    {
        var editor = await DocumentEditor.CreateAsync(document, ct);
        var memberAccess = invocation.Expression as MemberAccessExpressionSyntax;

        if (memberAccess == null) return document;

        var newMemberAccess = memberAccess.WithName(SyntaxFactory.IdentifierName("SetSpeedAsync"));
        var newInvocation = invocation.WithExpression(newMemberAccess);

        // Wrap in await expression
        var awaitExpr = SyntaxFactory.AwaitExpression(newInvocation)
            .WithLeadingTrivia(invocation.GetLeadingTrivia())
            .WithTrailingTrivia(invocation.GetTrailingTrivia());

        editor.ReplaceNode(invocation, awaitExpr);
        return editor.GetChangedDocument();
    }
}