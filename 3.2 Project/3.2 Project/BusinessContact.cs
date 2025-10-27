/************************************************************************** 
 * Author: Will Hughes
 * Date: 10/26/2025
 * SDC320L Week 3 Project
 * 
 * This is the BusinessContact class for my Rolodex/Contacts console application.
 * Adds the Company and Title properties to the base Contact Class output.
 * Is derived from the Contact abstract base class utilizing inheritance
 * and polymorphism.
 */

namespace RolodexApp
{
    public class BusinessContact : Contact
    {
        public string Company { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        //Full constructor
        public BusinessContact(int id, string first, string last, string phone, string email,
                    string company, string title) : base(id, first, last, phone, email)
        {
            Company = company ?? string.Empty;
            Title = title ?? string.Empty;
        }

        //Minimal constructor
        public BusinessContact(string first, string last)
            : base(0, first, last, "", "") { }

        //Clone constructor
        public BusinessContact(BusinessContact other)
            : this(0, other?.FirstName ?? "", other?.LastName ?? "",
                   other?.Phone ?? "", other?.Email ?? "", other?.Company ?? "", other?.Title ?? ""){ }
                             
        public override string GetCategory() => "Business";

        protected override string FormatExtras()
        {
            string company = $" {Company}".PadRight(18);
            string title = $" {Title}".PadRight(18);
            return $"{company} {title}";
        }
    }
}