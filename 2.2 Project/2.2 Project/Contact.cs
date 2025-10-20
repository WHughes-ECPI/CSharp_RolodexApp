/************************************************************************** 
 * Author: Will Hughes
 * Date: 10/19/2025
 * SDC320L Week 1 Project
 * 
 * This is the Contacts class for my Rolodex/Contacts console application.
 * Sets the base Contact information and display output format
 */

namespace RolodexApp
{
    //Interface contract for displayable contacts
    public interface IContactDisplay
    {
        string ToDisplayRow();
        string GetCategory();   
    }

    //Base class for all contacts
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

        protected Contact(int id, string first, string last, string phone, string email)
        {
            ContactID = id;
            FirstName = first ?? string.Empty;
            LastName = last ?? string.Empty;
            Phone = phone ?? string.Empty;
            Email = email ?? string.Empty;
        }

        public string FullName => $"{FirstName} {LastName}".Trim();

        //Virtual category that derived classes override
        public virtual string GetCategory() => "General";

        //Virtual display row with fixed columns for table-like listing
        public virtual string ToDisplayRow()
        {
            string id = ContactID.ToString().PadRight(4);
            string name = ($"{LastName}, {FirstName}").PadRight(21);
            string ph = (Phone ?? "").PadRight(14);
            string em = (Email ?? "").PadRight(26);
            string cat = $"[{GetCategory()}]".PadRight(12);
            return $"{id} {name} {ph} {em} {cat}";
        }

        public override string ToString() => ToDisplayRow();
    }

    public class ContactsList
    {
        private readonly List<Contact> _contacts = new List<Contact>();

        //Auto-incrementing ID generator
        private int _nextID = 100;

        public Contact AddContact(string first, string last, string phone, string email)
        {
            int newID = ++_nextID;
            var c = new FriendContact(newID, first, last, phone, email, nickname: ""); //default
            _contacts.Add(c);
            return c;
        }

        public void Add(Contact c)
        {
            if (c == null) return;
            if (c.ContactID == 0) c.ContactID = ++_nextID;
            _contacts.Add(c);
        }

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
            return null;
        }

        private static void PrintHeader()
        {
            Console.WriteLine("ID   Last, First         Phone           Email                      [Category]  Extras…");
            Console.WriteLine("---- ------------------- --------------- -------------------------- ----------- ------------------------------------");
        }
    }

    public class BusinessContact : Contact
    {
        public string Company { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public BusinessContact(int id, string first, string last, string phone, string email,
                    string company, string title) : base(id, first, last, phone, email)
                    {
                        Company = company ?? string.Empty;
                        Title = title ?? string.Empty;
                    }

        public override string GetCategory() => "Business";

        public override string ToDisplayRow()
        {
            string baseRow = base.ToDisplayRow();
            string company = $" {Company}".PadRight(18);
            string title = $" {Title}".PadRight(18);
            return $"{baseRow} {company} {title}";
        }
    }

    public class FamilyContact : Contact
    {
        public string Relationship { get; set; } = "Family";
        public DateTime? Birthday { get; set; }

        public FamilyContact(int id, string first, string last, string phone, string email,
                    string relationship, DateTime? birthday = null) : base(id, first, last, phone, email)
                {
                    Relationship = string.IsNullOrWhiteSpace(relationship) ? "Family" : relationship;
                    Birthday = birthday;
                }

                public override string GetCategory() => "Family";

                public override string ToDisplayRow()
                {
                    string baseRow = base.ToDisplayRow();
                    string rel = $" {Relationship}".PadRight(18);
                    string bday = (Birthday.HasValue ? $" {Birthday.Value:MM/dd}" : " ").PadRight(12);
                    return $"{baseRow} {rel} {bday}";
                }
    }

    public class FriendContact : Contact
    {
        public string Nickname { get; set; } = string.Empty;
        public string SocialHandle { get; set; } = string.Empty;

        public FriendContact(int id, string first, string last, string phone, string email,
                    string nickname, string socialHandle = "") : base(id, first, last, phone, email)
                {
                    Nickname = nickname ?? string.Empty;
                    SocialHandle = socialHandle ?? string.Empty;
                }

                public override string GetCategory() => "Friend";

                public override string ToDisplayRow()
                {
                    string baseRow = base.ToDisplayRow();
                    string nick = (string.IsNullOrWhiteSpace(Nickname) ? "" : $" \"{Nickname}\"").PadRight(18);
                    string soc = (string.IsNullOrWhiteSpace(SocialHandle) ? "" : $" @{SocialHandle}").PadRight(18);
                    return $"{baseRow} {nick} {soc}";
                }
    }

}
