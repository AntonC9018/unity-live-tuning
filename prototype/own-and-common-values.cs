#:package Microsoft.CodeAnalysis.CSharp@4.11.0
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
SyntaxNode root = CSharpSyntaxTree.ParseText(File.ReadAllText(args[0])).GetRoot();
void Set(string key, string field, string? value) {
  var entry = root.DescendantNodes().OfType<AssignmentExpressionSyntax>().Single(a => a.Left is ImplicitElementAccessSyntax e && ((LiteralExpressionSyntax)e.ArgumentList.Arguments[0].Expression).Token.ValueText == key);
  var init = ((ObjectCreationExpressionSyntax)entry.Right).Initializer!;
  var own = init.Expressions.OfType<AssignmentExpressionSyntax>().FirstOrDefault(a => a.Left.ToString() == field);
  if (value == null && own == null) return;
  var next = value == null ? init.WithExpressions(init.Expressions.Remove(own!)) : own != null ? init.ReplaceNode(own.Right, SyntaxFactory.ParseExpression(value)) : init.AddExpressions(SyntaxFactory.ParseExpression($"{field} = {value}"));
  root = root.ReplaceNode(init, next);
}
Set("Camel","walk","5.4f"); Set("HorseGrey","run","13"); Set("Usual","walk","8f"); Set("Camel","run",null); Set("Camel","run",null);
Console.WriteLine(root.ToFullString());
