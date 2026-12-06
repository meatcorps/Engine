using System.Text;

namespace Meatcorps.Engine.Ecs.CodeGenerator;

public static class CodeGenerator
{
    public static void Generate()
    {
        _ = new GenerateCode("TestParsing.cs");
        _ = new GenerateCode(Path.Combine("Query", "EcsQuery.cs"));
        _ = new GenerateCode(Path.Combine("Data", "ComponentsSignature.cs"));
        _ = new GenerateCode(Path.Combine("Data", "Collections", "EntityComponentPack.cs"));
        _ = new GenerateCode(Path.Combine("Extensions", "EcsWorldExtensions.cs"));
        _ = new GenerateCode(Path.Combine("Services", "EcsCommandBuffer.cs"));
        _ = new GenerateCode(Path.Combine("Query", "EcsTreeQuery1Group.cs"));
        _ = new GenerateCode(Path.Combine("Query", "EcsTreeQuery2Group.cs"));
    }
}

public class GenerateCode
{
    private StringBuilder _sb = new();
    public string Code => _sb.ToString()
        .Replace("_TEMPLATE", "")
        .Replace("internal class", "public class")
        .Replace("internal static class", "public static class")
        .Replace("internal struct", "public struct");
    
    public GenerateCode(string target)
    {
        _sb.AppendLine("//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!");
        _sb.AppendLine();
        Parse(File.ReadAllLines(Path.Combine("..", "..", "..", "..", "Meatcorps.Engine.Ecs", target)));
        Console.WriteLine(Code);
        if (File.Exists(Path.Combine("..", "..", "..", "..", "Meatcorps.Engine.Ecs", target.Replace(".cs", ".generated.cs"))))
            File.Delete(Path.Combine("..", "..", "..", "..", "Meatcorps.Engine.Ecs", target.Replace(".cs", ".generated.cs")));
        File.WriteAllText(Path.Combine("..", "..", "..", "..", "Meatcorps.Engine.Ecs", target.Replace(".cs", ".generated.cs")), Code);
    }

    public void Parse(string[] lines)
    {
        var repeatLines = new List<string>();
        var gatherRepeatLines = false;
        var startRepeat = 0;
        var endRepeat = 0;
        foreach (var line in lines)
        {
            if (line.Contains("//START REPEAT"))
            {
                gatherRepeatLines = true;
                var numbers = line.Split('=')[1].Split("-");
                startRepeat = int.Parse(numbers[0]);
                endRepeat = int.Parse(numbers[1]);
                continue;
            } 
            if (gatherRepeatLines)
            {
                repeatLines.Add(line);
            } 
            if (line.Contains("//END REPEAT"))
            {
                gatherRepeatLines = false;
                StartRepeat(repeatLines.ToArray(), startRepeat, endRepeat);
                repeatLines.Clear();
                continue;
            } 
            if (!gatherRepeatLines)
                _sb.AppendLine(line);
        }
    }

    public void StartRepeat(string[] lines, int skip, int end)
    {
        var repeatBlock = new List<string>();
        var gatherRepeatBlock = false;
        string[] repeatParams = [];
        var startInner = 1;
        for (int i = skip; i <= end; i++)
        {
            var sbInner = new StringBuilder();
            foreach (var line in lines)
            {
                if (line.Contains("//START_FROM:"))
                {
                    startInner = int.Parse(line.Split("//START_FROM:")[1]);
                } 
                else if (gatherRepeatBlock && line.Contains("//END_REPEAT_BLOCK"))
                {
                    gatherRepeatBlock = false;
                    StartInnerRepeat(sbInner, repeatBlock.ToArray(), startInner, i, repeatParams);
                    repeatBlock.Clear();
                } 
                else if (gatherRepeatBlock)
                {
                    repeatBlock.Add(line);
                } 
                else if (line.Contains("//REPLACE:"))
                {
                    var param = line.Split("//REPLACE: ")[1].Split("<>");
                    param[1] = param[1].Replace("_X_", i.ToString());
                    sbInner.Replace(param[0], param[1]);
                } else if (line.Contains("//CHANGEINLINE"))
                {
                    var toReplace = line.Split("//CHANGEINLINE: ")[1].Split("|||");
                    var currentLine = line;
                    foreach (var replaceAction in toReplace)
                    {
                        var param = replaceAction.Split("<>");
                        currentLine = InlineReplace(currentLine, param, startInner, i);
                    }
                    sbInner.AppendLine(currentLine.Split("//CHANGEINLINE: ")[0]);
                } else if (line.Contains("//DISCARD"))
                {
                    continue;
                } else if (line.Contains("//REPEAT_BLOCK: "))
                {
                    gatherRepeatBlock = true;
                    repeatParams = line.Split("//REPEAT_BLOCK: ")[1].Split("|||");
                }
                else
                {
                    sbInner.AppendLine(line);
                }
            }
            _sb.AppendLine(sbInner.ToString());
        }
    }

    public void StartInnerRepeat(StringBuilder sbInner, string[] lines, int start, int end, string[] collectionParam)
    {
        for (int i = start; i <= end; i++)
        {
            var block = string.Join(Environment.NewLine, lines);
            foreach (var param in collectionParam.Select(x => x.Split("<>")))
            {
                block = block.Replace(param[0], param[1].Replace("_X_", i.ToString()));
            }
            sbInner.AppendLine(block);
        }
    }

    public string InlineReplace(string line, string[] param, int start, int end)
    {
        var list = new List<string>();
        for (int i = start; i <= end; i++)
        {
            list.Add(param[1].Replace("_X_", i.ToString()));
        }
        line = line.Replace(param[0], string.Join(param[2], list));
        return line;
    }
    
    
}