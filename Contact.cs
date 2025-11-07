/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/7/2025
 * SDC320L Week 5 Project
 * 
 * This is the Contact class for my Rolodex/Contacts console application.
 * Sets the base Contact information and display output format
 */

namespace RolodexApp
{

    //Abstract Base class: forces all inheritors to provide category and extras
    public abstract class Contact : IContactDisplay
    {
        //Unique ID for each contact assigned by ContactsList
        public int ContactID { get; set; }

        //Core parameters
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        //Primary communication information
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        protected Contact() { }

        // Protected full constructor for inheritors
        protected Contact(int id, string first, string last, string phone, string email)
        {
            ContactID = id;
            FirstName = first ?? string.Empty;
            LastName = last ?? string.Empty;
            Phone = phone ?? string.Empty;
            Email = email ?? string.Empty;
        }

        // Convenience property for full name
        public string FullName => $"{FirstName} {LastName}".Trim();

        //Abstraction: forces subclasses to define category and extras
        public abstract string GetCategory();
        protected abstract string FormatExtras();

        //Virtual display row with fixed columns for table-like listing
        public virtual string ToDisplayRow()
        {
            string id = ContactID.ToString().PadRight(4);
            string name = ($"{LastName}, {FirstName}").PadRight(21);
            string ph = (Phone ?? "").PadRight(15);
            string em = (Email ?? "").PadRight(26);
            string cat = $"[{GetCategory()}]".PadRight(11);
            return $"{id} {name} {ph} {em} {cat} {FormatExtras()}";
        }

        public override string ToString() => ToDisplayRow();
    }

    public class ContactsList
    {
        private readonly List<Contact> _contacts = new List<Contact>();

        //Auto-incrementing ID generator starting at 100
        private int _nextID = 100;

        public Contact AddContact(string first, string last, string phone, string email)
        {
            int newID = ++_nextID;
            var c = new FriendContact(newID, first, last, phone, email, nickname: ""); //default
            _contacts.Add(c);
            return c;
        }

        public Contact AddContact(string first, string last)
        {
            return AddContact(first, last, "", "");
        }

        public BusinessContact AddContact(string first, string last, string phone, string email,
                                          string company, string title)
        {
            var c = new BusinessContact(0, first, last, phone, email, company, title);
            Add(c);
            return c;
        }

        public FamilyContact AddContact(string first, string last, string phone, string email,
                                        string relationship, DateTime? birthday = null)
        {
            var c = new FamilyContact(0, first, last, phone, email, relationship, birthday);
            Add(c);
            return c;
        }

        public void Add(Contact c)
        {
            if (c == null) return;
            if (c.ContactID == 0) c.ContactID = ++_nextID;
            _contacts.Add(c);
        }

        // Correction from Week 2: ensues each field is updated correctly
        public bool UpdateContact(int contactID, string newFirst, string newLast, string newPhone,
                        string newEmail)
        {
            var c = FindById(contactID);
            if (c == null) return false;

            if (!string.IsNullOrWhiteSpace(newFirst)) c.FirstName = newFirst;
            if (!string.IsNullOrWhiteSpace(newLast)) c.FirstName = newLast;
            if (!string.IsNullOrWhiteSpace(newPhone)) c.FirstName = newPhone;
            if (!string.IsNullOrWhiteSpace(newEmail)) c.FirstName = newEmail;

            return true;
        }

        public bool DeleteContact(int contactID)
        {
            var c = FindById(contactID);
            if (c == null) return false;
            _contacts.Remove(c);
            return true;
        }

        public void DisplayContacts()
        {
            if (_contacts.Count == 0)
            {
                Console.WriteLine("No contacts\n");
                return;
            }

            PrintHeader();
            foreach (var c in _contacts)
                Console.WriteLine(c.ToDisplayRow());
        }

        public static void DisplayFromInterface(IEnumerable<IContactDisplay> items)
        {
            if (items == null) return;
            PrintHeader();
            foreach (var item in items)
                Console.WriteLine(item.ToDisplayRow());
        }

        public Contact FindById(int id)
        {
            for (int i = 0; i < _contacts.Count; i++)
                if (_contacts[i].ContactID == id) return _contacts[i];
            return null!;
        }

        private static void PrintHeader()
        {
            Console.WriteLine("ID   Last, First           Phone           Email                      [Category]  Extras…");
            Console.WriteLine("---- --------------------- --------------- -------------------------- ----------- ------------------------------------");
        }
    }
}
