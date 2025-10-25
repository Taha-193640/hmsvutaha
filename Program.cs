using System;
using Delevery.Class.Library.Models; 
using Delevery.Class.Library.Interfaces; 
namespace Delevery.Class.Library
{
    internal class Program
    {
        // The main manager for deliveries
        static DeliveryManager manager = new DeliveryManager();
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Delivery Management System!");
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1. Add new delivery");
                Console.WriteLine("2. Show all deliveries");
                Console.WriteLine("3. Process all deliveries");
                Console.WriteLine("4. Track a delivery");
                Console.WriteLine("5. Cancel a delivery");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option (1-6): ");
                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        AddDelivery(); 
                        break;
                    case "2":
                        ShowDeliveries(); 
                        break;
                    case "3":
                        ProcessDeliveries(); 
                        break;
                    case "4":
                        TrackDelivery(); 
                        break;
                    case "5":
                        CancelDelivery(); 
                        break;
                    case "6":
                        exit = true; 
                        break;
                    default: 
                        Console.WriteLine("Invalid option. Please try again."); 
                        break;
                }
            }
            Console.WriteLine("Thank you for using the Delivery Management System!");
        }

        // Add a new delivery
        static void AddDelivery()
        {
            Console.WriteLine("\nSelect delivery type:");
            Console.WriteLine("1. Food Delivery");
            Console.WriteLine("2. Parcel Delivery");
            Console.WriteLine("3. Grocery Delivery");
            Console.WriteLine("4. Express Parcel Delivery");
            Console.Write("Type (1-4): ");
            var type = Console.ReadLine();
            Console.Write("Sender Name: "); var sender = Console.ReadLine();
            Console.Write("Recipient Name: "); var recipient = Console.ReadLine();
            Console.Write("Sender Address: "); var senderAddr = Console.ReadLine();
            Console.Write("Recipient Address: "); var recipientAddr = Console.ReadLine();
            Console.Write("Sender Phone: "); var senderPhone = Console.ReadLine();
            Console.Write("Recipient Phone: "); var recipientPhone = Console.ReadLine();
            DeliveryBase delivery = null;
            switch (type)
            {
                case "1":
                    Console.Write("Order Price: "); decimal price = decimal.Parse(Console.ReadLine());
                    Console.Write("Is Hot (true/false): "); bool isHot = bool.Parse(Console.ReadLine());
                    delivery = new FoodDelivery(sender, recipient, price, isHot);
                    break;
                case "2":
                    Console.Write("Parcel Weight (kg): "); decimal weight = decimal.Parse(Console.ReadLine());
                    delivery = new ParcelDelivery(sender, recipient, weight);
                    break;
                case "3":
                    Console.Write("Item Count: "); int count = int.Parse(Console.ReadLine());
                    delivery = new GroceryDelivery(sender, recipient, count);
                    break;
                case "4":
                    Console.Write("Parcel Weight (kg): "); decimal expWeight = decimal.Parse(Console.ReadLine());
                    Console.Write("Delivery Speed (hours): "); int speed = int.Parse(Console.ReadLine());
                    Console.Write("Courier Contact: "); string courier = Console.ReadLine();
                    delivery = new ExpressParcelDelivery(sender, recipient, expWeight, speed, courier);
                    break;
                default:
                    Console.WriteLine("Invalid type.");
                    return;
            }
            delivery.SenderAddress = senderAddr;
            delivery.RecipientAddress = recipientAddr;
            delivery.SenderPhone = senderPhone;
            delivery.RecipientPhone = recipientPhone;
            SubscribeEvents(delivery);
            manager.Add(delivery);
            Console.WriteLine("Delivery added successfully!");
        }

        // Show all deliveries
        static void ShowDeliveries()
        {
            Console.WriteLine("\nAll Deliveries:");
            foreach (var d in manager.Deliveries)
            {
                Console.WriteLine(d.GetDeliveryInfo());
            }
            Console.WriteLine($"Total completed: {DeliveryManager.CompletedCount}");
        }

        // Process all deliveries
        static void ProcessDeliveries()
        {
            Console.WriteLine("\nProcessing all deliveries...");
            manager.ProcessAll();
            Console.WriteLine("All deliveries processed.");
        }

        // Track a delivery by ID
        static void TrackDelivery()
        {
            Console.Write("Enter Delivery ID to track: ");
            var idStr = Console.ReadLine();
            if (Guid.TryParse(idStr, out Guid id))
            {
                var found = FindDeliveryById(id);
                if (found is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingInfo());
                }
                else if (found != null)
                {
                    Console.WriteLine($"Delivery {id} status: {found.Status}");
                }
                else
                {
                    Console.WriteLine("Delivery not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }

        // Cancel a delivery by ID
        static void CancelDelivery()
        {
            Console.Write("Enter Delivery ID to cancel: ");
            var idStr = Console.ReadLine();
            if (Guid.TryParse(idStr, out Guid id))
            {
                var found = FindDeliveryById(id);
                if (found != null && found.Status != DeliveryStatus.Completed && found.Status != DeliveryStatus.Cancelled)
                {
                    typeof(DeliveryBase).GetProperty("status", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        .SetValue(found, DeliveryStatus.Cancelled);
                    Console.WriteLine($"Delivery {id} cancelled successfully.");
                }
                else if (found != null)
                {
                    Console.WriteLine("Delivery already completed or cancelled.");
                }
                else
                {
                    Console.WriteLine("Delivery not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }

        // Find a delivery by its ID
        static DeliveryBase FindDeliveryById(Guid id)
        {
            foreach (var d in manager.Deliveries)
            {
                if (d.DeliveryId == id)
                    return d;
            }
            return null;
        }

        // Subscribe to delivery events
        static void SubscribeEvents(DeliveryBase delivery)
        {
            var eventProp = delivery.GetType().GetEvent("OnDelivered");
            if (eventProp != null)
            {
                eventProp.AddEventHandler(delivery, new EventHandler<DeliveryEventArgs>(Delivery_OnDelivered));
            }
        }

        // Event handler for delivery
        private static void Delivery_OnDelivered(object sender, DeliveryEventArgs e)
        {
            Console.WriteLine($"Event: {e.Message} (ID: {e.DeliveryId})");
        }
    }
}
