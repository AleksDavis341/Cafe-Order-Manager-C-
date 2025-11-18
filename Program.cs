using System;
using System.Configuration.Assemblies;
using System.Numerics;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text.Json;

class Program
{
    static List<CartItem> cart = new List<CartItem>();
    static decimal student10 = 0.90m;
    static bool discountUsed = false;
    static decimal taxRate = 0.095m;
    static string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    static string filepath = Path.Combine(documentsPath, "CoolBeansCart.json");
    static void Main()
    {
        LoadCartFromFile();
        bool mainMenuFlag = true;
        while (mainMenuFlag)
        {
            Console.Clear();
            int choice = MainMenu();

            switch (choice)
            {
                case 1:
                    CartItem newItem = AddItemMenu();
                    cart.Add(newItem);
                    System.Console.WriteLine($"{newItem.Quantity} x {newItem.Name} added @ {newItem.Price} each");
                    Pause();
                    break;
                case 2:
                    ViewCart();
                    Pause();
                    break;
                case 3:
                    RemoveItemMenu();
                    Pause();
                    break;
                case 4:
                    Checkout();
                    Pause();
                    break;
                case 5:
                    SaveCartToFile();
                    mainMenuFlag = false;
                    Pause();
                    break;
                default:
                    System.Console.WriteLine("Please select a valid option.");
                    Pause();
                    break;
            }
        }
    }

    static void WelcomeBanner()
    {
        System.Console.WriteLine("-------------------------------");
        System.Console.WriteLine("Welcome to Cool Beans Cafe! ");
        System.Console.WriteLine("-------------------------------");
    }

    static int MainMenu()
    {
        while (true)
        {
            WelcomeBanner();
            System.Console.WriteLine("1. Add Item");
            System.Console.WriteLine("2. View Cart");
            System.Console.WriteLine("3. Remove Item");
            System.Console.WriteLine("4. Checkout");
            System.Console.WriteLine("5. Quit");
            System.Console.Write("Please enter a number from 1-5: ");

            string? mainMenuInput = System.Console.ReadLine();
            System.Console.WriteLine("");
            if (int.TryParse(mainMenuInput, out int inputAsInt) && inputAsInt >= 1 && inputAsInt <= 5)
            {
                Console.Clear();
                return inputAsInt;
            }
            else
            {
                System.Console.WriteLine("Please select a valid option.");
                Pause();
                Console.Clear();
            }
        }
    }
    static void Pause()
    {
        System.Console.WriteLine("Press enter to continue");
        System.Console.ReadLine();
    }

