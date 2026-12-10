using System.IO;
using NUnit.Framework;

public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        TreeNode tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
    }

    [Test]
    public void Build_KeepsSiblingsAfterBlankLinesAndNestedEnd()
    {
        TreeNode root = TreeBuilder.Build(new[] { "A", "", "BEGIN B", "BEGIN C", "END", "", "END", "BEGIN D", "END" });

        Assert.That(root.Children.Select(child => child.Name), Is.EqualTo(new[] { "B", "D" }));
        Assert.That(root.Children[0].Children.Select(child => child.Name), Is.EqualTo(new[] { "C" }));
    }

    [Test]
    public void Build_RejectsMissingEnd()
    {
        Assert.Throws<FormatException>(() => TreeBuilder.Build(new[] { "A", "BEGIN B" }));
    }
}
