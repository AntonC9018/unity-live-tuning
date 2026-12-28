#:package Microsoft.CodeAnalysis.CSharp@4.11.0
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
var edits = new Dictionary<string,string>{["Player.jumpSpeed"]="6.2f",["Player.breeds[Camel].run"]="10.5f",["Player.exposure"]="-.25f",["Player.cream"]="new Color(.9f, .9f, .9f, .97f)"};
foreach (var f in Directory.GetFiles(args[0],"*.cs")) {
  var text = File.ReadAllText(f); var root = CSharpSyntaxTree.ParseText(text).GetRoot(); var spans = new List<(Microsoft.CodeAnalysis.Text.TextSpan,string)>();
  foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>().Where(x=>x.AttributeLists.Any(l=>l.Attributes.Any(a=>a.Name.ToString()=="Tune")))) {
    if (field.Declaration.Variables.Count!=1) { Console.WriteLine("several fields: "+f); continue; }
    var v = field.Declaration.Variables[0]; var key = ((TypeDeclarationSyntax)field.Parent!).Identifier+"."+v.Identifier; var value = v.Initializer!.Value;
    void At(string k, ExpressionSyntax e){ Console.WriteLine(k+" = "+e); if(edits.TryGetValue(k,out var n)) spans.Add((e.Span,n)); }
    if (value is ObjectCreationExpressionSyntax {Initializer: {} init}) foreach (var item in init.Expressions.OfType<AssignmentExpressionSyntax>()) {
      var name = ((LiteralExpressionSyntax)((ImplicitElementAccessSyntax)item.Left).ArgumentList.Arguments[0].Expression).Token.ValueText;
      foreach (var part in ((ObjectCreationExpressionSyntax)item.Right).Initializer!.Expressions.OfType<AssignmentExpressionSyntax>()) At($"{key}[{name}].{part.Left}", part.Right); }
    else At(key, value);
  }
  foreach (var (s,n) in spans.OrderByDescending(x=>x.Item1.Start)) text = text.Remove(s.Start,s.Length).Insert(s.Start,n);
  File.WriteAllText(f,text);
}
