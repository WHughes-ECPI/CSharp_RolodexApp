/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/1/2025
 * SDC320L Week 4 Project
 * 
 * This is the main Program for my Rolodex/Contacts console application.
 * This is the expanded Program for Week 4 including abstraction and 
 * constructors.
 */
namespace RolodexApp
{
    public class Program
    {
        static void Main()
        {
            //Banner
            Console.WriteLine("===============================================================");
            Console.WriteLine(" SDC320L - Project Week 4: Database Interaction");
            Console.WriteLine(" Rolodex / Contacts Application");
            Console.WriteLine(" Author: Will Hughes");
            Console.WriteLine("===============================================================\n");

            //Welcome message and basic instructions
            Console.WriteLine("Welcome to the Rolodex Application");
            Console.WriteLine("Instructions:");
            Console.WriteLine(" - Use the mini-menu to add/update/delete or display the list");

            var contacts = new ContactsRepository("rolodex.db");

            //Seed data into each class type
            var all = contacts.GetAll();
            if (all.Count == 0)
            {


                //Business
                contacts.Add(new BusinessContact(id: 0, first: "Alyssa", last: "Chen", phone: "555-0102",
                            email: "alyssa.chen@example.com", company: "Example Analytics", title: "Senior Analyst"));

                contacts.Add(new BusinessContact(id: 0, first: "Rohan", last: "Patel", phone: "555-0129",
                            email: "rohan.patel@example.com", company: "Google Cloud", title: "Solutions Architect"));

                //Family             
                contacts.Add(new FamilyContact(id: 0, first: "Marisol", last: "Diaz", phone: "555-0197",
                            email: "marisol.diaz@example.com", relationship: "Cousin", birthday: new DateTime(DateTime.Now.Year, 11, 14)));

                //Friend
                contacts.Add(new FriendContact(id: 0, first: "Nate", last: "Kim", phone: "555-0175",
                            email: "nk@example.com", nickname: "N8", socialHandle: "natek"));

                //Minimal Overloads
                contacts.Add(new FriendContact("Jordan", "Nguyen"));
                contacts.Add(new FamilyContact("Priya", "Singh"));
                contacts.Add(new BusinessContact("Diego", "Martinez"));
                contacts.Add(new FriendContact("Sofia", "Lopez"));
            }

            // Copy Constructor example
            var baseBiz = new BusinessContact(0, "Sam", "Taylor", "555-0147", "sam.taylor@example.com", "Tech Solutions", "Developer");
            var copyBiz = new BusinessContact(baseBiz) { Title = "Senior Developer" };
            contacts.Add(baseBiz);
            contacts.Add(copyBiz);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== Menu ===");
                Console.WriteLine("1) Add a contact");
                Console.WriteLine("2) Update a contact");
                Console.WriteLine("3) Delete a contact");
                Console.WriteLine("4) Display all contacts"); //virtual override polymorphism
                Console.WriteLine("5) Display via interface"); //(IContactDisplay polymorphism);
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Type B for Business, F for Family, R for Friend: ");
                        string type = (Console.ReadLine() ?? "").Trim().ToUpper();

                        //Input check for type of contact. Returns to menu if invalid
                        if (type != "B" && type != "F" && type != "R")
                        {
                            Console.WriteLine("Invalid type. Contact not added.");
                            break;
                        }
                        //Add a simple contact
                        Console.Write("First Name: ");
                        string first = ReadNonNull();
                        Console.Write("Last Name: ");
                        string last = ReadNonNull();
                        Console.Write("Phone: ");
                        string phone = ReadNonNull();
                        Console.Write("Email: ");
                        string email = ReadNonNull();

                        if (type == "B")
                        {
                            Console.Write("Company: ");
                            string company = ReadNonNull();
                            Console.Write("Title: ");
                            string title = ReadNonNull();
                            contacts.Add(first, last, phone, email, company, title, "Business");
                            Console.WriteLine("Business contact added.");
                            break;
                        }
                        else if (type == "F")
                        {
                            Console.Write("Relationship: ");
                            string relationship = ReadNonNull();
                            Console.Write("Birthday (MM/DD/YYYY) or leave blank: ");
                            string bdayInput = Console.ReadLine() ?? "";
                            DateTime? birthday = null;
                            if (DateTime.TryParse(bdayInput, out DateTime bday))
                                birthday = bday;

                            string birthdayText = birthday.HasValue ? birthday.Value.ToString("MM/dd/yyyy") : "";
                            contacts.Add(first, last, phone, email, relationship, birthdayText, "Family");
                            Console.WriteLine("Family contact added.");
                            break;
                        }
                        else if (type == "R")
                        {
                            Console.Write("Nickname: ");
                            string nickname = ReadNonNull();
                            Console.Write("Social Handle: ");
                            string socialHandle = ReadNonNull();
                            contacts.Add(first, last, phone, email, nickname, socialHandle, "Friend");
                            Console.WriteLine("Friend contact added.");
                            break;
                        }

                        Console.WriteLine("Contact added.");
                        break;

                    case "2":
                        //Update contact
                        Console.Write("Enter Contact ID to update: ");
                        if (int.TryParse(Console.ReadLine(), out int upId))
                        {
                            Console.WriteLine("New first name (leave blank to keep current): ");
                            string newFirst = Console.ReadLine() ?? "";
                            Console.WriteLine("New last name (leave blank to keep current): ");
                            string newLast = Console.ReadLine() ?? "";
                            Console.WriteLine("New phone (leave blank to keep current): ");
                            string newPhone = Console.ReadLine() ?? "";
                            Console.WriteLine("New email (leave blank to keep current): ");
                            string newEmail = Console.ReadLine() ?? "";

                            bool ok = contacts.UpdateContact(upId, newFirst, newLast, newPhone, newEmail);
                            Console.WriteLine(ok ? "Contact updated." : "Contact not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID.");
                        }
                        break;

                    case "3":
                        //Delete contact
                        Console.WriteLine("Enter Contact ID to delete: ");
                        if (int.TryParse(Console.ReadLine() ?? "", out int delId))
                        {
                            bool ok = contacts.DeleteContact(delId);
                            Console.WriteLine(ok ? "Contact deleted." : "Contact not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID.");
                        }
                        break;

                    case "4":
                        //Abstract methods in action
                        contacts.DisplayContacts();
                        break;

                    case "5":
                        //Polymorphism via interface
                        var display = new List<IContactDisplay>
                        {
                            new BusinessContact(0, "Priya", "Singh", "555-0190", "priya.singh@exmaple.com", "Tailwind Traders", "PM"),
                            new FamilyContact(0, "Diego", "Martinez", "555-0193", "diego.martinez@example.com", "Brother", new DateTime(DateTime.Now.Year, 12, 03)),
                            new FriendContact(0, "Sofia", "Lopez", "555-0177", "sofia.lopez@example.com", "Sofi", "sofiaL")
                        };

                        ContactsList.DisplayFromInterface(display);
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Application Closed. GoodBye!");
                        break;

                    //catch for invalid menu choice
                    default:
                        Console.WriteLine("Please choose 0, 1, 2, 3, 4, or 5.");
                        break;

                }
            }
        }

        private static string ReadNonNull()
        {
            string s = Console.ReadLine() ?? "";
            return string.IsNullOrWhiteSpace(s) ? "blank" : s.Trim();
        }
    }
}