using MetaAnalyticsMdx;

return SyntaxCommand.Run(args, "meta-analytics-mdx", new MetaAnalyticsMdxWorkspaceBinding(),
    MetaAnalyticsMdxModels.LoadContract, MdxSyntax.Write,
    MdxSyntax.ParseExpression, MdxSyntax.ParseQuery, MdxSyntax.ParseScript);
