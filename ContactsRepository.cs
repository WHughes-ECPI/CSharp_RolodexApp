/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/7/2025
 * SDC320L Week 5 Project
 * 
 *
 */
using System.Data.SQLite;

namespace RolodexApp
{
    public class ContactsRepository
    {
        private readonly string _connectionString;

        public ContactsRepository(string dbFile = "rolodex.db")
        {

            // Public constructor to initialize the repository with a database connection string
            _connectionString = $"Data Source={dbFile};Version=3;";
            Initialize();
        }

        private void Initialize()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Contacts (
                    ContactID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Phone TEXT,
                    Email TEXT,
                    Category TEXT NOT NULL,     -- 'Business', 'Family', 'Friend'
                    Company TEXT,
                    Title TEXT,
                    Relationship TEXT,
                    Birthday TEXT,
                    Nickname TEXT,
                    SocialHandle TEXT
                );";
            cmd.ExecuteNonQuery();
        }

        public int Add(Contact c)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Contacts 
                (FirstName, LastName, Phone, Email, Category, Company, Title, Relationship, Birthday, Nickname, SocialHandle)
                VALUES
                (@FirstName, @LastName, @Phone, @Email, @Category, @Company, @Title, @Relationship, @Birthday, @Nickname, @SocialHandle);
                SELECT last_insert_rowid();";

            // Common parameters
            cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
            cmd.Parameters.AddWithValue("@LastName", c.LastName);
            cmd.Parameters.AddWithValue("@Phone", c.Phone ?? "");
            cmd.Parameters.AddWithValue("@Email", c.Email ?? "");
            cmd.Parameters.AddWithValue("@Category", c.GetCategory());

            // initialize extras to blanks/nulls
            string company = "", title = "", relationship = "", nickname = "", social = "";
            object birthday = DBNull.Value;

            // Category-specific parameters
            if (c is BusinessContact bc)
            {
                company = bc.Company ?? "";
                title = bc.Title ?? "";
            }
            else if (c is FamilyContact fc)
            {
                relationship = fc.Relationship ?? "Family";
                if (fc.Birthday.HasValue)
                    // convert to string in ISO format for storage after entry
                    birthday = fc.Birthday.HasValue ? fc.Birthday.Value.ToString("MM/dd/yyyy") : (object)DBNull.Value;
            }
            else if (c is FriendContact frc)
            {
                nickname = frc.Nickname ?? "";
                social = frc.SocialHandle ?? "";
            }

            // Bind category-specific parameters
            cmd.Parameters.AddWithValue("@Company", company);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Relationship", relationship);
            cmd.Parameters.AddWithValue("@Birthday", birthday);
            cmd.Parameters.AddWithValue("@Nickname", nickname);
            cmd.Parameters.AddWithValue("@SocialHandle", social);

