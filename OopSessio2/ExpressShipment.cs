

namespace OopSessio2;

internal class ExpressShipment : Shipment
{

    private decimal extraFee;
    public decimal ExtraFee{
        get { 
        return extraFee;
        }
        set { extraFee = value > 0 ? value : 0; }
    }

    public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

}
