namespace Tool_Hazard.Biohazard.Script
{
    public interface IScriptAstNode
    {
        void Visit(ScriptAstVisitor visitor);
    }
}
