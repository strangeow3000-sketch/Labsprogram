public class TreeNode
{
    public string Name;
    public List<TreeNode> Children = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public static class TreeBuilder
{
    private const string BeginMarker = "BEGIN ";
    private const string EndMarker = "END";

    public static TreeNode Build(string[] lines)
    {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException("В первой строке должно быть имя корневого каталога.");
        }

        TreeNode root = new TreeNode(lines[0].Trim());
        int lineIndex = 1;
        BuildChildren(lines, root, ref lineIndex, isRoot: true);
        return root;
    }

    private static void BuildChildren(string[] lines, TreeNode parent, ref int lineIndex, bool isRoot)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (line.Length == 0)
            {
                continue;
            }

            if (line == EndMarker && !isRoot)
            {
                return;
            }

            if (!line.StartsWith(BeginMarker, StringComparison.Ordinal))
            {
                throw new FormatException($"Строка {lineIndex}: неожиданная запись «{line}».");
            }

            TreeNode child = new TreeNode(line[BeginMarker.Length..]);
            parent.Children.Add(child);
            BuildChildren(lines, child, ref lineIndex, isRoot: false);
        }

        if (!isRoot)
        {
            throw new FormatException($"Каталог «{parent.Name}» не закрыт строкой END.");
        }
    }
}

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "tree.txt"));
        TreeNode tree = TreeBuilder.Build(lines);
        Console.WriteLine(tree.Name);
        PrintChildren(tree, "");
    }

    private static void PrintChildren(TreeNode node, string indent)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            TreeNode child = node.Children[i];
            bool isLast = i == node.Children.Count - 1;
            string branch = isLast ? "└─" : "├─";
            string childIndent = indent + (isLast ? "  " : "│ ");

            Console.WriteLine(indent + branch + child.Name);
            PrintChildren(child, childIndent);
        }
    }
}
