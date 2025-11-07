/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/7/2025
 * SDC320L Week 5 Project
 * 
 * This is the Contact class for my Rolodex/Contacts console application.
 * Adds the Relationship and Birthday properties to the base Contact Class output.
 * Is derived from the Contact abstract base class utilizing inheritance
 */

namespace RolodexApp
{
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

        //Minimal overload
        public FamilyContact(string first, string last)
            : base(0, first, last, "", "") { }

        //Copy constructor
        public FamilyContact(FamilyContact other)
            : this(0, other?.FirstName ?? "", other?.LastName ?? "",
                   other?.Phone ?? "", other?.Email ?? "", other?.Relationship ?? "Family", other?.Birthday) { }

        public override string GetCategory() => "Family";

        protected override string FormatExtras()
        {
            string rel = $" {Relationship}".PadRight(18);
            string bday = (Birthday.HasValue ? $" {Birthday.Value:MM/dd/yyyy}" : " ").PadRight(12);
            return $"{rel} {bday}";
        }
    }
}