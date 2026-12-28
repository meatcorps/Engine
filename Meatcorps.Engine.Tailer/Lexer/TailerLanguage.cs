#nullable enable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Prowl.OrigamiUI;
using Prowl.Vector;

namespace Meatcorps.Engine.Tailer;

// Port of meatcorps/tailer, highlight-style-rules.ts (5111e7e).
// Each alternative has one outer capture. Keep inner groups non-capturing.
public sealed class TailerLanguage : CodeLanguage, ICodeLexer
{
    public override string Name => "Tailer";
    public override ICodeLexer Lexer => this;

    private static readonly (CodeTokenKind Kind, string Pattern)[] Rules =
    [
        (CodeTokenKind.Comment, @"\b(?:Trace)\b:"), // verbose
        (CodeTokenKind.Comment, @"\b(?:AEA)\b:"), // verbose
        (CodeTokenKind.Preprocessor, @"\b(?:DEBUG|Debug)\b|\b(?:debug):"), // debug
        (CodeTokenKind.Class, @"\b(?:HINT|INFO|INFORMATION|Info|NOTICE|II)\b|\b(?:info|information):"), // info
        (CodeTokenKind.Label, @"\b(?:WARNING|WARN|Warn|WW)\b|\b(?:warning):"), // warning
        (CodeTokenKind.ControlKeyword, @"\b(?:ALERT|CRITICAL|EMERGENCY|ERROR|FAILURE|FAIL|Fatal|FATAL|Error|EE)\b|\b(?:error):"), // error
        (CodeTokenKind.Number, @"\b\d{4}-\d{2}-\d{2}(?:T|\b)"), // date
        (CodeTokenKind.Number, @"(?<=(?:^|\s))\d{2}[^\w\s]\d{2}[^\w\s]\d{4}\b"), // date
        (CodeTokenKind.Number, @"\d{1,2}:\d{2}(?::\d{2}(?:[.,]\d{1,})?)?(?:Z| ?[+-]\d{1,2}:\d{2})?\b"), // date
        (CodeTokenKind.Method, @"\b(?:[0-9a-fA-F]{40}|[0-9a-fA-F]{10}|[0-9a-fA-F]{7})\b"), // language
        (CodeTokenKind.Constant, @"\b[0-9a-fA-F]{8}[-]?(?:[0-9a-fA-F]{4}[-]?){3}[0-9a-fA-F]{12}\b"), // constant
        (CodeTokenKind.Constant, @"\b(?:[0-9a-fA-F]{2,}[:-])+[0-9a-fA-F]{2,}\b"), // constant
        (CodeTokenKind.Constant, @"\b(?:[0-9]+|true|false|null)\b"), // constant
        (CodeTokenKind.String, @"""[^""]*"""), // string
        (CodeTokenKind.String, @"(?<![\w])'[^']*'"), // string
        (CodeTokenKind.Keyword, @"\b(?:[a-zA-Z.]*Exception)\b"), // regexp
        (CodeTokenKind.StringEscape, @"(?:http:|https:)//[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b(?:[-a-zA-Z0-9()@:%_\+.~#?&//=]*)?"), // url
        (CodeTokenKind.Property, @"(?<![\w/\\])(?:[\w-]+\.)+(?:[\w-])+(?![\w/\\])"), // keyword
    ];

    private static readonly Regex Matcher = new(
        string.Join("|", Array.ConvertAll(Rules, rule => "(" + rule.Pattern + ")")),
        RegexOptions.Compiled | RegexOptions.ECMAScript,
        TimeSpan.FromMilliseconds(100));

    public int Tokenize(string line, int state, List<CodeToken>? tokens)
    {
        // Tailer's rules do not carry state across lines.
        if (tokens is null || line.Length == 0)
            return 0;

        int start = 0;
        try
        {
            for (var m = Matcher.Match(line); m.Success; m = m.NextMatch())
            {
                if (start < m.Index)
                    tokens.Add(new CodeToken(start, m.Index - start, CodeTokenKind.Plain));

                for (int i = 0; i < Rules.Length; i++)
                {
                    if (!m.Groups[i + 1].Success)
                        continue;

                    tokens.Add(new CodeToken(m.Index, m.Length, Rules[i].Kind));
                    break;
                }
                start = m.Index + m.Length;
            }
        }
        catch (RegexMatchTimeoutException)
        {
            // Leave the rest of a pathological log line readable.
        }

        if (start < line.Length)
            tokens.Add(new CodeToken(start, line.Length - start, CodeTokenKind.Plain));
        return 0;
    }

    public static CodeEditor CreateEditor(string text)
    {
        var colors = CodeEditorColors.CreateDark();
        colors[CodeTokenKind.ControlKeyword] = new Color32(255, 0, 0, 255); // error
        colors[CodeTokenKind.Label] = new Color32(255, 255, 0, 255); // warning
        colors[CodeTokenKind.Class] = new Color32(0, 128, 0, 255); // CSS green
        var editor = new CodeEditor(text, new TailerLanguage()) { Colors = colors };
        editor.Options.ReadOnly = false;
        editor.Options.ShowFolding = false;
        editor.Options.ShowDiagnostics = false;
        editor.Options.ScrollBeyondLastLine = false;
        
        return editor;
    }
}
