public class ForageItem
{
    // 1. PRIVATE FIELDS: These hold the actual data safely inside the class.
    private string itemName;
    private int energyRestore;

    // 2. PROPERTIES: These let other scripts READ the private fields without changing them.
    public string ItemName
    {
        get { return itemName; }
    }

    public int EnergyRestore
    {
        get { return energyRestore; }
    }

    // 3. CONSTRUCTOR: Runs when we type 'new ForageItem("Sunberry", 20)'.
    // It takes the parameters and saves them into our private fields.
    public ForageItem(string name, int restoreAmount)
    {
        itemName = name;
        energyRestore = restoreAmount;
    }
}