            var newId = Convert.ToInt32((long)cmd.ExecuteScalar()!);
            c.ContactID = newId;
            return newId;

        }

        public int Add(string first, string last, string phone, string email,
                       string catExtra1, string catExtra2, string category)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            using var cmd = new SQLiteCommand(conn);

            cmd.CommandText = @"
                INSERT INTO Contacts
                (FirstName, LastName, Phone, Email, Category, Company, Title, Relationship, Birthday, Nickname, SocialHandle)
                VALUES (@fn, @ln, @ph, @em, @cat, @co, @ti, @rel, @bd, @nn, @sh);
                SELECT last_insert_rowid();";

            string co="", ti="", rel="", nn="", sh="";
            object bd = DBNull.Value;

            switch ((category ?? "Friend").Trim())
            {
                case "Business":
                    co = catExtra1 ?? "";
                    ti = catExtra2 ?? "";
                    break;
                case "Family":
                    rel = catExtra1 ?? "Family";
                    if (!string.IsNullOrWhiteSpace(catExtra2) &&
                        DateTime.TryParse(catExtra2, out var parsed))
                        bd = parsed.ToString("yyyy-MM-dd");
                    break;
                default: // Friend
                    nn = catExtra1 ?? "";
                    sh = catExtra2 ?? "";
                    break;
            }

            cmd.Parameters.AddWithValue("@fn", first ?? "");
            cmd.Parameters.AddWithValue("@ln", last  ?? "");
            cmd.Parameters.AddWithValue("@ph", phone ?? "");
            cmd.Parameters.AddWithValue("@em", email ?? "");
            cmd.Parameters.AddWithValue("@cat", category ?? "Friend");
            cmd.Parameters.AddWithValue("@co",  co);
            cmd.Parameters.AddWithValue("@ti",  ti);
            cmd.Parameters.AddWithValue("@rel", rel);
            cmd.Parameters.AddWithValue("@bd",  bd);
            cmd.Parameters.AddWithValue("@nn",  nn);
            cmd.Parameters.AddWithValue("@sh",  sh);

            var newId = Convert.ToInt32((long)cmd.ExecuteScalar()!);
            return newId;
        }

        public Contact? GetById(int id)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Contacts WHERE ContactID = @ContactID;";
            cmd.Parameters.AddWithValue("@ContactID", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string category = reader.GetString(reader.GetOrdinal("Category"));
                switch (category)
                {
                    case "Business":
                        return new BusinessContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Company")),
                            reader.GetString(reader.GetOrdinal("Title"))
                        );

                    case "Family":
                        DateTime? birthday = null;
                        if (!reader.IsDBNull(reader.GetOrdinal("Birthday")))
                        {
                            birthday = DateTime.Parse(reader.GetString(reader.GetOrdinal("Birthday")));
                        }
                        return new FamilyContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Relationship")),
                            birthday
                        );

                    case "Friend":
                        return new FriendContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Nickname")),
                            reader.GetString(reader.GetOrdinal("SocialHandle"))
                        );

                    default:
                        throw new ArgumentException("Unknown contact category");
                }
            }

            return null; // Not found
        }

        public List<Contact> GetAll()
        {
            var contacts = new List<Contact>();

            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Contacts;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string category = reader.GetString(reader.GetOrdinal("Category"));
                switch (category)
                {
                    case "Business":
                        contacts.Add(new BusinessContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Company")),
                            reader.GetString(reader.GetOrdinal("Title"))
                        ));
                        break;

                    case "Family":
                        DateTime? birthday = null;
                        if (!reader.IsDBNull(reader.GetOrdinal("Birthday")))
                        {
                            birthday = DateTime.Parse(reader.GetString(reader.GetOrdinal("Birthday")));
                        }
                        contacts.Add(new FamilyContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Relationship")),
                            birthday
                        ));
                        break;

                    case "Friend":
                        contacts.Add(new FriendContact(
                            reader.GetInt32(reader.GetOrdinal("ContactID")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Nickname")),
                            reader.GetString(reader.GetOrdinal("SocialHandle"))
                        ));
                        break;
                }
            }

            return contacts;
        }

        // ContactsRepository.cs
        public bool UpdateContact(int contactID, string newFirst, string newLast, string newPhone, string newEmail)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            // 1) Read existing row
            using (var read = conn.CreateCommand())
            {
                read.CommandText = "SELECT FirstName, LastName, Phone, Email FROM Contacts WHERE ContactID = @id;";
                read.Parameters.AddWithValue("@id", contactID);

                using var r = read.ExecuteReader();
                if (!r.Read()) return false;

                // 2) Coalesce blanks to existing values
                string fn = string.IsNullOrWhiteSpace(newFirst) ? r.GetString(0) : newFirst;
                string ln = string.IsNullOrWhiteSpace(newLast)  ? r.GetString(1) : newLast;
                string ph = string.IsNullOrWhiteSpace(newPhone) ? r.GetString(2) : newPhone;
                string em = string.IsNullOrWhiteSpace(newEmail) ? r.GetString(3) : newEmail;

                // 3) Update with the final values
                using var upd = conn.CreateCommand();
                upd.CommandText = @"
                    UPDATE Contacts
                    SET FirstName = @fn,
                        LastName  = @ln,
                        Phone     = @ph,
                        Email     = @em
                    WHERE ContactID = @id;";
                upd.Parameters.AddWithValue("@fn", fn);
                upd.Parameters.AddWithValue("@ln", ln);
                upd.Parameters.AddWithValue("@ph", ph);
                upd.Parameters.AddWithValue("@em", em);
                upd.Parameters.AddWithValue("@id", contactID);

                return upd.ExecuteNonQuery() > 0;
            }
        }


        public bool DeleteContact(int contactID)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Contacts WHERE ContactID = @ContactID;";
            cmd.Parameters.AddWithValue("@ContactID", contactID);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public void DisplayContacts()
        {
            var list = GetAll();
            Console.WriteLine("ID   Last, First           Phone           Email                      [Category]  Extras…");
            Console.WriteLine("---- --------------------- --------------- -------------------------- ----------- ------------------------------------");
            foreach (var c in list)
                Console.WriteLine(c.ToDisplayRow());
        }
    }
}