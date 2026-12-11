public class ForageItem
{
 
    private string itemName;
    private int energyRestore;

    
    public string ItemName
    {
        get { return itemName; }
    }

    public int EnergyRestore
    {
        get { return energyRestore; }
    }

    
    public ForageItem(string name, int restoreAmount)
    {
        itemName = name;
        energyRestore = restoreAmount;
    }
}