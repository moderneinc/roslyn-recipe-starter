using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Editing;
using MyRoslynRecipe.Analyzers;

namespace MyAnalyzer
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(SpeedOfLightCodeFixProvider)), Shared]
    public class SpeedOfLightCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds => [SpeedOfLightAnalyzer.DiagnosticId];

        public sealed override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

        public sealed override Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var diagnostic = context.Diagnostics.First();

            context.RegisterCodeFix(
                CodeAction.Create(
                    title: CodeFixResources.CodeFixTitle,
                    createChangedDocument: c => ApplyCodeFixAsync(context.Document, diagnostic, c),
                    equivalenceKey: nameof(CodeFixResources.CodeFixTitle)),
                diagnostic);
            return Task.CompletedTask;
        }

        private async Task<Document> ApplyCodeFixAsync(Document document, Diagnostic diagnostic, CancellationToken cancellationToken)
        {
            var editor = await DocumentEditor.CreateAsync(document, cancellationToken).ConfigureAwait(false);
            var diagnosticSpan = diagnostic.Location.SourceSpan;
            var root = (await editor.OriginalDocument.GetSyntaxRootAsync(cancellationToken))!;
            var oldSpeed = root.FindNode(diagnosticSpan, getInnermostNodeForTie: true);
            var newSpeed = SyntaxFactory.ParseExpression($"{SpeedOfLightAnalyzer.SpeedOfLight}");
            editor.ReplaceNode(oldSpeed, newSpeed);
            
            return editor.GetChangedDocument();
        }
    }
}
