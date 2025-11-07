/************************************************************************** 
 * Author: Will Hughes
 * Date: 2025-10-12
 * SDC320L
 * Project Week 1
 * 
 * This is the Contacts class for my Rolodex/Contacts console application.
 * Contains the AddContact, UpdateContact, DeleteContact, and DisplayContact
 * methods for the application to run.
 */

public class Contact
{
    //A unique ID for each contact
    public int ContactID { get; set; }

    //Main parameters
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Contact(int id, string first, string last, string phone, string email)
    {
        ContactID = id;
        FirstName = first;
        LastName = last;
        Phone = phone;
        Email = email;
    }
}

public class ContactsList
{
    //List to hold all contacts entered into application
    private List<Contact> _contacts = new List<Contact>();

    //parameter to assign new IDs to new entries
    private int _nextID = 100;

    //Add comand
    public void AddContact(string first, string last, string phone, string email)
    {
        _nextID++;
        Contact c = new Contact(_nextID, first, last, phone, email);
        _contacts.Add(c);
    }

    //Update command
    public bool UpdateContact(int contactID, string newFirst, string newLast, string newPhone, string newEmail)
    {
        Contact c = FindById(contactID);
        if (c == null) return false;

        if (!string.IsNullOrWhiteSpace(newFirst)) c.FirstName = newFirst;
        if (!string.IsNullOrWhiteSpace(newLast)) c.LastName = newLast;
        if (!string.IsNullOrWhiteSpace(newPhone)) c.Phone = newPhone;
        if (!string.IsNullOrWhiteSpace(newEmail)) c.Email = newEmail;

        return true;
    }

    //Delete command
    public bool DeleteContact(int contactID)
    {
        Contact c = FindById(contactID);
        if (c == null) return false;
        _contacts.Remove(c);
        return true;
    }

    //Display command
    public void DisplayContacts()
    {
        if (_contacts.Count == 0)
        {
            Console.WriteLine("No contacts");
            return;
        }

        Console.WriteLine("ID   Last, First         Phone           Email");
        Console.WriteLine("---- ------------------- --------------- ------------------------");
        for (int i = 0; i < _contacts.Count; i++)
        {
            Contact c = _contacts[i];

            string id = c.ContactID.ToString().PadRight(4);
            string name = (c.LastName + ", " + c.FirstName).PadRight(21);
            string ph = (c.Phone ?? "").PadRight(14);
            string em = (c.Email ?? "").PadRight(26);

            Console.WriteLine(id + " " + name + " " + ph + " " + em);
        }
    }
    
    private Contact FindById(int id)
    {
        for (int i = 0; i < _contacts.Count; i++)
        {
            if (_contacts[i].ContactID == id) return _contacts[i];
        }
        return null;
    }
}