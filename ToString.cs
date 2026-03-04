using DaJet.Scripting;
using DaJet.Runtime;

namespace DaJetPlugin.Cast;

public sealed class ToString(in ScriptScope scope) : UserDefinedProcessor(scope)
{
    public override void Process()
    {
        string name = _statement.Variables[0].Identifier;
        _ = _scope.TryGetValue(name, out var value);
        string? result = value is null
            ? string.Empty
            : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);

        if (_statement.Return is not null)
        {
            _ = _scope.TrySetValue(_statement.Return.Identifier, result);
        }
        _next?.Process();
    }
}
