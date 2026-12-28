#nullable enable
namespace Meatcorps.Engine.Tailer.Providers;

/// <summary>
/// Immutable Tailer filter. Create once per query, then apply to the editable source
/// document or to complete lines. Based on meatcorps/tailer 5111e7e, updateWithFilter.
/// </summary>
public sealed class TailerFilterProvider
{
    private readonly record struct Rule(ReadOnlyMemory<char> Text, bool Include, StringComparison Comparison);
    private readonly Rule[] _rules;
    private readonly int _count;
    private readonly bool _hasIncludes;

    // ECMAScript String.trim() whitespace, including BOM and excluding U+0085.
    private const string Whitespace = "\t\n\v\f\r \u00A0\u1680\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u2028\u2029\u202F\u205F\u3000\uFEFF";

    public TailerFilterProvider(string query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var text = query.AsSpan();
        _rules = text.IsEmpty ? [] : new Rule[text.Count('|') + 1];

        foreach (var range in text.Split('|'))
        {
            var part = text[range];
            var term = part.Trim(Whitespace);
            var exact = term.StartsWith("!!", StringComparison.Ordinal);
            var include = !exact && !term.StartsWith("--", StringComparison.Ordinal);
            if (!include) term = term[2..].Trim(Whitespace);
            if (term.IsEmpty) continue;

            // Keep a slice of the original query, including any internal spaces.
            var end = range.Start.Value + part.TrimEnd(Whitespace).Length;
            _rules[_count++] = new Rule(query.AsMemory(end - term.Length, term.Length), include,
                exact ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
            if (include) _hasIncludes = true;
        }
    }

    /// <summary>Last matching rule wins. Without a match, only exclusion-only queries accept the line.</summary>
    public bool Matches(ReadOnlySpan<char> line)
    {
        for (int i = _count - 1; i >= 0; i--)
        {
            ref readonly var rule = ref _rules[i];
            if (line.Contains(rule.Text.Span, rule.Comparison))
                return rule.Include;
        }
        return !_hasIncludes;
    }

    /// <summary>Equivalent to the original LF split/filter/join. CR characters stay in the line.</summary>
    public string Apply(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (_count == 0 || source.Length == 0) return source;

        int length = Scan(source, Span<char>.Empty);
        if (length == source.Length) return source;
        if (length == 0) return string.Empty;

        return string.Create(length, (Filter: this, Source: source), static (output, state) =>
            state.Filter.Scan(state.Source, output));
    }
    
    public readonly record struct LineMatch(int LineNumber, ReadOnlyMemory<char> Text);

    public List<LineMatch> ApplyLines(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var results = new List<LineMatch>();
        var text = source.AsSpan();
        var lineNumber = 0;

        foreach (var range in text.Split('\n'))
        {
            lineNumber++;
            if (Matches(text[range]))
                results.Add(new LineMatch(lineNumber, source.AsMemory(range)));
        }

        return results;
    }

    // Count first, then write directly into the final string. No line list or intermediate buffer.
    private int Scan(ReadOnlySpan<char> source, Span<char> output)
    {
        var length = 0;
        var first = true;
        foreach (var range in source.Split('\n'))
        {
            var line = source[range];
            if (!Matches(line)) continue;

            if (!first)
            {
                if (!output.IsEmpty) output[length] = '\n';
                length++;
            }
            if (!output.IsEmpty) line.CopyTo(output[length..]);
            length += line.Length;
            first = false;
        }
        return length;
    }
}
