using CommandLine;

namespace OpenDBDiff.CLI
{
    public class CommandlineOptions
    {
        [Option('b', "before", Required = true, HelpText = "应用更改之前的数据库连接字符串。")]
        public string Before { get; set; }

        [Option('a', "after", Required = true, HelpText = "应用更改之后的数据库连接字符串。")]
        public string After { get; set; }

        [Option('o', "outputfile", Required = false, HelpText = "操作脚本的输出文件。若省略该参数，则将脚本输出到控制台。")]
        public string OutputFile { get; set; }
    }
}
