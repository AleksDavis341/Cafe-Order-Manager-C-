using System;
using System.Configuration.Assemblies;
using System.Numerics;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
class Program
{
    static List<CartItem> cart = new List<CartItem>();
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
                    System.Console.WriteLine($"{newItem.quantity} x {newItem.name} added @ {newItem.price} each");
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
                    System.Console.WriteLine("We're still working on that one. Come back at a later date.");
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
            return inputAsInt;
        }
        else
        {
            System.Console.WriteLine("Please enter a valid number.");
            return MainMenu();
        }
        //I need to fix this 
        throw new System.InvalidOperationException("Unreachable");
    }
    static void Pause()
    {
        System.Console.WriteLine("Press enter to continue");
        System.Console.ReadLine();
    }

    /* 
    Sanitize input to a first letter capitalized form
    */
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
        return new CartItem { name = name, quantity = quantity, price = price };
    }
    static decimal ComputeItemTotal()
    {
        decimal total = 0;
        foreach (CartItem item in cart)
        {
            decimal itemTotal = item.quantity * item.price;
            total += itemTotal;
        }
        return total;
    }
    static void ViewCart()
    {
        if (cart.Count == 0)
        {
            System.Console.WriteLine("Your cart is empty!");
        }
        else
        {
            System.Console.WriteLine("========= Your Cart ==========");
            foreach (CartItem item in cart)
            {
                System.Console.WriteLine($"You have {item.quantity} x {item.name} @ ${item.price} each");
            }
            System.Console.WriteLine("==============================");
            System.Console.WriteLine($"Cart Subtotal: {ComputeItemTotal():C}");
        }
    }
    static void SaveCartToFile()
    {
        string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string filepath = Path.Combine(documentsPath, "CoolBeansCart.json");
        string json = JsonSerializer.Serialize(cart, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filepath, json);
        System.Console.WriteLine("Cart saved. Thank you for using Cafe Order Manager!");
    }
    static void LoadCartFromFile()
    {
        string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string filepath = Path.Combine(documentsPath, "CoolBeansCart.json");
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
            if (cart[i].name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                cart[i].quantity -= 1;
                if (cart[i].quantity <= 0)
                {
                    cart.RemoveAt(i);
                    System.Console.WriteLine($"{name} removed from cart.");
                    return;
                }
                else
                {
                    System.Console.WriteLine($"1 {cart[i].name} removed. There are {cart[i].quantity} x {cart[i].name} remaining");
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
                    System.Console.WriteLine($"You have {item.quantity} x {item.name} @ ${item.price} each");
                }
                System.Console.WriteLine("==============================");
                System.Console.WriteLine($"Cart Subtotal: {ComputeItemTotal():C}");
                System.Console.Write("Type an item to remove or type \"Back\" to return to menu: ");
                string? name = System.Console.ReadLine();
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
}


