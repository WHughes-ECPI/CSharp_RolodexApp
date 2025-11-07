/************************************************************************** 
 * Author: Will Hughes
 * Date: 2025-10-16
 * SDC320L
 * Project Week 2
 * 
 * This is the main Program for my Rolodex/Contacts console application.
 * This is the expanded Program for Week 2 including Interface and 
 * polymorphism introduced.
 */

using System;

public interface IContactDisplay
{
    //Returns a single formatted line for table-like listing
    string ToDisplayRow();

    //Returns the category label for the contact
    string GetCategory();
}

public class Contact : IContactDisplay
{
    public int ContactID { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Contact(int id, string first, string last, string phone, string email)
    {
        ContactID = id;
        FirstName = first ?? string.Empty;
        LastName = last ?? string.Empty;
        Phone = phone ?? string.Empty;
        Email = email ?? string.Empty;
    }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public virtual string GetCategory() => "General";

    public virtual string ToDisplayRow()
    {
        string id = ContactID.ToString().PadRight(4);
        string name = ($"{LastName}, {FirstName}").PadRight(21);
        string ph = (Phone ?? "").PadRight(14);
        string em = (Email ?? "").PadRight(26);
        string cat = $"[{GetCategory()}]".PadRight(12);
        return $"{id} {name} {ph} {em} {cat}";
    }
}

//Using inheritance for specialized contacts
public class BusinessContact : Contact
{
    public string Company { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    public BusinessContact(
            int id, string first, string last, string phone, string email, string company, string title)
            : base(id, first, last, phone, email)
    {
        Company = company ?? string.Empty;
        Title = title ?? string.Empty;
    }
    public override string GetCategory() => "Business";


    public override string ToDisplayRow()
    {
        //Overrides base formatting to include company/title through polymorphism
        string baseRow = base.ToDisplayRow();
        string company = $" {Company}".PadRight(18);
        string title = $" {Title}".PadRight(18);
        return $"{baseRow} {company} {title}";
    }

}

public class FamilyContact : Contact
{
    public string Relationship { get; set; } = "Family";

    public FamilyContact(
            int id, string first, string last, string phone, string email,
            string relationship) : base(id, first, last, phone, email)
    {
        Relationship = relationship ?? "Family";
    }

    public override string GetCategory() => "Family";

    public override string ToDisplayRow()
    {
        //Adds the relationship parameter using polymorphism
        string baseRow = base.ToDisplayRow();
        string rel = $" {Relationship}".PadRight(18);
        return $"{baseRow} {rel}";
    }
}

public class FriendContact : Contact
{
    public string Nickname { get; set; } = string.Empty;

    public FriendContact(
            int id, string first, string last, string phone, string email,
            string nickname) : base(id, first, last, phone, email)
    {
        Nickname = nickname ?? string.Empty;
    }

    public override string GetCategory() => "Friend";


    public override string ToString()
    {
        //Adds nickname parameter utilizing polymorphism
        string baseRow = base.ToDisplayRow();
        string nick = string.IsNullOrWhiteSpace(Nickname) ? "" : $" \"{Nickname}\"";
        nick = nick.PadRight(18);
        return $"{baseRow} {nick}";
    }  
}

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
                    if (string.IsNullOrEmpty(first))
                    {
                        first = "blank";
                    }
                    Console.Write("Last name: ");
                    string last = Console.ReadLine();
                    if (string.IsNullOrEmpty(last))
                    {
                        last = "blank";
                    }
                    Console.Write("Phone Number: ");
                    string phone = Console.ReadLine();
                    if (string.IsNullOrEmpty(phone))
                    {
                        phone = "blank";
                    }
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    if (string.IsNullOrEmpty(email))
                    {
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