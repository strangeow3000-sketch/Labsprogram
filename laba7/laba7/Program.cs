using System;
using System.IO;
using System.Collections.Generic;

public class TreeNode
{
    public string Name;
    public List<TreeNode> Children = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public class TreeBuilder
{
    private string[] _lines = Array.Empty<string>();
    private int _lineIndex;
    private int _depth;

    public static TreeNode Build(string[] lines)
    {
        TreeBuilder builder = new TreeBuilder();
        builder._lines = lines;
        builder._lineIndex = 0;
        builder._depth = 0;

        TreeNode root = new TreeNode(lines[0].Trim());
        builder._lineIndex++;

        builder.BuildChildren(root);

        return root;
    }

    private void BuildChildren(TreeNode parent)
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex].Trim();
            _lineIndex++;

            if (line == "")
            {
                continue;
            }

            if (line == "END")
            {
                _depth--;
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6).Trim();
                TreeNode child = new TreeNode(name);
                parent.Children.Add(child);

                _depth++;
                BuildChildren(child);
                _depth--;
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("tree.txt");
        TreeNode tree = TreeBuilder.Build(lines);

        PrintTree(tree, "");
    }

    private static void PrintTree(TreeNode node, string indent)
    {
        Console.WriteLine(indent + node.Name);

        for (int i = 0; i < node.Children.Count; i++)
        {
            bool isLast = i == node.Children.Count - 1;
            string prefix = isLast ? "└─" : "├─";
            string nextIndent = indent + (isLast ? "  " : "│ ");

            Console.WriteLine(indent + prefix + node.Children[i].Name);
            PrintChildren(node.Children[i], nextIndent);
        }
    }

    private static void PrintChildren(TreeNode node, string indent)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            bool isLast = i == node.Children.Count - 1;
            string prefix = isLast ? "└─" : "├─";
            string nextIndent = indent + (isLast ? "  " : "│ ");

            Console.WriteLine(indent + prefix + node.Children[i].Name);
            PrintChildren(node.Children[i], nextIndent);
        }
    }
}