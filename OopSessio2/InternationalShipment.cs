

namespace OopSessio2;

internal class InternationalShipment : Shipment
{

    private string destinationCountry;
    private decimal customsFee;
    public string DestinationCountry {

        get { return destinationCountry; }
        set {
            destinationCountry = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }

    }

    public decimal CustomsFee { 
        get {
            return customsFee;
        } set {
            customsFee = value > 0 ? value : 0;
        } }

    public override decimal EstimatedCost => base.EstimatedCost + customsFee;

    public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee , string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CustomsFee = customsFee;
        DestinationCountry = destinationCountry; 

    }

}
