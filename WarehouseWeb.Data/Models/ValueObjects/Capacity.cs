namespace WarehouseWeb.Data.Models.ValueObjects;

public class Capacity
{
    public int Weight { get; }
    public int Volume { get; }

    public Capacity() { }
    
    public Capacity(int weight, int volume)
    {
        if(Weight < 0 || Volume < 0) 
            throw new ArgumentException("Capacity weight and volume cannot be negative");
        
        Weight = weight; 
        Volume = volume;
    }
}