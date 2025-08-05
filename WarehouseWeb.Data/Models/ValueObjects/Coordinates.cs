namespace WarehouseWeb.Data.Models.ValueObjects;

public class Coordinates
{
    public int Latitude { get; }
    public int Longitude { get; }

    public Coordinates(int latitude, int longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");

        Latitude = latitude;
        Longitude = longitude;
    }
    
    public override string ToString() => $"{Latitude}, {Longitude}";

    public override bool Equals(object? obj)
    {
        if (obj is not Coordinates other)
            return false;

        return other.Longitude == Longitude && other.Latitude == Latitude;
    }
}