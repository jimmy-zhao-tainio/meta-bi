using MetaAnalyticsDax;

return SyntaxCommand.Run(args, "meta-analytics-dax", new MetaAnalyticsDaxWorkspaceBinding(),
    MetaAnalyticsDaxModels.LoadContract, DaxSyntax.Write,
    DaxSyntax.ParseExpression, DaxSyntax.ParseQuery);
