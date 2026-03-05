namespace Lettura_File_Dal_Nodo
{
    internal class Program
    {
        static void Main()
        {
            string path = "albero.txt";

            if (!File.Exists(path))
            {
                File.WriteAllText(path, @"A
-B
--C
--D
---E
-F
--G
---H
-I");
            }

            string[] righe = File.ReadAllLines(path);
            int indice = 0;

            try
            {
                TreeNode radice = CostruisciRicorsivo(righe, ref indice, 0);

                Console.WriteLine("ALBERO CARICATO:");
                StampaDFS(radice, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRORE: {ex.Message}");
            }
            Console.ReadKey();
        }

        static int ContaTrattini(string riga)
        {
            int conteggio = 0;
            while (conteggio < riga.Length && riga[conteggio] == '-')
            {
                conteggio++;
            }
            return conteggio;
        }

        static TreeNode CostruisciRicorsivo(string[] linee, ref int indiceLinea, int livelloCorrente)
        {
            string rigaCorrente = linee[indiceLinea];
            int livTrovato = ContaTrattini(rigaCorrente);
            string nomeNodo = rigaCorrente.Substring(livTrovato).Trim();

            TreeNode nodo = new TreeNode(nomeNodo);
            indiceLinea++;

            while (indiceLinea < linee.Length)
            {
                int livelloSuccessivo = ContaTrattini(linee[indiceLinea]);

                if (livelloSuccessivo > livelloCorrente)
                    nodo.Nodes.Add(CostruisciRicorsivo(linee, ref indiceLinea, livelloCorrente + 1));
                else if (livelloSuccessivo == livelloCorrente)
                    return nodo;
                else  if (livelloSuccessivo < livelloCorrente)
                    return nodo;
            }
            return nodo;
        }

        static void StampaDFS(TreeNode n, int liv)
        {
            // Indentazione manuale
            string spazio = "";
            for (int i = 0; i < liv; i++) spazio += "   ";

            Console.WriteLine($"{spazio}|-- {n.Name}");

            foreach (var f in n.Nodes)
            {
                StampaDFS(f, liv + 1);
            }
        }
    }
}