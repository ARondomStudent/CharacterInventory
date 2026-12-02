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
        string[] itemName = { "sword","axe","apple","notch apple"};
        int[] itemQuantity = { 1, 1, 30, 5};
        int[] itemValue = { 100,100,10,500};
        for (int i = 0; i < itemName.Length; i++)
        {
            Console.WriteLine((i+1) +  ". " + itemName[i] + " - quantity: " + itemQuantity[i] + " - value: " + itemValue[i]);
        }
        
        Console.WriteLine();
        Console.WriteLine("Nombre d'éléments dans l'inventaire: " +  itemName.Length);
        
        Console.WriteLine();
        int totalValue = 0;
        for (int i = 0; i < itemName.Length; i++)
        {
            totalValue += itemValue[i];
        }
        Console.WriteLine("La valeur totale de l'inventaire est: " + totalValue);
        
        Console.WriteLine();
        int highestValue = 0;
        string highestValueItem = "";
        for (int i = 0; i < itemName.Length; i++)
        {
            if (itemValue[i] > highestValue)
            {
                highestValue = itemValue[i];
                highestValueItem = itemName[i];
            }
        }
        Console.WriteLine("L'item le plus cher de l'inventaire est: " + highestValueItem);
    }
}