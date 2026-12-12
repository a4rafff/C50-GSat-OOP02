namespace OopSessio2
{
    class Program
    {

        static void Main(string[] args)
        {
            #region q1
            //a) What is the difference between a class and a struct?

            // class is a reference type, while a struct is a value type. This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, while an instance of a struct is stored on the stack and contains the actual data.


            // b) Why are classes more suitable than structs for large applications?

            // because class support inheritance and in large applications need to lagre storage and this in heap but stack is limited memory 
            #endregion


            #region Q2

            /*  
              
               
               a) Which class is the parent class?
                parent is Shipment


               b) Which class is the child class?
               child is ExpressShipment
                
                
               c) What members are inherited by ExpressShipment?
                ExtraFee , TracingCode
               
               
               d) Why is inheritance better than duplicating the same code in multiple classes?
               Inheritance is better because it allows us to reuse code from a parent class instead of writing the same code in multiple classes.



            */
            #endregion

            #region full example

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Details:");

            Console.Write("Tracking Code: ");
            string trackingCode1 = Console.ReadLine();

            Console.Write("Description: ");
            string description1 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Street Number: ");
            int number1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            DeliveryAddress address1 =
                new DeliveryAddress(number1, street1, city1);


            StandardShipment standard = new StandardShipment(
            trackingCode1,
            description1,
            weight1,
            deliveryFee1,
            address1
        );


            Console.WriteLine("\nEnter Express Shipment Details:");

            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine();

            Console.Write("Description: ");
            string description2 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee2 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Street Number: ");
            int number2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Extra Fee: ");
            decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address2 =
                new DeliveryAddress(number2, street2, city2);

            ExpressShipment express = new ExpressShipment(
                trackingCode2,
                description2,
                weight2,
                deliveryFee2,
                address2,
                extraFee
            );

            Console.WriteLine("\nEnter International Shipment Details:");

            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine();

            Console.Write("Description: ");
            string description3 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight3 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee3 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Street Number: ");
            int number3 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("DestinationCountry: ");
            string DestinationCountry = Console.ReadLine();

            DeliveryAddress address3 =
                new DeliveryAddress(number3, street3, city3);

            InternationalShipment international =
                new InternationalShipment(
                    trackingCode3,
                    description3,
                    weight3,
                    deliveryFee3,
                    address3,
                    customsFee,
                    DestinationCountry
                );


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            Console.WriteLine("\nAll Shipments");
            center.PrintAllShipments();


            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found!");
            }


            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            Console.WriteLine(
                removed ? "Shipment Removed Successfully!"
                        : "Shipment Not Found!"
            );



            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();
            #endregion

        }
    }
}
