using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lettura_File_Dal_Nodo
{
    public class TreeNode
    {
        public string Name { get; set; }
        public List<TreeNode> Nodes { get; set; } = new List<TreeNode>();
        public TreeNode(string name) => Name = name;
    }
}
