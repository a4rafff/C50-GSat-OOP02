namespace OopSessio2;

internal class Shipment
{

    private string trackingCode;
    private string description;
    private double weight;

    private decimal deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => deliveryFee + ((decimal)weight * 5);

    public Shipment(string trackingCode)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode)
        ? "Unknown"
        : trackingCode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = default;
    }

    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;

        Description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;

        Weight = weight > 0 ? weight : 1;

        DeliveryFee = deliveryFee > 0 ? deliveryFee : 50;

        Destination = destination;
    }



    public string TrackingCode
    {
        get
        {
            return trackingCode;
        }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }

    }



    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }

    public double Weight
    {
        get { return weight; }
        set { weight = value > 0 ? value : weight; }
    }

    public decimal DeliveryFee
    {

        get { return deliveryFee; }
        private set { deliveryFee = value > 0 ? value : deliveryFee; }
    }



    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            deliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        DeliveryAddress.GetFullAddress(Destination);
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }


}