    static CartItem AddItemMenu()
    {
        System.Console.WriteLine("========= Add an Item ==========");
        System.Console.Write("Please enter a name: ");
        string? name = System.Console.ReadLine()?.Trim();
        while (string.IsNullOrWhiteSpace(name))
        {
            System.Console.WriteLine("Name cannot be empty, please try again. ");
            name = System.Console.ReadLine()?.Trim();
        }

        if (name.Length > 1)
        {
            name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
        }
        else
        {
            name = name.ToUpper();
        }


        int quantity;
        while (true)
        {
            System.Console.Write("Please enter a quantity: ");
            string? rawQuantity = System.Console.ReadLine();
            if (int.TryParse(rawQuantity, out quantity) && quantity > 0)
                break;
            System.Console.WriteLine("Please enter a valid quantity.");
        }

        decimal price;
        while (true)
        {
            System.Console.Write("Please enter a price: ");
            string? rawPrice = System.Console.ReadLine();
            if (decimal.TryParse(rawPrice, out price) && price >= 0)
                break;
            System.Console.WriteLine("Please enter a valid price.");
        }

        System.Console.WriteLine($"You have added {quantity} x {name} @ ${price}");
        return new CartItem { Name = name, Quantity = quantity, Price = price };
    }
    static decimal ComputeItemTotal()
    {
        decimal total = 0;
        foreach (CartItem item in cart)
        {
            decimal itemTotal = item.Quantity * item.Price;
            total += itemTotal;
        }
        return total;
    }
    static void ViewCart()
    {
        if (cart.Count <= 0)
        {
            System.Console.WriteLine("Your cart is empty!");
        }
        else
        {
            System.Console.WriteLine("========= Your Cart ==========");
            foreach (CartItem item in cart)
            {
                System.Console.WriteLine($"You have {item.Quantity} x {item.Name} @ ${item.Price} each");
            }
            System.Console.WriteLine("==============================");
            System.Console.WriteLine($"Cart Subtotal: {ComputeItemTotal():C}");
            MostExpensiveItem();
            AverageOfCart();
            System.Console.WriteLine("");
        }
    }
    static void SaveCartToFile()
    {
        string json = JsonSerializer.Serialize(cart, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filepath, json);
        System.Console.WriteLine("Cart saved. Thank you for using Cafe Order Manager!");
    }
    static void LoadCartFromFile()
    {
        if (File.Exists(filepath))
        {
            string json = File.ReadAllText(filepath);
            cart = JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
            System.Console.WriteLine("\nCart loaded successfully.");
        }
        else
        {
            System.Console.WriteLine("No saved cart found.");
        }
    }
    static void RemoveItem(string name)
    {
        for (int i = 0; i < cart.Count; i++)
        {
            if (cart[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                cart[i].Quantity -= 1;
                if (cart[i].Quantity <= 0)
                {
                    cart.RemoveAt(i);
                    System.Console.WriteLine($"{name} removed from cart.");
                    return;
                }
                else
                {
                    System.Console.WriteLine($"1 {cart[i].Name} removed. There are {cart[i].Quantity} x {cart[i].Name} remaining");
                }
                return;
            }
        }
        System.Console.WriteLine("Item not found in cart. ");
    }
    static void RemoveItemMenu()
    {
        while (true)
        {
            if (cart.Count == 0)
            {
                System.Console.WriteLine("Your cart is empty!");
                break;
            }
            else
            {
                System.Console.WriteLine("========= Your Cart ==========");
                foreach (CartItem item in cart)
                {
                    System.Console.WriteLine($"You have {item.Quantity} x {item.Name} @ ${item.Price} each");
                }
                System.Console.WriteLine("==============================");
                System.Console.WriteLine($"Cart Subtotal: {ComputeItemTotal():C}");
                System.Console.Write("Type an item to remove or type \"Back\" to return to menu: ");
                string? name = System.Console.ReadLine();
                while (string.IsNullOrWhiteSpace(name))
                {
                    System.Console.WriteLine("Name cannot be empty, please try again. ");
                    name = System.Console.ReadLine()?.Trim();
                }
                if (name.Equals("Back", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                else
                {
                    RemoveItem(name);
                }
            }
        }
    }
    static void MostExpensiveItem()
    {
        if (cart.Count <= 0) return;

        decimal highestPrice = 0;
        string mostExpensiveItemName = "";
        foreach (CartItem item in cart)
        {
            if (item.Price > highestPrice)
            {
                highestPrice = item.Price;
                mostExpensiveItemName = item.Name;
            }
        }
        System.Console.WriteLine($"Your most expensive item is {mostExpensiveItemName} @ {highestPrice:C}");
    }
    static void AverageOfCart()
    {
        if (cart.Count <= 0) return;

        decimal counter = 0;
        decimal total = 0;
        foreach (CartItem item in cart)
        {
            counter += item.Quantity;
            total += item.Price * item.Quantity;
        }
        System.Console.WriteLine($"The average item cost in your cart is {total / counter:C} ");
    }
    static void Checkout()
    {
        decimal discountedSubTotal = ComputeItemTotal() * student10;

        if (cart.Count <= 0)
        {
            System.Console.WriteLine("Your cart is empty!");
        }
        else
        {
            foreach (CartItem item in cart)
            {
                System.Console.WriteLine($"You have {item.Quantity} x {item.Name} @ ${item.Price} each");
            }
            System.Console.WriteLine("==============================");
            System.Console.WriteLine($"Cart Subtotal: {ComputeItemTotal():C}");
            MostExpensiveItem();
            AverageOfCart();
            while (true)
            {
                string? discountCodeChoice = null;
                if (!discountUsed)
                {
                    System.Console.Write("Please enter a discount code. (Or type \"No\" to skip.) ");
                    discountCodeChoice = System.Console.ReadLine()?.Trim();
                    System.Console.WriteLine("");
                }
                else
                {
                    discountCodeChoice = "No";
                }

                while (string.IsNullOrWhiteSpace(discountCodeChoice))
                {
                    System.Console.WriteLine("Discount code cannot be empty, please try again. ");
                    discountCodeChoice = System.Console.ReadLine()?.Trim();
                }

                if (discountCodeChoice.Equals("Student10", StringComparison.OrdinalIgnoreCase))
                {
                    System.Console.WriteLine("Discount code applied!");
                    System.Console.WriteLine($"Discounted Subtotal: {discountedSubTotal:C}");
                    System.Console.WriteLine($"Total after tax: {discountedSubTotal + (discountedSubTotal * taxRate):C}");
                    System.Console.WriteLine("");
                }
                else if (discountCodeChoice.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    System.Console.WriteLine("No Discount code applied");
                    System.Console.WriteLine($"Subtotal {ComputeItemTotal():C}");
                    System.Console.WriteLine($"Total after tax: {ComputeItemTotal() + (ComputeItemTotal() * taxRate):C}");
                    System.Console.WriteLine("");
                }
                else
                {
                    System.Console.WriteLine("Invalid discount code! Try again");
                    continue;
                }
                while (true)
                {
                    System.Console.Write("Would you like to continue? (Please Type Yes to checkout or No to return to main menu.) ");
                    string? finalizeCheckout = System.Console.ReadLine();

                    while (string.IsNullOrWhiteSpace(finalizeCheckout))
                    {
                        System.Console.WriteLine("Input cannot be empty, please try again. ");
                        finalizeCheckout = System.Console.ReadLine()?.Trim();
                    }
                    if (finalizeCheckout.Equals("No", StringComparison.OrdinalIgnoreCase))
                    {
                        System.Console.WriteLine("Returning to main menu");
                        return;
                    }
                    else if (finalizeCheckout.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                    {
                        System.Console.WriteLine("");
                        System.Console.WriteLine("Checkout complete. Thank you for visiting Cool Beans Cafe. Come again soon! ");
                        if (discountCodeChoice.Equals("Student10", StringComparison.OrdinalIgnoreCase))
                        {
                            discountUsed = true;
                        }

                        cart.Clear();
                        File.WriteAllText(filepath, JsonSerializer.Serialize(cart));
                        return;
                    }
                    else
                    {
                        System.Console.WriteLine("Please enter Yes or No. ");
                        System.Console.WriteLine("");
                        continue;
                    }
                }
            }
        }
    }
}


