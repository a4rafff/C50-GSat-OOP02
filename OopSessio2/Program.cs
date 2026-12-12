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

        }
    }
}
