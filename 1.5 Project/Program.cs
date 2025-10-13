/************************************************************************** 
 * Author: Will Hughes
 * Date: 2025-10-12
 * SDC320L
 * Project Week 1
 * 
 * This is the main Program for my Rolodex/Contacts console application.
 */

using System;

public class Program
{
    static void Main()
    {
        //Create the contact list manager
        ContactsList contacts = new ContactsList();

        //Add sample contacts to populate list
        contacts.AddContact("Alyssa", "Chen", "555-0134", "alyssa.chen@example.com");
        contacts.AddContact("Marisol", "Diaz", "555-7770", "m.diaz@example.com");
        contacts.AddContact("Rohan", "Patel", "555-0134", "rohan.patel@example.com");

        //Simple menu until user enters quit command
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Rolodex / Contacts ===");
            Console.WriteLine("1) Add a contact");
            Console.WriteLine("2) Update a contact");
            Console.WriteLine("3) Delete a contact");
            Console.WriteLine("4) Display all contacts");
            Console.WriteLine("0) Quit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    //Add command
                    Console.Write("First name: ");
                    string first = Console.ReadLine();
                    if(string.IsNullOrEmpty(first)) {
                        first = "blank";
                    }
                    Console.Write("Last name: ");
                    string last = Console.ReadLine();
                    if (string.IsNullOrEmpty(last)){
                        last = "blank";
                    }
                    Console.Write("Phone Number: ");
                    string phone = Console.ReadLine();
                    if (string.IsNullOrEmpty(phone)){
                        phone = "blank";
                    }
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    if (string.IsNullOrEmpty(email)){
                        email = "blank";
                    }

                    contacts.AddContact(first, last, phone, email);
                    Console.WriteLine("Contact added.");
                    break;

                case "2":
                    //Update command
                    Console.Write("Enter Contact ID to update: ");
                    if (int.TryParse(Console.ReadLine(), out int upID))
                    {
                        Console.Write("New first name (leave blank to keep current): ");
                        string newFirst = Console.ReadLine();
                        Console.Write("New last name (leave blank to keep current): ");
                        string newLast = Console.ReadLine();
                        Console.Write("New phone number (leave blank to keep current): ");
                        string newPhone = Console.ReadLine();
                        Console.Write("New email (leave blank to keep current): ");
                        string newEmail = Console.ReadLine();
                        
                        bool ok = contacts.UpdateContact(upID, newFirst, newLast, newPhone, newEmail);
                        Console.WriteLine(ok ? "Contact updated" : "Contact not found");
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID");
                    }
                    break;

                case "3":
                    //Delete command
                    Console.Write("Enter Contact ID to delete: ");
                    if (int.TryParse(Console.ReadLine(), out int delID))
                    {
                        bool ok = contacts.DeleteContact(delID);
                        Console.WriteLine(ok ? "Contact deleted" : "Contact not found");
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID");
                    }
                    break;

                case "4":
                    //Display Contacts List
                    contacts.DisplayContacts();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Application Closed");
                    break;

                default:
                    Console.WriteLine("Please choose 0, 1, 2, 3, or 4");
                    break;
            }
        }
    }
}