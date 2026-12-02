namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "Potion magique", "Epée", "Bouclier", "Arc" };
        int[] itemQuantities = { 3, 1, 2, 5 };
        int[] itemValues = { 20, 150, 10, 25 };

        int mostExpensiveItemIndex = 0; // Index de l'élément par défaut
        int totalQuantities = 0;
        int totalValue = 0;
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + " (" + itemQuantities[i].ToString() + ") : " + itemValues[i].ToString() + " pièces d'or");

            totalQuantities += itemQuantities[i];
            totalValue += (itemValues[i] * itemQuantities[i]);

            if (itemValues[i] > itemValues[mostExpensiveItemIndex])
            {
                mostExpensiveItemIndex = i;
            }
        }
        
        Console.WriteLine("\nNombre total d'éléments : " + totalQuantities.ToString());
        Console.WriteLine("Valeur totale de l'inventaire : " + totalValue.ToString() + " pièces d'or");
        
        // La variable mostExpensiveItemIndex a maintenant l'index de l'élément le plus cher
        // On peut donc l'utiliser pour récupérer le nom, le prix ou la quantité de cet élément
        Console.WriteLine("Elément le plus cher : " + itemNames[mostExpensiveItemIndex] + " (" + itemValues[mostExpensiveItemIndex].ToString() + ")");
    }
}