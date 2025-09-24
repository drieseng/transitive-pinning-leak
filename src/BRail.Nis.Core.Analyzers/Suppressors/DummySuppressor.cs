using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace BRail.Nis.Core.Analyzers.Suppressors
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class DummySuppressor : DiagnosticSuppressor
    {
        public override void ReportSuppressions(SuppressionAnalysisContext context)
        {
        }

        public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions { get; } = [];
    }
}
