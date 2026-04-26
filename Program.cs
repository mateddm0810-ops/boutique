namespace boutique;

class Program
{
    static void Main(string[] args)
    {
        //Les variables
        string articles;
        double prix;
        int quantite;


        double prixTotalHT;
        double prixTotalTTC;

        //Demander à l'utilisateur de saisir
        Console.Write("Donnez le nom de l'article");
        articles=Console.ReadLine();

        Console.WriteLine("Donnernle prix unitaire");
        prix=Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Entrez la quantite de l'articles");
        quantite= Convert.ToInt32(Console.ReadLine());

        //Calculs : prix total en HT
        prixTotalHT = prix * quantite;

        //Calcul: le prix total en TTC
        prixTotalTTC = prixTotalHT * 0.18;


        //Affichage
        Console.WriteLine("Article : " + articles + "Total TTC :" + prixTotalTTC + "FCFA");




    }
}
